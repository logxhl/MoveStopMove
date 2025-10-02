using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;
using System.Collections;

public class PlayerSceneZombie : MonoBehaviour {
    [Header("------------References------------")]
    public AnimationController animationController;      // Controller animation của player
    public JoystickController joystick;                  // Joystick điều khiển
    public WeaponAttack weaponAttack;                    // Tấn công vũ khí
    public WeaponProjectile projectile;                  // Projectile của vũ khí

    [Header("------------UI References------------")]
    public GameObject fixedJoyStick;                     // UI Joystick
    public GameObject topUI;                             // UI top
    public TextMeshProUGUI textRank;                     // Hiển thị rank
    public TextMeshProUGUI coinText;                     // Hiển thị coin
    public TextMeshProUGUI textNamePlayer;           // Text hiển thị tên player
    public TextMeshProUGUI coinDeadScene;                // Hiển thị coin trong DeadScene
    public TextMeshProUGUI levelUp;                      // Text level up
    public ParticleSystem particleUpScale;               // Particle khi up scale

    [Header("------------Data------------")]
    public WeaponTableObject weaponData;                 // Dữ liệu weapon
    public ListWeapon listWeapon;                        // Danh sách weapon
    public PantTableObject listPant;                     // Danh sách pant
    public GameObject currentWeapon;                     // Vũ khí hiện tại
    public GameObject currentPant;                       // Quần hiện tại

    [Header("------------Shield Settings------------")]
    public GameObject shieldShpere;                      // Hiệu ứng shield
    public float shieldDuration = 3f;                    // Thời gian shield
    public int shieldCount = 0;                          // Số lần shield
    public bool isShieldActive = false;                  // Trạng thái shield

    [Header("------------Settings------------")]
    public float moveSpeed = 5f;                         // Tốc độ di chuyển
    public float currentSpeed;                           // Tốc độ hiện tại

    // ============ PRIVATE VARIABLES ============
    private Rigidbody rigid;                             // Rigidbody của player
    private PlayerState playerState;                     // Trạng thái player
    private Vector2 dir;                                 // Hướng di chuyển
    private Vector3 move;                                // Vector di chuyển
    private int coin = 0;                                // Coin hiện tại
    public int countUpCoin = 0;                          // Đếm coin để up scale
    private Skill activeSkill;                           // Skill đang kích hoạt
    private bool isDeadPlayer = false;                   // Trạng thái chết

    [Header("Floating Text Settings")]
    public GameObject floatingTextPrefab;   // Kéo prefab canvas +1 vào đây
    public Vector3 offset = new Vector3(0, 2f, 0); // Vị trí trên đầu player

    #region Unity Lifecycle
    // Khởi tạo player
    // ============ THÊM VÀO PLAYERSCENEZOMBIE ============

    public void Init() {
        rigid = GetComponent<Rigidbody>();

        // Set tên player từ DataManager
        if (textNamePlayer != null && DataManager.Ins != null && DataManager.Ins.isLoaded) {
            textNamePlayer.text = DataManager.Ins.GetPlayerName();
        }

        // Load shield data từ DataManager
        InitializeShieldFromSave();

        // Load speed data từ DataManager
        InitializeSpeedFromSave();

        // Load range data từ DataManager - THÊM MỚI
        InitializeRangeFromSave();
    }
    // 2. THÊM METHOD MỚI - Load range từ DataManager
    public void InitializeRangeFromSave() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            float savedRange = DataManager.Ins.GetCurrentRange() - 3;
            weaponAttack.SetAttackRadius(savedRange);

