using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerSceneZombie : MonoBehaviour {
    public static ControllerSceneZombie instance;

    // ============ GAME STATE ============
    public bool IsPlayerAlive { get; private set; } = true;

    // ============ UI REFERENCES ============
    [Header("-----------UI References-----------")]
    public GameObject winScene;                // Panel win scene
    public GameObject joyStick;                // Joystick controller
    public GameObject panelLoad;               // Panel loading

    [Header("-----------Panel CountDown Settings-----------")]
    public GameObject panelCountDown;          // Prefab panel countdown
    public Canvas parentCanvas;                // Canvas parent để spawn panel
    private GameObject panelCountDownInstance; // Instance của panel countdown

    // ============ REFERENCES ============
    [Header("-----------References-----------")]
    public AnimationController anim;           // Controller animation

    // ============ OBJECT INSTANCES ============
    [Header("------------ObjectInstance-----------")]
    public PlayerSceneZombie player;           // Player controller
    public SpawnZombie spawnZombie;            // Spawn zombie controller

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
        player.Init();
    }
    void Start() {
        InitializeGame();
    }
    private void InitializeGame() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        instance = this;
        winScene.SetActive(false);

        if (spawnZombie != null) {
            spawnZombie.ResetState();
        }
        if (PanelCountDown.instance != null)
            PanelCountDown.instance.isCount = true;
    }

    void Update() {
        CheckWinCondition();
    }

    /// <summary>
    /// Kiểm tra điều kiện chiến thắng
    
    private void CheckWinCondition() {
        if (IsPlayerAlive && winScene != null) {
            if (spawnZombie != null &&
                spawnZombie.HasSpawned() &&
                spawnZombie.GetRemainingCount() == 0) {
                HandleWin();
            }
        }
    }

    #region Player Event Handlers - Called directly by PlayerSceneZombie
    /// <summary>
    /// Xử lý khi player bị zombie tấn công
    
    /// <param name="zombie">Zombie tấn công</param>
    public void HandlePlayerHitByZombie(AIOfZombie zombie) {
        if (!IsPlayerAlive || player == null) return;

        Debug.Log("Player hit by zombie - handling in ControllerSceneZombie");

        // Kiểm tra shield active trước
        if (player.HasActiveShield()) {
            Debug.Log("Player đang có shield active, không chết");
            return;
        }

        // Kiểm tra có shield để sử dụng không
        if (player.CanUseShield()) {
            Debug.Log("Shield = " + player.GetShieldCount());
            player.UseShield();
            Debug.Log("Shield được kích hoạt để chặn zombie");
            return;
        }

        // Player chết
        HandlePlayerDeath(zombie);
    }

    /// <summary>
    /// Xử lý khi player chết
    
    /// <param name="zombie">Zombie gây ra cái chết</param>
    private void HandlePlayerDeath(AIOfZombie zombie) {
        Debug.Log("Player Dead - handling death logic");

        // Set game state
        SetPlayerAlive(false);

        // Báo cho zombie thắng
        zombie.SwitchState(ZombieState.Victory);

        // Handle SFX
        SFXManager.Instance.DeadSFX();
        SFXManager.Instance.LoseSFX();

        // Tell player to execute death sequence
        player.ExecuteDeath();
        player.SetUIElements(false);

        // Handle spawn zombie notification
        spawnZombie?.NotifyCharacterDied(true);

        // Handle countdown panel
        HandlePanelCountDown();

        // SỬA: Lưu coin thông qua DataManager
        SaveCoin(player.GetCoin());

        player.UpdateDeadSceneCoin(player.GetCoin().ToString());
    }

    /// <summary>
    /// Xử lý khi coin thay đổi
    
    /// <param name="newCoinAmount">Số coin mới</param>
    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");

        // Handle any coin-related logic
        CheckCoinMilestones(newCoinAmount);
    }

    /// <summary>
    /// Kiểm tra các mốc coin quan trọng
    
    /// <param name="coinAmount">Số coin hiện tại</param>
    private void CheckCoinMilestones(int coinAmount) {
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
            // Could trigger special effects or bonuses
        }
    }
    #endregion

    #region Death Handling
    /// <summary>
    /// Xử lý hiển thị panel countdown khi chết
    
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
    /// <summary>
    /// Xử lý khi player chiến thắng
    
    private void HandleWin() {
        Debug.Log("Player won!");

        CameraFollow.instance.WinCam();
        anim.SetDanceWinAnimation();
        winScene.SetActive(true);
        joyStick.SetActive(false);
    }
    #endregion

    #region Scene Management
    /// <summary>
    /// Load scene game chính
    
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    /// <summary>
    /// Load scene menu chính
    
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        panelLoad.SetActive(true);
        StartCoroutine(DelayLoadScene());
    }

    /// <summary>
    /// Coroutine delay load scene
    
    private IEnumerator DelayLoadScene() {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }

    /// <summary>
    /// Load scene zombie city
    
    public void LoadSceneZombieCity() {
        if (spawnZombie != null) {
            spawnZombie.ResetState();
        }
        winScene.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    /// <summary>
    /// Thoát game
    
    public void ExitGame() {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Tạm dừng game
    
    public void PauseGame() {
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Tiếp tục game
    
    public void UnPause() {
        Time.timeScale = 1f;
    }
    #endregion

    #region Public API
    /// <summary>
    /// Thiết lập trạng thái sống/chết của player
    
    /// <param name="alive">Trạng thái sống</param>
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    /// <summary>
    /// SỬA: Lưu coin thông qua DataManager thay vì PlayerPrefs
    
    /// <param name="coinEarned">Số coin kiếm được</param>
    public void SaveCoin(int coinEarned) {
        if (DataManager.Ins == null) {
            Debug.LogError("DataManager không khả dụng!");
            return;
        }

        int oldCoin = DataManager.Ins.GetCoin();

        // Cập nhật coin trong DataManager (sẽ tự động save)
        DataManager.Ins.UpdateCoin(coinEarned);

        int totalCoin = DataManager.Ins.GetCoin();
        Debug.Log($"Saved {coinEarned} coins. Old: {oldCoin}, Total: {totalCoin}");
    }

    /// <summary>
    /// Lưu weapon (chưa implement)
    
    public void SaveWeapon() {
        // Implement weapon saving logic
    }

    /// <summary>
    /// SỬA: Thêm coin cho player thông qua DataManager
    
    /// <param name="amount">Số lượng coin</param>
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }

        // Cập nhật coin trong DataManager
        if (DataManager.Ins != null) {
            DataManager.Ins.UpdateCoin(amount);
        }
    }

    /// <summary>
    /// Thêm shield cho player
    
    /// <param name="amount">Số lượng shield</param>
    public void AddShieldsToPlayer(int amount) {
        if (player != null) {
            player.AddShield(amount);
        }
    }

    /// <summary>
    /// Áp dụng skill cho player
    
    /// <param name="skill">Skill cần áp dụng</param>
    public void ApplySkillToPlayer(Skill skill) {
        if (player != null) {
            player.SetSkill(skill);
        }
    }

    /// <summary>
    /// Hiển thị hiệu ứng level up cho player
    
    public void ShowPlayerLevelUp() {
        if (player != null) {
            player.ShowLevelUp();
        }
    }

    /// <summary>
    /// Tăng tốc độ cho player
    
    /// <param name="percent">Phần trăm tăng</param>
    public void IncreasePlayerSpeed(float percent) {
        if (player != null) {
            player.IncreaseSpeed(percent);
        }
    }

    /// <summary>
    /// Tăng tầm đánh cho player
    
    /// <param name="percent">Phần trăm tăng</param>
    public void IncreasePlayerRange(float percent) {
        if (player != null) {
            player.IncreaseRange(percent);
        }
    }

    /// <summary>
    /// THÊM MỚI: Set coin trực tiếp (dùng cho testing hoặc reward system)
    
    /// <param name="amount">Số coin cần set</param>
    public void SetTotalCoin(int amount) {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetCoin(amount);
        }
        if (player != null) {
            player.SetCoin(amount);
        }
    }

    /// <summary>
    /// THÊM MỚI: Chi tiêu coin
    
    /// <param name="amount">Số coin cần chi tiêu</param>
    /// <returns>True nếu chi tiêu thành công</returns>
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

    /// <summary>
    /// THÊM MỚI: Đồng bộ coin giữa player và DataManager
    
    public void SyncPlayerCoinWithDataManager() {
        if (DataManager.Ins != null && player != null) {
            int savedCoin = DataManager.Ins.GetCoin();
            player.SetCoin(savedCoin);
            Debug.Log($"Đồng bộ coin trong zombie scene: {savedCoin}");
        }
    }
    #endregion

    #region Game State Queries
    /// <summary>
    /// Kiểm tra player có đang sống không
    
    /// <returns>True nếu player sống</returns>
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    /// <summary>
    /// SỬA: Lấy số coin từ DataManager thay vì từ player
    
    /// <returns>Số coin hiện tại</returns>
    public int GetPlayerCoin() {
        if (DataManager.Ins != null) {
            return DataManager.Ins.GetCoin();
        }
        return player != null ? player.GetCoin() : 0;
    }

    /// <summary>
    /// Lấy số shield của player
    
    /// <returns>Số shield hiện tại</returns>
    public int GetPlayerShieldCount() {
        return player != null ? player.GetShieldCount() : 0;
    }

    /// <summary>
    /// Kiểm tra shield có đang active không
    
    /// <returns>True nếu shield active</returns>
    public bool IsPlayerShieldActive() {
        return player != null ? player.HasActiveShield() : false;
    }

    /// <summary>
    /// Lấy trạng thái hiện tại của player
    
    /// <returns>PlayerState hiện tại</returns>
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    /// <summary>
    /// Lấy vị trí của player
    
    /// <returns>Vector3 position</returns>
    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }

    /// <summary>
    /// Lấy skill đang active của player
    
    /// <returns>Skill hiện tại</returns>
    public Skill GetPlayerActiveSkill() {
        return player != null ? player.GetActiveSkill() : null;
    }

    /// <summary>
    /// Ép player chết (dùng cho testing hoặc scenario đặc biệt)
    
    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            // Create a dummy zombie for the death handler
            GameObject dummyZombie = new GameObject("DummyZombie");
            AIOfZombie zombieAI = dummyZombie.AddComponent<AIOfZombie>();
            HandlePlayerDeath(zombieAI);
            Destroy(dummyZombie);
        }
    }

    /// <summary>
    /// Reset trạng thái player
    
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }
    #endregion
}