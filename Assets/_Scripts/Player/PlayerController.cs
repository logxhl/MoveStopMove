using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour, IGiftReceiver {
    public static PlayerController instance;

    [Header("References")]
    public AnimationController animationController;
    public JoystickController joystick;
    public WeaponAttack weaponAttack;
    public WeaponProjectile projectile;

    [Header("UI References")]
    public GameObject fixedJoyStick;
    public GameObject topUI;
    public TextMeshProUGUI textRank;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI coinDeadScene;
    public ParticleSystem particleUpScale;

    [Header("Data")]
    public WeaponTableObject weaponData;
    public ListWeapon listWeapon;
    public PantTableObject listPant;
    public GameObject currentWeapon;
    public GameObject currentPant;

    [Header("Settings")]
    public float moveSpeed = 5f;
    public float checkRadius = 2f;
    public LayerMask checkLayer;
    public Material transparentMat;

    // Private variables
    private Rigidbody rigid;
    private PlayerState playerState;
    private Vector2 dir;
    private Vector3 move;
    private bool originalWeaponRotateState;
    private int coin = 0;
    public int countUpCoin = 0;
    private bool isGift = false;
    private Dictionary<GameObject, Material> originalMats = new Dictionary<GameObject, Material>();
    public bool isDeadPlayer = false;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }
        instance = this;

        rigid = GetComponent<Rigidbody>();
        if (animationController == null)
            animationController = GetComponentInChildren<AnimationController>();

        SaveOriginalWeaponRotateState();
    }

    void Update() {
        if (isDeadPlayer) return; // Không xử lý gì khi đã chết

        CheckObstacle();
        ChangeWeapon();
        HandleMovement();
    }

    private void HandleMovement() {
        dir = joystick.inputDir;
        move = new Vector3(dir.x, 0, dir.y);

        if (move != Vector3.zero)
            if (!animationController.IsPlayingUnStopAnimation)
                animationController.OnSpecialAnimationEnd();

        if (!animationController.IsPlayingSpecialAnimation && !animationController.IsPlayingUnStopAnimation) {
            transform.Translate(move.normalized * moveSpeed * Time.deltaTime, Space.World);

            if (move != Vector3.zero) {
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

    #region Trigger Events - Chỉ thông báo cho Controller
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hammer")) {
            // Gọi trực tiếp đến SampleController
            if (SampleController.instance != null) {
                SampleController.instance.HandlePlayerDeath();
            }
        }
    }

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
    public void ExecuteDeath() {
        if (isDeadPlayer) return;

        isDeadPlayer = true;
        projectile.transform.localScale = new Vector3(20, 20, 20);

        playerState = PlayerState.Die;
        animationController.SetDeadAnimation();
        GetComponentInChildren<WeaponAttack>().SetDead(true);

        Invoke(nameof(SetDeactiveGameObj), 2);
    }

    public void SetUIElements(bool active) {
        fixedJoyStick.SetActive(active);
        topUI.SetActive(active);
    }

    public void UpdateRankText(string rank) {
        textRank.text = rank;
    }

    public void UpdateDeadSceneCoin(string coinAmount) {
        coinDeadScene.text = coinAmount;
    }

    public void AddCoin(int amount) {
        coin += amount;
        coinText.text = coin.ToString();
        countUpCoin++;
        UpScale();

        // Thông báo cho controller về việc coin thay đổi
        if (SampleController.instance != null) {
            SampleController.instance.HandleCoinChanged(coin);
        }
    }

    public int GetCoin() {
        return coin;
    }

    public void SetCoin(int coinSet) {
        this.coin = coinSet;
    }

    public PlayerState GetPlayerState() {
        return playerState;
    }

    public bool IsPlayerDead() {
        return isDeadPlayer;
    }
    #endregion

    #region Gift System
    public void ActivateGift() {
        if (!isGift) {
            isGift = true;
            Debug.Log("Player Gift activated!");

            projectile.checkRotate = false;
            weaponAttack.PushThrowOrigin(1f);
            weaponAttack.SetAttackRadius(7f);

            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.radius = 10f;
                circle.DrawCircle();
            }

            CameraFollow.instance.ShiftUp(3f);
        }
    }

    public void DeactivateGift() {
        if (isGift) {
            isGift = false;
            Debug.Log("Player Gift ended.");

            projectile.checkRotate = originalWeaponRotateState;
            weaponAttack.ResetThrowOrigin();
            weaponAttack.SetAttackRadius(5);

            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.radius = 7f;
                circle.DrawCircle();
            }

            CameraFollow.instance.ResetOffset();

            // Thông báo cho controller
            if (SampleController.instance != null) {
                SampleController.instance.HandleGiftDeactivated();
            }
        }
    }

    public void SetDefault() {
        DeactivateGift();
    }

    public bool HasGift() {
        return isGift;
    }
    #endregion

    #region Scaling Effects
    public void UpScale() {
        if (countUpCoin % 2 == 0 && countUpCoin != 0) {
            particleUpScale.gameObject.SetActive(true);
            particleUpScale.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particleUpScale.Play();
            transform.localScale += new Vector3(0.2f, 0.2f, 0.2f);
            CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
            if (circle != null) {
                circle.transform.localScale -= new Vector3(0.2f, 0.2f, 0.2f);
                circle.DrawCircle();
            }
            Invoke(nameof(DisUpScale), 2f);
        }
    }

    public void DisUpScale() {
        particleUpScale.gameObject.SetActive(false);
    }
    #endregion

    #region Helper Methods
    void SetDeactiveGameObj() => gameObject.SetActive(false);

    public Vector3 GetGiftProjectileScale() {
        return new Vector3(50, 50, 50);
    }

    public Vector3 GetNormalProjectileScale() {
        return new Vector3(20, 20, 20);
    }
    #endregion

    #region Existing Methods (kept as they are)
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

    private void SaveOriginalWeaponRotateState() {
        int indexWp = PlayerPrefs.GetInt("LoadWeapon", 0);

        for (int i = 0; i < listWeapon.weaponList.Length; i++) {
            if (indexWp == listWeapon.weaponList[i].index) {
                originalWeaponRotateState = listWeapon.weaponList[i].isRotate;
                break;
            }
        }
    }

    private void ChangeWeapon() {
        int indexWp = PlayerPrefs.GetInt("LoadWeapon", 0);
        int indMaterial = PlayerPrefs.GetInt("MaterialOfWp" + indexWp, 0);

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

        Material[] mats = meshRenderer.materials;
        Material[] matsOfBullet = meshProjectile.sharedMaterials;

        for (int i = 0; i < listWeapon.weaponList.Length; i++) {
            if (indexWp == listWeapon.weaponList[i].index) {
                currentWeapon.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;
                projectile.GetComponent<MeshFilter>().mesh = listWeapon.weaponList[i].meshWepon;

                bool isCustomMode = PlayerPrefs.GetInt("IsCustomMode_" + indexWp, 0) == 1;

                if (isCustomMode) {
                    ApplyCustomColorToPlayerWeapon(indexWp, mats, matsOfBullet);
                }
                else {
                    Material[] srcMats = weaponData.listMaterials[indexWp].materialOfHammer[indMaterial].materials;
                    int matCount = Mathf.Min(mats.Length, matsOfBullet.Length, srcMats.Length);

                    for (int j = 0; j < matCount; j++) {
                        mats[j] = srcMats[j];
                        matsOfBullet[j] = srcMats[j];
                    }
                }

                meshRenderer.materials = mats;
                meshProjectile.materials = matsOfBullet;

                originalWeaponRotateState = listWeapon.weaponList[i].isRotate;

                if (isGift) {
                    projectile.checkRotate = false;
                }
                else {
                    projectile.checkRotate = originalWeaponRotateState;
                }
            }
        }
    }

    private void ApplyCustomColorToPlayerWeapon(int weaponIndex, Material[] weaponMats, Material[] projectileMats) {
        if (weaponMats == null || projectileMats == null) {
            Debug.LogError("Material arrays bị null!");
            return;
        }

        Material[] defaultMats = null;
        if (weaponIndex < weaponData.listMaterials.Length &&
            weaponData.listMaterials[weaponIndex].materialOfHammer.Length > 0) {
            defaultMats = weaponData.listMaterials[weaponIndex].materialOfHammer[0].materials;
        }

        if (defaultMats == null) {
            Debug.LogError("Không tìm thấy default materials cho weapon " + weaponIndex);
            return;
        }

        int matCount = Mathf.Min(weaponMats.Length, projectileMats.Length, defaultMats.Length);
        for (int j = 0; j < matCount; j++) {
            if (defaultMats[j] != null) {
                weaponMats[j] = defaultMats[j];
                projectileMats[j] = defaultMats[j];
            }
        }

        bool hasCustomColors = false;

        for (int i = 0; i < weaponMats.Length; i++) {
            string colorKey = "CustomColor_" + weaponIndex + "_" + i;
            string colorHtml = PlayerPrefs.GetString(colorKey, "");

            if (!string.IsNullOrEmpty(colorHtml)) {
                Color customColor;
                if (ColorUtility.TryParseHtmlString("#" + colorHtml, out customColor)) {
                    if (weaponMats[i] != null) {
                        Material newWeaponMat = new Material(weaponMats[i]);
                        newWeaponMat.color = customColor;
                        weaponMats[i] = newWeaponMat;
                        hasCustomColors = true;
                    }

                    if (i < projectileMats.Length && projectileMats[i] != null) {
                        Material newProjectileMat = new Material(projectileMats[i]);
                        newProjectileMat.color = customColor;
                        projectileMats[i] = newProjectileMat;
                    }
                }
            }
        }
    }
    #endregion
}