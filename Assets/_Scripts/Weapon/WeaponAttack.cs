using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WeaponAttack : MonoBehaviour {
    // Lấy hướng bắn từ vị trí người bắn tới mục tiêu
    public Vector3 GetShootDirection(Transform target) {
        if (target == null || throwOrigin == null) return Vector3.forward;
        Vector3 direction = new Vector3(target.position.x, 0, target.position.z)
                        - new Vector3(throwOrigin.position.x, 0, throwOrigin.position.z);
        return direction.normalized;
    }

    // Bắn nhiều viên đạn song song nhau
    public void FireMultiShot(Vector3 dir, int bulletCount, float spacing = 0.8f) {
        if (bulletCount <= 0) return;

        // Nếu chỉ 1 viên thì bắn thẳng
        if (bulletCount == 1) {
            ThrowOneProjectile(dir, Vector3.zero);
            return;
        }

        // Tính vector vuông góc với hướng bắn (để tạo khoảng cách ngang)
        Vector3 perpendicular = Vector3.Cross(Vector3.up, dir).normalized;

        // Tính tổng chiều rộng và điểm bắt đầu
        float totalWidth = spacing * (bulletCount - 1);
        float startOffset = -totalWidth / 2f;

        // Bắn từng viên với offset ngang
        for (int i = 0; i < bulletCount; i++) {
            float offset = startOffset + spacing * i;
            Vector3 spawnOffset = perpendicular * offset;
            ThrowOneProjectile(dir, spawnOffset); // Cùng hướng dir, khác vị trí xuất phát
        }

        // Play SFX nem vu khi
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
        }
    }
    // ============ WEAPON REFERENCES ============
    public WeaponData currentWeapon;                   // Dữ liệu vũ khí hiện tại
    public GameObject weaponHandVisual;                // Visual vũ khí trên tay
    public Transform handHoldWeaponTransform;          // Transform giữ vũ khí

    // ============ ATTACK SETTINGS ============
    [Header("Attack Settings")]
    public float maxAttackCooldown = 5f;               // Thời gian chờ tấn công tối đa
    private float attackCooldown = 0f;                 // Bộ đếm thời gian chờ tấn công
    public float attackRadius = 7f;                    // Bán kính tấn công

    // ============ REFERENCES ============
    [Header("References")]
    public LayerMask targetLayer;                      // Layer mục tiêu có thể tấn công
    public AnimationController animationController;    // Controller animation
    public Transform weaponInstantiateTransform;       // Transform để instantiate vũ khí
    public Transform playerTransform;                  // Transform của player
    public Transform throwOrigin;                      // Điểm xuất phát projectile

    // ============ PRIVATE VARIABLES ============
    private Vector3 defaultLocalPos;                   // Vị trí local mặc định của throwOrigin
    private EnemyHighLight lastTargetHighLight;        // Highlight của mục tiêu cuối cùng

    private bool canAttack = false;                    // Có thể tấn công không
    private bool canHighlight = true;                  // Có thể highlight không (riêng biệt với attack)
    private bool isDead = false;                       // Trạng thái chết
    private bool isPlayer = false;                     // Kiểm tra xem đây có phải là player không

    // ============ HIGHLIGHT MANAGEMENT ============
    private HashSet<EnemyHighLight> currentHighlightedEnemies = new HashSet<EnemyHighLight>(); // Danh sách enemy đang được highlight
    private HashSet<Collider> enemiesInRange = new HashSet<Collider>(); // Danh sách enemy trong tầm

    // Event để weapon projectile thông báo khi hit enemy
    public static event System.Action<GameObject> OnPlayerWeaponHitEnemy;

    // ============ SKILLS ============
    private bool specialDoubleThrow = false;           // Skill ném đôi
    private bool specialTripleSpread = false;          // Skill ném ba
    private bool specialBoomerang = false;
    private bool specialTwinShot = false;      // Ném 2 viên cùng lúc
    private bool specialMultiShot2 = false;    // Bắn nhiều viên cùng lúc
    private bool specialMultiShot3 = false;    // Bắn nhiều viên cùng lúc
    private bool specialMultiShot4 = false;    // Bắn nhiều viên cùng lúc
    private bool specialMultiShot5 = false;    // Bắn nhiều viên cùng lúc

    // Khởi tạo - reset trạng thái và lấy references
    private void Awake() {
        specialDoubleThrow = false;
        specialTripleSpread = false;
        specialBoomerang = false;

        // Kiểm tra xem đây có phải là player không
        if (playerTransform != null) {
            isPlayer = playerTransform.CompareTag(Params.PlayerTag);
        }

        if (throwOrigin != null) {
            defaultLocalPos = throwOrigin.localPosition;
        }

        attackCooldown = 0f;
        canAttack = false;

        if (PoolManager.instance != null && PoolManager.instance.weaponHolder != null) {
            weaponInstantiateTransform = PoolManager.instance.weaponHolder;
        }
        else {
            // Debug.LogWarning("PoolManager chưa gán weaponHolder!");
        }
    }

    private void OnEnable() {
        // Chỉ player mới đăng ký event
        if (isPlayer) {
            OnPlayerWeaponHitEnemy += HandleWeaponHitEnemy;
        }
    }

    private void OnDisable() {
        // Chỉ player mới hủy đăng ký event
        if (isPlayer) {
            OnPlayerWeaponHitEnemy -= HandleWeaponHitEnemy;
        }
    }

    // Update - xử lý logic tấn công
    private void Update() {

        if (!isDead) {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius, targetLayer);
            if (isPlayer && canHighlight) {
                // Kiểm tra enemies trong tầm tấn công
                ManageHighlights(hits);
            }
            if (canAttack && hits.Length > 0 && attackCooldown <= 0f) {
                // logic attack
                // Logic tấn công cho cả player và enemy
                if (attackCooldown <= 0f && hits.Length > 0) {
                    // Tìm enemy gần nhất
                    Collider nearest = GetNearestValidTarget(hits);

                    if (nearest != null) {
                        // Chỉ highlight mục tiêu sắp tấn công cho non-player
                        if (!isPlayer) {
                            // Tắt highlight cũ
                            if (lastTargetHighLight != null && lastTargetHighLight.gameObject != nearest.gameObject) {
                                lastTargetHighLight.ShowCircle(false);
                            }
                            // Bật highlight mới
                            EnemyHighLight targetHighLight = nearest.GetComponent<EnemyHighLight>();
                            if (targetHighLight != null) {
                                targetHighLight.ShowCircle(true);
                                lastTargetHighLight = targetHighLight;
                            }
                        }

                        playerTransform.LookAt(nearest.transform);

                        if (animationController != null) {
                            animationController.OnAttack += () => {
                                if (nearest != null) FireProjectile(nearest);
                            };
                            animationController.SetAttackAnimation();
                        }

                        attackCooldown = maxAttackCooldown;
                    }
                }
                else {
                    attackCooldown -= Time.deltaTime;
                    if (attackCooldown <= 0f) {
                        attackCooldown = 0f;
                    }
                }
            }
            else {
                attackCooldown -= Time.deltaTime;
                if (attackCooldown <= 0f) {
                    attackCooldown = 0f;
                }
            }

        }
    }

    // Quản lý highlight cho player
    private void ManageHighlights(Collider[] currentHits) {
        // Tìm enemy gần nhất hợp lệ
        Collider nearest = GetNearestValidTarget(currentHits);

        // Tắt highlight cho tất cả enemy đang được highlight nếu không phải là nearest
        foreach (EnemyHighLight highlight in currentHighlightedEnemies) {
            if (highlight == null || highlight.gameObject == null || !highlight.gameObject.activeInHierarchy) continue;
            if (nearest == null || highlight.gameObject != nearest.gameObject) {
                highlight.ShowCircle(false);
            }
        }
        currentHighlightedEnemies.Clear();

        // Nếu có nearest thì bật highlight cho nó
        if (nearest != null) {
            EnemyHighLight nearestHighlight = nearest.GetComponent<EnemyHighLight>();
            if (nearestHighlight != null) {
                nearestHighlight.ShowCircle(true);
                currentHighlightedEnemies.Add(nearestHighlight);
            }
        }

        // Cập nhật enemiesInRange chỉ chứa nearest
        enemiesInRange.Clear();
        if (nearest != null) enemiesInRange.Add(nearest);
    }

    // Kiểm tra target có hợp lệ không
    private bool IsValidTarget(Collider hit) {
        if (hit.gameObject == playerTransform.gameObject) return false;
        if (!hit.gameObject.activeSelf) return false;
        if (!hit.CompareTag(Params.BotTag) && !hit.CompareTag(Params.PlayerTag)) return false;

        return true;
    }

    // Tìm mục tiêu gần nhất hợp lệ
    private Collider GetNearestValidTarget(Collider[] hits) {
        Collider nearest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider hit in hits) {
            if (!IsValidTarget(hit)) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < minDist) {
                minDist = dist;
                nearest = hit;
            }
        }

        return nearest;
    }

    // Xử lý khi vũ khí player hit enemy
    private void HandleWeaponHitEnemy(GameObject hitEnemy) {
        if (!isPlayer || hitEnemy == null) return;

        // Tắt highlight của enemy bị hit
        EnemyHighLight hitHighlight = hitEnemy.GetComponent<EnemyHighLight>();
        if (hitHighlight != null) {
            hitHighlight.ShowCircle(false);
            currentHighlightedEnemies.Remove(hitHighlight);
        }

        // Xóa enemy khỏi danh sách nếu có
        Collider hitCollider = hitEnemy.GetComponent<Collider>();
        if (hitCollider != null) {
            enemiesInRange.Remove(hitCollider);
        }

        // Làm mới highlight cho các enemy còn lại trong tầm
        RefreshHighlights();
    }

    // Làm mới highlight cho các enemy hiện tại trong tầm
    private void RefreshHighlights() {
        if (!isPlayer) return;

        // Kiểm tra lại enemies trong tầm
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius, targetLayer);
        ManageHighlights(hits);
    }

    // Static method để weapon projectile gọi khi hit enemy
    public static void NotifyPlayerWeaponHitEnemy(GameObject hitEnemy) {
        OnPlayerWeaponHitEnemy?.Invoke(hitEnemy);
    }

    // Kích hoạt skill ném đôi
    public void EnableDoubleThrow(bool active) {
        specialDoubleThrow = active;
    }

    // Kích hoạt skill ném ba
    public void EnableTripleSpread(bool active) {
        specialTripleSpread = active;
    }
    // Kích hoạt skill boomerang
    public void EnableBoomerangThrow(bool active) {
        specialBoomerang = active;
    }
    public void EnableTwinShot(bool active) {
        specialTwinShot = active;
    }
    public void EnableSpecialMultiShoot5(bool active) {
        specialMultiShot5 = active;
    }
    public void EnableSpecialMultiShoot4(bool active) {
        specialMultiShot4 = active;
    }
    public void EnableSpecialMultiShoot3(bool active) {
        specialMultiShot3 = active;
    }
    public void EnableSpecialMultiShoot2(bool active) {
        specialMultiShot2 = active;
    }

    // Thiết lập trạng thái chết
    public void SetDead(bool dead) {
        isDead = dead;
        if (dead) {
            canAttack = false;

            // Tắt tất cả highlights khi chết
            if (isPlayer) {
                foreach (EnemyHighLight highlight in currentHighlightedEnemies) {
                    if (highlight != null) {
                        highlight.ShowCircle(false);
                    }
                }
                currentHighlightedEnemies.Clear();
                enemiesInRange.Clear();
            }
            else {
                if (lastTargetHighLight != null) {
                    lastTargetHighLight.ShowCircle(false);
                    lastTargetHighLight = null;
                }
            }
        }
    }

    // Thiết lập có thể tấn công hay không
    public void SetCanAttack(bool can) {
        canAttack = can;
    }

    // Thiết lập có thể highlight hay không (riêng biệt với attack)
    public void SetCanHighlight(bool can) {
        canHighlight = can;

        // Nếu tắt highlight thì xóa tất cả highlight hiện tại
        if (!can && isPlayer) {
            foreach (EnemyHighLight highlight in currentHighlightedEnemies) {
                if (highlight != null) {
                    highlight.ShowCircle(false);
                }
            }
            currentHighlightedEnemies.Clear();
            enemiesInRange.Clear();
        }
    }

    // Bắn projectile về phía mục tiêu
    public void FireProjectile(Collider collider) {
        if (collider == null) return;

        Transform target = collider.transform;
        if (target == null) return;

        if (weaponHandVisual != null)
            weaponHandVisual.SetActive(false);

        Vector3 direction = new Vector3(collider.transform.position.x, 0, collider.transform.position.z)
                        - new Vector3(throwOrigin.position.x, 0, throwOrigin.position.z);
        Vector3 dir = direction.normalized;

        if (specialTripleSpread) {
            FireTripleSpread(dir);
        }
        if (specialMultiShot5) {
            FireMultiShot(dir, 5);
        }
        else if (specialMultiShot4) {
            FireMultiShot(dir, 4);
        }
        else if (specialMultiShot3) {
            FireMultiShot(dir, 3);
        }
        else if (specialMultiShot2) {
            FireMultiShot(dir, 2);
        }
        else if (specialTwinShot) {
            FireTwinShot(dir);
        }
        else {
            ThrowOneProjectile(dir, Vector3.zero);
            //Play SFX nem vu khi
            if (AudioManager.Ins != null) {
                AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
            }

            if (specialDoubleThrow) {
                StartCoroutine(ThrowSecondProjectileAfterDelay(dir, 0.1f));
            }
        }

        StartCoroutine(ShowWeaponInHandAfterDelay(1f));
    }

    // Hiển thị vũ khí trên tay sau delay
    private IEnumerator ShowWeaponInHandAfterDelay(float delay) {
        yield return new WaitForSeconds(delay);
        if (weaponHandVisual != null) {
            weaponHandVisual.SetActive(true);
        }
    }
    // Ném 2 viên cùng lúc, lệch sang trái – phải
    private void FireTwinShot(Vector3 dir) {
        float offsetDist = 0.5f; // khoảng cách lệch sang trái/phải

        // Tính vector ngang (vuông góc với hướng bắn)
        Vector3 perpendicular = Vector3.Cross(Vector3.up, dir).normalized;

        // Vị trí lệch trái – phải
        Vector3 leftOffset = perpendicular * -offsetDist;
        Vector3 rightOffset = perpendicular * offsetDist;

        // Ném 2 projectile
        ThrowOneProjectile(dir, leftOffset);
        ThrowOneProjectile(dir, rightOffset);

        //Play SFX nem vu khi
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
        }
    }

    private void ThrowBoomerangProjectile(Vector3 dir) {
        var projectileObj = Instantiate(
            currentWeapon.modelPrefab,
            throwOrigin.position,
            Quaternion.LookRotation(dir, Vector3.up),
            weaponInstantiateTransform
        );

        var weaponProjectile = projectileObj.GetComponent<WeaponProjectile>();
        if (weaponProjectile != null) {
            weaponProjectile.checkBoome = true; // bật chế độ boomerang
            weaponProjectile.Launch(dir, targetLayer, currentWeapon, playerTransform.gameObject);
        }
        else {
            Debug.LogError("ModelPrefab không có WeaponProjectile!");
        }

        //Play SFX nem vu khi
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
        }
    }

    // Tạo projectile
    private void ThrowOneProjectile(Vector3 dir, Vector3 offset) {
        var projectile = Instantiate(
            currentWeapon.modelPrefab.GetComponent<WeaponProjectile>(),
            throwOrigin.position + offset,
            Quaternion.LookRotation(dir, Vector3.up),
            weaponInstantiateTransform
        );
        projectile.Launch(dir, targetLayer, currentWeapon, playerTransform.gameObject);
    }

    // Bắn ba projectile spread
    private void FireTripleSpread(Vector3 dir) {
        float spreadAngle = 15f;
        ThrowOneProjectile(dir, Vector3.zero);

        Vector3 leftDir = Quaternion.Euler(0, -spreadAngle, 0) * dir;
        ThrowOneProjectile(leftDir, Vector3.zero);

        Vector3 rightDir = Quaternion.Euler(0, spreadAngle, 0) * dir;
        ThrowOneProjectile(rightDir, Vector3.zero);

        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
        }
    }

    // Ném projectile thứ hai sau delay (double throw)
    private IEnumerator ThrowSecondProjectileAfterDelay(Vector3 dir, float delay) {
        yield return new WaitForSeconds(delay);
        Vector3 offset = new Vector3(0.3f, 0, 0);
        ThrowOneProjectile(dir, offset);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.NemVuKhi);
        }
    }

    // Vẽ gizmos để debug attack radius
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }

    // ============ GETTERS / SETTERS ============

    public float GetAttackCooldown() => attackCooldown;
    public float GetAttackRadius() => attackRadius;
    public void SetAttackRadius(float radius) => attackRadius = radius;
    public LayerMask GetTargetLayer() => targetLayer;

    public void SetThrowOrigin(Vector3 throwOr) {
        throwOrigin.transform.position = throwOr;
    }
    public Transform GetThrowOrigin() => throwOrigin;

    public void PushThrowOrigin(float distance) {
        throwOrigin.localPosition = defaultLocalPos + new Vector3(0, 0, distance);
    }
    public void ResetThrowOrigin() {
        throwOrigin.localPosition = defaultLocalPos;
    }

    public void SetSpecialDoubleThrow(bool active) {
        specialDoubleThrow = active;
    }
}