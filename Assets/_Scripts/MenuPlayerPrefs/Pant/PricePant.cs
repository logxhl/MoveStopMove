using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PricePant : MonoBehaviour {
    [Header("------------Pant Buttons & Prices------------")]
    public List<Button> list_shopButtons;      // Danh sách các nút quần
    public int[] arrint_prices;                // Giá tương ứng từng quần

    [Header("------------Lock Icons------------")]
    public List<Image> lockIcons;              // Icon khóa  cho từng quần (kéo vào Inspector)

    [Header("------------UI Text Elements------------")]
    public TextMeshProUGUI textBuy;           // Text hiển thị giá mua

    [Header("------------Button References------------")]
    public GameObject btnSelect;              // Nút SELECT / EQUIPPED
    public GameObject btnBuy;                 // Nút BUY
    public GameObject btnAds;                 // Nút ADS

    // ==================== PRIVATE VARIABLES ====================
    private int int_layerBtn = -1;            // Quần đang được chọn
    private int currentPrice = 0;             // Giá của quần hiện tại
    private TextMeshProUGUI txtSelect;        // Text trên nút Select

    private void Awake() {
        txtSelect = btnSelect.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start() {
        // Gắn sự kiện click cho từng button quần
        for (int i = 0; i < list_shopButtons.Count; i++) {
            int index = i;
            int price = arrint_prices[i];
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }

        UpdateLockIcons();
        UpdateButtonState(DataManager.Ins.GetSelectedPantBtn());
    }

    private void Update() {
        if (int_layerBtn < 0) return;

        int equippedPant = DataManager.Ins.GetEquippedPant();
        if (int_layerBtn == equippedPant && equippedPant >= 0) {
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
        }
        else if (DataManager.Ins.IsPurchased("pant", int_layerBtn)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
        }
    }

    // ==================== KHI CLICK CHỌN 1 PANT ====================
    private void OnItemClick(int index, int price) {
        int_layerBtn = index;
        currentPrice = price;
        textBuy.text = price.ToString();

        SetDefaultBtn(index);
    }

    // ==================== KHI NHẤN BUY ====================
    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn pant nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("pant", int_layerBtn);
            Debug.Log(" Mua thành công! Coin còn: " + DataManager.Ins.GetCoin());

            // Cập nhật UI sau khi mua
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            // Cập nhật icon khóa
            UpdateLockIcons();

            // Chuyển sang trạng thái SELECT
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
        else {
            Debug.Log("Không đủ tiền mua pant");
        }
    }

    // ==================== CẬP NHẬT NÚT BUY / SELECT ====================
    public void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("pant", ind);

        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);

        UpdateButtonState(ind);
    }

    // ==================== KHI NHẤN SELECT ====================
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            // Clear toàn bộ trang bị khác trước khi equip pant
            DataManager.Ins.SetEquippedSetFull(-1);
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedShield(-1);

            DataManager.Ins.SetEquippedPant(int_layerBtn);
            DataManager.Ins.SetSelectedPantBtn(int_layerBtn);

            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
    }

    // ==================== CẬP NHẬT TRẠNG THÁI NÚT ====================
    public void UpdateButtonState(int index) {
        int_layerBtn = index;
        int equippedPant = DataManager.Ins.GetEquippedPant();

        if (index == equippedPant && equippedPant >= 0) {
            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;
        }
        else if (DataManager.Ins.IsPurchased("pant", index)) {
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
        else {
            btnSelect.SetActive(false);
        }
    }

    // ==================== CẬP NHẬT ICON KHÓA  ====================
    public void UpdateLockIcons() {
        for (int i = 0; i < lockIcons.Count; i++) {
            bool isPurchased = DataManager.Ins.IsPurchased("pant", i);
            lockIcons[i].gameObject.SetActive(!isPurchased); //  hiện nếu chưa mua, ẩn nếu đã mua
        }
    }
}
