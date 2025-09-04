//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEditor;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class ControllerSceneZombie : MonoBehaviour {
//    public static ControllerSceneZombie instance;
//    public bool IsPlayerAlive { get; private set; } = true;
//    public GameObject winScene;
//    public GameObject joyStick;

//    public AnimationController anim;
//    public GameObject panelLoad;

//    private void Awake() {
//        //Time.timeScale = 0f;
//    }
//    // Start is called before the first frame update
//    void Start() {
//        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
//        instance = this;
//        winScene.SetActive(false);

//        if (SpawnZombie.instance != null) {
//            SpawnZombie.instance.ResetState();
//        }
//        //deadScene.SetActive(false);
//        PanelCountDown.instance.isCount = true;
//    }

//    // Update is called once per frame
//    void Update() {
//        if (IsPlayerAlive && winScene != null) {
//            if (SpawnZombie.instance.HasSpawned() && SpawnZombie.instance.GetRemainingCount() == 0) {
//                CameraFollow.instance.WinCam();
//                anim.SetDanceWinAnimation();
//                winScene.SetActive(true);
//                joyStick.SetActive(false);
//            }
//        }
//    }
//    public void LoadScene() {
//        Time.timeScale = 1f;
//        SceneManager.LoadScene(1);
//    }
//    public void LoadSceneMenu() {
//        Time.timeScale = 1f;
//        panelLoad.SetActive(true);
//        StartCoroutine(DelayLoadScene());
//    }
//    private IEnumerator DelayLoadScene() {
//        yield return new WaitForSeconds(3f);
//        SceneManager.LoadScene(0);
//    }
//    public void LoadSceneZombieCity() {
//        if (SpawnZombie.instance != null) {
//            SpawnZombie.instance.ResetState();
//        }
//        winScene.SetActive(false);
//        Time.timeScale = 1f;
//        SceneManager.LoadScene(2);
//    }
//    public void ExitGame() {
//#if UNITY_EDITOR
//        EditorApplication.isPlaying = false;
//#else
//        Application.Quit();
//#endif
//    }

//    public void PauseGame() {
//        Time.timeScale = 0f;
//    }
//    public void UnPause() {
//        Time.timeScale = 1f;
//    }


//    public void SetPlayerAlive(bool alive) {
//        IsPlayerAlive = alive;
//    }
//    public void SaveCoin(int coinEarned) {
//        // Lấy coin cũ từ PlayerPrefs (nếu chưa có thì mặc định = 0)
//        int oldCoin = PlayerPrefs.GetInt("PlayerCoin", 0);

//        // Cộng coin mới vào coin cũ
//        int totalCoin = oldCoin + coinEarned;

//        // Lưu lại
//        PlayerPrefs.SetInt("PlayerCoin", totalCoin);
//        PlayerPrefs.Save();
//    }
//    public void SaveWeapon() {
//        //PlayerPrefs.SetInt("WeaponData", ChooseWepon.instance.count);
//    }
//}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerSceneZombie : MonoBehaviour {
    public static ControllerSceneZombie instance;

    //[Header("Game State")]
    public bool IsPlayerAlive { get; private set; } = true;

    [Header("UI References")]
    public GameObject winScene;
    public GameObject joyStick;
    public GameObject panelLoad;

    [Header("Panel CountDown Settings")]
    public GameObject panelCountDown;
    public Canvas parentCanvas;
    private GameObject panelCountDownInstance;

    [Header("References")]
    public AnimationController anim;
    public PlayerSceneZombie player;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    void Start() {
        InitializeGame();
    }

    private void InitializeGame() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        instance = this;
        winScene.SetActive(false);

        if (SpawnZombie.instance != null) {
            SpawnZombie.instance.ResetState();
        }

        PanelCountDown.instance.isCount = true;
    }

    void Update() {
        CheckWinCondition();
    }

    private void CheckWinCondition() {
        if (IsPlayerAlive && winScene != null) {
            if (SpawnZombie.instance.HasSpawned() && SpawnZombie.instance.GetRemainingCount() == 0) {
                HandleWin();
            }
        }
    }

    #region Player Event Handlers - Called directly by PlayerSceneZombie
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
        SpawnZombie.instance?.NotifyCharacterDied(true);

        // Handle countdown panel
        HandlePanelCountDown();

        // Save coin
        SaveCoin(player.GetCoin());
        player.UpdateDeadSceneCoin(player.GetCoin().ToString());
    }

    public void HandleCoinChanged(int newCoinAmount) {
        Debug.Log($"Coin changed to: {newCoinAmount}");

        // Handle any coin-related logic
        CheckCoinMilestones(newCoinAmount);
    }

    private void CheckCoinMilestones(int coinAmount) {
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
        anim.SetDanceWinAnimation();
        winScene.SetActive(true);
        joyStick.SetActive(false);
    }
    #endregion

    #region Scene Management
    public void LoadScene() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void LoadSceneMenu() {
        Time.timeScale = 1f;
        panelLoad.SetActive(true);
        StartCoroutine(DelayLoadScene());
    }

    private IEnumerator DelayLoadScene() {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(0);
    }

    public void LoadSceneZombieCity() {
        if (SpawnZombie.instance != null) {
            SpawnZombie.instance.ResetState();
        }
        winScene.SetActive(false);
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

    // Method to add coins to player
    public void AddCoinsToPlayer(int amount) {
        if (player != null) {
            player.AddCoin(amount);
        }
    }

    // Method to add shields to player
    public void AddShieldsToPlayer(int amount) {
        if (player != null) {
            player.AddShield(amount);
        }
    }

    // Method to apply skill to player
    public void ApplySkillToPlayer(Skill skill) {
        if (player != null) {
            player.SetSkill(skill);
        }
    }

    // Method to show level up effect
    public void ShowPlayerLevelUp() {
        if (player != null) {
            player.ShowLevelUp();
        }
    }

    // Method to increase player speed
    public void IncreasePlayerSpeed(float percent) {
        if (player != null) {
            player.IncreaseSpeed(percent);
        }
    }

    // Method to increase player range
    public void IncreasePlayerRange(float percent) {
        if (player != null) {
            player.IncreaseRange(percent);
        }
    }
    #endregion

    #region Game State Queries
    public bool IsPlayerCurrentlyAlive() {
        return IsPlayerAlive && (player != null && !player.IsPlayerDead());
    }

    public int GetPlayerCoin() {
        return player != null ? player.GetCoin() : 0;
    }

    public int GetPlayerShieldCount() {
        return player != null ? player.GetShieldCount() : 0;
    }

    public bool IsPlayerShieldActive() {
        return player != null ? player.HasActiveShield() : false;
    }

    public PlayerState GetCurrentPlayerState() {
        return player != null ? player.GetPlayerState() : PlayerState.Die;
    }

    public Vector3 GetPlayerPosition() {
        return player != null ? player.transform.position : Vector3.zero;
    }

    public Skill GetPlayerActiveSkill() {
        return player != null ? player.GetActiveSkill() : null;
    }

    // Force player death (for testing or special scenarios)
    public void ForcePlayerDeath() {
        if (IsPlayerAlive && player != null) {
            // Create a dummy zombie for the death handler
            GameObject dummyZombie = new GameObject("DummyZombie");
            AIOfZombie zombieAI = dummyZombie.AddComponent<AIOfZombie>();
            HandlePlayerDeath(zombieAI);
            Destroy(dummyZombie);
        }
    }

    // Reset player state
    public void ResetPlayerState() {
        if (player != null) {
            player.SetDefault();
        }
    }
    #endregion
}