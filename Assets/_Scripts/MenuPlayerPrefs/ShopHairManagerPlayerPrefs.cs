using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopHairManagerPlayerPrefs : MonoBehaviour {
    [Header("UI Buttons")]
    public List<Button> hairBtns;
    public Button buyButton;

    [Header("Hair Prefabs")]
    public List<GameObject> hairPrefabs; // list prefab tóc

    [Header("Attach Point")]
    public Transform hairParent; // vị trí gắn tóc vào (ví dụ Head bone)

    private int previewIndex = -1;
    private GameObject currentPreviewHair; // giữ prefab tạm thời khi preview

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewIndex = -1;

        if (hairBtns.Count > 0) {
            PreviewHair(0); // mặc định preview item đầu tiên
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreviewHair();
    }

    private void Start() {
        for (int i = 0; i < hairBtns.Count; i++) {
            int ind = i;
            hairBtns[i].onClick.AddListener(() => PreviewHair(ind));
        }

        buyButton.onClick.AddListener(BuyHair);
    }

    private void PreviewHair(int ind) {
        previewIndex = ind;

        // clear hair cũ nếu có
        ClearPreviewHair();

        // sinh prefab hair mới tạm thời
        if (ind >= 0 && ind < hairPrefabs.Count) {
            currentPreviewHair = Instantiate(hairPrefabs[ind], hairParent);
        }

        HighlightHair(ind);
        Debug.Log("Preview hair: " + ind);
    }

    private void BuyHair() {
        if (previewIndex < 0) return;

        string key = "PurchasedHair_" + previewIndex;

        // đánh dấu đã mua
        if (PlayerPrefs.GetInt(key, 0) == 0) {
            PlayerPrefs.SetInt(key, 1);
            Debug.Log("Đã mua hair: " + previewIndex);
        }

        // Gỡ setfull khi chọn item lẻ
        PlayerPrefs.SetInt("EquippedSetFull", -1);

        // Trang bị tóc vừa mua
        PlayerPrefs.SetInt("EquippedHair", previewIndex);

        PlayerPrefs.Save();

        // áp dụng vào player
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        // xoá hair preview tạm thời (vì ApplyEquippedItems sẽ tự gắn hair đã mua)
        //ClearPreviewHair();
    }

    private void ClearPreviewHair() {
        if (currentPreviewHair != null) {
            Destroy(currentPreviewHair);
            currentPreviewHair = null;
        }
    }

    private void HighlightHair(int ind) {
        for (int i = 0; i < hairBtns.Count; i++) {
            Outline outline = hairBtns[i].GetComponent<Outline>();

            if (outline == null) {
                outline = hairBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }

            outline.enabled = (i == ind);
        }
    }
}
