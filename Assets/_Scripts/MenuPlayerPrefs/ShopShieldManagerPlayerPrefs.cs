using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    // ==================== UI ELEMENTS ====================
    [Header("------------UI Buttons------------")]
    public List<Button> list_shieldBtns;             // Danh sách các nút shield trong shop
    public Button buyButton;                     // Nút Buy để mua shield

    // ==================== SHIELD PREFABS ====================
    [Header("------------Shield Prefabs------------")]
    public List<GameObject> list_shieldPrefabs;      // Danh sách prefab shield

    // ==================== ATTACH POINT ====================
    [Header("------------Attach Point------------")]
    public Transform trans_shieldParent;              // Vị trí attach shield lên nhân vật

    // ==================== PRIVATE VARIABLES ====================
    private int int_previewIndex = -1;            // Index của shield đang preview
    private GameObject obj_currentPreviewShield;    // Prefab shield đang spawn để preview

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        PlayerVisualManagerPlayerPrefs.instance.ApplyDefaultMaterial();
        int_previewIndex = -1;

        // Cập nhật UI equipped
        UpdateEquippedUI();

        if (list_shieldBtns.Count > 0) {
            PreviewShield(0); // Preview item đầu tiên
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            int ind = i;
            list_shieldBtns[i].onClick.AddListener(() => PreviewShield(ind));
        }
        buyButton.onClick.AddListener(BuyShield);
    }

    // Hiển thị preview shield được chọn    
    private void PreviewShield(int ind) {
        // Reset tất cả để chỉ hiển thị shield đang preview
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();
        ClearPreview();

        int_previewIndex = ind;
        if (ind >= 0 && ind < list_shieldPrefabs.Count && trans_shieldParent != null) {
            obj_currentPreviewShield = Instantiate(list_shieldPrefabs[ind], trans_shieldParent);
        }

        HighlightShield(ind);
        Debug.Log("Preview shield: " + ind);
    }

    // Mua và trang bị shield đang preview    
    private void BuyShield() {
        if (int_previewIndex < 0) return;

        DataManager.Ins.SetPurchased("shield", int_previewIndex);
        Debug.Log("Đã mua shield: " + int_previewIndex);

        // Gỡ bỏ tất cả item khác khi trang bị shield
        DataManager.Ins.SetEquippedSetFull(-1);    // Clear set full
        DataManager.Ins.SetEquippedPant(-1);       // Clear pant
        DataManager.Ins.SetEquippedHair(-1);       // Clear hair
        DataManager.Ins.SetEquippedShield(int_previewIndex); // Equip shield

        // Cập nhật UI equipped
        UpdateEquippedUI();
    }

    // Cập nhật hiển thị UI Equipped
    private void UpdateEquippedUI() {
        int equippedShield = DataManager.Ins.GetEquippedShield();
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            GameObject equippedObj = list_shieldBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // Chỉ hiện equipped khi shield được trang bị và không có setfull nào được trang bị
                bool isEquipped = (i == equippedShield && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // Xoá prefab shield đang preview    
    private void ClearPreview() {
        if (obj_currentPreviewShield != null) {
            Destroy(obj_currentPreviewShield);
            obj_currentPreviewShield = null;
        }
    }

    // Highlight nút shield đang chọn    
    private void HighlightShield(int ind) {
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            Outline outline = list_shieldBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = list_shieldBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}