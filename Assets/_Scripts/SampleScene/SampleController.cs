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

    [Header("----------Level Management----------")]
    public bool autoAdvanceLevel = true;                    // Tự động tăng level khi thắng
    public float levelUpDelay = 1f;                         // Delay trước khi tăng level
    private int int_currentLevel;                           // Level hiện tại
    private bool hasWon = false;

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
    }
    #endregion

    #region Initialization
    // Khởi tạo game (set skin, tắt deadScene, bật countDown)
    private void InitializeGame() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlayMusic(SoundData.SoundName.Music_Main);
        }
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        obj_deadScene.SetActive(false);

        if (PanelCountDown.instance != null) {
            PanelCountDown.instance.isCount = true;
        }
    }

    // Đồng bộ level hiện tại với DataManager và LevelManager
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
    // Kiểm tra điều kiện thắng
    private void CheckWinCondition() {
        // guard checks để tránh null ref và tránh gọi nhiều lần
        if (hasWon || !IsPlayerAlive || obj_winScene == null || spawnEnemy == null) return;

        if (spawnEnemy.GetRemainingCount() == 1) {
            hasWon = true;   // chặn các lần gọi tiếp theo
            HandleWin();
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameWin);
        }
    }


    // Xử lý khi người chơi thắng
    private void HandleWin() {
        if (hasWon == false) hasWon = true; // thêm guard an toàn
        IsPlayerAlive = false;              // nếu muốn chặn việc xử lý "còn sống" nữa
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

    //  Xử lý tăng level với delay    
    private IEnumerator HandleLevelAdvancement() {
        yield return new WaitForSeconds(levelUpDelay);

        AdvanceLevel();
    }


    //  Tăng level lên 1    
    public void AdvanceLevel() {
        // Tăng level trong LevelManager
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
    // Xử lý khi người chơi chết
    public void HandlePlayerDeath() {
        if (!IsPlayerAlive) return;

        Debug.Log("Player died - handling death logic in SampleController");

        SetPlayerAlive(false);

        // Phát âm thanh thua game
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.CharacterDie);
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameFail);
        }

        if (player != null) {
            player.ExecuteDeath();
            player.SetUIElements(false);

            int remainingCount = SampleController.instance.spawnEnemy?.GetRemainingCount() ?? 0;
            player.UpdateRankText("#" + (remainingCount + 1));

            //  Sử dụng DataManager thay vì PlayerPrefs
            //int currentCoin = DataManager.Ins != null ? DataManager.Ins.GetCoin() : 0;
            player.UpdateDeadSceneCoin(player.GetCoin().ToString());
            //player.UpdateDeadSceneCoin(currentCoin.ToString());
        }

        SampleController.instance.spawnEnemy?.NotifyCharacterDied(true);

        HandlePanelCountDown();

        //  Lưu coin thông qua DataManager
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

    // Load scene Zombie City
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

    // Dừng game
    public void PauseGame() {
        Time.timeScale = 0f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Bỏ dừng game
    public void UnPause() {
        Time.timeScale = 1f;
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }
    #endregion

    #region Public API
    // Set trạng thái sống/chết cho player
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    //  Lưu coin thông qua DataManager thay vì PlayerPrefs
    public void SaveCoin(int coinEarned) {
        if (DataManager.Ins == null) {
            Debug.LogError("DataManager chưa được khởi tạo!");
            return;
        }

        int oldCoin = DataManager.Ins.GetCoin();

        // Cập nhật coin trong DataManager (sẽ tự động save)
        DataManager.Ins.UpdateCoin(coinEarned);

        int totalCoin = DataManager.Ins.GetCoin();
        Debug.Log($"Saved {coinEarned} coins. Old: {oldCoin}, Total: {totalCoin}");
    }

    // Random 1 item gift và gán UI
    public void RandomItemGift() {
        if (freeItem.itemGift.Length != 0) {
            int ind = Random.Range(0, freeItem.itemGift.Length);
            iconSprite.sprite = freeItem.itemGift[ind].itemIcon;
            text_itemDes.text = freeItem.itemGift[ind].itemDescription;
        }
    }

    //  Trigger gift cho player
    public void TriggerGiftForPlayer() {
        if (player != null) {
            HandleGiftActivated();
        }
    }

    //  Thêm coin cho player thông qua DataManager
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }

        // Cập nhật coin trong DataManager
        if (DataManager.Ins != null) {
            DataManager.Ins.UpdateCoin(amount);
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

    //  Lấy số coin từ DataManager thay vì player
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

    //  Đồng bộ coin giữa player và DataManager
    public void SyncPlayerCoinWithDataManager() {
        if (DataManager.Ins != null && player != null) {
            int savedCoin = DataManager.Ins.GetCoin();
            player.SetCoin(savedCoin); // Giả sử player có method SetCoin
            Debug.Log($"Đồng bộ coin: {savedCoin}");
        }
    }

    //  Set coin trực tiếp (dùng cho testing hoặc reward system)
    public void SetTotalCoin(int amount) {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetCoin(amount);
        }
        if (player != null) {
            player.SetCoin(amount);
        }
    }

    //  Chi tiêu coin
    public bool SpendCoin(int amount) {
        if (DataManager.Ins != null) {
            bool success = DataManager.Ins.SpendCoin(amount);
            if (success && player != null) {
                // Cập nhật coin trong player nếu chi tiêu thành công
                player.SetCoin(DataManager.Ins.GetCoin());
            }
            return success;
        }
        return false;
    }

    //  Lấy level hiện tại    
    public int GetCurrentLevel() {
        return int_currentLevel;
    }


    //  Set level trực tiếp (dùng cho testing)    
    public void SetLevel(int level) {
        if (LevelManager.instance != null) {
            LevelManager.instance.SetLevel(level);
            int_currentLevel = level;
        }
    }


    //  Reset level về 1    
    public void ResetLevel() {
        if (LevelManager.instance != null) {
            LevelManager.instance.ResetLevel();
            int_currentLevel = 1;
        }
    }


    //  Tăng level thủ công (không cần thắng)    
    public void ForceAdvanceLevel() {
        AdvanceLevel();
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