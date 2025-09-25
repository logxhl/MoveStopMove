using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceShield : MonoBehaviour {
    // ==================== SHOP UI ELEMENTS ====================
    [Header("------------Shield Buttons & Prices------------")]
    public List<Button> list_shopButtons;          // Danh sách các nút item shield trong shop
    public int[] arrint_prices;                      // Mảng giá tiền tương ứng với các item shield

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;           // Text hiển thị giá mua
    private int int_currentPrice = 0;             // Giá tiền của shield hiện tại

    [Header("------------Button References------------")]
    public GameObject btnSelect;              // Nút Select/Equip
    public GameObject btnBuy;                 // Nút Buy
    public GameObject btnAds;                 // Nút Ads (xem quảng cáo để mở khóa)

    // ==================== PRIVATE VARIABLES ====================
    private int int_playerCoin;                   // Số coin của người chơi
    private int int_layerBtn;                     // Index của shield đang được chọn
    private TextMeshProUGUI txtSelect;        // Text component trong nút Select

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        // Gán sự kiện click cho từng button trong shop
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int price = arrint_prices[i];  // Giá shield tại index i
            int index = i;          // Lưu lại index để dùng trong lambda
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }
    }

    private void Update() {
        // Chỉ hiển thị "Equipped" khi shield này đang được trang bị
        int equippedShield = DataManager.Ins.GetEquippedShield();

        if (int_layerBtn == equippedShield && equippedShield >= 0) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
        else {
            if (DataManager.Ins.IsPurchased("shield", int_layerBtn)) {
                txtSelect.text = "SELECT";
                btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            }
        }
    }

    // Xử lý khi người dùng click vào một item trong shop    
    private void OnItemClick(int index, int price) {
        int_currentPrice = price;               // Lưu giá shield
        textBuy.text = price.ToString();    // Hiển thị giá lên UI
        int_layerBtn = index;                   // Lưu index shield
        SetDefaulBtn(int_layerBtn);             // Cập nhật trạng thái nút
    }

    // Xử lý khi người dùng click nút Buy
    // Kiểm tra coin và thực hiện giao dịch mua    
    public void OnBuyBtnClick() {
        if (int_currentPrice <= 0) {
            Debug.Log("Chưa chọn item nào");
            return;
        }

        int_playerCoin = DataManager.Ins.GetCoin(); // Lấy coin hiện tại để tham chiếu
        if (DataManager.Ins.SpendCoin(int_currentPrice)) {
            DataManager.Ins.SetPurchased("shield", int_layerBtn); // Đánh dấu là đã mua

            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());

            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Không đủ tiền mua");
        }
    }

    // Thiết lập trạng thái mặc định của các nút
    // (Buy/Select/Ads) dựa trên việc đã mua hay chưa
    public void SetDefaulBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("shield", ind);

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

    // Xử lý khi người dùng click nút Select/Equip
    // Thiết lập shield làm trang bị hiện tại    
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            // Clear tất cả item khác trước khi trang bị shield
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);

            // Trang bị shield
            DataManager.Ins.SetEquippedShield(int_layerBtn);
            DataManager.Ins.SetSelectedShieldBtn(int_layerBtn);

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
    }
}