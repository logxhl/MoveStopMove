using System;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour {
    public static DataManager Ins;
    public bool isLoaded = false;
    public GameSave gameSave;
    public GameSave gameSave_BackUp;

    void OnApplicationPause(bool pause) {
        if (pause == true)
            SaveGame();
    }

    void OnApplicationQuit() {
        SaveGame();
    }

    void Reset() {
        gameSave.isNew = true;
    }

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

    void InitData() {
        gameSave = new GameSave();
        gameSave.isNew = false;
    }

    // Original methods
    public int GetLevel() {
        return gameSave.level;
    }

    public void SaveLevel(int level) {
        gameSave.level = level;
        SaveGame();
    }

    public void UpdateSoundVolume(float volume) {
        gameSave.soundVolume = volume;
        SaveGame();
    }

    public void UpdateMusicVolume(float volume) {
        gameSave.musicVolume = volume;
        SaveGame();
    }

    public void UpdateVibrateAmount(float amount) {
        gameSave.vibrateAmount = amount;
        SaveGame();
    }

    public void UpdateCoin(int coin) {
        gameSave.coin += coin;
        SaveGame();
    }

    public int GetLevelId() {
        int levelCur = GetLevel();
        return levelCur;
    }

    // Equipment System Methods
    public int GetEquippedHair() {
        return gameSave.equippedHair;
    }

    public int GetEquippedPant() {
        return gameSave.equippedPant;
    }

    public int GetEquippedShield() {
        return gameSave.equippedShield;
    }

    public int GetEquippedSetFull() {
        return gameSave.equippedSetFull;
    }

    public void SetEquippedHair(int index) {
        gameSave.equippedHair = index;
        SaveGame();
    }

    public void SetEquippedPant(int index) {
        gameSave.equippedPant = index;
        SaveGame();
    }

    public void SetEquippedShield(int index) {
        gameSave.equippedShield = index;
        SaveGame();
    }

    public void SetEquippedSetFull(int index) {
        gameSave.equippedSetFull = index;
        SaveGame();
    }

    // Purchase Methods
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

    // UI Selection Methods
    public int GetSelectedPantBtn() {
        return gameSave.selectedPantBtn;
    }

    public void SetSelectedPantBtn(int index) {
        gameSave.selectedPantBtn = index;
        SaveGame();
    }

    public int GetSelectedHairBtn() {
        return gameSave.selectedHairBtn;
    }

    public void SetSelectedHairBtn(int index) {
        gameSave.selectedHairBtn = index;
        SaveGame();
    }

    public int GetSelectedShieldBtn() {
        return gameSave.selectedShieldBtn;
    }

    public void SetSelectedShieldBtn(int index) {
        gameSave.selectedShieldBtn = index;
        SaveGame();
    }

    public int GetSelectedSetFullBtn() {
        return gameSave.selectedSetFullBtn;
    }

    public void SetSelectedSetFullBtn(int index) {
        gameSave.selectedSetFullBtn = index;
        SaveGame();
    }

    // Coin Methods
    public int GetCoin() {
        return gameSave.coin;
    }

    public void SetCoin(int coin) {
        gameSave.coin = coin;
        SaveGame();
    }

    public bool SpendCoin(int amount) {
        if (gameSave.coin >= amount) {
            gameSave.coin -= amount;
            SaveGame();
            return true;
        }
        return false;
    }

    // Weapon System Methods
    public int GetEquippedWeapon() {
        return gameSave.equippedWeapon;
    }

    public void SetEquippedWeapon(int weaponIndex) {
        gameSave.equippedWeapon = weaponIndex;
        SaveGame();
    }

    public bool IsWeaponOwned(int weaponIndex) {
        return gameSave.ownedWeapons.Contains(weaponIndex);
    }

    public void AddOwnedWeapon(int weaponIndex) {
        if (!gameSave.ownedWeapons.Contains(weaponIndex)) {
            gameSave.ownedWeapons.Add(weaponIndex);
            SaveGame();
        }
    }

    public List<int> GetOwnedWeapons() {
        return new List<int>(gameSave.ownedWeapons);
    }

    public int GetWeaponMaterial(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponMaterials.Count <= weaponIndex) {
            gameSave.weaponMaterials.Add(0);
        }
        return gameSave.weaponMaterials[weaponIndex];
    }

    public void SetWeaponMaterial(int weaponIndex, int materialIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponMaterials.Count <= weaponIndex) {
            gameSave.weaponMaterials.Add(0);
        }
        gameSave.weaponMaterials[weaponIndex] = materialIndex;
        SaveGame();
    }

    public bool GetWeaponCustomMode(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomModes.Count <= weaponIndex) {
            gameSave.weaponCustomModes.Add(false);
        }
        return gameSave.weaponCustomModes[weaponIndex];
    }

    public void SetWeaponCustomMode(int weaponIndex, bool isCustom) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomModes.Count <= weaponIndex) {
            gameSave.weaponCustomModes.Add(false);
        }
        gameSave.weaponCustomModes[weaponIndex] = isCustom;
        SaveGame();
    }

    public string GetWeaponCustomColors(int weaponIndex) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomColors.Count <= weaponIndex) {
            gameSave.weaponCustomColors.Add("");
        }
        return gameSave.weaponCustomColors[weaponIndex];
    }

    public void SetWeaponCustomColors(int weaponIndex, string colorsData) {
        // Ensure lists are long enough
        while (gameSave.weaponCustomColors.Count <= weaponIndex) {
            gameSave.weaponCustomColors.Add("");
        }
        gameSave.weaponCustomColors[weaponIndex] = colorsData;
        SaveGame();
    }

    // Helper method to save individual weapon custom color
    public void SaveWeaponCustomColor(int weaponIndex, int materialIndex, Color color) {
        string key = $"CustomColor_{weaponIndex}_{materialIndex}";
        string colorValue = ColorUtility.ToHtmlStringRGBA(color);
        PlayerPrefs.SetString(key, colorValue);
    }

    // Helper method to load individual weapon custom color
    public bool LoadWeaponCustomColor(int weaponIndex, int materialIndex, out Color color) {
        string key = $"CustomColor_{weaponIndex}_{materialIndex}";
        string colorHtml = PlayerPrefs.GetString(key, "");

        if (!string.IsNullOrEmpty(colorHtml)) {
            return ColorUtility.TryParseHtmlString("#" + colorHtml, out color);
        }

        color = Color.white;
        return false;
    }
}