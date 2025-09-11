using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UIManager : MonoBehaviour {


    public TextMeshProUGUI shieldText;

    public static UIManager instance;

    [Header("--------DeadScene Settings----------")]
    public GameObject deadScene;
    //public Canvas parentCanvas;
    //private GameObject deadSceneInstance;

    public bool isDead = false;

    private void Start() {
        instance = this;
    }


    private void Update() {
        if (deadScene == null) return;
        if (PanelCountDown.instance != null && !PanelCountDown.instance.isCount) {
            deadScene.SetActive(true);
        }
    }


    public void UpdateShield(int count) {
        shieldText.text = count + " Time";
    }
    
}


