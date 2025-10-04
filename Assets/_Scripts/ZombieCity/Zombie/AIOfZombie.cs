using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIOfZombie : MonoBehaviour {
    public static AIOfZombie instance;

    // ============ REFERENCES ============
    [Header("------------References------------")]
    public NavMeshAgent agent;                          // NavMeshAgent điều hướng
    public Animator anim;                               // Animator điều khiển animation
    public Transform player;                            // Transform của player

    // ============ PATROL SETTINGS ============
    [Header("------------Patrol Settings------------")]
    public Transform[] patrolPoints;                    // Các điểm patrol
    public float patrolTolerance = 0.5f;                // Khoảng cách chấp nhận khi đến điểm patrol
    public int patrolIndex = 0;                         // Index điểm patrol hiện tại

    // ============ DETECTION SETTINGS ============
    [Header("------------Detection Settings------------")]
    public float sightRange = 10f;                      // Tầm nhìn phát hiện player
    public LayerMask detectionLayers;                   // Layers có thể phát hiện
    public GameObject effectDeadZombie;                 // Hiệu ứng khi zombie chết
    public bool isBoss;                                 // Có phải boss không
    public bool isBossEnd;                              // Có phải boss cuối không

    // ============ PRIVATE VARIABLES ============
    private int countAttackIsBoss = 4;                  // Số lần tấn công để giết boss
    private int countAttackIsBossEnd = 6;               // Số lần tấn công để giết boss cuối
    private ZombieState state = ZombieState.Walk;       // Trạng thái hiện tại của zombie

    private void Reset() {
        agent = GetComponent<NavMeshAgent>();
    }
    private void Awake() {
        instance = this;
        if (!agent) agent = GetComponent<NavMeshAgent>();
        if (!player) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }

        // Tự tìm patrol point nếu chưa gán
        if (patrolPoints == null || patrolPoints.Length == 0) {
            GameObject pointsParent = GameObject.Find("PatrolPoints");
            if (pointsParent != null) {
                List<Transform> list = new List<Transform>();
                foreach (Transform t in pointsParent.GetComponentsInChildren<Transform>()) {
                    if (t != pointsParent.transform) list.Add(t);
                }
                patrolPoints = list.ToArray();
            }
        }
    }

    // Bắt đầu - thiết lập patrol ban đầu
    private void Start() {
        if (patrolPoints != null && patrolPoints.Length > 0) {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas)) {
                transform.position = hit.position;
                agent.Warp(hit.position);
            }
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    // Update - xử lý trạng thái và animation
    private void Update() {
        if (!player) return;
        switch (state) {
            case ZombieState.Walk:
                Patrol();
                if (CanSeePlayer()) SwitchState(ZombieState.Run);
                break;
            case ZombieState.Run:
                ChasePlayer();
                break;
            case ZombieState.Victory:
                agent.ResetPath();
                break;
        }

        // Cập nhật animation parameters
        if (anim) {
            anim.SetBool("IsWalk", state == ZombieState.Walk);
            anim.SetBool("IsWin", state == ZombieState.Victory);
        }
    }

    // Đuổi theo player
    private void ChasePlayer() {
        if (player != null) {
            agent.SetDestination(player.position);
        }

        // Quay lại patrol nếu không thấy player
        if (!CanSeePlayer() && patrolPoints.Length > 0) {
            SwitchState(ZombieState.Walk);
        }
    }

    // Chuyển đổi trạng thái zombie
    public void SwitchState(ZombieState newState) {
        state = newState;
    }

    // Kiểm tra có thể nhìn thấy player không
    private bool CanSeePlayer() {
        Collider[] hits = Physics.OverlapSphere(transform.position, sightRange, detectionLayers);
        foreach (var hit in hits) {
            if (hit.CompareTag("Player")) {
                player = hit.transform;
                return true;
            }
        }
        return false;
    }

    // Patrol giữa các điểm
    private void Patrol() {
        if (!agent.pathPending && agent.remainingDistance <= patrolTolerance) {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    // Xử lý khi trigger với collider khác
    private void OnTriggerEnter(Collider other) {
        // Tấn công player khi ở trạng thái Run
        if (state == ZombieState.Run && other.CompareTag("Player")) {
            if (ControllerSceneZombie.instance.player != null) {
                // Gọi controller để xử lý logic player bị hit
                if (ControllerSceneZombie.instance != null) {
                    ControllerSceneZombie.instance.HandlePlayerHitByZombie(this);
                }
                else {
                    // Fallback: giết player ngay nếu chưa có controller
                    ControllerSceneZombie.instance.player.ExecuteDeath();
                }
            }
        }

        // Xử lý khi bị hammer đánh trúng
        if (other.CompareTag("Hammer")) {
            if (isBoss) {
                EffectHitZombie();
                transform.localScale -= new Vector3(0.3f, 0.3f, 0.3f);
                countAttackIsBoss -= 1;
                if (countAttackIsBoss <= 0) {
                    DieZombie();
                }
            }
            else if (isBossEnd) {
                EffectHitZombie();
                transform.localScale -= new Vector3(0.4f, 0.4f, 0.4f);
                countAttackIsBossEnd -= 1;
                if (countAttackIsBossEnd <= 0) {
                    DieZombie();
                }
            }
            else {
                DieZombie();
            }
        }
    }

    // Hiệu ứng khi zombie bị đánh
    public void EffectHitZombie() {
        GameObject effect = Instantiate(effectDeadZombie);
        effect.transform.rotation = Quaternion.identity;
        effect.transform.position = new Vector3(transform.position.x, 6f, transform.position.z);
        effect.GetComponent<ParticleSystem>().Play();
    }

    // Xử lý khi zombie chết
    private void DieZombie() {
        DisablePhysics();
        //SFXManager.Instance.DeadZombieSFX();
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound(SoundData.SoundName.ZombieDie);
        }
        EffectHitZombie();

        // Thông báo cho spawn system
        ControllerSceneZombie.instance.spawnZombie?.NotifyCharacterDied(false);

        // Thưởng coin cho player
        ControllerSceneZombie.instance.player.AddCoin(1);

        if (DataManager.Ins != null) {
            int maxWp = DataManager.Ins.GetWeaponCount();
            switch (maxWp) {
                case 2:
                    // Kiểm tra level up
                    int coin = ControllerSceneZombie.instance.player.GetCoin();
                    if (coin == 10) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot2(true);
                    }
                    break;
                case 3:
                    // Kiểm tra level up
                    int coin1 = ControllerSceneZombie.instance.player.GetCoin();
                    if (coin1 == 10) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot2(true);
                    }
                    if (coin1 == 20) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot3(true);
                    }
                    break;
                case 4:
                    // Kiểm tra level up
                    int coin2 = ControllerSceneZombie.instance.player.GetCoin();
                    if (coin2 == 7) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot2(true);
                    }
                    if (coin2 == 15) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot3(true);
                    }
                    if (coin2 == 22) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot4(true);
                    }
                    break;
                case 5:
                    // Kiểm tra level up
                    int coin3 = ControllerSceneZombie.instance.player.GetCoin();
                    if (coin3 == 7) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot2(true);
                    }
                    if (coin3 == 14) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot3(true);
                    }
                    if (coin3 == 20) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot4(true);
                    }
                    if (coin3 == 25) {
                        ControllerSceneZombie.instance.player.levelUp.gameObject.SetActive(true);
                        ControllerSceneZombie.instance.player.ShowLevelUp();

                        // Lấy hướng bắn từ player tới zombie (this.transform)
                        Vector3 dir = ControllerSceneZombie.instance.player.weaponAttack.GetShootDirection(this.transform);
                        // Bắn 5 viên đạn cùng lúc (ví dụ)
                        ControllerSceneZombie.instance.player.weaponAttack.EnableSpecialMultiShoot5(true);
                    }
                    break;
                default:
                    break;
            }
        }


        // Thưởng thêm coin nếu giết hết zombie
        if (ControllerSceneZombie.instance.spawnZombie.GetRemainingCount() == 0) {
            int coinPlayer = ControllerSceneZombie.instance.player.GetCoin() + 100;
            ControllerSceneZombie.instance.SaveCoin(coinPlayer);
        }

        Debug.Log("Coin player: " + ControllerSceneZombie.instance.player.GetCoin());

        // Hủy game object
        Destroy(gameObject);
    }

    // Vẽ gizmos để debug sight range
    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

    // Vô hiệu hóa physics khi chết
    private void DisablePhysics() {
        // Tắt tất cả Collider
        Collider[] cols = GetComponentsInChildren<Collider>();
        foreach (Collider col in cols) {
            col.enabled = false;
        }

        // Tắt tất cả Rigidbody
        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rbs) {
            rb.isKinematic = true;   // ngừng tính toán vật lý
            rb.detectCollisions = false; // ngừng va chạm
        }
    }
}