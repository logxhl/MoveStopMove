using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MaxWeapon : MonoBehaviour {
    [Header("Max Weapon Settings")]
    public int maxWeaponPrice = 200;          // Giá tiền để mua thêm weapon
    public int weaponIncreaseAmount = 1;      // Mỗi lần nhấn sẽ tăng thêm bao nhiêu weapon

    [Header("References")]
    public PlayerSceneZombie player;         // Tham chiếu đến player (nếu cần cập nhật lên player)

    public Button[] btnMaxWp;                  // Nút UI để thêm weapon
    public TextMeshProUGUI txtMaxWpPrice; // Text hiển thị giá tiền

    private void Start() {
        // Load số weapon từ DataManager khi game start
        LoadWeaponData();
        foreach (var button in btnMaxWp) {
            button.onClick.AddListener(AddWeapon);
        }
    }
    // Load dữ liệu weapon khi bắt đầu game
    public void LoadWeaponData() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            int savedWeaponCount = DataManager.Ins.GetWeaponCount();

            // Cập nhật UI
            UpdateUI();

            // Debug.Log($"Loaded weapon count: {savedWeaponCount}");
        }
    }

    // Gọi từ UI Button - Mỗi lần nhấn tăng số weapon
    public void AddWeapon() {
        if (DataManager.Ins != null && DataManager.Ins.SpendCoin(maxWeaponPrice)) {
            // Gọi hàm trong DataManager để cộng weapon
            DataManager.Ins.AddWeapon(weaponIncreaseAmount);
            // Cập nhật lên player nếu có
            if (player != null) {
                // player.weaponCount = DataManager.Ins.GetWeaponCount();
            }
            // Cập nhật UI
            UpdateUI();
            UpdateButtonState();

            ControllerSceneZombie.instance.UpdateCoinTextFromDataManager();

            Debug.Log($"Added {weaponIncreaseAmount} weapon(s). Current total: {DataManager.Ins.GetWeaponCount()}");
        }
        else {
            Debug.Log("Not enough coins to buy weapon upgrade!");
            ShowNotEnoughCoinsMessage();
        }
    }

    private void UpdateButtonState() {
        bool canBuy = CanBuyRange();
        foreach (var button in btnMaxWp) {
            button.interactable = canBuy;
        }
    }
    // Kiểm tra có thể mua range không
    private bool CanBuyRange() {
        return DataManager.Ins != null && DataManager.Ins.GetCoin() >= maxWeaponPrice;
    }

    // Cập nhật UI hiển thị số weapon hiện tại
    private void UpdateUI() {
        txtMaxWpPrice.text = "Max: " + DataManager.Ins.GetWeaponCount().ToString();
    }

    // Cho phép thay đổi số lượng weapon tăng thêm nếu cần
    public void SetWeaponIncreaseAmount(int newAmount) {
        weaponIncreaseAmount = newAmount;
    }
    // Hiển thị thông báo không đủ coin
    private void ShowNotEnoughCoinsMessage() {
        Debug.Log("Not enough coins for range upgrade!");
        // Có thể thêm popup thông báo ở đây
    }
}