            // Cập nhật circle around player
            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.radius = savedRange + 3;
                circle.DrawCircle();
            }

            Debug.Log($"Initialized range from save: {savedRange}");
        }
    }
    public void InitializeSpeedFromSave() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            moveSpeed = DataManager.Ins.GetCurrentSpeed();
            Debug.Log($"Initialized speed from save: {moveSpeed}");
        }
    }

    // 2. THÊM METHOD MỚI - Load shield từ DataManager
    public void InitializeShieldFromSave() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            shieldCount = DataManager.Ins.GetShieldCount();
            Debug.Log($"Initialized shield count from save: {shieldCount}");
        }
    }

    private void Start() {
        currentSpeed = moveSpeed;
        shieldShpere.SetActive(false);
    }

    public void HandleUpdate() {
        if (isDeadPlayer) return; // Không xử lý gì khi đã chết

        ChangeWeapon();
        HandleMovement();
    }
    #endregion

    #region Movement
    // Xử lý di chuyển player
    private void HandleMovement() {
        dir = joystick.inputDir;
        move = new Vector3(dir.x, 0, dir.y);

        if (move.sqrMagnitude > 1e-6f)
            if (!animationController.IsPlayingUnStopAnimation)
                animationController.OnSpecialAnimationEnd();

        if (!animationController.IsPlayingSpecialAnimation && !animationController.IsPlayingUnStopAnimation) {
            transform.Translate(move.normalized * moveSpeed * Time.deltaTime, Space.World);

            if (move.sqrMagnitude > 1e-6f) {
                playerState = PlayerState.Run;
                transform.forward = move.normalized;
                animationController.SetRunAnimation();
                weaponAttack.SetCanAttack(false);
            }
            else {
                playerState = PlayerState.Idle;
                animationController.SetIdleAnimation();
                weaponAttack.SetCanAttack(true);
            }
        }
    }
    #endregion

    #region Trigger Events - Chỉ thông báo cho Controller
    // Khi va chạm với zombie
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Bot")) {
            AIOfZombie zombie = other.GetComponent<AIOfZombie>();
            if (zombie != null && ControllerSceneZombie.instance != null) {
                ControllerSceneZombie.instance.HandlePlayerHitByZombie(zombie);
            }
        }
    }
    #endregion

    #region Public Methods for Controller
    // Xử lý khi player chết
    public void ExecuteDeath() {
        if (isDeadPlayer) return;

        isDeadPlayer = true;
        playerState = PlayerState.Die;

        // TẮT HẾT COMBAT TRƯỚC KHI CHẾT
        weaponAttack.SetDead(true);           // Tắt attack
        weaponAttack.SetCanAttack(false);     // Tắt canAttack
        weaponAttack.SetCanHighlight(false);  // Tắt highlight

        animationController.SetDeadAnimation();

        Invoke(nameof(SetDeactiveGameObj), 2);
    }

    // Bật/tắt UI
    public void SetUIElements(bool active) {
        fixedJoyStick.SetActive(active);
        topUI.SetActive(active);
    }

    // Cập nhật rank text
    public void UpdateRankText(string rank) {
        if (textRank != null)
            textRank.text = rank;
    }

    // Cập nhật coin trong DeadScene
    public void UpdateDeadSceneCoin(string coinAmount) {
        coinDeadScene.text = coinAmount;
    }

    // Kiểm tra có thể dùng shield không
    public bool CanUseShield() {
        return !isShieldActive && shieldCount > 0;
    }

    // Kiểm tra shield có đang hoạt động không
    public bool HasActiveShield() {
        return isShieldActive;
    }

    // Dùng shield
    public void UseShield() {
        if (CanUseShield()) {
            // Sử dụng DataManager để trừ shield - THAY ĐỔI
            if (DataManager.Ins != null && DataManager.Ins.UseShield()) {
                shieldCount = DataManager.Ins.GetShieldCount(); // Sync local count
                StartCoroutine(ActivateShield());
            }
        }
    }
    public void SyncShieldWithDataManager() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            DataManager.Ins.SetShieldCount(shieldCount);
        }
    }

    // Lấy trạng thái player
    public PlayerState GetPlayerState() {
        return playerState;
    }

    // Kiểm tra player đã chết chưa
    public bool IsPlayerDead() {
        return isDeadPlayer;
    }
    #endregion

    #region Shield System
    // Kích hoạt shield
    private IEnumerator ActivateShield() {
        shieldCount--;
        isShieldActive = true;
        shieldShpere.SetActive(true);

        Debug.Log("Shield activated! Remaining shields: " + shieldCount);

        yield return new WaitForSeconds(shieldDuration);

        shieldShpere.SetActive(false);
        isShieldActive = false;

        Debug.Log("Shield deactivated!");
    }

    public void AddShield(int amount) {
        shieldCount += amount;

        // Sync với DataManager - THÊM MỚI
        if (DataManager.Ins != null) {
            DataManager.Ins.SetShieldCount(shieldCount);
        }

        Debug.Log("Shield added! Total shields: " + shieldCount);
    }

    // Lấy số shield hiện tại
    public int GetShieldCount() {
        return shieldCount;
    }
    #endregion

    #region Coin System
    // Thêm coin
    public void AddCoin(int amount) {
        ShowKillText();
        coin += amount;
        coinText.text = coin.ToString();
        countUpCoin++;

        if (ControllerSceneZombie.instance != null) {
            ControllerSceneZombie.instance.HandleCoinChanged(coin);
        }
    }

    // Lấy số coin
    public int GetCoin() {
        return coin;
    }

    // Set coin trực tiếp
    public void SetCoin(int coinSet) {
        this.coin = coinSet;
    }
    #endregion

    #region Skill System
    // Set skill cho player
    public void SetSkill(Skill skill) {
        activeSkill = skill;
        if (skill.skillSpecial) {
            switch (skill.skillType) {
                case SkillType.DoubleThrow:
                    Debug.Log("Double Throw actived: " + skill.skillName);
                    weaponAttack.EnableDoubleThrow(true);
                    break;
                case SkillType.Triple:
                    Debug.Log("Triple Spread actived: " + skill.skillName);
                    weaponAttack.EnableTripleSpread(true);
                    break;
                case SkillType.UpScale:
                    Debug.Log("Skill UpScale");
                    SkillUpScale();
                    break;
                case SkillType.MoveFaster:
                    Debug.Log("Skill MoveFaster");
                    SkillMoveFaster();
                    break;
                default:
                    Debug.Log("Unknown special skill: " + skill.skillName);
                    break;
            }
        }
    }

    // Skill tăng kích thước
    public void SkillUpScale() {
        transform.localScale += new Vector3(0.4f, 0.4f, 0.4f);
        weaponAttack.SetAttackRadius(10f);
        CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
        if (circle != null) {
            circle.radius = 9f;
            circle.DrawCircle();
        }
    }

    // Skill tăng tốc độ di chuyển
    public void SkillMoveFaster() {
        moveSpeed = 7f;
    }

    // Tăng tốc độ theo %
    // 3. CẬP NHẬT METHOD INCREASESPEED (Thay thế method hiện tại)
    public void IncreaseSpeed(float percent) {
        // Không tính toán trực tiếp nữa, lấy từ DataManager
        if (DataManager.Ins != null) {
            moveSpeed = DataManager.Ins.GetCurrentSpeed();
        }
        else {
            // Fallback nếu DataManager chưa sẵn sàng
            moveSpeed += moveSpeed * percent;
        }
    }
    // 4. THÊM METHOD MỚI - Set speed trực tiếp từ DataManager
    public void SetSpeedFromDataManager() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            moveSpeed = DataManager.Ins.GetCurrentSpeed();
            Debug.Log($"Speed set from DataManager: {moveSpeed}");
        }
    }

    // 5. THÊM METHOD MỚI - Sync speed với DataManager
    public void SyncSpeedWithDataManager() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            // Lưu base speed hiện tại
            DataManager.Ins.SetBaseSpeed(moveSpeed);
        }
    }

    // Thay thế method IncreaseRange() trong PlayerSceneZombie

    public void IncreaseRange(float percent) {
        // KHÔNG tăng range level ở đây nữa, chỉ áp dụng range từ DataManager
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            // Lấy range hiện tại từ DataManager (đã được tăng ở RangeShopManager)
            float newRange = DataManager.Ins.GetCurrentRange() - 3;
            weaponAttack.SetAttackRadius(newRange);

            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.SetRadius(newRange); // Dùng SetRadius thay vì trực tiếp gán
            }

            // Tăng camera lên
            if (CameraFollow.instance != null) {
                CameraFollow.instance.ShiftUp(3f);
            }
        }
        else {
            // Fallback nếu DataManager chưa sẵn sàng (giữ logic cũ)
            float currentRange = weaponAttack.GetAttackRadius();
            currentRange += currentRange * percent;
            weaponAttack.SetAttackRadius(currentRange);

            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.SetRadius(currentRange);
            }

            if (CameraFollow.instance != null) {
                CameraFollow.instance.ShiftUp(3f);
            }
        }
    }

    // Lấy skill đang hoạt động
    public Skill GetActiveSkill() {
        return activeSkill;
    }
    #endregion

    #region Level Up System
    // Hiển thị hiệu ứng Level Up
    public void ShowLevelUp() {
        levelUp.color = new Color(1, 1, 1, 1);
        levelUp.transform.localPosition = Vector3.zero;
        levelUp.transform.DOLocalMoveY(100f, 1f).SetEase(Ease.OutCubic);

        DG.Tweening.DOTweenModuleUI.DOFade(levelUp, 0f, 1f)
            .SetEase(Ease.InCubic)
            .OnComplete(() => {
                levelUp.gameObject.SetActive(false);
            });

        levelUp.gameObject.SetActive(true);
        weaponAttack.EnableTwinShot(true);
    }
    #endregion

    #region Helper Methods
    // Ẩn player object
    void SetDeactiveGameObj() => gameObject.SetActive(false);

    // Reset player về trạng thái mặc định
    public void SetDefault() {
        // TODO: Reset player
    }
    #endregion

    #region Existing Methods
    // Đổi weapon dựa trên DataManager và GameSave
    private void ChangeWeapon() {
        // Kiểm tra DataManager có sẵn sàng không
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            return; // Thoát sớm nếu DataManager chưa sẵn sàng
        }

        int indexWp = DataManager.Ins.GetEquippedWeapon();
        int indMaterial = DataManager.Ins.GetWeaponMaterial(indexWp);

        if (indexWp < 0 || indexWp >= weaponData.listMaterials.Length) {
            Debug.LogError($"indexWp={indexWp} vượt quá giới hạn weaponData.listMaterials.Length={weaponData.listMaterials.Length}");
            return;
        }

        if (indMaterial < 0 || indMaterial >= weaponData.listMaterials[indexWp].materialOfHammer.Length) {
            Debug.LogError($"indMaterial={indMaterial} vượt quá giới hạn materialOfHammer.Length={weaponData.listMaterials[indexWp].materialOfHammer.Length}");
            return;
        }

        MeshRenderer meshRenderer = currentWeapon.GetComponent<MeshRenderer>();
        MeshRenderer meshProjectile = projectile.GetComponent<MeshRenderer>();

        if (meshRenderer == null || meshProjectile == null) {
            Debug.LogError("Không tìm thấy MeshRenderer trên weapon hoặc projectile!");
            return;
        }

        Material[] mats = meshRenderer.materials;
        Material[] matsOfBullet = meshProjectile.sharedMaterials;

        for (int i = 0; i < listWeapon.weaponList.Length; i++) {
            if (indexWp == listWeapon.weaponList[i].index) {
                // Gán mesh
                currentWeapon.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;
                projectile.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;

                // Kiểm tra custom mode
                bool isCustomMode = DataManager.Ins.GetWeaponCustomMode(indexWp);

                if (isCustomMode) {
                    ApplyCustomColorToPlayerWeapon(indexWp, mats, matsOfBullet);
                }
                else {
                    // Áp dụng material bình thường
                    Material[] srcMats = weaponData.listMaterials[indexWp].materialOfHammer[indMaterial].materials;
                    int matCount = Mathf.Min(mats.Length, matsOfBullet.Length, srcMats.Length);

                    for (int j = 0; j < matCount; j++) {
                        mats[j] = srcMats[j];
                        matsOfBullet[j] = srcMats[j];
                    }
                }

                meshRenderer.materials = mats;
                meshProjectile.materials = matsOfBullet;

                //projectile.checkRotate = listWeapon.weaponList[i].isRotate;
                // Ưu tiên boomerang hơn rotate
                if (listWeapon.weaponList[i].isBoome) {
                    projectile.checkBoome = true;
                    projectile.checkRotate = true;
                    weaponAttack.EnableBoomerangThrow(listWeapon.weaponList[i].isBoome);
                }
                else if (listWeapon.weaponList[i].isRotate) {
                    projectile.checkRotate = true;
                    projectile.checkBoome = false;
                }
                else {
                    projectile.checkRotate = false;
                    projectile.checkBoome = false;
                }

            }
        }
    }

    // Áp dụng màu custom cho vũ khí từ DataManager
    private void ApplyCustomColorToPlayerWeapon(int weaponIndex, Material[] weaponMats, Material[] projectileMats) {
        if (weaponMats == null || projectileMats == null) {
            Debug.LogError("Material arrays bị null!");
            return;
        }

        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            Debug.LogError("DataManager không sẵn sàng!");
            return;
        }

        // Lấy default materials làm base
        Material[] defaultMats = null;
        if (weaponIndex < weaponData.listMaterials.Length &&
            weaponData.listMaterials[weaponIndex].materialOfHammer.Length > 0) {
            defaultMats = weaponData.listMaterials[weaponIndex].materialOfHammer[0].materials;
        }

        if (defaultMats == null) {
            Debug.LogError("Không tìm thấy default materials cho weapon " + weaponIndex);
            return;
        }

        // Áp dụng default materials trước
        int matCount = Mathf.Min(weaponMats.Length, projectileMats.Length, defaultMats.Length);
        for (int j = 0; j < matCount; j++) {
            if (defaultMats[j] != null) {
                weaponMats[j] = new Material(defaultMats[j]);
                projectileMats[j] = new Material(defaultMats[j]);
            }
        }

        // Áp dụng custom colors từ DataManager
        bool hasCustomColors = false;
        for (int i = 0; i < weaponMats.Length; i++) {
            Color customColor;
            if (DataManager.Ins.LoadWeaponCustomColor(weaponIndex, i, out customColor)) {
                if (weaponMats[i] != null) {
                    weaponMats[i].color = customColor;
                    hasCustomColors = true;
                }

                if (i < projectileMats.Length && projectileMats[i] != null) {
                    projectileMats[i].color = customColor;
                }
            }
        }

        if (!hasCustomColors) {
            Debug.Log("Không tìm thấy custom colors cho weapon " + weaponIndex);
        }
    }
    #endregion
    public void ShowKillText() {
        if (floatingTextPrefab != null) {
            GameObject ft = Instantiate(floatingTextPrefab, transform.position + offset, Quaternion.identity);
            ft.transform.SetParent(transform); // Gắn làm con của player
            ft.transform.localPosition = offset; // Đặt vị trí offset trên đầu player

            // Nếu muốn gán text động
            var ftext = ft.GetComponent<FloatingText>();
            if (ftext != null) {
                ftext.SetText("+1", Color.white);
            }
        }
    }
    // Ẩn vũ khí trên tay trong một khoảng thời gian rồi hiện lại
    public void HideWeaponForSeconds(float seconds = 1f) {
        if (currentWeapon != null && currentWeapon.activeSelf) {
            currentWeapon.SetActive(false);
            CancelInvoke(nameof(ShowWeaponInHand));
            Invoke(nameof(ShowWeaponInHand), seconds);
        }
    }
    private void ShowWeaponInHand() {
        if (currentWeapon != null) currentWeapon.SetActive(true);
    }
}
