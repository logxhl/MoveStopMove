using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ShopHairManagerPlayerPrefs - Quản lý shop tóc (Hair Shop)
/// Xử lý preview, mua và highlight tóc.
/// </summary>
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
        int_previewIndex = -1;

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

    /// <summary>
    /// Hiển thị preview hair được chọn
    /// </summary>
    private void PreviewHair(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1);         // Tắt fullset
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems();    // Reset prefab + material
        PlayerVisualManagerPlayerPrefs.instance.ClearEquippedItems();    // Xoá item đang trang bị

        ClearPreview();

        int_previewIndex = ind;
        if (ind >= 0 && ind < list_hairPrefabs.Count && trans_hairParent != null) {
            obj_currentPreviewHair = Instantiate(list_hairPrefabs[ind], trans_hairParent);
        }

        HighlightHair(ind);
        Debug.Log("Preview hair: " + ind);
    }

    /// <summary>
    /// Mua và trang bị hair đang preview
    /// </summary>
    private void BuyHair() {
        if (int_previewIndex < 0) return;

        DataManager.Ins.SetPurchased("hair", int_previewIndex);
        Debug.Log("Đã mua hair: " + int_previewIndex);

        DataManager.Ins.SetEquippedSetFull(-1); // Clear set full
        DataManager.Ins.SetEquippedHair(int_previewIndex); // Equip hair

        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
    }

    /// <summary>
    /// Xoá prefab hair đang preview
    /// </summary>
    private void ClearPreview() {
        if (obj_currentPreviewHair != null) {
            Destroy(obj_currentPreviewHair);
            obj_currentPreviewHair = null;
        }
    }

    /// <summary>
    /// Highlight nút hair đang chọn
    /// </summary>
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
