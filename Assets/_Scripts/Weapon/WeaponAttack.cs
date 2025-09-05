using System.Collections;
using TMPro;
using UnityEngine;

public class WeaponAttack : MonoBehaviour {
    public WeaponData currentWeapon;
    public GameObject weaponHandVisual;
    public Transform handHoldWeaponTransform;

    [Header("Attack Settings")]
    public float maxAttackCooldown = 5f;
    private float attackCooldown = 0f;
    public float attackRadius = 7f;

    [Header("References")]
    public LayerMask targetLayer;
    public AnimationController animationController;
    public Transform weaponInstantiateTransform;
    public Transform playerTransform;
    public Transform throwOrigin;

    private Vector3 defaultLocalPos;
    private EnemyHighLight lastTargetHighLight;

    private bool canAttack = false;
    private bool isDead = false;

    // Skills
    private bool specialDoubleThrow = false;
    private bool specialTripleSpread = false;

    private void Awake() {
        specialDoubleThrow = false;
        specialTripleSpread = false;

        if (throwOrigin != null) {
            defaultLocalPos = throwOrigin.localPosition;
        }

        attackCooldown = 0f;
        canAttack = false;

        if (PoolManager.instance != null && PoolManager.instance.weaponHolder != null) {
            weaponInstantiateTransform = PoolManager.instance.weaponHolder;
        }
        else {
            Debug.LogWarning("PoolManager chưa gán weaponHolder!");
        }
    }

    private void Update() {
        if (!isDead && canAttack && attackCooldown <= 0f) {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius, targetLayer);
            if (hits.Length > 0) {
                // tìm enemy gần nhất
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

                    // tắt highlight cũ
                    if (lastTargetHighLight != null && lastTargetHighLight.gameObject != nearest.gameObject) {
                        lastTargetHighLight.ShowCircle(false);
                    }
                    // bật highlight mới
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
                // không có enemy -> tắt highlight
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

    public void EnableDoubleThrow(bool active) {
        specialDoubleThrow = active;
    }

    public void EnableTripleSpread(bool active) {
        specialTripleSpread = active;
    }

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

    public void SetCanAttack(bool can) {
        canAttack = can;
    }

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
        else {
            ThrowOneProjectile(dir, Vector3.zero);
            SFXManager.Instance.PlayAttack();

            if (specialDoubleThrow) {
                StartCoroutine(ThrowSecondProjectileAfterDelay(dir, 0.1f));
            }
        }

        StartCoroutine(ShowWeaponInHandAfterDelay(1f));
    }

    private IEnumerator ShowWeaponInHandAfterDelay(float delay) {
        yield return new WaitForSeconds(delay);
        if (weaponHandVisual != null) {
            weaponHandVisual.SetActive(true);
        }
    }

    private void ThrowOneProjectile(Vector3 dir, Vector3 offset) {
        var projectile = Instantiate(
            currentWeapon.modelPrefab.GetComponent<WeaponProjectile>(),
            throwOrigin.position + offset,
            Quaternion.LookRotation(dir, Vector3.up),
            weaponInstantiateTransform
        );

        projectile.Launch(dir, targetLayer, currentWeapon, playerTransform.gameObject);
    }

    private void FireTripleSpread(Vector3 dir) {
        float spreadAngle = 15f;
        ThrowOneProjectile(dir, Vector3.zero);

        Vector3 leftDir = Quaternion.Euler(0, -spreadAngle, 0) * dir;
        ThrowOneProjectile(leftDir, Vector3.zero);

        Vector3 rightDir = Quaternion.Euler(0, spreadAngle, 0) * dir;
        ThrowOneProjectile(rightDir, Vector3.zero);

        SFXManager.Instance.PlayAttack();
    }

    private IEnumerator ThrowSecondProjectileAfterDelay(Vector3 dir, float delay) {
        yield return new WaitForSeconds(delay);
        Vector3 offset = new Vector3(0.3f, 0, 0);
        ThrowOneProjectile(dir, offset);
        SFXManager.Instance.PlayAttack();
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }

    // Getters / Setters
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
