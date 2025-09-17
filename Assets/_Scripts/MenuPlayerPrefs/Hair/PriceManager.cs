using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceManager : MonoBehaviour {
    // ==================== SHOP UI ELEMENTS ====================
    [Header("------------Shop Buttons & Prices------------")]
    public List<Button> list_shopButtons;          // Danh sách các nút item trong shop
    public int[] arrint_prices;                      // Mảng giá tiền tương ứng với các item

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;           // Text hiển thị giá mua
    private int currentPrice = 0;             // Giá tiền của item currently selected

    [Header("------------Button References------------")]
    public GameObject btnSelect;              // Nút Select/Equip
    public GameObject btnBuy;                 // Nút Buy
    public GameObject btnAds;                 // Nút xem quảng cáo để mua

    // ==================== PRIVATE VARIABLES ====================
    private int int_playerCoin;                   // Số coin của người chơi
    private int int_layerBtn;                     // Index của nút currently selected
    private TextMeshProUGUI txtSelect;        // Text component của nút Select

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
    // private void Update() {
    //     int indBtn = DataManager.Ins.GetSelectedHairBtn();
    //     if (int_layerBtn == indBtn) {
    //         txtSelect.text = "Equipped";
    //         btnSelect.GetComponent<Image>().color = new Color(255f / 255f, 255f / 255f, 255f / 255f);
    //     }
    //     else {
    //         txtSelect.text = "SELECT";
    //         btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
    //     }
    // }
    private void Update() {
        var mode = DataManager.Ins.CurrentEquipMode;
        int equippedIndex = DataManager.Ins.GetSelectedHairBtn();

        if (mode == DataManager.EquipMode.SingleItems && int_layerBtn == equippedIndex) {
            // Chỉ khi đang ở chế độ SingleItems thì hair mới được Equipped
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
        else {
            if (DataManager.Ins.IsPurchased("hair", int_layerBtn)) {
                txtSelect.text = "SELECT";
                btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            }
        }
    }


    // Xử lý sự kiện khi người dùng click vào một item trong shop
    private void OnItemClick(int index, int price) {
        currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = index;
        SetDefaulBtn(int_layerBtn);
    }

    // Xử lý sự kiện khi người dùng click nút Buy
    // Kiểm tra đủ tiền và thực hiện giao dịch mua item    
    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chua chon item nao");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("hair", int_layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Khong du tien mua");
        }
    }

    // Thiết lập trạng thái mặc định của các nút dựa trên trạng thái mua hàng    
    public void SetDefaulBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("hair", ind);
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
    // Thiết lập item được chọn làm item đang trang bị    
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetSelectedHairBtn(int_layerBtn);
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = new Color(255f / 255f, 255f / 255f, 255f / 255f);
        }
    }
}