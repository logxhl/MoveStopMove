using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    [Header("UI Buttons")]
    public List<Button> shieldBtns;
    public Button buyButton;

    [Header("Shield Prefabs")]
    public List<GameObject> shieldPrefabs; // prefab các loại shield

    [Header("Attach Point")]
    public Transform shieldParent; // vị trí gắn khi preview (ví dụ: tay trái)

    private int previewIndex = -1;
    private GameObject currentPreviewShield;

    private void OnEnable() {
        // reset về đúng shield đã equip
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewIndex = -1;

        if (shieldBtns.Count > 0) {
            PreviewShield(0); // mặc định chọn item đầu tiên
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreviewShield();
    }

    private void Start() {
        for (int i = 0; i < shieldBtns.Count; i++) {
            int ind = i;
            shieldBtns[i].onClick.AddListener(() => PreviewShield(ind));
        }

        buyButton.onClick.AddListener(BuyShield);
    }

    private void PreviewShield(int ind) {
        previewIndex = ind;

        // xoá shield cũ
        ClearPreviewShield();

        // sinh shield mới
        if (ind >= 0 && ind < shieldPrefabs.Count) {
            currentPreviewShield = Instantiate(shieldPrefabs[ind], shieldParent);
        }

        HighlightShield(ind);
        Debug.Log("Preview shield: " + ind);
    }

    private void BuyShield() {
        if (previewIndex < 0) return;

        string key = "PurchasedShield_" + previewIndex;

        if (PlayerPrefs.GetInt(key, 0) == 0) {
            PlayerPrefs.SetInt(key, 1);
            Debug.Log("Đã mua shield: " + previewIndex);
        }

        // gỡ setfull khi chọn item lẻ
        PlayerPrefs.SetInt("EquippedSetFull", -1);

        // lưu shield đang chọn
        PlayerPrefs.SetInt("EquippedShield", previewIndex);

        PlayerPrefs.Save();

        // áp dụng shield đã mua
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        // xoá shield preview tạm
        //ClearPreviewShield();
    }

    private void ClearPreviewShield() {
        if (currentPreviewShield != null) {
            Destroy(currentPreviewShield);
            currentPreviewShield = null;
        }
    }

    private void HighlightShield(int ind) {
        for (int i = 0; i < shieldBtns.Count; i++) {
            Outline outline = shieldBtns[i].GetComponent<Outline>();

            if (outline == null) {
                outline = shieldBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }

            outline.enabled = (i == ind);
        }
    }
}
