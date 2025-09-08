using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PoolManager
/// Quản lý pool dùng chung cho nhiều loại prefab (weapon, enemy, gift).
/// Sử dụng Dictionary để gom nhóm object theo prefab.
/// </summary>
public class PoolManager : MonoBehaviour {
    public static PoolManager instance;

    [Header("------------ Child Holders ------------")]
    public Transform weaponHolder; // Holder chứa weapon
    public Transform enemyHolder;  // Holder chứa enemy
    public Transform giftHolder;   // Holder chứa gift

    // Dictionary: prefab -> danh sách object được tạo từ prefab đó
    private Dictionary<GameObject, List<GameObject>> pool = new Dictionary<GameObject, List<GameObject>>();

    private void Awake() {
        // Singleton đảm bảo chỉ có 1 PoolManager
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    /// <summary>
    /// Lấy object từ pool (hoặc tạo mới nếu chưa có)
    /// </summary>
    /// <param name="prefab">Prefab để tạo object</param>
    /// <param name="parent">Holder chứa object (nếu null thì PoolManager là parent)</param>
    /// <param name="pos">Vị trí spawn (optional)</param>
    /// <param name="rot">Rotation spawn (optional)</param>
    public GameObject GetObj(GameObject prefab, Transform parent = null, Vector3? pos = null, Quaternion? rot = null) {
        // Nếu chưa có key trong dictionary thì tạo list rỗng
        if (!pool.ContainsKey(prefab)) {
            pool[prefab] = new List<GameObject>();
        }

        // Kiểm tra object chưa active trong pool
        foreach (GameObject obj in pool[prefab]) {
            if (obj == null) continue; // loại object đã bị Destroy
            if (!obj.activeSelf) {
                obj.SetActive(true);
                obj.transform.SetParent(parent != null ? parent : transform);
                if (pos.HasValue) obj.transform.position = pos.Value;
                if (rot.HasValue) obj.transform.rotation = rot.Value;
                return obj;
            }
        }

        // Nếu không có object rảnh → tạo mới
        GameObject newObj = Instantiate(prefab,
            pos ?? Vector3.zero,
            rot ?? Quaternion.identity,
            parent != null ? parent : transform);

        pool[prefab].Add(newObj);
        return newObj;
    }
}
