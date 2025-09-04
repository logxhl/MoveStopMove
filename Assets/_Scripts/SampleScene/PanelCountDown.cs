using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelCountDown : MonoBehaviour {
    [SerializeField] private GameObject panelCountDown;
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Image circleImg;
    //[SerializeField] private float countdownTime;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float currentTime;

    public TextMeshProUGUI shieldText;

    public static PanelCountDown instance;
    public bool isCount = true;

    private void Start() {
        instance = this;
        currentTime = 5;
        isCount = true;
    }


    private void Update() {
        Load();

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
        }
    }
    public void SetIsCount(bool isCount) {
        this.isCount = isCount;
    }
}
