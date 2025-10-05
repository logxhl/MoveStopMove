using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldShopManager : MonoBehaviour {
    [Header("Shield Shop Settings")]
    public int shieldPrice = 100;              // Giá tiền mua shield
    public int shieldAmount = 1;               // Số shield được mua mỗi lần

    [Header("References")]
    public PlayerSceneZombie player;           // Reference đến player

    private void Start() {
        // Load shield count từ DataManager khi start
        LoadShieldData();
    }

    // Mua shield - Method chính được gọi từ UI Button
    public void BuyShield() {
        // Kiểm tra đủ tiền không
        if (DataManager.Ins != null && DataManager.Ins.SpendCoin(shieldPrice)) {
            // Thêm shield vào DataManager
            DataManager.Ins.AddShield(shieldAmount);

            // Cập nhật player shield count nếu có
            if (player != null) {
                player.shieldCount = DataManager.Ins.GetShieldCount();
            }
            ControllerSceneZombie.instance.UpdateCoinTextFromDataManager();

            // Cập nhật UI nếu có UIManager
            UpdateUI();

            Debug.Log($"Bought {shieldAmount} shield(s) for {shieldPrice} coins");
        }
        else {
            Debug.Log("Not enough coins to buy shield!");
            // Hiển thị thông báo không đủ tiền
            ShowNotEnoughCoinsMessage();
        }
    }

    // Load shield data từ DataManager
    public void LoadShieldData() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            int savedShieldCount = DataManager.Ins.GetShieldCount();

            // Sync với player nếu có
            if (player != null) {
                player.shieldCount = savedShieldCount;
            }

            // Cập nhật UI nếu có UIManager
            UpdateUI();

            // Debug.Log($"Loaded shield count: {savedShieldCount}");
        }
    }

    // Cập nhật UI
    private void UpdateUI() {
        // Nếu có UIManager trong project
        if (UIManager.instance != null) {
            UIManager.instance.UpdateShield(DataManager.Ins.GetShieldCount());
            // UIManager.instance.UpdateCoin(DataManager.Ins.GetCoin());
        }
        // Nếu không có UIManager, có thể cập nhật trực tiếp text UI ở đây
        // Ví dụ: shieldCountText.text = DataManager.Ins.GetShieldCount().ToString();
    }

    // Kiểm tra đủ tiền mua không
    public bool CanBuyShield() {
        return DataManager.Ins != null && DataManager.Ins.GetCoin() >= shieldPrice;
    }

    // Hiển thị thông báo không đủ tiền
    private void ShowNotEnoughCoinsMessage() {
        // Có thể implement popup hoặc notification ở đây
        Debug.Log("Not enough coins!");

        // Ví dụ đơn giản: có thể dùng một UI text để hiển thị thông báo
        // notificationText.text = "Not enough coins!";
        // notificationText.gameObject.SetActive(true);
        // Invoke("HideNotification", 2f);
    }

    // Method để check và update button state (nếu cần)
    private void Update() {
        // Có thể dùng để update trạng thái button real-time
        // Hoặc call từ nơi khác khi coin thay đổi
        UpdateBuyButtonState();
    }

    // Cập nhật trạng thái button mua
    private void UpdateBuyButtonState() {
        // Nếu có button reference
        // buyButton.interactable = CanBuyShield();
    }

    // Method để set giá shield từ ngoài (nếu cần)
    public void SetShieldPrice(int newPrice) {
        shieldPrice = newPrice;
    }

    // Method để set số lượng shield mua được (nếu cần)
    public void SetShieldAmount(int newAmount) {
        shieldAmount = newAmount;
    }
}