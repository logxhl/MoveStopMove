using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceManager : MonoBehaviour {
    // ==================== SHOP UI ELEMENTS ====================
    [Header("------------Shop Buttons & Prices------------")]
    public List<Button> list_shopButtons;        // Danh sách các nút item trong shop
    public int[] arrint_prices;                  // Mảng giá tiền tương ứng với từng item

    [Header("------------Lock Icons------------")]
    public List<Image> lockIcons;               // Ảnh khóa tương ứng từng button (kéo vào trong Inspector)

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;             // Text hiển thị giá mua
    private int currentPrice = 0;               // Giá tiền của item currently selected

    [Header("------------Button References------------")]
    public GameObject btnSelect;                // Nút Select/Equip
    public GameObject btnBuy;                   // Nút Buy
    public GameObject btnAds;                   // Nút xem quảng cáo để mua

    // ==================== PRIVATE VARIABLES ====================
    private int int_layerBtn;                   // Index của nút currently selected
    private TextMeshProUGUI txtSelect;          // Text component của nút Select

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        // Gắn sự kiện click cho từng button
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int price = arrint_prices[i];
            int index = i;
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }

        // Cập nhật trạng thái khóa ngay khi mở shop
        UpdateLockIcons();
        UpdateButtonState(DataManager.Ins.GetSelectedHairBtn());
    }

    // ==================== SỰ KIỆN CLICK VÀO ITEM ====================
    private void OnItemClick(int index, int price) {
        currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = index;
        SetDefaultBtn(int_layerBtn);
    }
    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn item nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("hair", int_layerBtn);
            Debug.Log("Mua thành công! Xu còn lại: " + DataManager.Ins.GetCoin());

            // TRANG BỊ LUÔN SAU KHI MUA
            DataManager.Ins.SetEquippedSetFull(-1);   // Clear set full nếu có
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(-1);
            DataManager.Ins.SetEquippedHair(int_layerBtn);       // Trang bị hair
            DataManager.Ins.SetSelectedHairBtn(int_layerBtn);    // Lưu nút đang chọn

            // Cập nhật UI
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            txtSelect.text = "Equipped"; // đổi trạng thái sang Equipped luôn
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;

            // Cập nhật icon khóa
            UpdateLockIcons();
        }
        else {
            Debug.Log("Không đủ tiền mua");
        }
        UpdateEquippedUI();
    }

    // Cập nhật hiển thị UI Equipped
    private void UpdateEquippedUI() {
        int equippedHair = DataManager.Ins.GetEquippedHair();
        for (int i = 0; i < list_shopButtons.Count; i++) {
            GameObject equippedObj = list_shopButtons[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // Chỉ hiện equipped khi hair được trang bị và không có setfull nào được trang bị
                bool isEquipped = (i == equippedHair && DataManager.Ins.GetEquippedSetFull() < 0);
                equippedObj.SetActive(isEquipped);
            }
        }
    }


    // ==================== CẬP NHẬT TRẠNG THÁI NÚT ====================
    public void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("hair", ind);

        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);

        UpdateButtonState(ind);
    }

    // ==================== TRANG BỊ ITEM ====================
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            // Clear các item khác trước khi trang bị
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(-1);

            // Trang bị hair
            DataManager.Ins.SetEquippedHair(int_layerBtn);
            DataManager.Ins.SetSelectedHairBtn(int_layerBtn);

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
    }

    // ==================== CẬP NHẬT UI NÚT SELECT ====================
    public void UpdateButtonState(int layerBtn) {
        int_layerBtn = layerBtn;
        int equippedHair = DataManager.Ins.GetEquippedHair();

        if (layerBtn == equippedHair && equippedHair >= 0) {
            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("hair", layerBtn)) {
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
            bool isPurchased = DataManager.Ins.IsPurchased("hair", i);
            lockIcons[i].gameObject.SetActive(!isPurchased); // hiện nếu chưa mua, ẩn nếu đã mua
        }
    }
}
