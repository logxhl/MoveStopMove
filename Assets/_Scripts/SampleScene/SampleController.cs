using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SampleController : MonoBehaviour {
    public static SampleController instance;

    public bool IsPlayerAlive { get; private set; } = true; // Trạng thái còn sống của player

    [Header("---------Win Scene Settings---------")]
    public GameObject obj_winScene;                         // Prefab Win Scene
    public Canvas parentCanvas;                             // Canvas cha để spawn UI
    private GameObject winSceneInstance;                    // Instance Win Scene

    [Header("---------Panel CountDown Settings---------")]
    public GameObject panelCountDown;                       // Prefab CountDown
    private GameObject panelCountDownInstance;              // Instance CountDown

    [Header("---------UI References---------")]
    public GameObject obj_joyStick;                         // Joystick UI

    [Header("---------References---------")]
    public AnimationController animationController;         // Controller animation

    [Header("----------Object Instances---------")]
    public PlayerController player;                         // Tham chiếu Player
    public EnemyAI enemyAI;                                 // Tham chiếu Enemy AI
    public SpawnEnemy spawnEnemy;                           // Quản lý spawn enemy
    public EnemyIndicatorManager enemyIndi;                 // Quản lý chỉ báo enemy
    public PoolManager poolManager;                         // Quản lý Pool

    [Header("----------Level Management----------")]
    public bool autoAdvanceLevel = true;                    // Tự động tăng level khi thắng
    public float levelUpDelay = 1f;                         // Delay trước khi tăng level
    private int int_currentLevel;                           // Level hiện tại
    private bool hasWon = false;

    [Header("---------UI Prefabs---------")]
    public GameObject deadScenePrefab;
    private GameObject deadSceneInstance;


    #region Unity Lifecycle
    private void Awake() {
        instance = this;
        player.Init();
    }

    private void Start() {
        instance = this;
        InitializeGame();
        SyncCurrentLevel();
    }

    private void Update() {
        CheckWinCondition();

        if (!hasWon) {
            player.HandleUpdatePlayer();
        }

        // Khi player chết và countdown đã kết thúc thì spawn DeadScene
        if (!IsPlayerAlive && PanelCountDown.instance != null && PanelCountDown.instance.finished) {
            if (deadSceneInstance == null) {
                ShowDeadScene();
            }
        }
    }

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
    private void InitializeGame() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlayMusic(SoundData.SoundName.Music_Main);
        }
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        if (PanelCountDown.instance != null) {
            PanelCountDown.instance.isCount = true;
        }
    }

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
    private void CheckWinCondition() {
        if (hasWon || !IsPlayerAlive || obj_winScene == null || spawnEnemy == null) return;

        if (spawnEnemy.GetRemainingCount() == 1) {
            hasWon = true;
            HandleWin();
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameWin);
        }
    }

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

    private IEnumerator HandleLevelAdvancement() {
        yield return new WaitForSeconds(levelUpDelay);
        AdvanceLevel();
    }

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

            int remainingCount = SampleController.instance.spawnEnemy?.GetRemainingCount() ?? 0;
            //player.UpdateRankText("#" + (remainingCount + 1));
            //player.UpdateDeadSceneCoin(player.GetCoin().ToString());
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

    public void HandleGiftActivated() {
        Debug.Log("Gift activated - handling in SampleController");
        if (player != null) player.ActivateGift();
    }

    public void HandleGiftDeactivated() {
        Debug.Log("Gift deactivated - handling in SampleController");
    }

    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");
        CheckCoinMilestones(newCoinAmount);
    }

    private void CheckCoinMilestones(int coinAmount) {
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
        }
    }
    #endregion


    #region Death Handling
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
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.Button_Click);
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
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void PauseGame() {
        Time.timeScale = 0f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    public void UnPause() {
        Time.timeScale = 1f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    #endregion


    #region Public API
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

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
     
    public void TriggerGiftForPlayer() {
        if (player != null) {
            HandleGiftActivated();
        }
    }

    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }

        if (DataManager.Ins != null) {
            DataManager.Ins.UpdateCoin(amount);
        }
    }

    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }

    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    public int GetPlayerCoin() {
        if (DataManager.Ins != null) {
            return DataManager.Ins.GetCoin();
        }
        return player != null ? player.GetCoin() : 0;
    }

    public bool DoesPlayerHaveGift() {
        return player != null ? player.HasGift() : false;
    }

    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            HandlePlayerDeath();
        }
    }

    public void ActivatePlayerGift() {
        if (player != null && IsPlayerAlive) {
            HandleGiftActivated();
        }
    }

    public void DeactivatePlayerGift() {
        if (player != null) {
            player.DeactivateGift();
        }
    }

    public void SyncPlayerCoinWithDataManager() {
        if (DataManager.Ins != null && player != null) {
            int savedCoin = DataManager.Ins.GetCoin();
            player.SetCoin(savedCoin);
            Debug.Log($"Đồng bộ coin: {savedCoin}");
        }
    }

    public void SetTotalCoin(int amount) {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetCoin(amount);
        }
        if (player != null) {
            player.SetCoin(amount);
        }
    }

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

    public int GetCurrentLevel() {
        return int_currentLevel;
    }

    public void SetLevel(int level) {
        if (LevelManager.instance != null) {
            LevelManager.instance.SetLevel(level);
            int_currentLevel = level;
        }
    }

    public void ResetLevel() {
        if (LevelManager.instance != null) {
            LevelManager.instance.ResetLevel();
            int_currentLevel = 1;
        }
    }

    public void ForceAdvanceLevel() {
        AdvanceLevel();
    }
    #endregion


    #region Game State Queries
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }
    #endregion
}
