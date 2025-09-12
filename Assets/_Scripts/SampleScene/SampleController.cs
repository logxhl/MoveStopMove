using System.Collections;
using TMPro;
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

    [Header("---------Panel CountDown Settings---------")]
    public GameObject panelCountDown;                       // Prefab countdown
    private GameObject panelCountDownInstance;              // Instance countdown

    [Header("---------UI References---------")]
    public GameObject obj_joyStick;                         // Joystick UI

    [Header("---------References---------")]
    public AnimationController animationController;         // Animation controller

    [Header("----------Object Instances---------")]
    public PlayerController player;                         // Player controller
    public EnemyAI enemyAI;                                 // Enemy AI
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

    #region Unity Lifecycle

    // Khởi tạo instance và init player
    private void Awake() {
        instance = this;
        player.Init();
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
        }

        // Hiển thị dead scene khi player chết và countdown kết thúc
        if (!IsPlayerAlive && PanelCountDown.instance != null && PanelCountDown.instance.finished) {
            if (deadSceneInstance == null) {
                ShowDeadScene();
            }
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

        Debug.Log($"Current level synced: {int_currentLevel}");
    }
    #endregion

    #region Win Condition

    // Kiểm tra điều kiện win
    private void CheckWinCondition() {
        if (hasWon || !IsPlayerAlive || obj_winScene == null || spawnEnemy == null) return;

        if (spawnEnemy.GetRemainingCount() == 1) {
            hasWon = true;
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

        if (autoAdvanceLevel) {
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

    // Xử lý khi gift deactivated
    public void HandleGiftDeactivated() {
        Debug.Log("Gift deactivated - handling in SampleController");
    }

    // Xử lý khi coin thay đổi
    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");
        CheckCoinMilestones(newCoinAmount);
    }

    // Kiểm tra milestone coin
    private void CheckCoinMilestones(int coinAmount) {
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
        }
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
        SceneManager.LoadScene(1);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Load scene menu
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.Button_Click);
        }
    }

    // Load scene zombie city
    public void LoadSceneZombieCity() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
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
        Debug.Log($"Saved {coinEarned} coins. Old: {oldCoin}, Total: {totalCoin}");
    }

    // Kích hoạt gift cho player
    public void TriggerGiftForPlayer() {
        if (player != null) {
            HandleGiftActivated();
        }
    }

    // Thêm coin cho player
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }

        if (DataManager.Ins != null) {
            DataManager.Ins.UpdateCoin(amount);
        }
    }

    // Reset trạng thái player
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }

    // Kiểm tra player có đang sống không
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    // Lấy số coin của player
    public int GetPlayerCoin() {
        if (DataManager.Ins != null) {
            return DataManager.Ins.GetCoin();
        }
        return player != null ? player.GetCoin() : 0;
    }

    // Kiểm tra player có gift không
    public bool DoesPlayerHaveGift() {
        return player != null ? player.HasGift() : false;
    }

    // Ép player chết
    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            HandlePlayerDeath();
        }
    }

    // Kích hoạt gift cho player
    public void ActivatePlayerGift() {
        if (player != null && IsPlayerAlive) {
            HandleGiftActivated();
        }
    }

    // Vô hiệu hóa gift của player
    public void DeactivatePlayerGift() {
        if (player != null) {
            player.DeactivateGift();
        }
    }

    // Đồng bộ coin giữa player và DataManager
    public void SyncPlayerCoinWithDataManager() {
        if (DataManager.Ins != null && player != null) {
            int savedCoin = DataManager.Ins.GetCoin();
            player.SetCoin(savedCoin);
            Debug.Log($"Đồng bộ coin: {savedCoin}");
        }
    }

    // Thiết lập tổng coin
    public void SetTotalCoin(int amount) {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetCoin(amount);
        }
        if (player != null) {
            player.SetCoin(amount);
        }
    }

    // Tiêu coin
    public bool SpendCoin(int amount) {
        if (DataManager.Ins != null) {
            bool success = DataManager.Ins.SpendCoin(amount);
            if (success && player != null) {
                player.SetCoin(DataManager.Ins.GetCoin());
            }
            return success;
        }
        return false;
    }

    // Lấy level hiện tại
    public int GetCurrentLevel() {
        return int_currentLevel;
    }

    // Thiết lập level
    public void SetLevel(int level) {
        if (LevelManager.instance != null) {
            LevelManager.instance.SetLevel(level);
            int_currentLevel = level;
        }
    }

    // Reset level
    public void ResetLevel() {
        if (LevelManager.instance != null) {
            LevelManager.instance.ResetLevel();
            int_currentLevel = 1;
        }
    }

    // Ép tăng level
    public void ForceAdvanceLevel() {
        AdvanceLevel();
    }
    #endregion

    #region Game State Queries

    // Lấy trạng thái hiện tại của player
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    // Lấy vị trí player
    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }
    #endregion
}