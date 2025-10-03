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

            // ✅ TRANG BỊ LUÔN SAU KHI MUA
            DataManager.Ins.SetEquippedSetFull(int_layerBtn);
            DataManager.Ins.SetSelectedSetFullBtn(int_layerBtn);

            // ✅ Clear các trang bị đơn lẻ nếu có
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(-1);

            // ✅ Cập nhật UI nút sau khi mua
            btnBuy.SetActive(false);
            btnAds.SetActive(false);
            btnSelect.SetActive(true);

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;

            // ✅ Cập nhật icon khóa và UI Equipped
            UpdateLockIcons();
            UpdateEquippedUI();

            // ✅ Báo cho ShopSetFullManager biết để đồng bộ UI
            shopManager?.OnItemEquippedFromPriceManager(int_layerBtn);
        }
        else {
            Debug.Log("Không đủ tiền để mua SetFull");
        }
    }
    // ==================== Cập nhật hiển thị UI Equipped ====================
    private void UpdateEquippedUI() {
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();
        for (int i = 0; i < list_shopButtons.Count; i++) {
            GameObject equippedObj = list_shopButtons[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                // ✅ Chỉ hiện Equipped khi SetFull đang được trang bị
                bool isEquipped = (i == equippedSetFull && equippedSetFull >= 0);
                equippedObj.SetActive(isEquipped);
            }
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

            txtSelect.text = "Equipped";
            btnSelect.GetComponent<Image>().color = Color.white;
            btnSelect.GetComponent<Button>().interactable = false;

            shopManager?.OnItemEquippedFromPriceManager(int_layerBtn);
        }
    }

    // ==================== Gọi từ ShopSetFullManager để đồng bộ UI ====================
    public void UpdateButtonState(int index) {
        int_layerBtn = index;
        int Equipped = DataManager.Ins.GetEquippedSetFull();

        if (index == Equipped && Equipped >= 0) {
            txtSelect.text = "Equipped";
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
