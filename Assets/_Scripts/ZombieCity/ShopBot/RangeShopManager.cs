using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RangeShopManager : MonoBehaviour {
    [Header("Range Shop Settings")]
    public Button btnBuyRange;
    public TextMeshProUGUI txtRangePercent;
    public int rangePrice = 75;                 // Giá mua range
    public float rangeIncreasePercent = 0.1f;   // 10% mỗi lần mua

    private int rangeLevel = 0;

    private void Start() {
        btnBuyRange.onClick.AddListener(BuyRange);
        LoadRangeData();
        UpdateRangeText();
        UpdateButtonState();
    }

    // Load range data từ DataManager
    private void LoadRangeData() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            rangeLevel = DataManager.Ins.GetRangeLevel();
            Debug.Log($"Loaded range level: {rangeLevel}");
            int shiftUp = DataManager.Ins.GetRangeLevel() * 3;
            if (CameraFollow.instance != null) {
                CameraFollow.instance.ShiftUp(shiftUp);
            }
        }
    }

    // Mua range upgrade
    private void BuyRange() {
        // Kiểm tra đủ coin không
        if (DataManager.Ins != null && DataManager.Ins.SpendCoin(rangePrice)) {
            // Tăng range level trong DataManager
            DataManager.Ins.IncreaseRangeLevel();
            rangeLevel = DataManager.Ins.GetRangeLevel();

            // Áp dụng range cho player hiện tại
            ApplyRangeToPlayer();

            // Cập nhật UI
            UpdateRangeText();
            UpdateButtonState();
            UpdateCoinUI();
            if (CameraFollow.instance != null) {
                CameraFollow.instance.ShiftUp(3f);
            }
            ControllerSceneZombie.instance.UpdateCoinTextFromDataManager();

            Debug.Log($"Range upgraded to level {rangeLevel}");
        }
        else {
            Debug.Log("Not enough coins to buy range upgrade!");
            ShowNotEnoughCoinsMessage();
        }
    }

    // Áp dụng range cho player
    private void ApplyRangeToPlayer() {
        if (ControllerSceneZombie.instance != null && ControllerSceneZombie.instance.player != null) {
            PlayerSceneZombie player = ControllerSceneZombie.instance.player;

            // Set range mới từ DataManager
            float newRange = DataManager.Ins.GetCurrentRange();
            player.weaponAttack.SetAttackRadius(newRange - 3);

            // Cập nhật circle around player
            CircleAroundPlayer circle = player.GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.radius = newRange; // Trừ 1 để circle nhỏ hơn attack radius một chút
                circle.DrawCircle();
            }

            Debug.Log($"Applied range to player: {newRange}");
        }
    }

    // Cập nhật text hiển thị range
    private void UpdateRangeText() {
        int bonusPercent = DataManager.Ins != null ? DataManager.Ins.GetRangeBonusPercent() : rangeLevel * 10;
        txtRangePercent.text = "+ " + bonusPercent + " % Range";
    }

    // Cập nhật trạng thái button
    private void UpdateButtonState() {
        bool canBuy = CanBuyRange();
        btnBuyRange.interactable = canBuy;

        // Có thể thay đổi màu button hoặc text
        if (!canBuy) {
            // btnBuyRange.GetComponent<Image>().color = Color.gray;
        }
    }

    // Kiểm tra có thể mua range không
    private bool CanBuyRange() {
        return DataManager.Ins != null && DataManager.Ins.GetCoin() >= rangePrice;
    }

    // Cập nhật UI coin
    private void UpdateCoinUI() {
        if (UIManager.instance != null) {
            // UIManager.instance.UpdateCoin(DataManager.Ins.GetCoin());
        }
    }

    // Hiển thị thông báo không đủ coin
    private void ShowNotEnoughCoinsMessage() {
        Debug.Log("Not enough coins for range upgrade!");
        // Có thể thêm popup thông báo ở đây
    }

    // Áp dụng range đã lưu khi player spawn
    public void ApplySavedRangeToPlayer() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            ApplyRangeToPlayer();
        }
    }

    // Update để kiểm tra coin thay đổi
    private void Update() {
        // Cập nhật button state khi coin thay đổi
        UpdateButtonState();
    }

    // Method để set giá range từ ngoài (nếu cần)
    public void SetRangePrice(int newPrice) {
        rangePrice = newPrice;
    }

    // Method để reset range (nếu cần)
    public void ResetRange() {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetRangeLevel(0);
            rangeLevel = 0;
            UpdateRangeText();
            ApplyRangeToPlayer();
        }
    }
}