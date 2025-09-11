using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelCountDown : MonoBehaviour {
    public GameObject panelCountDown;
    public TextMeshProUGUI countdownText;
    public Image circleImg;
    public float rotationSpeed = 100f;
    public float currentTime;

    public TextMeshProUGUI shieldText;

    public static PanelCountDown instance;
    public bool isCount = true;
    public bool finished = false;
    public Button exit;

    private void Awake() {
        instance = this;
        currentTime = 5;
        isCount = true;
        finished = false;
        if(exit != null ) {
            exit.onClick.AddListener(FinishFunction);
        }
    }

    private void FinishFunction() {
        finished = true;
    }

    private void Update() {
        if (isCount) {
            Load();
        }
    }

    public void UpdateShield(int count) {
        shieldText.text = count + " Time";
    }

    public void Load() {
        currentTime -= Time.deltaTime;
        if (currentTime < 0) {
            currentTime = 0;
        }

        countdownText.text = Mathf.CeilToInt(currentTime).ToString();
        circleImg.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);

        if (currentTime <= 0) {
            panelCountDown.SetActive(false);
            isCount = false;
            finished = true;  
        }
    }

    public void SetIsCount(bool isCount) {
        this.isCount = isCount;
    }
}
