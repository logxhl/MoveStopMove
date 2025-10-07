using System.Collections;
using TMPro;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SampleController : MonoBehaviour {
    public static SampleController instance;

    public bool IsPlayerAlive { get; private set; } = true; // Trạng thái sống của player

    [Header("---------Win Scene Settings---------")]
    public GameObject obj_winScene;                         // Prefab win scene
    public Canvas parentCanvas;                             // Canvas parent
    private GameObject winSceneInstance;                    // Instance win scene
    public GameObject obj_topUI;

    [Header("---------Panel CountDown Settings---------")]
    public GameObject panelCountDown;                       // Prefab countdown
    private GameObject panelCountDownInstance;              // Instance countdown

    [Header("---------UI References---------")]
    public GameObject obj_joyStick;                         // Joystick UI

    [Header("---------References---------")]
    public AnimationController animationController;         // Animation controller

    [Header("----------Object Instances---------")]
    public PlayerController player;                         // Player controller
    public EnemyAI enemyAI;                                 // Enemy AI (legacy, dùng cho 1 enemy)
    public List<EnemyAI> enemyList = new List<EnemyAI>();   // Danh sách quản lý tất cả enemy
    public SpawnEnemy spawnEnemy;                           // Spawn enemy manager
    public EnemyIndicatorManager enemyIndi;                 // Enemy indicator manager
    public PoolManager poolManager;                         // Pool manager

    [Header("----------Level Management----------")]
    public bool autoAdvanceLevel = true;                    // Tự động tăng level
    public float levelUpDelay = 1f;                         // Delay tăng level
    private int int_currentLevel;                           // Level hiện tại
    private bool hasWon = false;                            // Đã thắng chưa

    [Header("---------UI Prefabs---------")]
    public GameObject deadScenePrefab;                      // Prefab dead scene
    private GameObject deadSceneInstance;                   // Instance dead scene
    [Header("---------Scene Settings---------")]
    public bool isTutorialScene = false;  // Gán = true nếu là tutorial scene

    #region Unity Lifecycle

    // Khởi tạo instance và init player
    private void Awake() {
        instance = this;
        player.Init();
        // int currentLevel = DataManager.Ins.GetLevel();
        // AnalyticsEventManager.LogStartGame(currentLevel);
    }

    // Khởi tạo game
    private void Start() {
        instance = this;
        InitializeGame();
        SyncCurrentLevel();
    }

    // Update - kiểm tra win condition và xử lý player
    private void Update() {
        CheckWinCondition();

        if (!hasWon) {
            player.HandleUpdatePlayer();
            // Quản lý update cho tất cả enemy
            foreach (var enemy in enemyList) {
                if (enemy != null && enemy.gameObject.activeSelf) {
                    enemy.HandleUpdateEnemy();
                }
            }
        }

        // Hiển thị dead scene khi player chết và countdown kết thúc
        if (!IsPlayerAlive && PanelCountDown.instance != null && PanelCountDown.instance.finished) {
            if (deadSceneInstance == null) {
                ShowDeadScene();
            }
        }
    }

    // Thêm enemy vào danh sách quản lý    
    public void RegisterEnemyAI(EnemyAI enemy) {
        if (enemy != null && !enemyList.Contains(enemy)) {
            enemyList.Add(enemy);
        }
    }

    // Xóa enemy khỏi danh sách quản lý    
    public void UnregisterEnemyAI(EnemyAI enemy) {
        if (enemy != null && enemyList.Contains(enemy)) {
            enemyList.Remove(enemy);
        }
    }

    // Hiển thị dead scene
    private void ShowDeadScene() {
        if (deadScenePrefab != null && parentCanvas != null) {
            deadSceneInstance = Instantiate(deadScenePrefab, parentCanvas.transform);

            DeadSceneUI ui = deadSceneInstance.GetComponent<DeadSceneUI>();
            if (ui != null && player != null) {
                ui.SetCoin(player.GetCoin());
                int remainingCount = spawnEnemy != null ? spawnEnemy.GetRemainingCount() : 0;
                ui.SetRank("#" + (remainingCount + 2));
            }
        }
    }
    #endregion

    #region Initialization

    // Khởi tạo game
    private void InitializeGame() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlayMusic(SoundData.SoundName.Music_Main);
        }
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        if (PanelCountDown.instance != null) {
            PanelCountDown.instance.isCount = true;
        }
    }

    // Đồng bộ level hiện tại
    private void SyncCurrentLevel() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            int_currentLevel = DataManager.Ins.GetLevel();
        }
        else if (LevelManager.instance != null) {
            int_currentLevel = LevelManager.instance.GetCurrentLevel();
        }
        else {
            int_currentLevel = 1;
        }

        // Debug.Log($"Current level synced: {int_currentLevel}");
    }
    #endregion

    #region Win Condition

    // Kiểm tra điều kiện win
    private void CheckWinCondition() {
        if (hasWon || !IsPlayerAlive || obj_winScene == null || spawnEnemy == null) return;

        if (spawnEnemy.GetRemainingCount() == 1) {
            hasWon = true;
            obj_topUI.SetActive(false);
            HandleWin();
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameWin);
        }
    }

    // Xử lý khi win
    private void HandleWin() {
        if (hasWon == false) hasWon = true;
        IsPlayerAlive = false;
        Debug.Log("Player won!");

        CameraFollow.instance.WinCam();
        animationController.SetDanceWinAnimation();
        obj_joyStick.SetActive(false);

        if (winSceneInstance == null) {
            if (obj_winScene != null && parentCanvas != null) {
                winSceneInstance = Instantiate(obj_winScene, parentCanvas.transform);
            }
            else {
                Debug.LogError("Chưa gán WinScenePrefab hoặc Canvas trong GameController!");
            }
        }

        // CHỈ tăng level nếu không phải tutorial scene
        if (autoAdvanceLevel && !isTutorialScene) {
            StartCoroutine(HandleLevelAdvancement());
        }
    }

    // Xử lý tăng level sau delay
    private IEnumerator HandleLevelAdvancement() {
        yield return new WaitForSeconds(levelUpDelay);
        AdvanceLevel();
    }

    // Tăng level
    public void AdvanceLevel() {
        if (LevelManager.instance != null && LevelManager.instance.CanAdvanceLevel()) {
            LevelManager.instance.NextLevel();
            int_currentLevel = LevelManager.instance.GetCurrentLevel();
            Debug.Log($"Level advanced to: {int_currentLevel}");
        }
        else {
            Debug.LogError("LevelManager không khả dụng hoặc không thể tăng level!");
        }
    }
    #endregion

    #region Player Event Handlers

    // Xử lý khi player chết
    public void HandlePlayerDeath() {
        if (!IsPlayerAlive) return;

        Debug.Log("Player died - handling death logic in SampleController");

        SetPlayerAlive(false);

        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.CharacterDie);
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameFail);
        }

        if (player != null) {
            player.ExecuteDeath();
            player.SetUIElements(false);
        }

        SampleController.instance.spawnEnemy?.NotifyCharacterDied(true);

        HandlePanelCountDown();

        if (player != null) {
            SaveCoin(player.GetCoin());
        }

        if (enemyAI != null && enemyAI.weaponProjectile != null) {
            enemyAI.weaponProjectile.transform.localScale = new Vector3(20, 20, 20);
        }
    }

    // Xử lý khi gift activated
    public void HandleGiftActivated() {
        Debug.Log("Gift activated - handling in SampleController");
        if (player != null) player.ActivateGift();
    }
    #endregion

    #region Death Handling

    // Xử lý hiển thị panel countdown
    private void HandlePanelCountDown() {
        if (panelCountDownInstance == null) {
            if (panelCountDown != null && parentCanvas != null) {
                panelCountDownInstance = Instantiate(panelCountDown, parentCanvas.transform);
            }
            else {
                Debug.LogError("Chưa gán panelCountDown hoặc Canvas!");
            }
        }
    }
    #endregion

    #region Scene Management

    // Load scene game
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Load scene menu
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.Button_Click);
        }
    }

    // Load scene zombie city
    public void LoadSceneZombieCity() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(3);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Thoát game
    public void ExitGame() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Tạm dừng game
    public void PauseGame() {
        Time.timeScale = 0f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Tiếp tục game
    public void UnPause() {
        Time.timeScale = 1f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    #endregion

    #region Public API

    // Thiết lập trạng thái sống của player
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    // Lưu coin
    public void SaveCoin(int coinEarned) {
        if (DataManager.Ins == null) {
            Debug.LogError("DataManager chưa được khởi tạo!");
            return;
        }

        int oldCoin = DataManager.Ins.GetCoin();
        DataManager.Ins.UpdateCoin(coinEarned);
        int totalCoin = DataManager.Ins.GetCoin();
        // Debug.Log($"Saved {coinEarned} coins. Old: {oldCoin}, Total: {totalCoin}");
    }
    #endregion

    // Khi enemy chết
    public void OnEnemyDie(EnemyAI enemy) {
        // Debug.Log($"Enemy {enemy.name} died");

        if (spawnEnemy != null) {
            spawnEnemy.NotifyCharacterDied(false);
        }

        if (enemyIndi != null) {
            enemyIndi.UnregisterEnemy(enemy.transform);
        }

        UnregisterEnemyAI(enemy);

        CheckWinCondition();
    }
}