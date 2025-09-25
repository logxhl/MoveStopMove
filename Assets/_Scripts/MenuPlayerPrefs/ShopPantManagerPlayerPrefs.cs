using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPantManagerPlayerPrefs : MonoBehaviour {
    // ==================== UI ELEMENTS ====================
    [Header("------------UI Buttons------------")]
    public List<Button> list_pantBtns;             // Danh sách nút quần trong shop
    public Button buyButton;                  // Nút Buy để mua pant

    // ==================== PANT MATERIALS ====================
    [Header("------------Pant Materials------------")]
    public List<Material> list_pantMaterials;      // Danh sách material của pant
    public Renderer pantRenderer;             // Renderer để hiển thị pant

    // ==================== PRIVATE VARIABLES ====================
    private int previewInd = -1;              // Index của pant đang preview

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        PlayerVisualManagerPlayerPrefs.instance.ApplyDefaultMaterial();
        previewInd = -1;

        // Cập nhật UI equipped
        UpdateEquippedUI();

        if (list_pantBtns.Count > 0) {
            PreviewPant(0); // Preview item đầu tiên
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
    }

    private void Start() {
        for (int i = 0; i < list_pantBtns.Count; i++) {
            int ind = i;
            list_pantBtns[i].onClick.AddListener(() => PreviewPant(ind));
        }
        buyButton.onClick.AddListener(BuyPant);
    }

    // Mua và trang bị pant đang preview    
    private void BuyPant() {
        if (previewInd < 0) return;

        DataManager.Ins.SetPurchased("pant", previewInd);

        // Gỡ bỏ tất cả item khác khi trang bị pant
        DataManager.Ins.SetEquippedSetFull(-1);   // Clear set full
        DataManager.Ins.SetEquippedHair(-1);      // Clear hair
        DataManager.Ins.SetEquippedShield(-1);    // Clear shield
        DataManager.Ins.SetEquippedPant(previewInd); // Equip pant

        // Cập nhật UI equipped
        UpdateEquippedUI();

        Debug.Log("Đã mua và trang bị pant: " + previewInd);
    }

    // Hiển thị preview pant được chọn    
    private void PreviewPant(int ind) {
        // Reset tất cả để chỉ hiển thị pant đang preview
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();

        previewInd = ind;
        ShowPant(ind);
        HighlightPant(ind);
        Debug.Log("Preview pant: " + ind);
    }

    // Cập nhật hiển thị UI Equipped
    private void UpdateEquippedUI() {
        int equippedPant = DataManager.Ins.GetEquippedPant();
        for (int i = 0; i < list_pantBtns.Count; i++) {
            GameObject equippedObj = list_pantBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // Chỉ hiện equipped khi pant được trang bị và không có setfull nào được trang bị
                bool isEquipped = (i == equippedPant && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // Hiển thị pant bằng cách đổi material    
    private void ShowPant(int ind) {
        if (pantRenderer != null && ind >= 0 && ind < list_pantMaterials.Count) {
            pantRenderer.material = list_pantMaterials[ind];
        }
    }

    // Highlight nút pant đang chọn    
    private void HighlightPant(int ind) {
        for (int i = 0; i < list_pantBtns.Count; i++) {
            Outline outline = list_pantBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = list_pantBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}