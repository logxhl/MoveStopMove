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
}
