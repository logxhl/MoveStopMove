using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceSetFull : MonoBehaviour {
    public List<Button> shopButtons;
    public int[] prices;
    public TextMeshProUGUI textBuy;
    private int currentPrice = 0;
    private int playerCoin;
    public GameObject btnSelect;
    public GameObject btnBuy;
    public GameObject btnAds;
    private int layerBtn;
    private TextMeshProUGUI txtSelect;

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        for (int i = 0; i < shopButtons.Count; i++) {
            int price = prices[i];
            int ind = i;
            shopButtons[i].onClick.AddListener(() => OnItemClick(ind, price));
        }
    }

    private void Update() {
        int indBtn = DataManager.Ins.GetSelectedSetFullBtn();
        if (layerBtn == indBtn) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = new Color(255f / 255f, 255f / 255f, 255f / 255f);
        }
        else {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
        }
    }

    private void OnItemClick(int ind, int price) {
        currentPrice = price;
        textBuy.text = price.ToString();
        layerBtn = ind;
        SetDefaulBtn(layerBtn);
    }

    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chua chon item nao");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("setfull", layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Khong du tien mua");
        }
    }

    private void SetDefaulBtn(int layerBtn) {
        bool isPurchased = DataManager.Ins.IsPurchased("setfull", layerBtn);
        if (isPurchased) {
            btnSelect.SetActive(true);
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
        }
        else {
            btnSelect.SetActive(false);
            btnBuy.SetActive(true);
            btnAds.SetActive(true);
        }
    }

    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetSelectedSetFullBtn(layerBtn);
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = new Color(255f / 255f, 255f / 255f, 255f / 255f);
        }
    }
}