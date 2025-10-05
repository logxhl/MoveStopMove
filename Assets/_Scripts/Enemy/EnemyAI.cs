using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour, IGiftReceiver {
    [Header("-----------Weapon Visual-----------")]
    public GameObject weaponHandVisual; // Kéo vũ khí trên tay enemy vào đây
    // ============ MOVE SETTINGS ============
    [Header("-----------Move Settings-----------")]
    public float moveSpeed = 5f;                       // Tốc độ di chuyển
    public float wanderChangeDirTime = 2.5f;           // Thời gian đổi hướng khi đi lang thang

    // ============ REFERENCES ============
    [Header("-----------References-----------")]
    public WeaponAttack weaponAttack;                  // Tham chiếu controller tấn công
    public AnimationController animationController;    // Tham chiếu controller animation

    // ============ AI STATE ============
    private Vector3 wanderDir;                         // Hướng di chuyển khi đi lang thang
    private float moveTimer = 0f;                      // Bộ đếm thời gian di chuyển
    private float wanderTimer;                         // Bộ đếm thời gian đổi hướng
    private EnemyState state = EnemyState.Run;         // Trạng thái hiện tại của enemy
    public event Action OnDie;                         // Sự kiện khi enemy chết

    // ============ FLAGS ============
    private bool isPlayerAlive = true;                 // Cờ kiểm tra player còn sống
    private bool isGift = false;                       // Cờ kiểm tra enemy đang có gift

    // ============ COIN ============
    [Header("-----------Coin Settings-----------")]
    private int coin = 0;                              // Số coin hiện tại của enemy
    public TextMeshProUGUI coinText;                   // Text hiển thị coin
    public WeaponProjectile weaponProjectile;          // Tham chiếu projectile của enemy
    private Vector3 defaultThrow;                      // Vị trí gốc khi ném vũ khí

    // ============ GIFT SYSTEM ============
    private bool originalWeaponRotateState = true;     // Trạng thái xoay mặc định của weapon

    // ============ COLOR ============
    [Header("-----------Color Info-----------")]
    public Color currentColor = Color.white;           // Màu hiện tại của enemy
    public Image coinImage;
    public TextMeshProUGUI nameText;

    [SerializeField] private SkinnedMeshRenderer skinnedRenderer;

    private void OnEnable() {
        if (SampleController.instance != null) {
            SampleController.instance.RegisterEnemyAI(this);
        }
    }

    private void OnDisable() {
        if (SampleController.instance != null) {
            SampleController.instance.UnregisterEnemyAI(this);
        }
    }

    private void Start() {
        if (weaponAttack != null && weaponAttack.GetThrowOrigin() != null) {
            defaultThrow = weaponAttack.GetThrowOrigin().position;
        }

        ChooseRandomDirection();

        // Khởi tạo trạng thái xoay ban đầu của weapon
        if (weaponProjectile != null) {
            weaponProjectile.checkRotate = originalWeaponRotateState;
        }
    }

    // Gọi từ SampleController
    public void HandleUpdateEnemy() {
        if (state == EnemyState.Dead) return;

        // ===== Kiểm tra player còn sống không =====
        if (SampleController.instance != null && !SampleController.instance.IsPlayerAlive) {
            state = EnemyState.Idle;
            weaponAttack.SetCanAttack(false);
            animationController.SetIdleAnimation();
            return;
        }

        // ===== Tìm mục tiêu gần nhất trong bán kính tấn công =====
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            weaponAttack.GetAttackRadius(),
            weaponAttack.GetTargetLayer()
        );

        Transform closestTarget = null;
        float minDist = float.MaxValue;

        foreach (Collider hit in hits) {
            if (hit.gameObject == gameObject) continue;
            if (!hit.gameObject.activeSelf) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < minDist) {
                minDist = dist;
                closestTarget = hit.transform;
            }
        }

        // ===== Nếu có mục tiêu và đã sẵn sàng tấn công =====
        if (closestTarget != null && weaponAttack.GetAttackCooldown() <= 0f) {
            state = EnemyState.Attack;
            weaponAttack.SetCanAttack(true);
            moveTimer = 0f;
        }
        else {
            if (animationController.IsPlayingUnStopAnimation || animationController.IsPlayingSpecialAnimation)
                return;

            // ===== Đi lang thang =====
            state = EnemyState.Idle;
            weaponAttack.SetCanAttack(false);

            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0) {
                ChooseRandomDirection();
            }

            if (moveTimer > 0) {
                state = EnemyState.Run;
                moveTimer -= Time.deltaTime;
                transform.Translate(wanderDir * moveSpeed * Time.deltaTime, Space.World);
                transform.forward = wanderDir;
                animationController.SetRunAnimation();
            }
            else {
                moveTimer = 0f;
                animationController.SetIdleAnimation();
            }
        }
    }

    // ===== Chọn hướng đi ngẫu nhiên khi lang thang =====
    private void ChooseRandomDirection() {
        moveTimer = Random.Range(2f, 4f);
        float angleDeg = Random.Range(0f, 360f);
        float angleRad = angleDeg * Mathf.Deg2Rad;
        wanderDir = new Vector3(Mathf.Cos(angleRad), 0, Mathf.Sin(angleRad)).normalized;
        wanderTimer = wanderChangeDirTime + Random.Range(-0.5f, 0.5f);
    }

    // Ẩn vũ khí trên tay trong một khoảng thời gian rồi hiện lại
    public void HideWeaponForSeconds(float seconds = 1f) {
        if (weaponHandVisual != null && weaponHandVisual.activeSelf) {
            weaponHandVisual.SetActive(false);
            CancelInvoke(nameof(ShowWeaponInHand));
            Invoke(nameof(ShowWeaponInHand), seconds);
        }
    }
    private void ShowWeaponInHand() {
        if (weaponHandVisual != null) weaponHandVisual.SetActive(true);
    }

    // ===== Xử lý khi enemy chết =====
    public void Die() {
        state = EnemyState.Dead;
        animationController.SetDeadAnimation();
        DisablePhysics();

        // Gọi SampleController quản lý
        if (SampleController.instance != null) {
            SampleController.instance.OnEnemyDie(this);
        }

        Invoke(nameof(SetDeactiveGameObj), 2f);
    }

    private void SetDeactiveGameObj() => gameObject.SetActive(false);

    // ===== Reset trạng thái AI =====
    public void ResetAI() {
        state = EnemyState.Run;
        if (animationController != null)
            animationController.Reset();
        moveTimer = 0f;
        wanderTimer = 0f;
    }

    public bool HasListeners() {
        return OnDie != null;
    }

    // ===== Xử lý va chạm =====
    private void OnCollisionStay(Collision other) {
        if (other.gameObject.CompareTag(Params.WallTag) || other.gameObject.CompareTag(Params.BotTag)) {
            ChooseRandomDirection();
        }
    }

    // ===== Hệ thống coin =====
    public void AddCoin(int amount) {
        coin += amount;
        coinText.text = coin.ToString();
    }

    public int GetCoin() {
        return coin;
    }

    // ===== Xử lý trigger =====
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hammer")) {
            DisablePhysics();
            if (SampleController.instance.spawnEnemy.GetRemainingCount() == 1) {
                int coinPlayer = SampleController.instance.player.GetCoin() + 100;
                SampleController.instance.SaveCoin(coinPlayer);
            }
        }
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag(Params.GiftTag)) {
            ActivateGift();
        }
    }

    // ============ GIFT SYSTEM INTERFACE ============
    public bool HasGift() {
        return isGift;
    }

    public Vector3 GetGiftProjectileScale() {
        return new Vector3(100, 100, 100);
    }

    public Vector3 GetNormalProjectileScale() {
        return new Vector3(20, 20, 20);
    }

    public void ActivateGift() {
        if (!isGift) {
            isGift = true;

            weaponAttack.PushThrowOrigin(1f);
            weaponAttack.SetAttackRadius(7f);

            if (weaponProjectile != null) {
                weaponProjectile.checkRotate = false;
            }
        }
    }

    public void DeactivateGift() {
        if (isGift) {
            isGift = false;
            Debug.Log($"Enemy {gameObject.name} Gift ended. Weapon behavior reset to original.");

            // Reset sức mạnh tấn công về mặc định
            weaponAttack.ResetThrowOrigin();
            weaponAttack.SetAttackRadius(5f);

            // Khôi phục trạng thái ban đầu của weapon
            if (weaponProjectile != null) {
                weaponProjectile.checkRotate = originalWeaponRotateState;
                Debug.Log($"Weapon restored to original state (checkRotate = {originalWeaponRotateState})");
            }
        }
    }

    public void SetDefault() {
        DeactivateGift();
    }

    // ===== Vô hiệu hóa physics sau khi chết =====
    private void DisablePhysics() {
        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider col in cols) {
            col.enabled = false;
        }

        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rbs) {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }
    }

    // ============ COLOR SYSTEM ============
    public Color GetCurrentColor() {
        return currentColor;
    }

    public void SetEnemyColor(Material material) {
        if (material != null) {
            currentColor = material.color;

            // Đổi màu skinned mesh (không cần GetComponentInChildren nữa)
            if (skinnedRenderer != null) {
                skinnedRenderer.material = material;
            }

            // Đổi màu UI nếu có gắn reference
            if (coinImage != null) {
                coinImage.color = currentColor;
            }
            if (nameText != null) {
                nameText.color = currentColor;
            }

            // Cập nhật indicator
            UpdateIndicatorColor();
        }
        else {
            Debug.LogError($"SetEnemyColor: Material is NULL for {gameObject.name}");
        }
    }

    private void UpdateIndicatorColor() {
        if (SampleController.instance.enemyIndi != null) {
            SampleController.instance.enemyIndi.UpdateEnemyColor(transform, currentColor);
        }
    }

    // Tự động lấy màu từ SkinnedMeshRenderer hiện tại và cập nhật indicator    
    public void UpdateColorFromCurrentMaterial() {
        if (skinnedRenderer != null && skinnedRenderer.material != null) {
            currentColor = skinnedRenderer.material.color;

            // Đồng bộ UI nếu có
            if (coinImage != null) {
                coinImage.color = currentColor;
            }
            if (nameText != null) {
                nameText.color = currentColor;
            }

            // Cập nhật indicator
            UpdateIndicatorColor();

            // Debug.Log($"Enemy {gameObject.name} color updated from material: {currentColor}");
        }
        else {
            Debug.LogWarning($"Enemy {gameObject.name} không có SkinnedMeshRenderer hoặc Material");
        }
    }
}
