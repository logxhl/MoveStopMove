using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceSetFull : MonoBehaviour {
    [Header("------------Shop Buttons & Prices------------")]
    public List<Button> list_shopButtons;
    public int[] arrint_prices;

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;

    [Header("------------Button References------------")]
    public GameObject btnSelect;
    public GameObject btnBuy;
    public GameObject btnAds;

    private int int_layerBtn = -1;
    private int currentPrice = 0;
    private TextMeshProUGUI txtSelect;

    private ShopSetFullManager shopManager;

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
        shopManager = FindObjectOfType<ShopSetFullManager>();
    }

    private void Start() {
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int price = arrint_prices[i];
            int ind = i;
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(ind, price));
        }
    }

    private void OnItemClick(int ind, int price) {
        currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = ind;
        SetDefaultBtn(ind);

        shopManager?.OnItemSelectedFromPriceManager(ind);
    }

    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn item");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("setfull", int_layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());
            SetDefaultBtn(int_layerBtn);
        }
        else {
            Debug.Log("Không đủ tiền");
        }
    }

    private void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("setfull", ind);
        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);
    }

    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetEquippedSetFull(int_layerBtn);
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;

            shopManager?.OnItemEquippedFromPriceManager(int_layerBtn);
        }
    }

    // ✅ Gọi từ ShopSetFullManager để đồng bộ UI khi preview đổi
    public void UpdateButtonState(int index) {
        int_layerBtn = index;
        int equipped = DataManager.Ins.GetEquippedSetFull();

        if (equipped == index && equipped >= 0) {
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("setfull", index)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
        else {
            txtSelect.text = "LOCKED";
            btnSelect.GetComponent<Button>().interactable = false;
        }
    }
}
