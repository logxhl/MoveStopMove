using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    [Header("------------UI Buttons------------")]
    public List<Button> list_shieldBtns;
    public Button buyButton;
    public TextMeshProUGUI textBuy;
    public GameObject obj_btnBuyAds;

    [Header("------------Shield Prefabs------------")]
    public List<GameObject> list_shieldPrefabs;

    [Header("------------Attach Point------------")]
    public Transform trans_shieldParent;

    [Header("------------References------------")]
    public PriceShield priceShield;

    private int int_previewIndex = -1;
    private GameObject obj_currentPreviewShield;

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        PlayerVisualManagerPlayerPrefs.instance.ApplyDefaultMaterial();
        int_previewIndex = -1;

        UpdateEquippedUI();

        int equippedShield = DataManager.Ins.GetEquippedShield();
        if (equippedShield >= 0 && equippedShield < list_shieldBtns.Count) {
            PreviewShield(equippedShield); // Preview shield đang equipped
        }
        else {
            if (list_shieldBtns.Count > 0) {
                PreviewShield(0); // Preview item đầu tiên
            }
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        if (priceShield == null) priceShield = GetComponent<PriceShield>();

        for (int i = 0; i < list_shieldBtns.Count; i++) {
            int ind = i;
            list_shieldBtns[i].onClick.AddListener(() => PreviewShield(ind));
        }

        buyButton.onClick.AddListener(BuyShield);
    }

    // ================= PREVIEW =================
    private void PreviewShield(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();
        ClearPreview();

        int_previewIndex = ind;
        if (ind >= 0 && ind < list_shieldPrefabs.Count && trans_shieldParent != null) {
            obj_currentPreviewShield = Instantiate(list_shieldPrefabs[ind], trans_shieldParent);
        }

        HighlightShield(ind);
        UpdateBuyButtonState(ind);

        // Báo PriceShield cập nhật nút
        priceShield?.UpdateButtonState(ind);
    }

    // ================= BUY / EQUIP =================
    private void BuyShield() {
        if (int_previewIndex < 0) return;

        if (DataManager.Ins.IsPurchased("shield", int_previewIndex)) {
            // Đã mua → Equip
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(int_previewIndex);

            Debug.Log("Equipped shield: " + int_previewIndex);
            UpdateEquippedUI();
            UpdateBuyButtonState(int_previewIndex);
            priceShield?.UpdateButtonState(int_previewIndex);
        }
    }

    // ================= UPDATE UI =================
    private void UpdateBuyButtonState(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("shield", ind);
        int equippedShield = DataManager.Ins.GetEquippedShield();

        if (isPurchased) {
            buyButton.gameObject.SetActive(true);
            obj_btnBuyAds.SetActive(false);

            if (textBuy != null) {
                if (equippedShield == ind && DataManager.Ins.GetEquippedSetFull() < 0) {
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

    public void OnItemSelectedFromPriceManager(int index) {
        PreviewShield(index);
    }

    public void OnItemEquippedFromPriceManager(int index) {
        UpdateEquippedUI();
        UpdateBuyButtonState(index);
    }

    private void UpdateEquippedUI() {
        int equippedShield = DataManager.Ins.GetEquippedShield();
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            GameObject equippedObj = list_shieldBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedShield && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    private void ClearPreview() {
        if (obj_currentPreviewShield != null) {
            Destroy(obj_currentPreviewShield);
            obj_currentPreviewShield = null;
        }
    }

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
