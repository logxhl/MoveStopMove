using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PriceShield - Quản lý shop khiên (Shield Shop)
/// Xử lý hiển thị giá, mua, và chọn shield để trang bị
/// </summary>
public class PriceShield : MonoBehaviour {
    // ==================== SHOP UI ELEMENTS ====================
    [Header("------------Shield Buttons & Prices------------")]
    public List<Button> list_shieldBtns;           // Danh sách các nút shield trong shop
    public int[] arrint_prices;                      // Mảng giá tiền tương ứng với các shield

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
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            int price = arrint_prices[i];  // Giá shield tại index i
            int index = i;          // Lưu lại index để dùng trong lambda
            list_shieldBtns[i].onClick.AddListener(() => OnItemClick(index, price));
        }
    }

    private void Update() {
        // Lấy index shield đang trang bị từ DataManager
        int indBtn = DataManager.Ins.GetSelectedShieldBtn();

        if (int_layerBtn == indBtn) {
            txtSelect.text = "Equipped";  // Nếu đang trang bị
            btnSelect.GetComponent<Image>().color = new Color(1f, 1f, 1f);
        }
        else {
            txtSelect.text = "SELECT";    // Nếu chưa trang bị
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
        }
    }

    /// <summary>
    /// Xử lý khi người dùng click vào một shield trong shop
    /// </summary>
    /// <param name="index">Index của shield</param>
    /// <param name="price">Giá của shield</param>
    private void OnItemClick(int index, int price) {
        int_currentPrice = price;               // Lưu giá shield
        textBuy.text = price.ToString();    // Hiển thị giá lên UI
        int_layerBtn = index;                   // Lưu index shield
        SetDefaulBtn(int_layerBtn);             // Cập nhật trạng thái nút
    }

    /// <summary>
    /// Xử lý khi người dùng click nút Buy
    /// Kiểm tra coin và thực hiện giao dịch mua
    /// </summary>
    public void OnBuyBtnClick() {
        if (int_currentPrice <= 0) {
            Debug.Log("Chưa chọn item nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(int_currentPrice)) {
            DataManager.Ins.SetPurchased("shield", int_layerBtn);
            Debug.Log("Đã mua! Xu còn lại: " + DataManager.Ins.GetCoin());

            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);
        }
        else {
            Debug.Log("Không đủ tiền mua");
        }
    }

    /// <summary>
    /// Thiết lập trạng thái mặc định của các nút
    /// (Buy/Select/Ads) dựa trên việc đã mua hay chưa
    /// </summary>
    /// <param name="ind">Index shield</param>
    private void SetDefaulBtn(int ind) {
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

    /// <summary>
    /// Xử lý khi người dùng click nút Select/Equip
    /// Thiết lập shield làm trang bị hiện tại
    /// </summary>
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetSelectedShieldBtn(int_layerBtn);
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = new Color(1f, 1f, 1f);
        }
    }
}
