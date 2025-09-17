using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceSetFull : MonoBehaviour {
    // ==================== SHOP UI ELEMENTS ====================
    [Header("------------Shop Buttons & Prices------------")]
    public List<Button> list_shopButtons;          // Danh sách các nút set full trong shop
    public int[] arrint_prices;                      // Mảng giá tiền tương ứng với các set full

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;           // Text hiển thị giá mua
    private int int_currentPrice = 0;             // Giá tiền của set full currently selected

    [Header("------------Button References------------")]
    public GameObject btnSelect;              // Nút Select/Equip
    public GameObject btnBuy;                 // Nút Buy
    public GameObject btnAds;                 // Nút xem quảng cáo để mua

    // ==================== PRIVATE VARIABLES ====================
    private int int_playerCoin;                   // Số coin của người chơi
    private int int_layerBtn;                     // Index của set full currently selected
    private TextMeshProUGUI txtSelect;        // Text component của nút Select

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int price = arrint_prices[i];
            int ind = i;
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(ind, price));
        }
    }

    private void Update() {
        var mode = DataManager.Ins.CurrentEquipMode;
        int equippedIndex = DataManager.Ins.GetSelectedSetFullBtn();

        if (mode == DataManager.EquipMode.SetFull && int_layerBtn == equippedIndex) {
            // Chỉ khi đang ở chế độ SetFull thì setfull mới được Equipped
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
        else {
            if (DataManager.Ins.IsPurchased("setfull", int_layerBtn)) {
                txtSelect.text = "SELECT";
                btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            }
        }
    }



    // Xử lý sự kiện khi người dùng click vào một set full trong shop
    private void OnItemClick(int ind, int price) {
        int_currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = ind;
        SetDefaulBtn(int_layerBtn);
    }

    // Xử lý sự kiện khi người dùng click nút Buy
    // Kiểm tra đủ tiền và thực hiện giao dịch mua set full    
    public void OnBuyBtnClick() {
        if (int_currentPrice <= 0) {
            Debug.Log("Chua chon item nao");
            return;
        }

        if (DataManager.Ins.SpendCoin(int_currentPrice)) {
            DataManager.Ins.SetPurchased("setfull", int_layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Khong du tien mua");
        }
    }

    // Thiết lập trạng thái mặc định của các nút dựa trên trạng thái mua hàng của set full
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

    // Xử lý sự kiện khi người dùng click nút Select/Equip
    // Thiết lập set full được chọn làm set đang trang bị   
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetSelectedSetFullBtn(int_layerBtn);
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = new Color(255f / 255f, 255f / 255f, 255f / 255f);
        }
    }
}