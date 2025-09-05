using System;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour {
        [Header("Child Objects")]
    public Transform weaponHolder;   // object con 1
    public Transform enemyHolder;    // object con 2
    public Transform giftHolder;    // object con 3

    private Dictionary<GameObject, List<GameObject>> pool = new Dictionary<GameObject, List<GameObject>>();

    public GameObject GetObj(GameObject prefab, Transform parent = null) {
        if (!pool.ContainsKey(prefab)) {
            pool[prefab] = new List<GameObject>();
        }

        foreach (GameObject obj in pool[prefab]) {
            if (!obj.activeSelf) {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(prefab, parent != null ? parent : transform);
        pool[prefab].Add(newObj);
        return newObj;
    }
}