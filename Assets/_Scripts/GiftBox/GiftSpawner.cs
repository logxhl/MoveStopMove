using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// GiftSpawner
/// Controls automatic spawning of gifts at intervals using ObjectPool.
/// </summary>
public class GiftSpawner : MonoBehaviour {
    public ObjectPool giftPool;        // Pool chứa gift
    public float spawnInterval = 20f;  // Thời gian giữa các lần spawn
    public Vector2 spawnRangeX = new Vector2(-10, 10); // Phạm vi random trục X
    public Vector2 spawnRangeZ = new Vector2(-10, 10); // Phạm vi random trục Z 
    public float spawnHeight = 10f;    // Độ cao spawn gift

    private float timer; // Bộ đếm thời gian spawn

    private void Update() {
        timer -= Time.deltaTime;
        if (timer <= 0) {
            SpawnGift();
            timer = spawnInterval;
        }
    }

    /// <summary>
    /// Spawn một gift tại vị trí random
    /// </summary>
    private void SpawnGift() {
        GameObject gift = giftPool.GetFromPool();

        // Random vị trí spawn trên cả trục X và Z
        float randomX = Random.Range(spawnRangeX.x, spawnRangeX.y);
        float randomZ = Random.Range(spawnRangeZ.x, spawnRangeZ.y); 
        Vector3 spawnPos = new Vector3(randomX, spawnHeight, randomZ); 
        gift.transform.position = spawnPos;
        gift.transform.rotation = Quaternion.identity;

        // Reset lại vận tốc khi spawn
        Rigidbody rb = gift.GetComponent<Rigidbody>();
        if (rb != null) {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}