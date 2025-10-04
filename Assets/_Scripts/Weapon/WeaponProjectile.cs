using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponProjectile : MonoBehaviour {
    // ============ WEAPON DATA & TARGETING ============
    private WeaponData weaponData;                      // Dữ liệu vũ khí
    private LayerMask targetLayer;                      // Layer mục tiêu có thể tấn công

    // ============ PROJECTILE SETTINGS ============
    [Header("-------------Projectile Settings-------------")]
    public float maxLifeTime = 1f;                    // Thời gian tồn tại tối đa
    private Vector3 direction;                          // Hướng bay của projectile
    private float timer;                                // Bộ đếm thời gian
    public float rotateSpeed;                           // Tốc độ xoay (nếu có)

    // ============ PHYSICS & OWNER REFERENCES ============
    private Rigidbody _rigidbody;                       // Rigidbody component
    private GameObject owner;                           // Người sở hữu projectile
    public bool checkRotate;                            // Có xoay projectile hay không
    public bool checkBoome;
    private bool isPlayerProjectile = false;            // Kiểm tra đây có phải projectile của player không

    // ============ COLLISION SETTINGS ============
    private Collider shooterCollider;                   // Collider của người bắn
    private Collider projectileCollider;                // Collider của projectile
    public float ignoreCollisionTime = 4f;            // Thời gian ignore collision với shooter

    // ============ GIFT SCALING SETTINGS ============
    [Header("------------Gift Scaling Settings------------")]
    public float scaleUpDuration = 0.3f;                // Thời gian scale up
    private Vector3 normalScale = new Vector3(20, 20, 20);  // Scale bình thường
    private Vector3 giftScale = new Vector3(100, 100, 100); // Scale khi có gift

    private Coroutine scaleCoroutine;                   // Coroutine scaling
    private bool hasGift;                               // Có gift active không
    private HashSet<GameObject> hitTargets = new HashSet<GameObject>(); // Danh sách target đã trúng

    public MeshFilter mesh;
    // ============ BOOMERANG SETTINGS ============
    private bool returning = false;          // Đang quay về?
    private Vector3 startPos;                // Vị trí bắt đầu ném
    public float maxBoomerangDistance = 5f; // Khoảng cách tối đa

    private void Awake() {
        mesh = GetComponent<MeshFilter>();
        _rigidbody = GetComponent<Rigidbody>();
        projectileCollider = GetComponent<Collider>();
    }
    private void Start() {
        // Chỉ áp dụng scaling theo weapon index nếu owner là Player
        if (owner != null && owner.CompareTag(Params.PlayerTag)) {
            if (DataManager.Ins != null) {
                int wpIndex = DataManager.Ins.GetEquippedWeapon();
                if (wpIndex == 4) {
                    // Debug.LogError("Plane weapon equipped");
                    transform.localScale = new Vector3(6, 6, 6);
                }
                else {
                    // Debug.LogError("Not plane weapon");
                    transform.localScale = new Vector3(20, 20, 20);
                }
            }
        }
    }

    // Thiết lập ignore collision tạm thời với shooter    
    private void SetupIgnoreCollision() {
        if (owner != null && projectileCollider != null) {
            // Lấy collider của người bắn
            shooterCollider = owner.GetComponent<Collider>();

            if (shooterCollider != null) {
                // Bỏ qua va chạm với người bắn
                Physics.IgnoreCollision(projectileCollider, shooterCollider, true);

                // Sau một khoảng thời gian thì cho phép va chạm trở lại
                StartCoroutine(EnableCollisionAfterDelay());
            }
            else {
                Debug.LogWarning($"Shooter {owner.name} không có Collider!");
            }
        }
    }

    // Xử lý khi trúng player    
    private void HandlePlayerHit(Collider other) {
        EnemyAI actor = owner.GetComponent<EnemyAI>();
        SampleController.instance.spawnEnemy.canSpawn = false;
        actor.AddCoin(1);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.CharacterDie);
            AudioManager.Ins.PlaySound(SoundData.SoundName.GameFail);
        }
    }

    // Xử lý khi trúng enemy    
    private void HandleEnemyHit(Collider other) {
        // Lấy AI của mục tiêu bị bắn
        EnemyAI targetEnemy = other.GetComponent<EnemyAI>();

        // Lấy thông tin chủ bắn
        PlayerController playerShooter = owner.GetComponent<PlayerController>();
        EnemyAI enemyShooter = owner.GetComponent<EnemyAI>();

        if (targetEnemy != null) {
            // Giết mục tiêu
            targetEnemy.Die();

            // Nếu chủ bắn là Player
            if (playerShooter != null) {
                playerShooter.AddCoin(1);
                // Debug.Log($"Player coin: {playerShooter.GetCoin()}");
            }
            // Nếu chủ bắn là Enemy
            else if (enemyShooter != null) {
                enemyShooter.AddCoin(1);
                // Debug.Log($"Enemy coin: {enemyShooter.GetCoin()}");
            }

            //Play SFX Die
            if (AudioManager.Ins != null) {
                AudioManager.Ins.PlaySound(SoundData.SoundName.CharacterDie);
            }
        }
    }

    // Deactivate projectile và reset trạng thái    
    void Deactivate() {
        // Reset ignore collision trước khi deactivate
        if (shooterCollider != null && projectileCollider != null) {
            Physics.IgnoreCollision(projectileCollider, shooterCollider, false);
        }

        // Stop tất cả coroutines
        StopAllCoroutines();

        // Reset danh sách target đã trúng
        hitTargets.Clear();

        gameObject.SetActive(false);
    }

    // Đảm bảo reset collision khi object bị disable    
    private void OnDisable() {
        // Đảm bảo reset collision khi object bị disable
        if (shooterCollider != null && projectileCollider != null) {
            Physics.IgnoreCollision(projectileCollider, shooterCollider, false);
        }
    }

    // Kích hoạt lại collision sau delay    
    private IEnumerator EnableCollisionAfterDelay() {
        yield return new WaitForSeconds(ignoreCollisionTime);

        // Kiểm tra lại để đảm bảo các object vẫn tồn tại
        if (shooterCollider != null && projectileCollider != null && gameObject.activeInHierarchy) {
            Physics.IgnoreCollision(projectileCollider, shooterCollider, false);
        }
    }

    // Kiểm tra và áp dụng hiệu ứng gift nếu owner có gift    
    private void CheckAndApplyGiftEffect() {
        // Kiểm tra owner có implement IGiftReceiver không
        IGiftReceiver giftReceiver = owner.GetComponent<IGiftReceiver>();

        if (giftReceiver != null && giftReceiver.HasGift()) {
            // Scale từ bình thường lên Gift size
            if (owner != null && owner.CompareTag(Params.PlayerTag)) {
                if (DataManager.Ins != null) {
                    int wpIndex = DataManager.Ins.GetEquippedWeapon();
                    if (wpIndex == 4) {
                        StartSmoothScaling(new Vector3(6, 6, 6), new Vector3(15, 15, 15));
                    }
                    else {
                        StartSmoothScaling(normalScale, giftScale);
                    }
                }
            }
            else {
                StartSmoothScaling(normalScale, giftScale);
            }
            Debug.Log($"{owner.name} has Gift! Projectile scaling up!");
        }
        else {
            // Scale bình thường
            transform.localScale = normalScale;
        }
    }

    // Bắt đầu smooth scaling từ scale hiện tại đến scale mới    
    private void StartSmoothScaling(Vector3 fromScale, Vector3 toScale) {
        // Stop coroutine cũ nếu có
        if (scaleCoroutine != null) {
            StopCoroutine(scaleCoroutine);
        }

        // Set scale ban đầu
        transform.localScale = fromScale;

        // Start scaling
        scaleCoroutine = StartCoroutine(SmoothScaleCoroutine(fromScale, toScale));
    }

    // Coroutine thực hiện smooth scaling    
    private IEnumerator SmoothScaleCoroutine(Vector3 fromScale, Vector3 toScale) {
        float elapsed = 0f;

        while (elapsed < scaleUpDuration) {
            elapsed += Time.deltaTime;
            float t = elapsed / scaleUpDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(fromScale, toScale, smoothT);

            yield return null;
        }

        // Đảm bảo scale chính xác
        transform.localScale = toScale;
        scaleCoroutine = null;
    }

    // Update - xử lý thời gian tồn tại và rotation    
    void Update() {
        // if (mesh.mesh.name == "Plane Instance") {
        //     // Debug.LogError("Plane6");
        //     transform.localScale = new Vector3(6, 6, 6);
        // }
        timer += Time.deltaTime;
        if (timer >= maxLifeTime) {
            Deactivate();
        }

        // Xử lý rotation
        if (checkRotate) {
            transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
        }
        else {
            Quaternion offset = Quaternion.Euler(90f, 180f, 0f);
            transform.rotation = Quaternion.LookRotation(direction) * offset;
        }
        // --- Boomerang logic ---
        if (checkBoome) {
            float traveled = Vector3.Distance(startPos, transform.position);

            if (!returning && traveled >= maxBoomerangDistance) {
                returning = true;
            }

            if (returning && owner != null) {
                Vector3 dirBack = (owner.transform.position - transform.position).normalized;
                direction = dirBack;

                if (Vector3.Distance(transform.position, owner.transform.position) < 0.5f) {
                    Deactivate(); // về tay thì biến mất
                }
            }
        }
    }

    // FixedUpdate - di chuyển projectile    
    private void FixedUpdate() {
        _rigidbody.linearVelocity = direction * weaponData.speed;
    }

    // Bắn projectile với hướng, layer mục tiêu, dữ liệu vũ khí và owner
    public void Launch(Vector3 direction, LayerMask targetLayer, WeaponData weaponData, GameObject owner) {
        this.direction = direction.normalized;
        this.targetLayer = targetLayer;
        this.weaponData = weaponData;
        this.owner = owner;
        this.timer = 0f;

        // Kiểm tra xem đây có phải projectile của player không
        if (owner != null) {
            isPlayerProjectile = owner.CompareTag(Params.PlayerTag);
        }

        // Thiết lập ignore collision với người bắn
        SetupIgnoreCollision();

        // Thiết lập rotation ban đầu
        if (!checkRotate && this.direction.sqrMagnitude > 1e-6f) {
            transform.rotation = Quaternion.LookRotation(this.direction);
        }
        else if (checkRotate) {
            // Khi checkRotate = true → spawn với góc (90, 0, 0)
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
        gameObject.SetActive(true);

        // Kiểm tra trạng thái gift của owner
        IGiftReceiver giftReceiver = owner.GetComponent<IGiftReceiver>();
        hasGift = giftReceiver != null && giftReceiver.HasGift();

        // Áp dụng hiệu ứng gift nếu có
        CheckAndApplyGiftEffect();

        // --- Boomerang setup ---
        if (checkBoome) {
            maxLifeTime = 5f;
            startPos = transform.position;
            returning = false;
        }
    }

    // Xử lý khi trigger với collider khác
    private void OnTriggerEnter(Collider other) {
        // Kiểm tra xem có phải target layer không
        if (((1 << other.gameObject.layer) & targetLayer) != 0) {
            // Nếu đã trúng target này rồi thì bỏ qua (cho gift)
            if (hitTargets.Contains(other.gameObject)) return;
            hitTargets.Add(other.gameObject);

            // Thông báo về va chạm nếu là projectile của player
            if (isPlayerProjectile) {
                // Gọi static method để thông báo cho WeaponAttack
                WeaponAttack.NotifyPlayerWeaponHitEnemy(other.gameObject);
            }

            // Xử lý theo tag của target
            if (other.CompareTag(Params.PlayerTag)) {
                HandlePlayerHit(other);
            }
            else if (other.CompareTag(Params.BotTag)) {
                HandleEnemyHit(other);
            }

            // Deactivate nếu không có gift (projectile thường)
            if (!hasGift && !checkBoome) {
                Deactivate();
            }
            // Đối với boomerang, chỉ deactivate khi đang returning và về gần owner
            else if (checkBoome && returning && Vector3.Distance(transform.position, owner.transform.position) < 0.5f) {
                Deactivate();
            }
        }
    }
}