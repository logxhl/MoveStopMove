using System.Collections;
using TMPro;
using UnityEngine;

public class WeaponAttack : MonoBehaviour {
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
    private bool isDead = false;                       // Trạng thái chết

    // ============ SKILLS ============
    private bool specialDoubleThrow = false;           // Skill ném đôi
    private bool specialTripleSpread = false;          // Skill ném ba
    private bool specialBoomerang = false;
    private bool specialTwinShot = false;      // Ném 2 viên cùng lúc

    // Khởi tạo - reset trạng thái và lấy references
    private void Awake() {
        specialDoubleThrow = false;
        specialTripleSpread = false;
        specialBoomerang = false;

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

    // Update - xử lý logic tấn công
    private void Update() {
        if (!isDead && canAttack && attackCooldown <= 0f) {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius, targetLayer);
            if (hits.Length > 0) {
                // Tìm enemy gần nhất
                Collider nearest = null;
                float minDist = Mathf.Infinity;
                foreach (Collider hit in hits) {
                    if (hit.gameObject == playerTransform.gameObject) continue;
                    if (!hit.gameObject.activeSelf) continue;
                    if (!hit.CompareTag(Params.BotTag) && !hit.CompareTag(Params.PlayerTag)) continue;

                    float dist = Vector3.Distance(transform.position, hit.transform.position);
                    if (dist < minDist) {
                        minDist = dist;
                        nearest = hit;
                    }
                }

                if (nearest != null) {
                    bool isPlayerAttacking = playerTransform.CompareTag(Params.PlayerTag) && nearest.CompareTag(Params.BotTag);

                    // Tắt highlight cũ
                    if (lastTargetHighLight != null && lastTargetHighLight.gameObject != nearest.gameObject) {
                        lastTargetHighLight.ShowCircle(false);
                    }
                    // Bật highlight mới
                    EnemyHighLight targetHighLight = nearest.GetComponent<EnemyHighLight>();
                    if (targetHighLight != null) {
                        targetHighLight.ShowCircle(isPlayerAttacking);
                        lastTargetHighLight = targetHighLight;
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
                // Không có enemy -> tắt highlight
                if (lastTargetHighLight != null) {
                    lastTargetHighLight.ShowCircle(false);
                    lastTargetHighLight = null;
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

    // Thiết lập trạng thái chết
    public void SetDead(bool dead) {
        isDead = dead;
        if (dead) {
            canAttack = false;
            if (lastTargetHighLight != null) {
                lastTargetHighLight.ShowCircle(false);
                lastTargetHighLight = null;
            }
        }
    }

    // Thiết lập có thể tấn công hay không
    public void SetCanAttack(bool can) {
        canAttack = can;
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