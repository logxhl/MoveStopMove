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

    private void Update() {
        // Chỉ hiển thị "Equipped" khi hair này đang được trang bị
        int equippedHair = DataManager.Ins.GetEquippedHair();

        if (int_layerBtn == equippedHair && equippedHair >= 0) {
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
            // Clear tất cả item khác trước khi trang bị hair
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(-1);

            // Trang bị hair
            DataManager.Ins.SetEquippedHair(int_layerBtn);
            DataManager.Ins.SetSelectedHairBtn(int_layerBtn);

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
    }
    // Method public để ShopHairManager gọi khi cần cập nhật UI
    public void UpdateButtonState(int layerBtn) {
        int_layerBtn = layerBtn;
        int equippedHair = DataManager.Ins.GetEquippedHair();

        if (layerBtn == equippedHair && equippedHair >= 0) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false; // Không thể click khi đã equipped
        }
        else {
            if (DataManager.Ins.IsPurchased("hair", layerBtn)) {
                txtSelect.text = "SELECT";
                btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
                btnSelect.GetComponent<Button>().interactable = true;
            }
        }
    }
}