using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadGameController : MonoBehaviour {
    public static LoadGameController instance;


    public GameObject panelLoad;               // Panel loading    

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }
    private void Start() {
        bool isFirstLaunch = DataManager.Ins.IsFirstLaunch;
        if (isFirstLaunch) {
            Invoke(nameof(LoadTutGame), 2f);
        }
        else {
            Invoke(nameof(LoadSceneMenu), 2f);
        }

    }
    public void LoadTutGame() {
        SceneManager.LoadScene(1);
    }
    public void LoadSceneMenu() {
        SceneManager.LoadScene(2);
    }
}
