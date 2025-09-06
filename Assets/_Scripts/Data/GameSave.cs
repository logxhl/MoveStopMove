using System;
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
    public float soundVolume;
    public float musicVolume;
    public float vibrateAmount;
    public int daysPlayed;
    public int sessionStart;
    public bool isNoAds;
    //public FirstTimeAction isFirstReward = new FirstTimeAction();
    //public FirstTimeAction isFirstIAP = new FirstTimeAction();
    public string heartTime;

    public GameSave() {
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
        //isFirstReward.timeStart = DateTime.Now.ToString();
        //isFirstIAP.timeStart = DateTime.Now.ToString();
        amountBoosterAddSlotTemp = amountBoosterEmptySlotTemp = amountBoosterHammerBreak = amountBoosterMagnet = 1;
    }
}