using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class SpawnZombie : MonoBehaviour {
    // ============ PREFAB & SPAWN COUNT ============
    [Header("------------Prefab & Số lượng------------")]
    public GameObject zombiePrefab;                    // Prefab zombie thường
    public GameObject zombieDog;                       // Prefab zombie dog
    public GameObject bossLv1;                         // Prefab boss level 1
    public GameObject bossLv2;                         // Prefab boss level 2
    public int fixedSpawnCount = 5;                    // Số lượng spawn cố định
    public int randomSpawnCount = 25;                  // Số lượng spawn ngẫu nhiên

    // ============ ZOMBIE COLORS ============
    [Header("------------Zombie color------------")]
    public Material[] zombieMaterials;                 // Materials cho zombie
    public Material[] dogMaterials;                    // Materials cho zombie dog

    // ============ SPAWN SETTINGS ============
    [Header("------------Spawn random------------")]
    public float randomSpawnRadius = 50f;              // Bán kính spawn ngẫu nhiên
    public Vector3 randomCenter = Vector3.zero;        // Tâm điểm spawn ngẫu nhiên

    [Header("------------Điểm spawn cố định------------")]
    public Transform[] fixedSpawnPoints;               // Các điểm spawn cố định

    [Header("------------NavMesh------------")]
    public float navMeshCheckDistance = 2f;            // Khoảng cách check NavMesh

    [Header("------------Spawn Timing------------")]
    public float spawnDelay = 2f;                      // Delay giữa các lần spawn
    public float bossSpawnDelay = 3f;                  // Delay spawn boss

    // ============ UI ============
    [Header("------------UI------------")]
    public TextMeshProUGUI aliveCountText;             // Text hiển thị số còn sống

    // ============ REFERENCES ============
    [Header("------------References------------")]
    [SerializeField] private Transform player;         // Reference đến player

    // ============ PRIVATE VARIABLES ============
    private int zombiesKilled = 0;                     // Số zombie đã giết
    private int bossLv1Spawned = 0;                    // Số boss level 1 đã spawn
    private bool bossLv2Spawned = false;               // Boss level 2 đã spawn chưa
    private int maxBossLv1 = 3;                        // Số boss level 1 tối đa

    private List<GameObject> spawnZombies = new List<GameObject>(); // Danh sách zombie đã spawn
    private int totalZombiesToSpawn;                   // Tổng số zombie sẽ spawn
    private int zombiesAlive;                          // Số zombie còn sống
    private bool playerAlive = true;                   // Trạng thái sống của player
    private int diedCount = 0;                         // Số character đã chết
    private bool hasSpawned = false;                   // Đã spawn xong chưa

    private void Start() {
        totalZombiesToSpawn = fixedSpawnCount + randomSpawnCount + 4;
        zombiesAlive = totalZombiesToSpawn;

        UpDateAliveUI();
        StartCoroutine(DelayedSpawn());
    }

    /// <summary>
    /// Delay spawn để đảm bảo PoolManager đã khởi tạo
    /// </summary>
    private IEnumerator DelayedSpawn() {
        yield return null; // đợi 1 frame để PoolManager kịp Awake
        StartCoroutine(SpawnZombies());
    }

    /// <summary>
    /// Spawn zombies theo trình tự: cố định -> ngẫu nhiên -> boss
    /// </summary>
    private IEnumerator SpawnZombies() {
        hasSpawned = true;

        // Spawn cố định
        for (int i = 0; i < fixedSpawnCount; i++) {
            if (!playerAlive) yield break;
            Transform spawnPoint = fixedSpawnPoints[Random.Range(0, fixedSpawnPoints.Length)];
            GameObject zombies = Random.Range(0f, 1f) < 0.7f ? zombiePrefab : zombieDog;
            Transform enemyPos = SpawnZombieAt(spawnPoint.position, Quaternion.identity, zombies);
            yield return new WaitForSeconds(spawnDelay);
        }

        // Spawn random
        for (int i = 0; i < randomSpawnCount; i++) {
            if (!playerAlive) yield break;
            Vector3 spawnPos = GetRandomNavMeshPoint(randomCenter, randomSpawnRadius);
            GameObject zombies = Random.Range(0f, 1f) < 0.6f ? zombiePrefab : zombieDog;
            Transform enemyPos = SpawnZombieAt(spawnPos, Quaternion.identity, zombies);
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    /// <summary>
    /// Spawn zombie tại vị trí cụ thể với prefab được chọn
    /// </summary>
    private Transform SpawnZombieAt(Vector3 pos, Quaternion rot, GameObject prefabZombie) {
        var zombie = PoolManager.instance.GetObj(prefabZombie, PoolManager.instance.enemyHolder, pos, rot);
        ApplyRandomColor(zombie, prefabZombie);

        // Quay về hướng Player
        if (player != null) {
            Vector3 dir = (player.position - pos).normalized;
            if (dir != Vector3.zero) {
                zombie.transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z));
            }
        }

        spawnZombies.Add(zombie);
        zombiesAlive++;
        UpDateAliveUI();
        return zombie.transform;
    }

    /// <summary>
    /// Áp dụng màu ngẫu nhiên cho zombie dựa trên loại prefab
    /// </summary>
    private void ApplyRandomColor(GameObject zombie, GameObject prefabZombie) {
        Material[] materialsToUse = null;

        // Chọn materials phù hợp với loại enemy
        if (prefabZombie == zombiePrefab)
            materialsToUse = zombieMaterials;
        else if (prefabZombie == zombieDog)
            materialsToUse = dogMaterials;

        // Kiểm tra có material để áp dụng không
        if (materialsToUse == null || materialsToUse.Length == 0) {
            Debug.LogWarning($"Không có material nào cho {prefabZombie.name}!");
            return;
        }

        // Tìm renderer trong enemy
        SkinnedMeshRenderer skinnedRenderer = zombie.GetComponentInChildren<SkinnedMeshRenderer>();
        MeshRenderer meshRenderer = zombie.GetComponentInChildren<MeshRenderer>();

        if (skinnedRenderer != null) {
            Material randomMaterial = materialsToUse[Random.Range(0, materialsToUse.Length)];
            skinnedRenderer.material = randomMaterial;
        }
        else if (meshRenderer != null) {
            Material randomMaterial = materialsToUse[Random.Range(0, materialsToUse.Length)];
            meshRenderer.material = randomMaterial;
        }
        else {
            Debug.LogWarning($"Không tìm thấy Renderer trong enemy: {zombie.name}");
        }
    }

    /// <summary>
    /// Lấy số zombie còn sống
    /// </summary>
    public int GetZombieAlive() {
        return zombiesAlive;
    }

    /// <summary>
    /// Lấy điểm ngẫu nhiên trên NavMesh
    /// </summary>
    private Vector3 GetRandomNavMeshPoint(Vector3 center, float radius) {
        for (int i = 0; i < 30; i++) {
            Vector3 randomPos = center + Random.insideUnitSphere * radius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPos, out hit, navMeshCheckDistance, NavMesh.AllAreas)) {
                return hit.position;
            }
        }
        return center;
    }

    /// <summary>
    /// Thông báo character chết (player hoặc enemy)
    /// </summary>
    public void NotifyCharacterDied(bool isPlayer = false) {
        NotifyEnemyKilled(isPlayer);
    }

    /// <summary>
    /// Xử lý khi enemy bị giết và kiểm tra spawn boss
    /// </summary>
    public void NotifyEnemyKilled(bool isPlayer = false) {
        if (isPlayer) {
            if (playerAlive) {
                playerAlive = false;
                StopAllCoroutines();
            }
            return;
        }

        zombiesKilled++;
        diedCount++;
        if (diedCount > totalZombiesToSpawn) diedCount = totalZombiesToSpawn;
        UpDateAliveUI();
        zombiesAlive--;

        if (!playerAlive) return;

        // Spawn Boss Level 1 mỗi khi giết được 10 zombie
        if (zombiesKilled % 10 == 0 && bossLv1Spawned < maxBossLv1) {
            StartCoroutine(SpawnBossLevel1());
        }

        // Spawn Boss Level 2 khi còn 5 enemies sống
        if (GetRemainingCount() == 5 && !bossLv2Spawned) {
            StartCoroutine(SpawnBossLevel2());
        }

        UpDateAliveUI();
    }

    /// <summary>
    /// Spawn boss level 1 sau delay
    /// </summary>
    private IEnumerator SpawnBossLevel1() {
        yield return new WaitForSeconds(bossSpawnDelay);

        Vector3 spawnPos = GetRandomNavMeshPoint(randomCenter, randomSpawnRadius);
        SpawnZombieAt(spawnPos, Quaternion.identity, bossLv1);

        bossLv1Spawned++;
    }

    /// <summary>
    /// Spawn boss level 2 sau delay
    /// </summary>
    private IEnumerator SpawnBossLevel2() {
        yield return new WaitForSeconds(bossSpawnDelay);

        Vector3 spawnPos = GetRandomNavMeshPoint(randomCenter, randomSpawnRadius);
        SpawnZombieAt(spawnPos, Quaternion.identity, bossLv2);

        bossLv2Spawned = true;
        Debug.Log("Boss Level 2 (Final Boss) spawned!");
    }

    /// <summary>
    /// Lấy số lượng enemy còn lại
    /// </summary>
    public int GetRemainingCount() {
        int remainingEnemies = Mathf.Max(0, totalZombiesToSpawn - diedCount);
        return remainingEnemies;
    }

    /// <summary>
    /// Cập nhật UI hiển thị số enemy còn sống
    /// </summary>
    private void UpDateAliveUI() {
        if (aliveCountText != null) {
            aliveCountText.text = $"Alive: {GetRemainingCount()}";
        }
    }

    // ============ UTILITY METHODS ============

    /// <summary>
    /// Lấy số zombie đã giết
    /// </summary>
    public int GetZombiesKilled() {
        return zombiesKilled;
    }

    /// <summary>
    /// Lấy số boss level 1 đã spawn
    /// </summary>
    public int GetBossLevel1Count() {
        return bossLv1Spawned;
    }

    /// <summary>
    /// Kiểm tra boss level 2 đã spawn chưa
    /// </summary>
    public bool IsBossLevel2Spawned() {
        return bossLv2Spawned;
    }

    /// <summary>
    /// Kiểm tra tất cả enemy đã chết chưa
    /// </summary>
    public bool IsAllEnemiesDead() {
        return zombiesAlive <= 0;
    }

    /// <summary>
    /// Kiểm tra đã spawn xong chưa
    /// </summary>
    public bool HasSpawned() {
        return hasSpawned;
    }

    /// <summary>
    /// Reset trạng thái spawner
    /// </summary>
    public void ResetState() {
        zombiesKilled = 0;
        bossLv1Spawned = 0;
        bossLv2Spawned = false;
        diedCount = 0;
        zombiesAlive = 0;
        totalZombiesToSpawn = 0;
        hasSpawned = false;

        spawnZombies.Clear();
        UpDateAliveUI();
    }
}