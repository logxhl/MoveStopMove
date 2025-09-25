using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceShield : MonoBehaviour {
    [Header("------------Shield Buttons & Prices------------")]
    public List<Button> list_shopButtons;
    public int[] arrint_prices;

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;

    [Header("------------Button References------------")]
    public GameObject btnSelect;
    public GameObject btnBuy;
    public GameObject btnAds;

    [Header("------------References------------")]
    public ShopShieldManagerPlayerPrefs shopShieldManager;

    private int int_layerBtn = -1;
    private int currentPrice = 0;
    private TextMeshProUGUI txtSelect;

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int index = i;
            int price = arrint_prices[i];
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }
    }

    private void Update() {
        if (int_layerBtn < 0) return;

        int equippedShield = DataManager.Ins.GetEquippedShield();

        if (int_layerBtn == equippedShield && equippedShield >= 0) {
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
        else if (DataManager.Ins.IsPurchased("shield", int_layerBtn)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
        }
    }

    private void OnItemClick(int index, int price) {
        int_layerBtn = index;
        currentPrice = price;
        textBuy.text = price.ToString();
        SetDefaultBtn(index);

        shopShieldManager?.OnItemSelectedFromPriceManager(index);
    }

    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn shield nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("shield", int_layerBtn);
            Debug.Log("Mua thành công! Coin còn: " + DataManager.Ins.GetCoin());
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Không đủ tiền mua shield");
        }
    }

    public void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("shield", ind);
        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);
    }

    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);

            DataManager.Ins.SetEquippedShield(int_layerBtn);
            DataManager.Ins.SetSelectedShieldBtn(int_layerBtn);

            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
    }

    public void UpdateButtonState(int index) {
        int_layerBtn = index;
        int equippedShield = DataManager.Ins.GetEquippedShield();

        if (index == equippedShield && equippedShield >= 0) {
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("shield", index)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
    }
}
