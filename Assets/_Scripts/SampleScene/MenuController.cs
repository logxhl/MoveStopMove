using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour {
    public static MenuController instance;
    public bool IsPlayerAlive { get; private set; } = true;

    [Header("---------UI References-----------")]
    public TextMeshProUGUI textCoin;
    private int int_coin = 0;

    private int currentLevel;


    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }
    // Start is called before the first frame update
    void Start() {
        instance = this;
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        //textint_coin.text = coin.ToString();
    }

    // Update is called once per frame
    void Update() {
        if (textCoin != null) {
            int_coin = DataManager.Ins.GetCoin();
            textCoin.text = int_coin.ToString();
        }
    }

    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    public void LoadSceneZombieCity() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    public void ExitGame() {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void PauseGame() {
        Time.timeScale = 0f;
    }
    public void UnPause() {
        Time.timeScale = 1f;
    }
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }
    public void SaveCoin(int coinEarned) {
        // Lấy coin cũ từ PlayerPrefs (nếu chưa có thì mặc định = 0)
        int oldCoin = PlayerPrefs.GetInt("PlayerCoin", 0);

        // Cộng coin mới vào coin cũ
        int totalCoin = oldCoin + coinEarned;

        // Lưu lại
        PlayerPrefs.SetInt("PlayerCoin", totalCoin);
        PlayerPrefs.Save();
    }
    public void SaveWeapon() {
        //PlayerPrefs.SetInt("WeaponData", ChooseWepon.instance.count);
    }
}
