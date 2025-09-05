using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using DG.Tweening;
using System;
using System.Collections;

public class PlayerSceneZombie : MonoBehaviour {
    [Header("------------References------------")]
    public AnimationController animationController;
    public JoystickController joystick;
    public WeaponAttack weaponAttack;
    public WeaponProjectile projectile;

    [Header("------------UI References------------")]
    public GameObject fixedJoyStick;
    public GameObject topUI;
    public TextMeshProUGUI textRank;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI coinDeadScene;
    public TextMeshProUGUI levelUp;
    public ParticleSystem particleUpScale;

    [Header("------------Data------------")]
    public WeaponTableObject weaponData;
    public ListWeapon listWeapon;
    public PantTableObject listPant;
    public GameObject currentWeapon;
    public GameObject currentPant;

    [Header("------------Shield Settings------------")]
    public GameObject shieldShpere;
    public float shieldDuration = 3f;
    public int shieldCount = 0;
    public bool isShieldActive = false;

    [Header("------------Settings------------")]
    public float moveSpeed = 5f;
    public float currentSpeed;

    // Private variables
    private Rigidbody rigid;
    private PlayerState playerState;
    private Vector2 dir;
    private Vector3 move;
    private int coin = 0;
    public int countUpCoin = 0;
    private Skill activeSkill;
    private bool isDeadPlayer = false;

    public void Init() {
        rigid = GetComponent<Rigidbody>();
        if (animationController == null)
            animationController = GetComponentInChildren<AnimationController>();
    }

    private void Start() {
        currentSpeed = moveSpeed;
        shieldShpere.SetActive(false);
    }

    void Update() {
        if (isDeadPlayer) return; // Không xử lý gì khi đã chết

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
        if (other.CompareTag("Bot")) {
            AIOfZombie zombie = other.GetComponent<AIOfZombie>();
            if (zombie != null) {
                // Gọi trực tiếp đến ControllerSceneZombie
                if (ControllerSceneZombie.instance != null) {
                    ControllerSceneZombie.instance.HandlePlayerHitByZombie(zombie);
                }
            }
        }
    }
    #endregion

    #region Public Methods for Controller
    public void ExecuteDeath() {
        if (isDeadPlayer) return;

        isDeadPlayer = true;
        playerState = PlayerState.Die;
        animationController.SetDeadAnimation();

        Invoke(nameof(SetDeactiveGameObj), 2);
    }

    public void SetUIElements(bool active) {
        fixedJoyStick.SetActive(active);
        topUI.SetActive(active);
    }

    public void UpdateRankText(string rank) {
        if (textRank != null)
            textRank.text = rank;
    }

    public void UpdateDeadSceneCoin(string coinAmount) {
        coinDeadScene.text = coinAmount;
    }

    public bool CanUseShield() {
        return !isShieldActive && shieldCount > 0;
    }

    public bool HasActiveShield() {
        return isShieldActive;
    }

    public void UseShield() {
        if (CanUseShield()) {
            StartCoroutine(ActivateShield());
        }
    }

    public PlayerState GetPlayerState() {
        return playerState;
    }

    public bool IsPlayerDead() {
        return isDeadPlayer;
    }
    #endregion

    #region Shield System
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
        Debug.Log("Shield added! Total shields: " + shieldCount);
    }

    public int GetShieldCount() {
        return shieldCount;
    }
    #endregion

    #region Coin System
    public void AddCoin(int amount) {
        coin += amount;
        coinText.text = coin.ToString();
        countUpCoin++;

        // Thông báo cho controller
        if (ControllerSceneZombie.instance != null) {
            ControllerSceneZombie.instance.HandleCoinChanged(coin);
        }
    }

    public int GetCoin() {
        return coin;
    }

    public void SetCoin(int coinSet) {
        this.coin = coinSet;
    }
    #endregion

    #region Skill System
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

    public void SkillUpScale() {
        transform.localScale += new Vector3(0.4f, 0.4f, 0.4f);
        weaponAttack.SetAttackRadius(10f);
        CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
        if (circle != null) {
            circle.radius = 9f;
            circle.DrawCircle();
        }
    }

    public void SkillMoveFaster() {
        moveSpeed = 7f;
    }

    public void IncreaseSpeed(float percent) {
        moveSpeed += moveSpeed * percent;
    }

    public void IncreaseRange(float percent) {
        float currentRange = weaponAttack.GetAttackRadius();
        currentRange += currentRange * percent;
        weaponAttack.SetAttackRadius(currentRange);
        CircleAroundPlayer circle = GetComponentInChildren<CircleAroundPlayer>();
        if (circle != null) {
            circle.radius += circle.radius * percent;
            circle.DrawCircle();
        }
        CameraFollow.instance.ShiftUp(3f);
    }

    public Skill GetActiveSkill() {
        return activeSkill;
    }
    #endregion

    #region Level Up System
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
        weaponAttack.EnableDoubleThrow(true);
    }
    #endregion

    #region Scaling Effects
    public void UpScale() {
        if (countUpCoin % 2 == 0 && countUpCoin != 0) {
            particleUpScale.gameObject.SetActive(true);
            particleUpScale.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particleUpScale.Play();
            transform.localScale += new Vector3(0.2f, 0.2f, 0.2f);
            Invoke(nameof(DisUpScale), 2f);
        }
    }

    public void DisUpScale() {
        particleUpScale.gameObject.SetActive(false);
    }
    #endregion

    #region Helper Methods
    void SetDeactiveGameObj() => gameObject.SetActive(false);

    public void SetDefault() {
        // Reset player to default state
    }
    #endregion

    #region Existing Methods (kept as they are)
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

                Material[] srcMats = weaponData.listMaterials[indexWp].materialOfHammer[indMaterial].materials;
                int matCount = Mathf.Min(mats.Length, matsOfBullet.Length, srcMats.Length);

                for (int j = 0; j < matCount; j++) {
                    mats[j] = srcMats[j];
                    matsOfBullet[j] = srcMats[j];
                }

                meshRenderer.materials = mats;
                meshProjectile.materials = matsOfBullet;

                projectile.checkRotate = listWeapon.weaponList[i].isRotate;
            }
        }
    }

    public void GetPant() {
        int index = PlayerPrefs.GetInt("SelectedPant");
        for (int i = 0; i < listPant.pantInfo.Length; i++) {
            if (index == listPant.pantInfo[i].index) {
                currentPant.GetComponent<SkinnedMeshRenderer>().material = listPant.pantInfo[i].pantMaterials;
            }
        }
    }
    #endregion
}