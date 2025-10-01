using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using AppsFlyerSDK;

public class GameController : MonoBehaviour {
    public static GameController instance;
    public DataManager dataManager;
    private static bool hasSentStartEvent = false;
    public FirebaseInit firebaseInit;

    private void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        dataManager.Init();
        AppsFlyer.startSDK();
        firebaseInit.Init(() => {
            if (!hasSentStartEvent) {
                int currentLevel = DataManager.Ins.GetLevel();
                AnalyticsEventManager.LogStartGame(currentLevel);
                hasSentStartEvent = true;
            }
        });
    }
}

