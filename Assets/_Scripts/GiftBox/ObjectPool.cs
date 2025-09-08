using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ObjectPool
/// Manages pooling system for gifts (reuse objects instead of creating/destroying repeatedly).
/// </summary>
public class ObjectPool : MonoBehaviour {
    public GameObject giftPrefab; // Prefab quà
    public int int_poolSize = 10;     // Kích thước pool ban đầu

    private Queue<GameObject> pool = new Queue<GameObject>(); // Hàng đợi chứa object trong pool

    private void Awake() {
        // Khởi tạo pool với số lượng poolSize
        for (int i = 0; i < int_poolSize; i++) {
            GameObject obj = Instantiate(giftPrefab, SampleController.instance.poolManager.giftHolder);
            obj.SetActive(false);

            // Nếu prefab có GiftItem thì gán pool
            GiftItem giftItem = obj.GetComponent<GiftItem>();
            if (giftItem != null) {
                giftItem.SetPool(this);
            }
            pool.Enqueue(obj);
        }
    }

    /// <summary>
    /// Lấy object từ pool (hoặc tạo mới nếu hết)
    /// </summary>
    public GameObject GetFromPool() {
        if (pool.Count > 0) {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            obj.transform.SetParent(SampleController.instance.poolManager.giftHolder, false); // đảm bảo luôn vào holder
            return obj;
        }
        else {
            // Nếu hết obj thì tạo thêm
            GameObject obj = Instantiate(giftPrefab, SampleController.instance.poolManager.giftHolder);
            GiftItem giftItem = obj.GetComponent<GiftItem>();
            if (giftItem != null) {
                giftItem.SetPool(this);
            }
            return obj;
        }
    }

    /// <summary>
    /// Trả object về pool để tái sử dụng
    /// </summary>
    public void ReturnToPool(GameObject obj) {
        obj.SetActive(false);
        obj.transform.SetParent(SampleController.instance.poolManager.giftHolder, false); // trả về holder
        pool.Enqueue(obj);
    }
}
