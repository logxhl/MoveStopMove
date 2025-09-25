using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriceSetFull : MonoBehaviour {
    [Header("------------SetFull Buttons & Prices------------")]
    public List<Button> list_shopButtons;
    public int[] arrint_prices;

    [Header("------------Lock Icons------------")]
    public List<Image> lockIcons; // Icon khóa tương ứng từng SetFull button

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
            int index = i;
            int price = arrint_prices[i];
            list_shopButtons[i].onClick.AddListener(() => OnItemClick(index, price));
        }

        UpdateLockIcons();
        UpdateButtonState(DataManager.Ins.GetSelectedSetFullBtn());
    }

    // ==================== Khi chọn 1 item ====================
    private void OnItemClick(int ind, int price) {
        currentPrice = price;
        textBuy.text = price.ToString();
        int_layerBtn = ind;
        SetDefaultBtn(ind);

        shopManager?.OnItemSelectedFromPriceManager(ind);
    }

    // ==================== Khi nhấn BUY ====================
    public void OnBuyBtnClick() {
        if (currentPrice <= 0) {
            Debug.Log("Chưa chọn item nào");
            return;
        }

        if (DataManager.Ins.SpendCoin(currentPrice)) {
            DataManager.Ins.SetPurchased("setfull", int_layerBtn);
            Debug.Log("Mua thành công! Coin còn lại: " + DataManager.Ins.GetCoin());

            // Cập nhật UI sau khi mua
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            // Cập nhật icon khóa
            UpdateLockIcons();

            // Hiển thị SELECT ngay sau khi mua
            txtSelect.text = "SELECT";
            btnSelect.GetComponent<Image>().color = new Color(1f, 221f / 255f, 0f);
            btnSelect.GetComponent<Button>().interactable = true;
        }
        else {
            Debug.Log("Không đủ tiền để mua SetFull");
        }
    }

    // ==================== Cập nhật trạng thái nút ====================
    private void SetDefaultBtn(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("setfull", ind);

        btnSelect.SetActive(isPurchased);
        btnBuy.SetActive(!isPurchased);
        btnAds.SetActive(!isPurchased);

        UpdateButtonState(ind);
    }

    // ==================== Khi nhấn SELECT ====================
    public void ButtonSelect() {
        if (txtSelect.text == "SELECT") {
            DataManager.Ins.SetEquippedSetFull(int_layerBtn);
            DataManager.Ins.SetSelectedSetFullBtn(int_layerBtn);

            txtSelect.text = "EQUIPPED";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;

            shopManager?.OnItemEquippedFromPriceManager(int_layerBtn);
        }
    }

    // ==================== Gọi từ ShopSetFullManager để đồng bộ UI ====================
    public void UpdateButtonState(int index) {
        int_layerBtn = index;
        int equipped = DataManager.Ins.GetEquippedSetFull();

        if (index == equipped && equipped >= 0) {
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
            btnSelect.SetActive(false);
        }
    }

    // ==================== Cập nhật icon khóa ====================
    public void UpdateLockIcons() {
        for (int i = 0; i < lockIcons.Count; i++) {
            bool isPurchased = DataManager.Ins.IsPurchased("setfull", i);
            lockIcons[i].gameObject.SetActive(!isPurchased); // hiện nếu chưa mua, ẩn nếu đã mua
        }
    }
}
