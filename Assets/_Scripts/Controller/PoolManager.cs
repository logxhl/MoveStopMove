using System;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour {
    public static PoolManager instance;
    [Header("Child Objects")]
    public Transform weaponHolder;   // object con 1
    public Transform enemyHolder;    // object con 2
    public Transform giftHolder;    // object con 3

    private Dictionary<GameObject, List<GameObject>> pool = new Dictionary<GameObject, List<GameObject>>();

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return; 
        }
        instance = this;
    }
    //public GameObject GetObj(GameObject prefab, Transform parent = null) {
    //    if (!pool.ContainsKey(prefab)) {
    //        pool[prefab] = new List<GameObject>();
    //    }

    //    foreach (GameObject obj in pool[prefab]) {
    //        if (!obj.activeSelf) {
    //            obj.SetActive(true);
    //            return obj;
    //        }
    //    }

    //    GameObject newObj = Instantiate(prefab, parent != null ? parent : transform);
    //    pool[prefab].Add(newObj);
    //    return newObj;
    //}
    public GameObject GetObj(GameObject prefab, Transform parent = null, Vector3? pos = null, Quaternion? rot = null) {
        if (!pool.ContainsKey(prefab)) {
            pool[prefab] = new List<GameObject>();
        }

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


        // tạo mới
        GameObject newObj = Instantiate(prefab,
            pos ?? Vector3.zero,
            rot ?? Quaternion.identity,
            parent != null ? parent : transform);

        pool[prefab].Add(newObj);
        return newObj;
    }

}