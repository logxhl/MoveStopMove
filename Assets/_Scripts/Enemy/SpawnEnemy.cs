using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnEnemy : MonoBehaviour {
    [Header("------------Enemy Names------------")]
    public string[] enemyNames; // Mảng tên có sẵn
    // ============ SPAWN CONFIGURATION ============
    [Header("------------Spawn Config------------")]
    public GameObject enemyPrefab;             // Prefab enemy để spawn
    public float spawnInterval = 3f;           // Khoảng thời gian giữa các lần spawn
    public Vector2 spawnAreaMin;               // Vùng spawn tối thiểu (x,z)
    public Vector2 spawnAreaMax;               // Vùng spawn tối đa (x,z)
    public float spawnY = 0.66f;               // Tọa độ Y cố định khi spawn
    public bool canSpawn = true;               // Có thể spawn hay không

    [Header("------------Spawn Limit------------")]
    public int totalEnemiesToSpawn = 5;        // Tổng số enemy sẽ spawn
    private int spawnCount = 0;                // Đếm số enemy đã spawn

    [Header("------------Count behavior------------")]
    public bool includePlayerInCount = false;  // Có tính player trong số lượng alive
    private bool playerAlive = true;           // Trạng thái sống/chết của player
    private int diedCount = 0;                 // Số character đã chết

    [Header("------------UI------------")]
    public TextMeshProUGUI aliveCountText;     // Text hiển thị số character còn sống

    private int totalAliveCharacters = 0;      // Tổng số character còn sống

    [Header("------------Enemy Colors------------")]
    public Material[] colorMaterials;          // Danh sách materials cho màu enemy

    public float minDistanceToPlayer = 4f; // khoảng cách tối thiểu
    public Transform playerTransform; // kéo player vào Inspector
    void Start() {
        UpDateAliveUI();
        InvokeRepeating(nameof(SpawnEnemyPrefab), 3f, spawnInterval);
    }
    private void Update() {
        if (aliveCountText != null) {
            aliveCountText.text = $"Alive: {GetRemainingCount()}";
        }
    }

    // Spawn enemy prefab tại vị trí ngẫu nhiên trong khu vực spawn    
    void SpawnEnemyPrefab() {
        if (!canSpawn) { return; }

        // Dừng spawn nếu đã đạt giới hạn
        if (spawnCount >= totalEnemiesToSpawn) {
            canSpawn = false;
            CancelInvoke(nameof(SpawnEnemyPrefab));
            return;
        }

        Vector3 randomPos = GetRandomPosition();
        // Spawn enemy và đặt vào holder để quản lý
        GameObject enemyObj = Instantiate(
            enemyPrefab,
            randomPos,
            Quaternion.identity,
            SampleController.instance.poolManager.enemyHolder   // Parent để quản lý
        );

        // LẤY ENEMYAI TRƯỚC
        EnemyAI enemyAI = enemyObj.GetComponent<EnemyAI>();
        if (enemyAI == null) {
            Debug.LogError("Enemy prefab thiếu component EnemyAI!");
            return;
        }

        // ĐĂNG KÝ INDICATOR TRƯỚC (với màu mặc định)
        SampleController.instance.enemyIndi.RegisterEnemy(enemyAI);

        // ÁP DỤNG MÀU SAU (sẽ tự động cập nhật indicator)
        Material usedMaterial = ApplyRandomColor(enemyObj);
        enemyAI.SetEnemyColor(usedMaterial); // Này sẽ gọi UpdateIndicatorColor()

        // Gán tên random cho enemy
        if (enemyNames != null && enemyNames.Length > 0) {
            string randomName = enemyNames[Random.Range(0, enemyNames.Length)];
            // Tìm TextMeshProUGUI tên trong canvas của enemyObj
            var canvas = enemyObj.GetComponentInChildren<Canvas>(true);
            if (canvas != null) {
                var textName = canvas.GetComponentInChildren<TMPro.TextMeshProUGUI>(true);
                if (textName != null) {
                    textName.text = randomName;
                }
            }
        }
        spawnCount++;
        UpDateAliveUI();
    }

    // Áp dụng màu ngẫu nhiên cho enemy từ danh sách materials
    private Material ApplyRandomColor(GameObject enemy) {
        if (colorMaterials == null || colorMaterials.Length == 0) {
            Debug.Log("Khong co ds material");
            return null;
        }

        SkinnedMeshRenderer skinnedRenderer = enemy.GetComponentInChildren<SkinnedMeshRenderer>();
        if (skinnedRenderer != null) {
            Material randomMaterial = colorMaterials[Random.Range(0, colorMaterials.Length)];

            skinnedRenderer.material = randomMaterial;
            return randomMaterial;
        }
        else {
            Debug.Log("Khong tim thay skinnedmeshrenderer trong enemy");
            return null;
        }
    }

    // Lấy vị trí ngẫu nhiên trong khu vực spawn được xác định
    // Vector3 GetRandomPosition() {
    //     float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
    //     float z = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
    //     return new Vector3(x, spawnY, z);
    // }
    Vector3 GetRandomPosition() {
        Vector3 pos;
        int maxTry = 20;
        int tryCount = 0;
        do {
            float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float z = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            pos = new Vector3(x, spawnY, z);
            tryCount++;
        } while (playerTransform != null && Vector3.Distance(pos, playerTransform.position) < minDistanceToPlayer && tryCount < maxTry);
        return pos;
    }

    // Thông báo khi một character chết (player hoặc enemy)
    public void NotifyCharacterDied(bool isPlayer = false) {
        if (isPlayer) {
            if (playerAlive) {
                playerAlive = false;
            }
        }

        diedCount++;
        if (diedCount > totalEnemiesToSpawn) diedCount = totalEnemiesToSpawn;
        UpDateAliveUI();
    }

    // Lấy số lượng character còn sống (bao gồm cả player nếu được tính)
    public int GetRemainingCount() {
        int remainingEnemies = Mathf.Max(0, totalEnemiesToSpawn - diedCount);
        int playerPart = (includePlayerInCount && playerAlive) ? 1 : 0;
        return remainingEnemies + playerPart;
    }

    // Cập nhật UI hiển thị số character còn sống
    private void UpDateAliveUI() {
        if (aliveCountText != null) {
            aliveCountText.text = $"Alive: {GetRemainingCount()}";
        }
    }
}