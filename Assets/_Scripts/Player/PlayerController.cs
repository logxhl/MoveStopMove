using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour, IGiftReceiver {
    // ============ REFERENCES ============
    [Header("------------References------------")]
    public AnimationController animationController;  // Controller điều khiển animation
    public JoystickController joystick;              // Controller joystick di chuyển
    public WeaponAttack weaponAttack;                // Controller tấn công vũ khí
    public WeaponProjectile projectile;              // Projectile của vũ khí

    [Header("------------UI References------------")]
    public GameObject fixedJoyStick;                 // Joystick cố định trên UI
    public GameObject topUI;                         // UI panel phía trên
    public TextMeshProUGUI coinText;                 // Text hiển thị coin
    public TextMeshProUGUI textNamePlayer;           // Text hiển thị tên player
    public ParticleSystem particleUpScale;           // Hiệu ứng particle khi up scale

    [Header("------------Data------------")]
    public WeaponTableObject weaponData;             // Dữ liệu vũ khí
    public ListWeapon listWeapon;                    // Danh sách vũ khí
    public PantTableObject listPant;                 // Danh sách quần
    public GameObject currentWeapon;                 // Vũ khí hiện tại
    public GameObject currentPant;                   // Quần hiện tại

    [Header("------------Settings------------")]
    public float moveSpeed = 5f;                     // Tốc độ di chuyển
    public float checkRadius = 2f;                   // Bán kính kiểm tra vật cản
    public LayerMask checkLayer;                     // Layer để kiểm tra
    public Material transparentMat;                  // Material trong suốt cho vật cản

    // ============ PRIVATE VARIABLES ============
    private Rigidbody rigid;                         // Rigidbody component
    private PlayerState playerState;                 // Trạng thái hiện tại của player
    private Vector2 dir;                             // Hướng di chuyển từ joystick
    private Vector3 move;                            // Vector di chuyển
    private bool originalWeaponRotateState;          // Trạng thái xoay vũ khí gốc
    private int coin = 0;                            // Số coin hiện tại
    public int countUpCoin = 0;                      // Đếm số lần nhận coin để up scale
    private bool isGift = false;                     // Trạng thái có gift active
    private Dictionary<GameObject, Material> originalMats = new Dictionary<GameObject, Material>(); // Lưu materials gốc
    public bool isDeadPlayer = false;                // Trạng thái player đã chết
    public CircleAroundPlayer circle;                // Vòng tròn xung quanh player

    [Header("Floating Text Settings")]
    public GameObject floatingTextPrefab;   // Kéo prefab canvas +1 vào đây
    public Vector3 offset = new Vector3(0, 2f, 0); // Vị trí trên đầu player

    public void Init() {
        rigid = GetComponent<Rigidbody>();
        SaveOriginalWeaponRotateState();
        // Set tên player từ DataManager
        if (textNamePlayer != null && DataManager.Ins != null && DataManager.Ins.isLoaded) {
            textNamePlayer.text = DataManager.Ins.GetPlayerName();
        }
    }

    // Xử lý update cho player - được gọi mỗi frame từ controller    
    public void HandleUpdatePlayer() {
        if (isDeadPlayer) return; // Không xử lý gì khi đã chết

        CheckObstacle();
        ChangeWeapon();
        HandleMovement();
    }

    // // Xử lý di chuyển của player dựa trên input từ joystick    
    // private void HandleMovement() {
    //     dir = joystick.inputDir;
    //     move = new Vector3(dir.x, 0, dir.y);

    //     if (move.sqrMagnitude > 1e-6f)
    //         if (!animationController.IsPlayingUnStopAnimation)
    //             animationController.OnSpecialAnimationEnd();

    //     if (!animationController.IsPlayingSpecialAnimation && !animationController.IsPlayingUnStopAnimation) {
    //         transform.Translate(move.normalized * moveSpeed * Time.deltaTime, Space.World);

    //         if (move.sqrMagnitude > 1e-6f) {
    //             playerState = PlayerState.Run;
    //             transform.forward = move.normalized;
    //             animationController.SetRunAnimation();
    //             weaponAttack.SetCanAttack(false);
    //         }
    //         else {
    //             playerState = PlayerState.Idle;
    //             animationController.SetIdleAnimation();
    //             weaponAttack.SetCanAttack(true);
    //         }
    //     }
    // }
    // Chỉ cần thay đổi phần HandleMovement trong PlayerController hiện tại

    private void HandleMovement() {
        dir = joystick.inputDir;
        move = new Vector3(dir.x, 0, dir.y);

        if (move.sqrMagnitude > 1e-6f)
            if (!animationController.IsPlayingUnStopAnimation)
                animationController.OnSpecialAnimationEnd();

        if (!animationController.IsPlayingSpecialAnimation && !animationController.IsPlayingUnStopAnimation) {
            transform.Translate(move.normalized * moveSpeed * Time.deltaTime, Space.World);

            if (move.sqrMagnitude > 1e-6f) {
                // Player đang chạy
                playerState = PlayerState.Run;
                transform.forward = move.normalized;
                animationController.SetRunAnimation();

                weaponAttack.SetCanAttack(false);    // chạy thì không tấn công
                weaponAttack.SetCanHighlight(true);  // vẫn highlight kẻ địch
            }
            else {
                // Player đứng yên
                playerState = PlayerState.Idle;
                animationController.SetIdleAnimation();

                weaponAttack.SetCanAttack(true);     // đứng thì có thể tấn công
                weaponAttack.SetCanHighlight(true);  // và vẫn highlight
            }
        }
    }

    #region Trigger Events - Chỉ thông báo cho Controller

    // Xử lý khi trigger enter - thông báo cho controller chính

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hammer")) {
            // Gọi trực tiếp đến SampleController
            if (SampleController.instance != null) {
                SampleController.instance.HandlePlayerDeath();
            }
        }
    }


    // Xử lý khi collision enter - thông báo cho controller chính

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Gift")) {
            // Gọi trực tiếp đến SampleController
            if (SampleController.instance != null) {
                SampleController.instance.HandleGiftActivated();
            }
        }
    }
    #endregion

    #region Public Methods for Controller

    // Thực hiện animation và xử lý khi player chết
    public void ExecuteDeath() {
        if (isDeadPlayer) return;

        isDeadPlayer = true;
        projectile.transform.localScale = new Vector3(20, 20, 20);

        playerState = PlayerState.Die;
        animationController.SetDeadAnimation();
        weaponAttack.SetDead(true);

        Invoke(nameof(SetDeactiveGameObj), 2);
    }

    // Bật/tắt UI elements của player
    public void SetUIElements(bool active) {
        fixedJoyStick.SetActive(active);
        topUI.SetActive(active);
    }

    // Thêm coin và xử lý up scale nếu đủ điều kiện
    public void AddCoin(int amount) {
        ShowKillText();
        coin += amount;
        coinText.text = coin.ToString();
        countUpCoin++;
        UpScale();

        // Thông báo cho controller về việc coin thay đổi
        Debug.Log($"Coin changed to: {coin}");
    }

    public int GetCoin() => coin;
    public void SetCoin(int coinSet) => this.coin = coinSet;
    public PlayerState GetPlayerState() => playerState;
    public bool IsPlayerDead() => isDeadPlayer;
    #endregion

    #region Gift System

    // Kích hoạt gift - tăng sức mạnh và kích thước    
    public void ActivateGift() {
        if (!isGift) {
            isGift = true;
            Debug.Log("Player Gift activated!");

            projectile.checkRotate = false;
            weaponAttack.PushThrowOrigin(1f);
            weaponAttack.SetAttackRadius(7f);

            if (circle != null) {
                circle.radius = 10f;
                circle.DrawCircle();
            }

            CameraFollow.instance.ShiftUp(3f);
        }
    }

    // Vô hiệu hóa gift - trở về trạng thái ban đầu    
    public void DeactivateGift() {
        if (isGift) {
            isGift = false;
            Debug.Log("Player Gift ended.");

            projectile.checkRotate = originalWeaponRotateState;
            weaponAttack.ResetThrowOrigin();
            weaponAttack.SetAttackRadius(5);

            if (circle != null) {
                circle.radius = 7f;
                circle.DrawCircle();
            }

            CameraFollow.instance.ResetOffset();

            // Thông báo cho controller
            if (SampleController.instance != null) {
                Debug.Log("Gift deactivated - handling in SampleController");
            }
        }
    }
    public void SetDefault() => DeactivateGift();
    public bool HasGift() => isGift;
    #endregion

    #region Scaling Effects

    // Tăng kích thước player và hiệu ứng particle sau mỗi 3 coin
    public void UpScale() {
        if (countUpCoin % 5 == 0 && countUpCoin != 0) {
            particleUpScale.gameObject.SetActive(true);
            particleUpScale.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particleUpScale.Play();
            transform.localScale += new Vector3(0.2f, 0.2f, 0.2f);
            if (circle != null) {
                circle.transform.localScale -= new Vector3(0.2f, 0.2f, 0.2f);
                circle.DrawCircle();
            }
            Invoke(nameof(DisUpScale), 2f);
        }
    }

    // Tắt hiệu ứng particle up scale
    public void DisUpScale() {
        particleUpScale.gameObject.SetActive(false);
    }
    #endregion

    #region Helper Methods

    // Vô hiệu hóa game object sau khi chết
    void SetDeactiveGameObj() => gameObject.SetActive(false);

    // Lấy scale projectile khi có gift
    public Vector3 GetGiftProjectileScale() {
        return new Vector3(50, 50, 50);
    }

    // Lấy scale projectile bình thường
    public Vector3 GetNormalProjectileScale() {
        return new Vector3(20, 20, 20);
    }
    #endregion

    #region Weapon Management - Updated with DataManager

    // Kiểm tra vật cản xung quanh và làm trong suốt vật cản gần player    
    private void CheckObstacle() {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, checkRadius, checkLayer);

        foreach (Collider col in hitColliders) {
            if (col.CompareTag("Obstacle")) {
                Renderer rend = col.GetComponent<Renderer>();
                if (rend != null) {
                    if (!originalMats.ContainsKey(col.gameObject)) {
                        originalMats[col.gameObject] = rend.material;
                        rend.material = transparentMat;
                    }
                }
            }
        }

        List<GameObject> toRestore = new List<GameObject>();
        foreach (var kvp in originalMats) {
            bool stillInside = false;
            foreach (Collider col in hitColliders) {
                if (col.gameObject == kvp.Key) {
                    stillInside = true;
                    break;
                }
            }

            if (!stillInside) {
                Renderer rend = kvp.Key.GetComponent<Renderer>();
                if (rend != null) {
                    rend.material = kvp.Value;
                }
                toRestore.Add(kvp.Key);
            }
        }

        foreach (var obj in toRestore) {
            originalMats.Remove(obj);
        }
    }

    // Lưu trạng thái xoay vũ khí gốc từ DataManager    
    private void SaveOriginalWeaponRotateState() {
        // Kiểm tra DataManager có sẵn sàng không
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            // Fallback về weapon 0 nếu DataManager chưa sẵn sàng
            originalWeaponRotateState = false;
            return;
        }

        int indexWp = DataManager.Ins.GetEquippedWeapon();

        for (int i = 0; i < listWeapon.weaponList.Length; i++) {
            if (indexWp == listWeapon.weaponList[i].index) {
                originalWeaponRotateState = listWeapon.weaponList[i].isRotate;
                break;
            }
        }
    }

    // Thay đổi vũ khí dựa trên DataManager và custom settings    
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
                // Thay đổi mesh
                currentWeapon.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;
                projectile.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;

                // Kiểm tra xem có phải custom mode không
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

                //originalWeaponRotateState = listWeapon.weaponList[i].isRotate;

                // Set rotate state dựa trên gift status
                if (isGift) {
                    projectile.checkRotate = false;
                }
                else {
                    // projectile.checkRotate = originalWeaponRotateState;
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

                break;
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

        // Áp dụng custom colors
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
}