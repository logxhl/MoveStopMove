using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour {
    [SerializeField] private GameObject giftPrefab;
    [SerializeField] private int poolSize = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake() {
        //Khởi tạo pool
        for (int i = 0; i < poolSize; i++) {
            GameObject obj = Instantiate(giftPrefab, SampleController.instance.poolManager.giftHolder);
            obj.SetActive(false);

            GiftItem giftItem = obj.GetComponent<GiftItem>();
            if (giftItem != null) {
                giftItem.SetPool(this);
            }
            pool.Enqueue(obj);
        }
    }

    public GameObject GetFromPool() {
        if (pool.Count > 0) {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            obj.transform.SetParent(SampleController.instance.poolManager.giftHolder, false); // đảm bảo luôn vào holder
            return obj;
        }
        else {
            //Nếu hết obj thì tạo thêm
            GameObject obj = Instantiate(giftPrefab, SampleController.instance.poolManager.giftHolder);
            GiftItem giftItem = obj.GetComponent<GiftItem>();
            if (giftItem != null) {
                giftItem.SetPool(this);
            }
            return obj;
        }
    }

    public void ReturnToPool(GameObject obj) {
        obj.SetActive(false);
        obj.transform.SetParent(SampleController.instance.poolManager.giftHolder, false); // trả về holder
        pool.Enqueue(obj);
    }

}
