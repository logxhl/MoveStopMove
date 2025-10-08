using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSave {
    // ============ BASIC GAME DATA ============
    [Header("------------Basic Game Data------------")]
    public bool isNew;                          // Đánh dấu save mới
    public bool IsFirstLaunch = true;           // Đánh dấu lần đầu launch game
    public string playerName = "You";           // Tên người chơi
    public int coin;                            // Số xu của người chơi
    public int heart;                           // Số mạng/HP của người chơi
    public int amountBoosterAddSlotTemp, amountBoosterEmptySlotTemp, amountBoosterHammerBreak, amountBoosterMagnet;
    // Số lượng booster hiện có
    public bool isDoneTutGameplay;              // Đã hoàn thành tutorial gameplay chưa
    public bool isUnlockBoosterAddSlotTemp, isUnlockBoosterEmptySlotTemp, isUnlockBoosterHammerBreak, isUnlockBoosterMagnet;
    // Trạng thái mở khóa booster
    public int level;                           // Level hiện tại
    public int levelStart;                      // Level bắt đầu
    public int levelEnd;                        // Level kết thúc

    [Space]
    // ============ SHOP EQUIPMENT DATA ============
    [Header("------------Shop Equipment Data------------")]
    public int equippedHair = -1;               // ID tóc đang trang bị
    public int equippedPant = -1;               // ID quần đang trang bị
    public int equippedShield = -1;             // ID khiên đang trang bị
    public int equippedSetFull = -1;            // ID set full đang trang bị

    // ============ PURCHASED ITEMS ============
    [Header("------------Purchased Items------------")]
    public List<int> purchasedHairs = new List<int>();       // Danh sách tóc đã mua
    public List<int> purchasedPants = new List<int>();       // Danh sách quần đã mua
    public List<int> purchasedShields = new List<int>();     // Danh sách khiên đã mua
    public List<int> purchasedSetFulls = new List<int>();    // Danh sách set full đã mua

    // ============ LEGACY FIELDS ============
    [Header("------------Legacy Fields------------")]
    public string idPant;                       // Legacy - ID quần
    public string idHat;                        // Legacy - ID mũ
    public string idShield;                     // Legacy - ID khiên
    public List<string> objectsBought;          // Legacy - Danh sách object đã mua

    [Space]
    // ============ UI SELECTION ============
    [Header("------------UI Selection------------")]
    public int selectedPantBtn = -1;            // Nút preview quần
    public int selectedHairBtn = -1;            // Nút preview tóc
    public int selectedShieldBtn = -1;          // Nút preview khiên
    public int selectedSetFullBtn = -1;         // Nút preview set full

    // ============ SETTINGS ============
    [Header("------------Settings------------")]
    public float soundVolume;                   // Âm lượng hiệu ứng
    public float musicVolume;                   // Âm lượng nhạc nền
    public float vibrateAmount;                 // Độ rung
    public int daysPlayed;                      // Số ngày đã chơi
    public int sessionStart;                    // Session bắt đầu
    public bool isNoAds;                        // Đã mua No Ads chưa
    public string heartTime;                    // Thời gian hồi tim

    [Space]
    // ============ WEAPON SYSTEM ============
    [Header("------------Weapon System------------")]
    public int equippedWeapon;                  // Vũ khí đang trang bị
    public List<int> ownedWeapons = new List<int>();        // Danh sách vũ khí đã sở hữu
    public List<int> weaponMaterials = new List<int>();     // Danh sách materials vũ khí
    public List<bool> weaponCustomModes = new List<bool>(); // Danh sách chế độ custom
    public List<string> weaponCustomColors = new List<string>(); // Danh sách màu custom

    // Thêm vào class GameSave
    [Header("------------Shield System------------")]
    public int shieldCount = 0;                     // Số lượng shield hiện có
                                                    // Thêm vào class GameSave
    [Header("------------Speed System------------")]
    public int speedLevel = 0;                      // Level speed đã mua
    public float baseSpeed = 5f;                    // Speed cơ bản
                                                    // Thêm vào class GameSave
    [Header("------------Range System------------")]
    public int rangeLevel = 0;                      // Level range đã mua
    public float baseRange = 5f;                    // Range cơ bản

    public int weaponCount;

    // ===== Constructor =====
    public GameSave() {
        // Legacy initialization
        idPant = "";
        idHat = "";
        idShield = "";
        objectsBought = new List<string>();

        // Khởi tạo hệ thống equipment mới
        equippedHair = -1;
        equippedPant = -1;
        equippedShield = -1;
        equippedSetFull = -1;

        purchasedHairs = new List<int>();
        purchasedPants = new List<int>();
        purchasedShields = new List<int>();
        purchasedSetFulls = new List<int>();

        selectedPantBtn = -1;
        selectedHairBtn = -1;
        selectedShieldBtn = -1;
        selectedSetFullBtn = -1;

        // Khởi tạo hệ thống vũ khí
        equippedWeapon = 0;                     // Vũ khí mặc định
        ownedWeapons = new List<int> { 0 };     // Mặc định sở hữu vũ khí 0
        weaponMaterials = new List<int>();
        weaponCustomModes = new List<bool>();
        weaponCustomColors = new List<string>();

        // Khởi tạo dữ liệu cơ bản
        isNew = true;
        playerName = "You";                     // Tên mặc định
        level = 0;
        levelStart = -1;
        levelEnd = -1;
        soundVolume = 1;
        musicVolume = 0;
        vibrateAmount = 1;
        coin = 0;
        isNoAds = false;
        sessionStart = 0;
        daysPlayed = 0;

        shieldCount = 0;                               // Shield mặc định
        speedLevel = 0;                                 // Speed level mặc định
        baseSpeed = 5f;                                 // Base speed mặc định
        rangeLevel = 0;                                 // Range level mặc định
        baseRange = 5f;                                 // Base range mặc định
        weaponCount = 2;

        // Booster mặc định = 1
        amountBoosterAddSlotTemp = amountBoosterEmptySlotTemp = amountBoosterHammerBreak = amountBoosterMagnet = 1;
    }
}