using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class GameController : MonoBehaviour {
    public static GameController instance;
    public bool IsPlayerAlive { get; private set; } = true;

    [Header("----------Win Scene Settings-----------")]
    public GameObject obj_winScene;
    public Canvas parentCanvas;
    private GameObject winSceneInstance;

    [Header("---------UI References-----------")]
    public GameObject obj_joyStick;
    public TextMeshProUGUI textCoin;
    private int int_coin = 0;

    public GameObject setting;

    [Header("FreeItemSetting")]
    [SerializeField] private Image iconSprite;
    [SerializeField] private TextMeshProUGUI text_itemDes;
    [SerializeField] private ItemDatabase freeItem;

    [SerializeField] private AnimationController animationController;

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
            int_coin = PlayerPrefs.GetInt("PlayerCoin");
            textCoin.text = int_coin.ToString();
        }
        if (IsPlayerAlive && obj_winScene != null) {
            if (SpawnEnemy.Instance.GetRemainingCount() == 1) {
                HandleWin();
            }
        }
    }
    private void HandleWin() {
        CameraFollow.instance.WinCam();
        animationController.SetDanceWinAnimation();
        obj_joyStick.SetActive(false);

        if (winSceneInstance == null) // tránh spawn nhiều lần
        {
            if (obj_winScene != null && parentCanvas != null) {
                winSceneInstance = Instantiate(obj_winScene, parentCanvas.transform);
            }
            else {
                Debug.LogError("Chưa gán WinScenePrefab hoặc Canvas trong GameController!");
            }
        }
    }
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    public void LoadSceneZombieCity() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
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

    public void RandomItemGift() {
        if (freeItem.itemGift.Length != 0) {
            int ind = Random.Range(0, freeItem.itemGift.Length);
            iconSprite.sprite = freeItem.itemGift[ind].itemIcon;
            text_itemDes.text = freeItem.itemGift[ind].itemDescription;
        }
    }
}
