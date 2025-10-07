using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopPantManagerPlayerPrefs : MonoBehaviour {
    [Header("------------UI Buttons------------")]
    public List<Button> list_pantBtns;
    public Button buyButton;
    public TextMeshProUGUI textBuy;
    public GameObject obj_btnBuyAds;

    [Header("------------Pant Materials------------")]
    public List<Material> list_pantMaterials;
    public Renderer pantRenderer;

    [Header("------------References------------")]
    public PricePant priceManager;

    private int previewInd = -1;

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        PlayerVisualManagerPlayerPrefs.instance.ApplyDefaultMaterial();
        previewInd = -1;

        UpdateEquippedUI();

        int equippedPant = DataManager.Ins.GetEquippedPant();
        if (equippedPant >= 0 && equippedPant < list_pantBtns.Count) {
            PreviewPant(equippedPant);
        }
        else {
            if (list_pantBtns.Count > 0) {
                PreviewPant(0); // Preview item đầu tiên
            }
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
    }

    private void Start() {
        if (priceManager == null) priceManager = GetComponent<PricePant>();

        for (int i = 0; i < list_pantBtns.Count; i++) {
            int ind = i;
            list_pantBtns[i].onClick.AddListener(() => PreviewPant(ind));
        }
        buyButton.onClick.AddListener(BuyPant);
    }

    // 🛒 Mua hoặc trang bị pant
    private void BuyPant() {
        if (previewInd < 0) return;

        if (DataManager.Ins.IsPurchased("pant", previewInd)) {
            // Nếu đã mua rồi → Equip
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedShield(-1);
            DataManager.Ins.SetEquippedPant(previewInd);

            Debug.Log("Đã trang bị pant: " + previewInd);

            UpdateEquippedUI();
            UpdateBuyButtonState(previewInd);

            if (priceManager != null)
                priceManager.UpdateButtonState(previewInd);
        }
    }

    // 👖 Preview pant
    private void PreviewPant(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();

        previewInd = ind;
        ShowPant(ind);
        HighlightPant(ind);

        UpdateBuyButtonState(ind);

        if (priceManager != null)
            priceManager.UpdateButtonState(ind);

        Debug.Log("Preview pant: " + ind);
    }

    // ✅ Cập nhật trạng thái buy button
    private void UpdateBuyButtonState(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("pant", ind);
        int equippedPant = DataManager.Ins.GetEquippedPant();

        if (isPurchased) {
            buyButton.gameObject.SetActive(true);
            obj_btnBuyAds.SetActive(false);

            if (textBuy != null) {
                if (equippedPant == ind && DataManager.Ins.GetEquippedSetFull() < 0) {
                    textBuy.text = "EQUIPPED";
                    buyButton.interactable = false;
                }
                else {
                    textBuy.text = "SELECT";
                    buyButton.interactable = true;
                }
            }
        }
        else {
            buyButton.gameObject.SetActive(false);
            obj_btnBuyAds.SetActive(true);
        }
    }

    // ✅ Cập nhật UI trạng thái Equipped
    private void UpdateEquippedUI() {
        int equippedPant = DataManager.Ins.GetEquippedPant();
        for (int i = 0; i < list_pantBtns.Count; i++) {
            GameObject equippedObj = list_pantBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedPant && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // 🎨 Đổi material pant
    private void ShowPant(int ind) {
        if (pantRenderer != null && ind >= 0 && ind < list_pantMaterials.Count) {
            pantRenderer.material = list_pantMaterials[ind];
        }
    }

    // ✨ Highlight item đang chọn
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

    // 👈 Gọi từ PricePant
    public void OnItemSelectedFromPriceManager(int index) {
        PreviewPant(index);
    }

    public void OnItemEquippedFromPriceManager(int index) {
        UpdateEquippedUI();
        UpdateBuyButtonState(index);
    }
}
