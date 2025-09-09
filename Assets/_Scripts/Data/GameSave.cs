using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSave {
    public bool isNew;
    public int coin;
    public int heart;
    public int amountBoosterAddSlotTemp, amountBoosterEmptySlotTemp, amountBoosterHammerBreak, amountBoosterMagnet;
    public bool isDoneTutGameplay;
    public bool isUnlockBoosterAddSlotTemp, isUnlockBoosterEmptySlotTemp, isUnlockBoosterHammerBreak, isUnlockBoosterMagnet;
    public int level;
    public int levelStart;
    public int levelEnd;

    [Space]
    // Shop Equipment Data
    public int equippedHair = -1;
    public int equippedPant = -1;
    public int equippedShield = -1;
    public int equippedSetFull = -1;

    // Purchased Items
    public List<int> purchasedHairs = new List<int>();
    public List<int> purchasedPants = new List<int>();
    public List<int> purchasedShields = new List<int>();
    public List<int> purchasedSetFulls = new List<int>();

    // Legacy fields (keep for backward compatibility)
    public string idPant;
    public string idHat;
    public string idShield;
    public List<string> objectsBought;

    [Space]
    // UI Selection (for shop preview)
    public int selectedPantBtn = -1;
    public int selectedHairBtn = -1;
    public int selectedShieldBtn = -1;
    public int selectedSetFullBtn = -1;

    public float soundVolume;
    public float musicVolume;
    public float vibrateAmount;
    public int daysPlayed;
    public int sessionStart;
    public bool isNoAds;
    public string heartTime;

    [Space]
    public int equippedWeapon;
    public List<int> ownedWeapons = new List<int>();
    public List<int> weaponMaterials = new List<int>();
    public List<bool> weaponCustomModes = new List<bool>();
    public List<string> weaponCustomColors = new List<string>();
    public GameSave() {
        // Legacy initialization
        idPant = "";
        idHat = "";
        idShield = "";
        objectsBought = new List<string>();

        // New equipment system initialization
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

        // Weapon system initialization
        equippedWeapon = 0; // default weapon
        ownedWeapons = new List<int> { 0 }; // player owns weapon 0 by default
        weaponMaterials = new List<int>();
        weaponCustomModes = new List<bool>();
        weaponCustomColors = new List<string>();

        isNew = true;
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
        amountBoosterAddSlotTemp = amountBoosterEmptySlotTemp = amountBoosterHammerBreak = amountBoosterMagnet = 1;
    }
}