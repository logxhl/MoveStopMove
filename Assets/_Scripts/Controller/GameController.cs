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
    public FirebaseInit firebaseInit;
    // public AdMobAppOpenManager adMobAppOpenManager;

    private void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        dataManager.Init();
        AppsFlyer.startSDK();
        firebaseInit.Init();
        // adMobAppOpenManager.Init();
    }
}


