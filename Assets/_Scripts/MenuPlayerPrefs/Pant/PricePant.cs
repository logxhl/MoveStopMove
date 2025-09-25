using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PricePant : MonoBehaviour {
    [Header("------------Pant Buttons & Prices------------")]
    public List<Button> list_shopButtons;
    public int[] arrint_prices;

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;
    private int int_currentPrice = 0;

    [Header("------------Button References------------")]
    public GameObject btnSelect;
    public GameObject btnBuy;
    public GameObject btnAds;

    private int int_layerBtn;
    private TextMeshProUGUI txtSelect;

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int price = arrint_prices[i];
            int index = i;
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }
    }

    private void Update() {
        int equippedPant = DataManager.Ins.GetEquippedPant();

        if (int_layerBtn == equippedPant && equippedPant >= 0) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("pant", int_layerBtn)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
    }

    // 🧠 Khi chọn 1 item
    private void OnItemClick(int index, int price) {
        int_currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = index;
        SetDefaultBtn(index);
    }

    // 🛒 Khi nhấn Buy
    public void OnBuyBtnClick() {
        if (int_currentPrice <= 0) {
            Debug.Log("Chưa chọn item nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(int_currentPrice)) {
            DataManager.Ins.SetPurchased("pant", int_layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());
            SetDefaultBtn(int_layerBtn);
        }
        else {
            Debug.Log("Không đủ tiền mua");
        }
    }

    // ⚙️ Cập nhật trạng thái các nút
    public void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("pant", ind);
        bool isEquipped = DataManager.Ins.GetEquippedPant() == ind;

        if (isPurchased) {
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            if (isEquipped) {
                txtSelect.text = "Equipped";
                btnSelect.GetComponent<Image>().color = Color.white;
            }
            else {
                txtSelect.text = "SELECT";
                btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            }
        }
        else {
            btnSelect.SetActive(false);
            btnBuy.SetActive(true);
            btnAds.SetActive(true);
        }
    }

    // 👖 Khi nhấn SELECT
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedShield(-1);

            DataManager.Ins.SetEquippedPant(int_layerBtn);
            DataManager.Ins.SetSelectedPantBtn(int_layerBtn);

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
    }

    // 📡 Để ShopPantManager gọi cập nhật UI
    public void UpdateButtonState(int layerBtn) {
        int_layerBtn = layerBtn;
        int equippedPant = DataManager.Ins.GetEquippedPant();

        if (layerBtn == equippedPant && equippedPant >= 0) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("pant", layerBtn)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
    }
}
