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
    public GameObject obj_deadScene;                            // Màn hình Dead Scene

    [Header("---------Free Item Settings---------")]
    public Image iconSprite;                                // Icon hiển thị item gift
    public TextMeshProUGUI text_itemDes;                    // Text mô tả item gift
    public ItemDatabase freeItem;                           // Database chứa item free

    [Header("---------References---------")]
    public AnimationController animationController;         // Controller animation

    [Header("----------Object Instances---------")]
    public PlayerController player;                         // Tham chiếu Player
    public EnemyAI enemyAI;                                 // Tham chiếu Enemy AI
    public SpawnEnemy spawnEnemy;                           // Quản lý spawn enemy
    public EnemyIndicatorManager enemyIndi;                 // Quản lý chỉ báo enemy
    public PoolManager poolManager;                         // Quản lý Pool

    private int int_currentLevel;                               // Level hiện tại

    #region Unity Lifecycle
    private void Awake() {
        instance = this;
        player.Init();
    }

    private void Start() {
        instance = this;
        InitializeGame();
    }

    private void Update() {
        CheckWinCondition();
        player.HandleUpdatePlayer();
    }
    #endregion

    #region Initialization
    // Khởi tạo game (set skin, tắt deadScene, bật countDown)
    private void InitializeGame() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        obj_deadScene.SetActive(false);

        if (PanelCountDown.instance != null) {
            PanelCountDown.instance.isCount = true;
        }
    }
    #endregion

    #region Win Condition
    // Kiểm tra điều kiện thắng
    private void CheckWinCondition() {
        if (IsPlayerAlive && obj_winScene != null) {
            if (spawnEnemy.GetRemainingCount() == 1) {
                HandleWin();
            }
        }
    }

    // Xử lý khi người chơi thắng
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

    #region Player Event Handlers
    // Xử lý khi người chơi chết
    public void HandlePlayerDeath() {
        if (!IsPlayerAlive) return;

        Debug.Log("Player died - handling death logic in SampleController");

        SetPlayerAlive(false);

        SFXManager.Instance.DeadSFX();
        SFXManager.Instance.LoseSFX();

        if (player != null) {
            player.ExecuteDeath();
            player.SetUIElements(false);

            int remainingCount = SampleController.instance.spawnEnemy?.GetRemainingCount() ?? 0;
            player.UpdateRankText("#" + (remainingCount + 1));
            player.UpdateDeadSceneCoin(player.GetCoin().ToString());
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

    // Xử lý khi gift được kích hoạt
    public void HandleGiftActivated() {
        Debug.Log("Gift activated - handling in SampleController");
        if (player != null) player.ActivateGift();
    }

    // Xử lý khi gift hết hiệu lực
    public void HandleGiftDeactivated() {
        Debug.Log("Gift deactivated - handling in SampleController");
    }

    // Xử lý khi số coin thay đổi
    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");
        CheckCoinMilestones(newCoinAmount);
    }

    // Kiểm tra mốc coin đạt được
    private void CheckCoinMilestones(int coinAmount) {
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
        }
    }
    #endregion

    #region Death Handling
    // Hiển thị panel CountDown khi chết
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
    // Load lại scene game
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    // Load scene menu
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    // Load scene Zombie City
    public void LoadSceneZombieCity() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    // Thoát game
    public void ExitGame() {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Dừng game
    public void PauseGame() {
        Time.timeScale = 0f;
    }

    // Bỏ dừng game
    public void UnPause() {
        Time.timeScale = 1f;
    }
    #endregion

    #region Public API
    // Set trạng thái sống/chết cho player
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    // Lưu coin vào PlayerPrefs
    public void SaveCoin(int coinEarned) {
        int oldCoin = PlayerPrefs.GetInt("PlayerCoin", 0);
        int totalCoin = oldCoin + coinEarned;
        PlayerPrefs.SetInt("PlayerCoin", totalCoin);
        PlayerPrefs.Save();

        Debug.Log($"Saved {coinEarned} coins. Total: {totalCoin}");
    }

    // Random 1 item gift và gán UI
    public void RandomItemGift() {
        if (freeItem.itemGift.Length != 0) {
            int ind = Random.Range(0, freeItem.itemGift.Length);
            iconSprite.sprite = freeItem.itemGift[ind].itemIcon;
            text_itemDes.text = freeItem.itemGift[ind].itemDescription;
        }
    }

    // Test: Trigger gift cho player
    public void TriggerGiftForPlayer() {
        if (player != null) {
            HandleGiftActivated();
        }
    }

    // Thêm coin cho player từ bên ngoài
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }
    }

    // Reset trạng thái player về mặc định
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }

    // Kiểm tra player còn sống không
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    // Lấy số coin của player
    public int GetPlayerCoin() {
        return player != null ? player.GetCoin() : 0;
    }

    // Kiểm tra player có gift không
    public bool DoesPlayerHaveGift() {
        return player != null ? player.HasGift() : false;
    }

    // Bắt buộc player chết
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

    // Hủy gift của player
    public void DeactivatePlayerGift() {
        if (player != null) {
            player.DeactivateGift();
        }
    }
    #endregion

    #region Game State Queries
    // Lấy trạng thái hiện tại của player
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    // Lấy vị trí hiện tại của player
    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }
    #endregion
}
