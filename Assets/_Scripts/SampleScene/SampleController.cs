using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SampleController : MonoBehaviour {
    public static SampleController instance;

    //[Header("Game State")]
    public bool IsPlayerAlive { get; private set; } = true;

    [Header("---------Win Scene Settings---------")]
    public GameObject obj_winScene;
    public Canvas parentCanvas;
    private GameObject winSceneInstance;

    [Header("---------Panel CountDown Settings---------")]
    public GameObject panelCountDown;
    private GameObject panelCountDownInstance;

    [Header("---------UI References---------")]
    public GameObject obj_joyStick;
    public GameObject deadScene;

    [Header("---------Free Item Settings---------")]
    public Image iconSprite;
    public TextMeshProUGUI text_itemDes;
    public ItemDatabase freeItem;

    [Header("---------References---------")]
    public AnimationController animationController;

    [Header("----------ObjectInstance---------")]
    public PlayerController player;
    public EnemyAI enemyAI;
    public SpawnEnemy spawnEnemy;
    public EnemyIndicatorManager enemyIndi;
    public PoolManager poolManager;

    private int currentLevel;

    private void Awake() {
        instance = this;
        player.Init();
    }

    void Start() {
        instance = this;
        InitializeGame();
    }

    private void InitializeGame() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        deadScene.SetActive(false);
        if(PanelCountDown.instance != null) 
            PanelCountDown.instance.isCount = true;
    }

    void Update() {
        CheckWinCondition();
        player.HandleUpdatePlayer();
    }

    private void CheckWinCondition() {
        if (IsPlayerAlive && obj_winScene != null) {
            if (spawnEnemy.GetRemainingCount() == 1) {
                HandleWin();
            }
        }
    }

    #region Player Event Handlers - Called directly by PlayerController
    public void HandlePlayerDeath() {
        if (!IsPlayerAlive) return; // Tránh gọi nhiều lần

        Debug.Log("Player died - handling death logic in SampleController");

        // Set game state
        SetPlayerAlive(false);

        // Handle SFX
        SFXManager.Instance.DeadSFX();
        SFXManager.Instance.LoseSFX();

        // Tell player to execute death sequence
        if (player != null) {
            player.ExecuteDeath(); // Player thực hiện animation chết
            player.SetUIElements(false); // Ẩn joystick và top UI

            // Update rank and coin display
            int remainingCount = SampleController.instance.spawnEnemy?.GetRemainingCount() ?? 0;
            player.UpdateRankText("#" + (remainingCount + 1));
            player.UpdateDeadSceneCoin(player.GetCoin().ToString());
        }

        // Handle spawn enemy notification
        SampleController.instance.spawnEnemy?.NotifyCharacterDied(true);

        // Handle countdown panel
        HandlePanelCountDown();

        // Save coin
        if (player != null) {
            SaveCoin(player.GetCoin());
        }

        // Handle enemy AI weapon scale
        if (enemyAI != null && enemyAI.weaponProjectile != null) {
            enemyAI.weaponProjectile.transform.localScale = new Vector3(20, 20, 20);
        }
    }

    public void HandleGiftActivated() {
        Debug.Log("Gift activated - handling in SampleController");

        if (player != null) {
            player.ActivateGift();
        }

        // Add any additional gift logic here
        // For example: UI updates, sound effects, etc.
        // Could play gift activation sound
        // Could show gift UI indicators
    }

    public void HandleGiftDeactivated() {
        Debug.Log("Gift deactivated - handling in SampleController");

        // Handle any cleanup or UI updates when gift ends
        // Could play gift end sound
        // Could hide gift UI indicators
    }

    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");

        // Handle any coin-related logic
        // Could trigger achievements
        // Could unlock features
        // Could update leaderboards
        CheckCoinMilestones(newCoinAmount);
    }

    private void CheckCoinMilestones(int coinAmount) {
        // Example: Check if player reached certain coin milestones
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
            // Could trigger special effects or bonuses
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

    #region Win Handling
    private void HandleWin() {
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
    }
    #endregion

    #region Scene Management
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
    #endregion

    #region Public API
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    public void SaveCoin(int coinEarned) {
        int oldCoin = PlayerPrefs.GetInt("PlayerCoin", 0);
        int totalCoin = oldCoin + coinEarned;
        PlayerPrefs.SetInt("PlayerCoin", totalCoin);
        PlayerPrefs.Save();

        Debug.Log($"Saved {coinEarned} coins. Total: {totalCoin}");
    }

    public void SaveWeapon() {
        // Implement weapon saving logic
    }

    public void RandomItemGift() {
        if (freeItem.itemGift.Length != 0) {
            int ind = Random.Range(0, freeItem.itemGift.Length);
            iconSprite.sprite = freeItem.itemGift[ind].itemIcon;
            text_itemDes.text = freeItem.itemGift[ind].itemDescription;
        }
    }

    // Method to manually trigger gift for testing
    public void TriggerGiftForPlayer() {
        if (player != null) {
            HandleGiftActivated();
        }
    }

    // Method to add coins to player from external sources
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }
    }

    // Method to reset player to default state
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }

    // Get player information
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    public int GetPlayerCoin() {
        return player != null ? player.GetCoin() : 0;
    }

    public bool DoesPlayerHaveGift() {
        return player != null ? player.HasGift() : false;
    }

    // Force player death (for testing or special scenarios)
    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            HandlePlayerDeath();
        }
    }

    // Manual gift management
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