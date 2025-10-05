using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeedShopManager : MonoBehaviour {
    [Header("Speed Shop Settings")]
    public Button btnBuySpeed;
    public TextMeshProUGUI txtSpeedPercent;
    public int speedPrice = 50;                 // Giá mua speed
    public float speedIncreasePercent = 0.1f;   // 10% mỗi lần mua

    private int speedLevel = 0;

    private void Start() {
        btnBuySpeed.onClick.AddListener(BuySpeed);
        LoadSpeedData();
        UpdateSpeedText();
        UpdateButtonState();
    }

    // Load speed data từ DataManager
    private void LoadSpeedData() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            speedLevel = DataManager.Ins.GetSpeedLevel();
            // Debug.Log($"Loaded speed level: {speedLevel}");
        }
    }

    // Mua speed upgrade
    private void BuySpeed() {
        // Kiểm tra đủ coin không
        if (DataManager.Ins != null && DataManager.Ins.SpendCoin(speedPrice)) {
            // Tăng speed level trong DataManager
            DataManager.Ins.IncreaseSpeedLevel();
            speedLevel = DataManager.Ins.GetSpeedLevel();

            // Áp dụng speed cho player hiện tại
            ApplySpeedToPlayer();

            // Cập nhật UI
            UpdateSpeedText();
            UpdateButtonState();
            UpdateCoinUI();
            ControllerSceneZombie.instance.UpdateCoinTextFromDataManager();

            Debug.Log($"Speed upgraded to level {speedLevel}");
        }
        else {
            Debug.Log("Not enough coins to buy speed upgrade!");
            ShowNotEnoughCoinsMessage();
        }
    }

    // Áp dụng speed cho player
    private void ApplySpeedToPlayer() {
        if (ControllerSceneZombie.instance != null && ControllerSceneZombie.instance.player != null) {
            PlayerSceneZombie player = ControllerSceneZombie.instance.player;

            // Set speed mới từ DataManager
            float newSpeed = DataManager.Ins.GetCurrentSpeed();
            player.moveSpeed = newSpeed;

            Debug.Log($"Applied speed to player: {newSpeed}");
        }
    }

    // Cập nhật text hiển thị speed
    private void UpdateSpeedText() {
        int bonusPercent = DataManager.Ins != null ? DataManager.Ins.GetSpeedBonusPercent() : speedLevel * 10;
        txtSpeedPercent.text = "+ " + bonusPercent + " % Speed";
    }

    // Cập nhật trạng thái button
    private void UpdateButtonState() {
        bool canBuy = CanBuySpeed();
        btnBuySpeed.interactable = canBuy;

        // Có thể thay đổi màu button hoặc text
        if (!canBuy) {
            // btnBuySpeed.GetComponent<Image>().color = Color.gray;
        }
    }

    // Kiểm tra có thể mua speed không
    private bool CanBuySpeed() {
        return DataManager.Ins != null && DataManager.Ins.GetCoin() >= speedPrice;
    }

    // Cập nhật UI coin
    private void UpdateCoinUI() {
        if (UIManager.instance != null) {
            // UIManager.instance.UpdateCoin(DataManager.Ins.GetCoin());
        }
    }

    // Hiển thị thông báo không đủ coin
    private void ShowNotEnoughCoinsMessage() {
        Debug.Log("Not enough coins for speed upgrade!");
        // Có thể thêm popup thông báo ở đây
    }

    // Áp dụng speed đã lưu khi player spawn
    public void ApplySavedSpeedToPlayer() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            ApplySpeedToPlayer();
        }
    }

    // Update để kiểm tra coin thay đổi
    private void Update() {
        // Cập nhật button state khi coin thay đổi
        UpdateButtonState();
    }

    // Method để set giá speed từ ngoài (nếu cần)
    public void SetSpeedPrice(int newPrice) {
        speedPrice = newPrice;
    }

    // Method để reset speed (nếu cần)
    public void ResetSpeed() {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetSpeedLevel(0);
            speedLevel = 0;
            UpdateSpeedText();
            ApplySpeedToPlayer();
        }
    }
}