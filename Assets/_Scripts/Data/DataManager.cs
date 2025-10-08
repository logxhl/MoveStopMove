using System;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour {
    public static DataManager Ins;                          // Singleton instance
    public bool isLoaded = false;                           // Đã load data chưa
    public GameSave gameSave;                               // Data game hiện tại
    public GameSave gameSave_BackUp;                        // Backup data
    public enum EquipMode {
        None,
        SetFull,
        SingleItems
    }


    public bool IsFirstLaunch => gameSave?.IsFirstLaunch ?? true;
    public void SetFirstLaunch(bool isFirst) {
        gameSave.IsFirstLaunch = isFirst;
        SaveGame();
    }

    // Lưu game khi ứng dụng pause
    void OnApplicationPause(bool pause) {
        if (pause == true)
            SaveGame();
    }

    // Lưu game khi ứng dụng quit
    void OnApplicationQuit() {
        SaveGame();
    }

    // Reset data khi reset component
    void Reset() {
        gameSave.isNew = true;
    }

    // Khởi tạo DataManager
    public void Init() {
        if (Ins == null) {
            Ins = this;
            DontDestroyOnLoad(gameObject);
            LoadData(); // load data ngay khi game start
        }
        else {
            Destroy(gameObject);
        }
    }

    // Load data
    public void LoadData() {
        if (isLoaded == false) {
            if (PlayerPrefs.HasKey("GameSave"))
                gameSave = JsonUtility.FromJson<GameSave>(PlayerPrefs.GetString("GameSave"));
            if (gameSave.isNew) {
                InitData();
            }
            isLoaded = true;
        }
    }

    // Lưu game
    public void SaveGame() {
        try {
            if (!isLoaded)
                return;
            if (gameSave == null) {
                if (gameSave_BackUp != null) {
                    gameSave = gameSave_BackUp;
                    Debug.LogError("gameSave bị null , backup thành công ");
                }
                else {
                    InitData();
                    Debug.LogError("gameSave bị null , backup không thành công . Reset data");
                }
            }
            gameSave_BackUp = gameSave;
            PlayerPrefs.SetString("GameSave", JsonUtility.ToJson(gameSave));
            PlayerPrefs.Save();
        }
        catch (Exception ex) {
            Debug.LogError("Lỗi LoadData:" + ex);
        }
    }

    // Khởi tạo data mới
    void InitData() {
        gameSave = new GameSave();
        gameSave.isNew = false;
    }

    // ============ ORIGINAL METHODS ============

    // Lấy level hiện tại
    public int GetLevel() {
        return gameSave.level;
    }

    // Lưu level
    public void SaveLevel(int level) {
        gameSave.level = level;
        SaveGame();
    }

    // Cập nhật volume sound
    public void UpdateSoundVolume(float volume) {
        gameSave.soundVolume = volume;
        SaveGame();
    }

    // Cập nhật volume music
    public void UpdateMusicVolume(float volume) {
        gameSave.musicVolume = volume;
        SaveGame();
    }

    // Cập nhật độ rung
    public void UpdateVibrateAmount(float amount) {
        gameSave.vibrateAmount = amount;
        SaveGame();
    }

    // Cập nhật coin
    public void UpdateCoin(int coin) {
        gameSave.coin += coin;
        SaveGame();
    }

    // Lấy ID level
    public int GetLevelId() {
        int levelCur = GetLevel();
        return levelCur;
    }

    // ============ COIN METHODS ============

    // Lấy số coin hiện tại
    public int GetCoin() {
        return gameSave.coin;
    }

    // Thiết lập số coin
    public void SetCoin(int coin) {
        gameSave.coin = coin;
        SaveGame();
    }

    // Tiêu coin
    public bool SpendCoin(int amount) {
        if (gameSave.coin >= amount) {
            gameSave.coin -= amount;
            SaveGame();
            return true;
        }
        return false;
    }

    // ============ WEAPON SYSTEM METHODS ============

    // Lấy weapon đang trang bị
    public int GetEquippedWeapon() {
        return gameSave.equippedWeapon;
    }

    // Thiết lập weapon trang bị
    public void SetEquippedWeapon(int weaponIndex) {
        gameSave.equippedWeapon = weaponIndex;
        SaveGame();
    }

    // Kiểm tra weapon đã sở hữu chưa
    public bool IsWeaponOwned(int weaponIndex) {
        return gameSave.ownedWeapons.Contains(weaponIndex);
    }

    // Thêm weapon đã sở hữu
    public void AddOwnedWeapon(int weaponIndex) {
        if (!gameSave.ownedWeapons.Contains(weaponIndex)) {
            gameSave.ownedWeapons.Add(weaponIndex);
            SaveGame();
        }
    }

    // Lấy danh sách weapon đã sở hữu
    public List<int> GetOwnedWeapons() {
        return new List<int>(gameSave.ownedWeapons);
    }

    // Lấy material index của weapon
    public int GetWeaponMaterial(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponMaterials.Count <= weaponIndex) {
            gameSave.weaponMaterials.Add(0);
        }
        return gameSave.weaponMaterials[weaponIndex];
    }

    // Thiết lập material index cho weapon
    public void SetWeaponMaterial(int weaponIndex, int materialIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponMaterials.Count <= weaponIndex) {
            gameSave.weaponMaterials.Add(0);
        }
        gameSave.weaponMaterials[weaponIndex] = materialIndex;
        SaveGame();
    }

    // Kiểm tra weapon có đang custom mode không
    public bool GetWeaponCustomMode(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomModes.Count <= weaponIndex) {
            gameSave.weaponCustomModes.Add(false);
        }
        return gameSave.weaponCustomModes[weaponIndex];
    }

    // Thiết lập custom mode cho weapon
    public void SetWeaponCustomMode(int weaponIndex, bool isCustom) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomModes.Count <= weaponIndex) {
            gameSave.weaponCustomModes.Add(false);
        }
        gameSave.weaponCustomModes[weaponIndex] = isCustom;
        SaveGame();
    }

    // Lấy custom colors của weapon
    public string GetWeaponCustomColors(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomColors.Count <= weaponIndex) {
            gameSave.weaponCustomColors.Add("");
        }
        return gameSave.weaponCustomColors[weaponIndex];
    }

    // Thiết lập custom colors cho weapon
    public void SetWeaponCustomColors(int weaponIndex, string colorsData) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomColors.Count <= weaponIndex) {
            gameSave.weaponCustomColors.Add("");
        }
        gameSave.weaponCustomColors[weaponIndex] = colorsData;
        SaveGame();
    }

    // Lưu màu custom cho weapon material
    public void SaveWeaponCustomColor(int weaponIndex, int materialIndex, Color color) {
        string key = $"CustomColor_{weaponIndex}_{materialIndex}";
        string colorValue = ColorUtility.ToHtmlStringRGBA(color);
        PlayerPrefs.SetString(key, colorValue);
    }

    // Load màu custom cho weapon material
    public bool LoadWeaponCustomColor(int weaponIndex, int materialIndex, out Color color) {
        string key = $"CustomColor_{weaponIndex}_{materialIndex}";
        string colorHtml = PlayerPrefs.GetString(key, "");

        if (!string.IsNullOrEmpty(colorHtml)) {
            return ColorUtility.TryParseHtmlString("#" + colorHtml, out color);
        }

        color = Color.white;
        return false;
    }

    // ============ EQUIPMENT SYSTEM METHODS ============

    // Lấy hair đang trang bị
    public int GetEquippedHair() {
        return gameSave.equippedHair;
    }

    // Lấy pant đang trang bị
    public int GetEquippedPant() {
        return gameSave.equippedPant;
    }

    // Lấy shield đang trang bị
    public int GetEquippedShield() {
        return gameSave.equippedShield;
    }

    // Lấy set full đang trang bị
    public int GetEquippedSetFull() {
        return gameSave.equippedSetFull;
    }

    // Thiết lập hair trang bị
    public void SetEquippedHair(int index) {
        gameSave.equippedHair = index;
        SaveGame();
    }

    // Thiết lập pant trang bị
    public void SetEquippedPant(int index) {
        gameSave.equippedPant = index;
        SaveGame();
    }

    // Thiết lập shield trang bị
    public void SetEquippedShield(int index) {
        gameSave.equippedShield = index;
        SaveGame();
    }

    // Thiết lập set full trang bị
    public void SetEquippedSetFull(int index) {
        gameSave.equippedSetFull = index;
        SaveGame();
    }

    // ============ PURCHASE METHODS ============

    // Kiểm tra item đã mua chưa
    public bool IsPurchased(string itemType, int index) {
        switch (itemType.ToLower()) {
            case "hair":
                return gameSave.purchasedHairs.Contains(index);
            case "pant":
                return gameSave.purchasedPants.Contains(index);
            case "shield":
                return gameSave.purchasedShields.Contains(index);
            case "setfull":
                return gameSave.purchasedSetFulls.Contains(index);
            default:
                return false;
        }
    }

    // Đánh dấu item đã mua
    public void SetPurchased(string itemType, int index) {
        switch (itemType.ToLower()) {
            case "hair":
                if (!gameSave.purchasedHairs.Contains(index))
                    gameSave.purchasedHairs.Add(index);
                break;
            case "pant":
                if (!gameSave.purchasedPants.Contains(index))
                    gameSave.purchasedPants.Add(index);
                break;
            case "shield":
                if (!gameSave.purchasedShields.Contains(index))
                    gameSave.purchasedShields.Add(index);
                break;
            case "setfull":
                if (!gameSave.purchasedSetFulls.Contains(index))
                    gameSave.purchasedSetFulls.Add(index);
                break;
        }
        SaveGame();
    }

    // ============ UI SELECTION METHODS ============

    // Lấy nút pant đang chọn
    public int GetSelectedPantBtn() {
        return gameSave.selectedPantBtn;
    }

    // Thiết lập nút pant chọn
    public void SetSelectedPantBtn(int index) {
        gameSave.selectedPantBtn = index;
        SaveGame();
    }

    // Lấy nút hair đang chọn
    public int GetSelectedHairBtn() {
        return gameSave.selectedHairBtn;
    }

    // Thiết lập nút hair chọn
    public void SetSelectedHairBtn(int index) {
        gameSave.selectedHairBtn = index;
        SaveGame();
    }

    // Lấy nút shield đang chọn
    public int GetSelectedShieldBtn() {
        return gameSave.selectedShieldBtn;
    }

    // Thiết lập nút shield chọn
    public void SetSelectedShieldBtn(int index) {
        gameSave.selectedShieldBtn = index;
        SaveGame();
    }

    // Lấy nút set full đang chọn
    public int GetSelectedSetFullBtn() {
        return gameSave.selectedSetFullBtn;
    }

    // Thiết lập nút set full chọn
    public void SetSelectedSetFullBtn(int index) {
        gameSave.selectedSetFullBtn = index;
        SaveGame();
    }
    public EquipMode CurrentEquipMode {
        get {
            if (GetEquippedSetFull() >= 0) return EquipMode.SetFull;
            if (GetEquippedPant() >= 0 || GetEquippedHair() >= 0 || GetEquippedShield() >= 0)
                return EquipMode.SingleItems;
            return EquipMode.None;
        }
    }
    // ============ PLAYER NAME METHODS ============

    // Lấy tên player hiện tại
    public string GetPlayerName() {
        return gameSave.playerName;
    }

    // Thiết lập tên player
    public void SetPlayerName(string name) {
        if (!string.IsNullOrWhiteSpace(name)) {
            gameSave.playerName = name;
            SaveGame();
        }
    }

    // ============ SHIELD SYSTEM METHODS ============
    // Thêm các methods này vào cuối class DataManager, trước dấu }

    // Lấy số shield hiện tại
    public int GetShieldCount() {
        return gameSave.shieldCount;
    }

    // Thiết lập số shield
    public void SetShieldCount(int count) {
        gameSave.shieldCount = Mathf.Max(0, count); // Không cho phép âm
        SaveGame();
    }

    // Thêm shield
    public void AddShield(int amount) {
        gameSave.shieldCount += amount;
        SaveGame();
    }

    // Tiêu thụ shield (trả về true nếu thành công)
    public bool UseShield() {
        if (gameSave.shieldCount > 0) {
            gameSave.shieldCount--;
            SaveGame();
            return true;
        }
        return false;
    }

    // Kiểm tra có shield không
    public bool HasShield() {
        return gameSave.shieldCount > 0;
    }

    // ============ SPEED SYSTEM METHODS ============
    // Thêm vào cuối class DataManager

    // Lấy speed level hiện tại
    public int GetSpeedLevel() {
        return gameSave.speedLevel;
    }

    // Thiết lập speed level
    public void SetSpeedLevel(int level) {
        gameSave.speedLevel = Mathf.Max(0, level);
        SaveGame();
    }

    // Tăng speed level
    public void IncreaseSpeedLevel() {
        gameSave.speedLevel++;
        SaveGame();
    }

    // Lấy base speed
    public float GetBaseSpeed() {
        return gameSave.baseSpeed;
    }

    // Thiết lập base speed
    public void SetBaseSpeed(float speed) {
        gameSave.baseSpeed = speed;
        SaveGame();
    }

    // Tính toán speed hiện tại dựa trên level
    public float GetCurrentSpeed() {
        float speedBonus = gameSave.speedLevel * 0.1f; // 10% mỗi level
        return gameSave.baseSpeed * (1f + speedBonus);
    }

    // Lấy speed bonus percent
    public int GetSpeedBonusPercent() {
        return gameSave.speedLevel * 10; // 10% mỗi level
    }
    // ============ RANGE SYSTEM METHODS ============
    // Thêm vào cuối class DataManager

    // Lấy range level hiện tại
    public int GetRangeLevel() {
        return gameSave.rangeLevel;
    }

    // Thiết lập range level
    public void SetRangeLevel(int level) {
        gameSave.rangeLevel = Mathf.Max(0, level);
        SaveGame();
    }

    // Tăng range level
    public void IncreaseRangeLevel() {
        gameSave.rangeLevel++;
        SaveGame();
    }

    // Lấy base range
    public float GetBaseRange() {
        return gameSave.baseRange;
    }

    // Thiết lập base range
    public void SetBaseRange(float range) {
        gameSave.baseRange = range;
        SaveGame();
    }

    // Tính toán range hiện tại dựa trên level
    public float GetCurrentRange() {
        float rangeBonus = gameSave.rangeLevel * 0.1f; // 10% mỗi level
        return gameSave.baseRange * (1 + rangeBonus);
    }

    // Lấy range bonus percent
    public int GetRangeBonusPercent() {
        return gameSave.rangeLevel * 10; // 10% mỗi level
    }

    public void AddWeapon(int amount) {
        gameSave.weaponCount += amount;
        SaveGame();
    }

    public int GetWeaponCount() {
        return gameSave.weaponCount;
    }

    public void SetWeaponCount(int count) {
        gameSave.weaponCount = count;
        SaveGame();
    }
}