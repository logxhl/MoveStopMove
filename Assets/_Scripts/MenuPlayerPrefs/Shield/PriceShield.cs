using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceShield : MonoBehaviour {
    [Header("------------Shield Buttons & Prices------------")]
    public List<Button> list_shopButtons;      // Danh sách các nút shield
    public int[] arrint_prices;                // Giá tương ứng từng shield

    [Header("------------Lock Icons------------")]
    public List<Image> lockIcons;              // Icon khóa cho từng shield (kéo vào Inspector)

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;           // Text hiển thị giá mua

    [Header("------------Button References------------")]
    public GameObject btnSelect;              // Nút SELECT / EQUIPPED
    public GameObject btnBuy;                 // Nút BUY
    public GameObject btnAds;                 // Nút ADS

    [Header("------------References------------")]
    public ShopShieldManagerPlayerPrefs shopShieldManager; // Tham chiếu đến script quản lý preview

    // ==================== PRIVATE VARIABLES ====================
    private int int_layerBtn = -1;            // Shield đang được chọn
    private int currentPrice = 0;             // Giá của shield hiện tại
    private TextMeshProUGUI txtSelect;        // Text trên nút Select

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        // Gắn sự kiện click cho từng button shield
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int index = i;
            int price = arrint_prices[i];
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }

        // Cập nhật icon khóa khi shop mở
        UpdateLockIcons();
        UpdateButtonState(DataManager.Ins.GetSelectedShieldBtn());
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

    // ==================== KHI CLICK CHỌN 1 SHIELD ====================
    private void OnItemClick(int index, int price) {
        int_layerBtn = index;
        currentPrice = price;
        textBuy.text = price.ToString();

        SetDefaultBtn(index);
        shopShieldManager?.OnItemSelectedFromPriceManager(index);
    }

    // ==================== KHI NHẤN NÚT MUA ====================
    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn shield nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("shield", int_layerBtn);
            Debug.Log("Mua thành công! Coin còn: " + DataManager.Ins.GetCoin());

            // Cập nhật UI ngay sau khi mua
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            // Cập nhật icon khóa
            UpdateLockIcons();

            // Chuyển nút sang trạng thái SELECT
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
        else {
            Debug.Log("Không đủ tiền mua shield");
        }
    }

    // ==================== CẬP NHẬT NÚT BUY / SELECT ====================
    public void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("shield", ind);

        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);

        UpdateButtonState(ind);
    }

    // ==================== KHI NHẤN NÚT SELECT ====================
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            // Clear toàn bộ trang bị khác trước khi equip shield
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);

            DataManager.Ins.SetEquippedShield(int_layerBtn);
            DataManager.Ins.SetSelectedShieldBtn(int_layerBtn);

            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
    }

    // ==================== CẬP NHẬT TRẠNG THÁI NÚT ====================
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
        else {
            btnSelect.SetActive(false);
        }
    }

    // ==================== CẬP NHẬT ICON KHÓA ====================
    public void UpdateLockIcons() {
        for (int i = 0; i < lockIcons.Count; i++) {
            bool isPurchased = DataManager.Ins.IsPurchased("shield", i);
            lockIcons[i].gameObject.SetActive(!isPurchased); // hiện nếu chưa mua, ẩn nếu đã mua
        }
    }
}
