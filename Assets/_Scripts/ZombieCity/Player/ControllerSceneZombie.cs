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
    /// </summary>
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
    /// </summary>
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
    /// </summary>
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

        // Save coin
        SaveCoin(player.GetCoin());
        player.UpdateDeadSceneCoin(player.GetCoin().ToString());
    }

    /// <summary>
    /// Xử lý khi coin thay đổi
    /// </summary>
    /// <param name="newCoinAmount">Số coin mới</param>
    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");

        // Handle any coin-related logic
        CheckCoinMilestones(newCoinAmount);
    }

    /// <summary>
    /// Kiểm tra các mốc coin quan trọng
    /// </summary>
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
    /// </summary>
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
    /// </summary>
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
    /// </summary>
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    /// <summary>
    /// Load scene menu chính
    /// </summary>
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        panelLoad.SetActive(true);
        StartCoroutine(DelayLoadScene());
    }

    /// <summary>
    /// Coroutine delay load scene
    /// </summary>
    private IEnumerator DelayLoadScene() {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }

    /// <summary>
    /// Load scene zombie city
    /// </summary>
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
    /// </summary>
    public void ExitGame() {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Tạm dừng game
    /// </summary>
    public void PauseGame() {
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Tiếp tục game
    /// </summary>
    public void UnPause() {
        Time.timeScale = 1f;
    }
    #endregion

    #region Public API
    /// <summary>
    /// Thiết lập trạng thái sống/chết của player
    /// </summary>
    /// <param name="alive">Trạng thái sống</param>
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    /// <summary>
    /// Lưu coin vào PlayerPrefs
    /// </summary>
    /// <param name="coinEarned">Số coin kiếm được</param>
    public void SaveCoin(int coinEarned) {
        int oldCoin = PlayerPrefs.GetInt("PlayerCoin", 0);
        int totalCoin = oldCoin + coinEarned;
        PlayerPrefs.SetInt("PlayerCoin", totalCoin);
        PlayerPrefs.Save();

        Debug.Log($"Saved {coinEarned} coins. Total: {totalCoin}");
    }

    /// <summary>
    /// Lưu weapon (chưa implement)
    /// </summary>
    public void SaveWeapon() {
        // Implement weapon saving logic
    }

    /// <summary>
    /// Thêm coin cho player
    /// </summary>
    /// <param name="amount">Số lượng coin</param>
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }
    }

    /// <summary>
    /// Thêm shield cho player
    /// </summary>
    /// <param name="amount">Số lượng shield</param>
    public void AddShieldsToPlayer(int amount) {
        if (player != null) {
            player.AddShield(amount);
        }
    }

    /// <summary>
    /// Áp dụng skill cho player
    /// </summary>
    /// <param name="skill">Skill cần áp dụng</param>
    public void ApplySkillToPlayer(Skill skill) {
        if (player != null) {
            player.SetSkill(skill);
        }
    }

    /// <summary>
    /// Hiển thị hiệu ứng level up cho player
    /// </summary>
    public void ShowPlayerLevelUp() {
        if (player != null) {
            player.ShowLevelUp();
        }
    }

    /// <summary>
    /// Tăng tốc độ cho player
    /// </summary>
    /// <param name="percent">Phần trăm tăng</param>
    public void IncreasePlayerSpeed(float percent) {
        if (player != null) {
            player.IncreaseSpeed(percent);
        }
    }

    /// <summary>
    /// Tăng tầm đánh cho player
    /// </summary>
    /// <param name="percent">Phần trăm tăng</param>
    public void IncreasePlayerRange(float percent) {
        if (player != null) {
            player.IncreaseRange(percent);
        }
    }
    #endregion

    #region Game State Queries
    /// <summary>
    /// Kiểm tra player có đang sống không
    /// </summary>
    /// <returns>True nếu player sống</returns>
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    /// <summary>
    /// Lấy số coin của player
    /// </summary>
    /// <returns>Số coin hiện tại</returns>
    public int GetPlayerCoin() {
        return player != null ? player.GetCoin() : 0;
    }

    /// <summary>
    /// Lấy số shield của player
    /// </summary>
    /// <returns>Số shield hiện tại</returns>
    public int GetPlayerShieldCount() {
        return player != null ? player.GetShieldCount() : 0;
    }

    /// <summary>
    /// Kiểm tra shield có đang active không
    /// </summary>
    /// <returns>True nếu shield active</returns>
    public bool IsPlayerShieldActive() {
        return player != null ? player.HasActiveShield() : false;
    }

    /// <summary>
    /// Lấy trạng thái hiện tại của player
    /// </summary>
    /// <returns>PlayerState hiện tại</returns>
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    /// <summary>
    /// Lấy vị trí của player
    /// </summary>
    /// <returns>Vector3 position</returns>
    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }

    /// <summary>
    /// Lấy skill đang active của player
    /// </summary>
    /// <returns>Skill hiện tại</returns>
    public Skill GetPlayerActiveSkill() {
        return player != null ? player.GetActiveSkill() : null;
    }

    /// <summary>
    /// Ép player chết (dùng cho testing hoặc scenario đặc biệt)
    /// </summary>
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
    /// </summary>
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }
    #endregion
}