using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopHairManagerPlayerPrefs : MonoBehaviour {
    // ==================== UI ELEMENTS ====================
    [Header("------------UI Buttons------------")]
    public List<Button> list_hairBtns;             // Danh sách các nút hair trong shop
    public Button buyButton;                  // Nút Buy để mua hair

    // ==================== HAIR PREFABS ====================
    [Header("------------Hair Prefabs------------")]
    public List<GameObject> list_hairPrefabs;      // Danh sách prefab tóc

    // ==================== ATTACH POINT ====================
    [Header("------------Attach Point------------")]
    public Transform trans_hairParent;              // Vị trí attach tóc lên nhân vật

    // ==================== PRIVATE VARIABLES ====================
    private int int_previewIndex = -1;            // Index của hair đang preview
    private GameObject obj_currentPreviewHair;    // Prefab hair đang spawn để preview

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        PlayerVisualManagerPlayerPrefs.instance.ApplyDefaultMaterial();
        int_previewIndex = -1;

        // Chỉ hiện Equipped cho item đang thực sự được trang bị
        int equippedHair = DataManager.Ins.GetEquippedHair();
        for (int i = 0; i < list_hairBtns.Count; i++) {
            GameObject equippedObj = list_hairBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // Chỉ hiện equipped khi hair được trang bị và không có setfull nào được trang bị
                bool isEquipped = (i == equippedHair && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }

        if (list_hairBtns.Count > 0) {
            PreviewHair(0); // Preview item đầu tiên
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        for (int i = 0; i < list_hairBtns.Count; i++) {
            int ind = i;
            list_hairBtns[i].onClick.AddListener(() => PreviewHair(ind));
        }
        buyButton.onClick.AddListener(BuyHair);
    }

    // Hiển thị preview hair được chọn    
    private void PreviewHair(int ind) {
        // Reset tất cả để chỉ hiển thị hair đang preview
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();
        ClearPreview();

        int_previewIndex = ind;
        if (ind >= 0 && ind < list_hairPrefabs.Count && trans_hairParent != null) {
            obj_currentPreviewHair = Instantiate(list_hairPrefabs[ind], trans_hairParent);
        }

        HighlightHair(ind);
        Debug.Log("Preview hair: " + ind);
    }

    // Mua và trang bị hair đang preview    
    private void BuyHair() {
        if (int_previewIndex < 0) return;

        DataManager.Ins.SetPurchased("hair", int_previewIndex);
        Debug.Log("Đã mua hair: " + int_previewIndex);

        // Gỡ bỏ tất cả item khác khi trang bị hair
        DataManager.Ins.SetEquippedSetFull(-1);    // Clear set full
        DataManager.Ins.SetEquippedPant(-1);       // Clear pant
        DataManager.Ins.SetEquippedShield(-1);     // Clear shield
        DataManager.Ins.SetEquippedHair(int_previewIndex); // Equip hair

        // Cập nhật UI equipped
        UpdateEquippedUI();
    }

    // Cập nhật hiển thị UI Equipped
    private void UpdateEquippedUI() {
        int equippedHair = DataManager.Ins.GetEquippedHair();
        for (int i = 0; i < list_hairBtns.Count; i++) {
            GameObject equippedObj = list_hairBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // Chỉ hiện equipped khi hair được trang bị và không có setfull nào được trang bị
                bool isEquipped = (i == equippedHair && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // Xoá prefab hair đang preview    
    private void ClearPreview() {
        if (obj_currentPreviewHair != null) {
            Destroy(obj_currentPreviewHair);
            obj_currentPreviewHair = null;
        }
    }

    // Highlight nút hair đang chọn    
    private void HighlightHair(int ind) {
        for (int i = 0; i < list_hairBtns.Count; i++) {
            Outline outline = list_hairBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = list_hairBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}