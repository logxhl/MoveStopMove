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

    public TextMeshProUGUI coinText;          // Text hiển thị coin

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
        player.Init();
    }
    void Start() {
        InitializeGame();
        UpdateCoinTextFromDataManager();
    }
    private void InitializeGame() {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlayMusic(SoundData.SoundName.Music_Main);
        }
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        instance = this;
        winScene.SetActive(false);

        if (spawnZombie != null) {
            spawnZombie.ResetState();
        }
        if (PanelCountDown.instance != null)
            PanelCountDown.instance.isCount = true;
    }
    // Cập nhật coinText từ DataManager
    public void UpdateCoinTextFromDataManager() {
        if (coinText != null && DataManager.Ins != null) {
            coinText.text = DataManager.Ins.GetCoin().ToString();
        }
    }

    void Update() {
        if (player != null) player.HandleUpdate();
        CheckWinCondition();
    }

    // Kiểm tra điều kiện chiến thắng    
    private void CheckWinCondition() {
        if (IsPlayerAlive && winScene != null) {
            if (spawnZombie != null &&
                spawnZombie.HasSpawned() &&
                spawnZombie.GetRemainingCount() == 0) {
                HandleWin();
                AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameWin);
            }
        }
    }

    #region Player Event Handlers - Called directly by PlayerSceneZombie    
    // Xử lý khi player bị zombie tấn công    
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

    // Xử lý khi player chết
    private void HandlePlayerDeath(AIOfZombie zombie) {
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.CharacterDie);
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.GameFail);

        }
        Debug.Log("Player Dead - handling death logic");
        SetPlayerAlive(false);
        zombie.SwitchState(ZombieState.Victory);
        player.ExecuteDeath();
        player.SetUIElements(false);
        spawnZombie?.NotifyCharacterDied(true);
        HandlePanelCountDown();
        // Lưu coin thông qua DataManager
        SaveCoin(player.GetCoin());
        player.UpdateDeadSceneCoin(player.GetCoin().ToString());
    }

    // Xử lý khi coin thay đổi
    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");

        // Handle any coin-related logic
        CheckCoinMilestones(newCoinAmount);
        UpdateCoinTextFromDataManager();
    }

    // Kiểm tra các mốc coin quan trọng

    private void CheckCoinMilestones(int coinAmount) {
        if (coinAmount >= 100 && coinAmount % 100 == 0) {
            Debug.Log("Coin milestone reached: " + coinAmount);
            // Could trigger special effects or bonuses
        }
    }
    #endregion

    #region Death Handling

    // Xử lý hiển thị panel countdown khi chết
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

    // Xử lý khi player chiến thắng
    private void HandleWin() {
        Debug.Log("Player won!");

        CameraFollow.instance.WinCam();
        anim.SetDanceWinAnimation();
        winScene.SetActive(true);
        joyStick.SetActive(false);
    }
    #endregion

    #region Scene Management

    // Load scene game chính
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Load scene menu chính
    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        panelLoad.SetActive(true);
        StartCoroutine(DelayLoadScene());
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_StopMusic(SoundData.SoundName.Button_Click);
        }
    }

    // Coroutine delay load scene
    private IEnumerator DelayLoadScene() {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(0);
    }

    // Load scene zombie city
    public void LoadSceneZombieCity() {
        if (spawnZombie != null) {
            spawnZombie.ResetState();
        }
        winScene.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
        if (AudioManager.Ins != null) {
            AudioManager.Ins.PlaySound_ButtonClick();
        }
    }

    // Thoát game
    public void ExitGame() {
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

    // Thiết lập trạng thái sống/chết của player
    public void SetPlayerAlive(bool alive) {
        IsPlayerAlive = alive;
    }

    // Lưu coin thông qua DataManager thay vì PlayerPrefs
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

    // Lưu weapon (chưa implement)
    public void SaveWeapon() {
        // Implement weapon saving logic
    }

    // Thêm coin cho player thông qua DataManager
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }

        // Cập nhật coin trong DataManager
        if (DataManager.Ins != null) {
            DataManager.Ins.UpdateCoin(amount);
        }
    }

    // Thêm shield cho player
    public void AddShieldsToPlayer(int amount) {
        if (player != null) {
            player.AddShield(amount);
        }
    }

    // Áp dụng skill cho player
    public void ApplySkillToPlayer(Skill skill) {
        if (player != null) {
            player.SetSkill(skill);
        }
    }

    // Hiển thị hiệu ứng level up cho player
    public void ShowPlayerLevelUp() {
        if (player != null) {
            player.ShowLevelUp();
        }
    }

    // Tăng tốc độ cho player
    public void IncreasePlayerSpeed(float percent) {
        if (player != null) {
            player.IncreaseSpeed(percent);
        }
    }

    // Tăng tầm đánh cho player
    public void IncreasePlayerRange(float percent) {
        if (player != null) {
            player.IncreaseRange(percent);
        }
    }

    // Set coin trực tiếp (dùng cho testing hoặc reward system)
    public void SetTotalCoin(int amount) {
        if (DataManager.Ins != null) {
            DataManager.Ins.SetCoin(amount);
        }
        if (player != null) {
            player.SetCoin(amount);
        }
    }

    // Chi tiêu coin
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


    // Đồng bộ coin giữa player và DataManager
    public void SyncPlayerCoinWithDataManager() {
        if (DataManager.Ins != null && player != null) {
            int savedCoin = DataManager.Ins.GetCoin();
            player.SetCoin(savedCoin);
            Debug.Log($"Đồng bộ coin trong zombie scene: {savedCoin}");
        }
    }
    #endregion

    #region Game State Queries

    // Kiểm tra player có đang sống không
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    // Lấy số coin từ DataManager thay vì từ player
    public int GetPlayerCoin() {
        if (DataManager.Ins != null) {
            return DataManager.Ins.GetCoin();
        }
        return player != null ? player.GetCoin() : 0;
    }

    // Lấy số shield của player
    public int GetPlayerShieldCount() {
        return player != null ? player.GetShieldCount() : 0;
    }


    // Kiểm tra shield có đang active không
    public bool IsPlayerShieldActive() {
        return player != null ? player.HasActiveShield() : false;
    }

    // Lấy trạng thái hiện tại của player
    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    // Lấy vị trí của player
    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }

    // Lấy skill đang active của player
    public Skill GetPlayerActiveSkill() {
        return player != null ? player.GetActiveSkill() : null;
    }

    // Ép player chết (dùng cho testing hoặc scenario đặc biệt)
    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            // Create a dummy zombie for the death handler
            GameObject dummyZombie = new GameObject("DummyZombie");
            AIOfZombie zombieAI = dummyZombie.AddComponent<AIOfZombie>();
            HandlePlayerDeath(zombieAI);
            Destroy(dummyZombie);
        }
    }

    // Reset trạng thái player
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }
    #endregion
}