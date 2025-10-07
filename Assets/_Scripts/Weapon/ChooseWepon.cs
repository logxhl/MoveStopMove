using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseWepon : MonoBehaviour {
    [Header("------------Custom Weapon Objects------------")]
    public GameObject[] customWeaponObjects; // Mảng chứa các vũ khí custom cho từng loại vũ khí
    public static ChooseWepon instance; // Singleton instance

    [Header("------------Weapon Data------------")]
    public WeaponTableObject weaponData; // ScriptableObject chứa dữ liệu vũ khí
    public GameObject[] wps;             // Danh sách weapon UI objects
    public int count;                    // Index weapon hiện tại
    public TextMeshProUGUI nameWeapon;   // Text hiển thị tên vũ khí
    public TextMeshProUGUI unLock;       // Text điều kiện unlock
    public TextMeshProUGUI damage;       // Text sát thương
    public TextMeshProUGUI coin;         // Text giá coin

    [Header("------------Weapon Holder (Right Hand)------------")]
    public Transform weaponHolder;       // Transform giữ weapon
    private GameObject currentWeapon;    // Weapon đang trang bị

    [Header("------------UI Buy Button------------")]
    public Button btnBuyCoin;            // Button trang bị
    public Image btnBuyCoinImg;          // Image button
    public TextMeshProUGUI textBuyCoin;  // Text button
    public Color equipColor = Color.yellow * 0.8f; // Màu khi đã equip
    public Color buyColor = Color.green;           // Màu khi mua
    public Color ownedColor = Color.yellow;        // Màu khi đã sở hữu
    public Image imgCoin;                // Icon coin

    [Header("------------UI Item Select------------")]
    public GameObject panelItemSelect;   // Panel chọn skin
    public Button[] btnSelect;       // Nút chọn skin
    private bool isBought = false;       // Đã mua weapon chưa
    public int indexWp;                  // Index weapon
    private int tempSelectedSkin = 0;    // Skin tạm thời chọn

    [Header("------------Custom Color System------------")]
    public GameObject customColorPanel;  // Panel custom màu
    public Transform colorButtonContainer; // Container button màu
    public GameObject colorButtonPrefab; // Prefab button màu
    public Button btnSelectCustom;       // Button xác nhận custom
    public Color[] availableColors = new Color[] {
            Color.red * 0.7f, Color.green, Color.blue, Color.yellow * 0.8f, Color.cyan,
            Color.magenta, new Color(0.5f, 0f, 1f), new Color(0.5f, 0.5f, 0f), Color.black,
            Color.red, Color.green * 1.2f, new Color(0.3f, 0.3f, 1f), Color.yellow,
            new Color(0f, 1f, 1f), new Color(1f, 0.7f, 0.8f), new Color(0.7f, 0f, 1f),
            new Color(0.7f, 1f, 0.3f), Color.white
        };

    [Header("------------Material Selection------------")]
    public Transform materialSelectionContainer;     // Container button material
    public GameObject materialSelectionButtonPrefab; // Prefab button material

    private List<Button> colorButtons = new List<Button>();   // Danh sách button màu
    private List<Button> materialButtons = new List<Button>(); // Danh sách button material
    private int selectedMaterialIndex = 0;            // Index material đang chọn
    private Color selectedCustomColor = Color.white;  // Màu custom đang chọn
    private bool isCustomMode = false;                // Đang ở chế độ custom

    [Header("------------UI References------------")]
    public Button btnWeapon;              // Nút weapon chính(Nút nhấn vào để hiện popup shop weapon)

    [Header("------------Exit Button------------")]
    public Button btnExit;

    [Header("------------Outline Prefabs------------")]
    public GameObject outlinePrefabSkin;
    public GameObject outlinePrefabMaterial;
    private bool isCustom = false;

    #region Unity Methods
    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if (weaponHolder.childCount > 0 && weaponHolder != null) {
            currentWeapon = weaponHolder.GetChild(0).gameObject;
        }
        if (btnBuyCoin != null) {
            btnBuyCoin.onClick.RemoveListener(OnBuyOrEquip);
            btnBuyCoin.onClick.AddListener(OnBuyOrEquip);
        }
    }

    private void Start() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            StartCoroutine(WaitForDataManager());
            return;
        }
        InitializeWeapons();
        if (btnExit != null) {
            btnExit.onClick.AddListener(LoadEquippedWeapon);
        }
        // Spawn outlinePrefabSkin cho skin đang được trang bị
        int equippedWeapon = DataManager.Ins.GetEquippedWeapon();
        int equippedMaterial = DataManager.Ins.GetWeaponMaterial(equippedWeapon);
        bool isCustomEquipped = DataManager.Ins.GetWeaponCustomMode(equippedWeapon);
        if (isCustom) {
            // Nếu đang ở custom mode, chỉ spawn outline ở btnSelect[0] và xóa hết outline các nút khác
            for (int i = 0; i < btnSelect.Length; i++) {
                Transform oldOutline = btnSelect[i].transform.Find("OutlineSelectSkin(Clone)");
                if (oldOutline != null) Destroy(oldOutline.gameObject);
            }
            if (btnSelect.Length > 0 && outlinePrefabSkin != null) {
                GameObject outline = Instantiate(outlinePrefabSkin, btnSelect[0].transform);
                outline.transform.SetAsLastSibling();
            }
        }
        else {
            int btnIndex = isCustomEquipped ? 0 : (equippedMaterial + 1); // btnSelect[0] là custom
            if (btnIndex >= 0 && btnIndex < btnSelect.Length) {
                // Xóa outline cũ nếu có
                for (int i = 0; i < btnSelect.Length; i++) {
                    Transform oldOutline = btnSelect[i].transform.Find("OutlineSelectSkin(Clone)");
                    if (oldOutline != null) Destroy(oldOutline.gameObject);
                }
                // Spawn outline mới
                Button btn = btnSelect[btnIndex].GetComponent<Button>();
                if (btn != null && outlinePrefabSkin != null) {
                    GameObject outline = Instantiate(outlinePrefabSkin, btn.transform);
                    outline.transform.SetAsLastSibling();
                }
            }
        }
    }
    #endregion

    #region Init Methods

    // Chờ DataManager load hoàn tất
    private IEnumerator WaitForDataManager() {
        while (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            yield return null;
        }
        InitializeWeapons();
    }

    // Khởi tạo danh sách weapon và UI
    private void InitializeWeapons() {
        foreach (GameObject wp in wps)
            wp.SetActive(false);

        count = DataManager.Ins.GetEquippedWeapon();
        UpdateWeapon(count);

        // Xóa weapon cũ trong holder
        if (weaponHolder != null) {
            for (int i = weaponHolder.childCount - 1; i >= 0; i--) {
                Destroy(weaponHolder.GetChild(i).gameObject);
            }
        }

        // Trang bị weapon
        EquipWeapon(count);
        SetMaterial();

        if (btnWeapon != null) {
            btnWeapon.onClick.RemoveAllListeners();
            btnWeapon.onClick.AddListener(OnWeaponButtonClicked);
        }

        // Gán listener cho nút chọn skin
        for (int i = 0; i < btnSelect.Length; i++) {
            int index = i;
            btnSelect[index].GetComponent<Button>().onClick.RemoveAllListeners();
            btnSelect[index].GetComponent<Button>().onClick.AddListener(() => {
                OnSelectSkin(index, weaponData.GetWeapon(count));
            });
        }

        bool isCurrentWeaponCustom = DataManager.Ins.GetWeaponCustomMode(count);
        if (isCurrentWeaponCustom) {
            isCustomMode = true;
            customColorPanel.SetActive(true);
            UpdateBuyBtnUI();
        }
        else {
            isCustomMode = false;
            customColorPanel.SetActive(false);
        }
    }
    #endregion

    // Xử lý click nút weapon
    private void OnWeaponButtonClicked() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        bool isCurrentWeaponCustom = DataManager.Ins.GetWeaponCustomMode(count);

        if (isCurrentWeaponCustom) {
            customColorPanel.SetActive(true);
            btnSelectCustom.gameObject.SetActive(true);
            btnBuyCoin.gameObject.SetActive(false);
        }
        else {
            customColorPanel.SetActive(false);
            btnSelectCustom.gameObject.SetActive(false);
            btnBuyCoin.gameObject.SetActive(true);
            UpdateBuyBtnUI();
        }
    }

    // Tải weapon hiện tại lên PopupShopWeapon và cập nhật toàn bộ UI
    public void LoadCurrentWp() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        // Tắt tất cả weapon UI objects
        foreach (GameObject wp in wps)
            wp.SetActive(false);

        // Lấy weapon hiện tại đang trang bị
        count = DataManager.Ins.GetEquippedWeapon();
        ApplySavedCustomColorsToWeapon(customWeaponObjects[count], count);

        // Hiển thị weapon hiện tại
        wps[count].SetActive(true);

        // Cập nhật thông tin weapon UI (tên, damage, coin, unlock)
        Weapon currentWp = weaponData.GetWeapon(count);
        nameWeapon.text = currentWp.nameWepon;
        unLock.text = currentWp.unlock;
        damage.text = currentWp.damage;
        coin.text = currentWp.coin.ToString();

        // Áp dụng skin/material đã lưu cho weapon display
        bool isCustomMode = DataManager.Ins.GetWeaponCustomMode(count);

        if (isCustomMode) {
            // Áp dụng lại material gốc trước khi chèn màu custom
            MeshRenderer meshRenderer = wps[count].GetComponent<MeshRenderer>();
            if (meshRenderer != null && weaponData.listMaterials.Length > count && weaponData.listMaterials[count].materialOfHammer.Length > 0) {
                Material[] baseMats = weaponData.listMaterials[count].materialOfHammer[0].materials;
                Material[] mats = meshRenderer.materials;
                int max = Mathf.Min(mats.Length, baseMats.Length);
                for (int i = 0; i < max; i++) {
                    mats[i] = new Material(baseMats[i]);
                }
                meshRenderer.materials = mats;
            }
            // Sau đó mới chèn màu custom lên material gốc
            ApplySavedCustomColorsToWeapon(wps[count], count);
            this.isCustomMode = true;

            // Đồng bộ màu giữa wps custom và customWeaponObjects
            if (customWeaponObjects != null && count < customWeaponObjects.Length) {
                GameObject customObj = customWeaponObjects[count];
                if (customObj != null) {
                    MeshRenderer displayRenderer = wps[count].GetComponent<MeshRenderer>();
                    MeshRenderer customRenderer = customObj.GetComponent<MeshRenderer>();
                    if (displayRenderer != null && customRenderer != null) {
                        Material[] displayMaterials = displayRenderer.materials;
                        Material[] customMaterials = customRenderer.materials;
                        int max = Mathf.Min(displayMaterials.Length, customMaterials.Length);
                        for (int i = 0; i < max; i++) {
                            if (displayMaterials[i].HasProperty("_Color")) {
                                customMaterials[i].color = displayMaterials[i].color;
                            }
                        }
                        customRenderer.materials = customMaterials;
                    }
                }
            }
            // Spawn outlinePrefabSkin cho skin đang được trang bị
            int equippedWeapon = DataManager.Ins.GetEquippedWeapon();
            int equippedMaterial = DataManager.Ins.GetWeaponMaterial(equippedWeapon);
            bool isCustomEquipped = DataManager.Ins.GetWeaponCustomMode(equippedWeapon);
            if (isCustom) {
                // Nếu đang ở custom mode, chỉ spawn outline ở btnSelect[0] và xóa hết outline các nút khác
                for (int i = 0; i < btnSelect.Length; i++) {
                    Transform oldOutline = btnSelect[i].transform.Find("OutlineSelectSkin(Clone)");
                    if (oldOutline != null) Destroy(oldOutline.gameObject);
                }
                if (btnSelect.Length > 0 && outlinePrefabSkin != null) {
                    GameObject outline = Instantiate(outlinePrefabSkin, btnSelect[0].transform);
                    outline.transform.SetAsLastSibling();
                }
            }
            else {
                int btnIndex = isCustomEquipped ? 0 : (equippedMaterial + 1); // btnSelect[0] là custom
                if (btnIndex >= 0 && btnIndex < btnSelect.Length) {
                    // Xóa outline cũ nếu có
                    for (int i = 0; i < btnSelect.Length; i++) {
                        Transform oldOutline = btnSelect[i].transform.Find("OutlineSelectSkin(Clone)");
                        if (oldOutline != null) Destroy(oldOutline.gameObject);
                    }
                    // Spawn outline mới
                    Button btn = btnSelect[btnIndex].GetComponent<Button>();
                    if (btn != null && outlinePrefabSkin != null) {
                        GameObject outline = Instantiate(outlinePrefabSkin, btn.transform);
                        outline.transform.SetAsLastSibling();
                    }
                }
            }
        }
        else {
            // Áp dụng material đã lưu cho weapon
            ApplySavedSkinToWeapon(wps[count], count);
            this.isCustomMode = false;
        }

        // Cập nhật UI panel và buttons
        if (DataManager.Ins.IsWeaponOwned(count)) {
            // Hiển thị panel chọn skin nếu đã sở hữu weapon
            panelItemSelect.SetActive(true);

            // Thiết lập các nút chọn skin
            SetupSkinButtons(currentWp);

            // Thiết lập hệ thống custom color
            SetupCustomColorSystem(currentWp);

            // Cập nhật trạng thái custom color panel
            if (isCustomMode) {
                customColorPanel.SetActive(true);
                btnSelectCustom.gameObject.SetActive(true);
                btnBuyCoin.gameObject.SetActive(false);
            }
            else {
                customColorPanel.SetActive(false);
                btnSelectCustom.gameObject.SetActive(false);
                btnBuyCoin.gameObject.SetActive(true);
            }
        }
        else {
            // Ẩn panel chọn skin nếu chưa sở hữu
            panelItemSelect.SetActive(false);
            customColorPanel.SetActive(false);
            btnBuyCoin.gameObject.SetActive(true);
            btnSelectCustom.gameObject.SetActive(false);
        }

        // Cập nhật UI button mua/trang bị
        UpdateBuyBtnUI();
    }

    // Hàm phụ trợ: Áp dụng skin đã lưu cho weapon (cho trường hợp không custom)
    private void ApplySavedSkinToWeapon(GameObject weaponObj, int weaponIndex) {
        if (weaponObj == null || DataManager.Ins == null) return;

        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        // Lấy material index đã lưu
        int materialIndex = DataManager.Ins.GetWeaponMaterial(weaponIndex);

        // Kiểm tra bounds
        if (weaponIndex < weaponData.listMaterials.Length &&
            materialIndex < weaponData.listMaterials[weaponIndex].materialOfHammer.Length) {

            Material[] newMaterials = weaponData.listMaterials[weaponIndex].materialOfHammer[materialIndex].materials;
            Material[] currentMaterials = meshRenderer.materials;

            int maxMaterials = Mathf.Min(currentMaterials.Length, newMaterials.Length);

            for (int i = 0; i < maxMaterials; i++) {
                currentMaterials[i] = newMaterials[i];
            }

            meshRenderer.materials = currentMaterials;
        }
    }

    // Áp dụng màu custom đã lưu cho weapon
    private void ApplySavedCustomColorsToWeapon(GameObject weaponObj, int weaponIndex) {
        if (weaponObj == null || DataManager.Ins == null) return;

        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        Material[] materials = meshRenderer.materials;
        bool hasCustomColors = false;

        for (int i = 0; i < materials.Length; i++) {
            Color customColor;
            if (DataManager.Ins.LoadWeaponCustomColor(weaponIndex, i, out customColor)) {
                Material newMat = new Material(materials[i]);
                newMat.color = customColor;
                materials[i] = newMat;
                hasCustomColors = true;
            }
        }

        if (hasCustomColors) {
            meshRenderer.materials = materials;
        }
    }

    // Bật/tắt hiển thị weapon
    public void SetActiveWp(bool active) {
        foreach (GameObject wp in wps)
            wp.SetActive(active);
    }

    // Nút next weapon
    public void NextButton() {
        wps[count].SetActive(false);
        count++;
        if (count > (weaponData.GetCountWeapon() - 1)) {
            count = 0;
        }
        wps[count].SetActive(true);
        ApplySavedCustomColorsToWeapon(customWeaponObjects[count], count);

        // Kiểm tra nếu weapon này là weapon đang equipped
        if (DataManager.Ins.GetEquippedWeapon() == count) {
            // Weapon đang equipped - giữ nguyên material và hiện outline
            UpdateWeapon(count);
            SpawnEquippedSkinOutline();
        }
        else {
            // Weapon KHÔNG phải đang equipped - reset về material mặc định và xóa outline
            MeshRenderer meshRenderer = wps[count].GetComponent<MeshRenderer>();
            if (meshRenderer != null && weaponData.listMaterials.Length > count &&
                weaponData.listMaterials[count].materialOfHammer.Length > 0) {
                Material[] defaultMats = weaponData.listMaterials[count].materialOfHammer[0].materials;
                Material[] currentMats = meshRenderer.materials;
                int max = Mathf.Min(currentMats.Length, defaultMats.Length);
                for (int i = 0; i < max; i++) {
                    currentMats[i] = defaultMats[i];
                }
                meshRenderer.materials = currentMats;
            }

            // Xóa hết outline
            foreach (var btn in btnSelect) {
                Transform oldOutline = btn.transform.Find("OutlineSelectSkin(Clone)");
                if (oldOutline != null) Destroy(oldOutline.gameObject);
            }

            UpdateWeapon(count);
        }
    }

    // Nút back weapon
    public void BackButton() {
        wps[count].SetActive(false);
        count--;
        if (count < 0) {
            count = weaponData.GetCountWeapon() - 1;
        }
        wps[count].SetActive(true);
        ApplySavedCustomColorsToWeapon(customWeaponObjects[count], count);

        // Kiểm tra nếu weapon này là weapon đang equipped
        if (DataManager.Ins.GetEquippedWeapon() == count) {
            // Weapon đang equipped - giữ nguyên material và hiện outline
            UpdateWeapon(count);
            SpawnEquippedSkinOutline();
        }
        else {
            // Weapon KHÔNG phải đang equipped - reset về material mặc định và xóa outline
            MeshRenderer meshRenderer = wps[count].GetComponent<MeshRenderer>();
            if (meshRenderer != null && weaponData.listMaterials.Length > count &&
                weaponData.listMaterials[count].materialOfHammer.Length > 0) {
                Material[] defaultMats = weaponData.listMaterials[count].materialOfHammer[0].materials;
                Material[] currentMats = meshRenderer.materials;
                int max = Mathf.Min(currentMats.Length, defaultMats.Length);
                for (int i = 0; i < max; i++) {
                    currentMats[i] = defaultMats[i];
                }
                meshRenderer.materials = currentMats;
            }

            // Xóa hết outline
            foreach (var btn in btnSelect) {
                Transform oldOutline = btn.transform.Find("OutlineSelectSkin(Clone)");
                if (oldOutline != null) Destroy(oldOutline.gameObject);
            }

            UpdateWeapon(count);
        }
    }

    // Cập nhật thông tin weapon UI
    public void UpdateWeapon(int count) {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        Weapon currentWp = weaponData.GetWeapon(count);

        nameWeapon.text = currentWp.nameWepon;
        unLock.text = currentWp.unlock;
        damage.text = currentWp.damage;
        coin.text = currentWp.coin.ToString();

        isCustomMode = false;

        if (DataManager.Ins.IsWeaponOwned(count)) {
            panelItemSelect.SetActive(true);
            SetupSkinButtons(currentWp);
            SetupCustomColorSystem(currentWp);

            bool isCurrentWeaponCustom = DataManager.Ins.GetWeaponCustomMode(count);

            if (isCurrentWeaponCustom) {
                isCustomMode = true;
                customColorPanel.SetActive(true);
                ApplySavedCustomColorsToWeapon(wps[count], count);
            }
            else {
                isCustomMode = false;
                customColorPanel.SetActive(false);
            }
        }
        else {
            panelItemSelect.SetActive(false);
            customColorPanel.SetActive(false);
            isCustomMode = false;
        }

        UpdateBuyBtnUI();
        OnWeaponButtonClicked();
    }
    // Trang bị weapon vào tay phải
    private void SetupSkinButtons(Weapon currentWp) {
        for (int i = 0; i < btnSelect.Length; i++) {
            int index = i;
            btnSelect[i].gameObject.SetActive(true);

            if (i == 0) {
                // Item đầu tiên là custom
                btnSelect[i].gameObject.SetActive(true);
                var childRawImg = btnSelect[i].transform.Find("RawImage").GetComponent<RawImage>();
                childRawImg.texture = currentWp.renderTextures[4];
                btnSelect[i].GetComponent<Button>().onClick.RemoveAllListeners();
                btnSelect[i].GetComponent<Button>().onClick.AddListener(() => {
                    OnSelectCustomMode();
                    SpawnOutlineForButton(btnSelect[index].GetComponent<Button>(), btnSelect); // Highlight
                });
            }
            else if (i - 1 < currentWp.renderTextures.Length) {
                // Các item còn lại là skin mặc định
                btnSelect[i].gameObject.SetActive(true);
                RawImage childRawImg = btnSelect[i].transform.Find("RawImage").GetComponent<RawImage>();
                childRawImg.texture = currentWp.renderTextures[i - 1];
                int skinIndex = i - 1;
                btnSelect[i].GetComponent<Button>().onClick.RemoveAllListeners();
                btnSelect[i].GetComponent<Button>().onClick.AddListener(() => {
                    OnSelectSkin(skinIndex, currentWp);
                    SpawnOutlineForButton(btnSelect[index].GetComponent<Button>(), btnSelect); // Highlight
                });
            }
            else {
                btnSelect[i].gameObject.SetActive(false);
            }
        }

    }

    // Thiết lập hệ thống custom màu
    private void SetupCustomColorSystem(Weapon weapon) {
        // Thiết lập nút chọn material
        foreach (var btn in materialButtons) {
            if (btn != null) Destroy(btn.gameObject);
        }
        materialButtons.Clear();

        // Lấy materials từ customWeaponObjects thay vì wps
        // Lấy materials từ customWeaponObjects khi có thể
        Material[] materialsToDisplay = null;

        if (customWeaponObjects != null && count < customWeaponObjects.Length) {
            GameObject customObj = customWeaponObjects[count];
            if (customObj != null) {
                MeshRenderer customRenderer = customObj.GetComponent<MeshRenderer>();
                if (customRenderer != null) {
                    materialsToDisplay = customRenderer.materials;
                }
            }
        }

        // Chỉ fallback về wps khi thực sự cần thiết
        if (materialsToDisplay == null) {
            GameObject weaponObj = wps[count];
            MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
            if (meshRenderer != null) {
                materialsToDisplay = meshRenderer.materials;
            }
        }

        if (materialsToDisplay == null) return;

        for (int i = 0; i < materialsToDisplay.Length; i++) {
            GameObject btnObj = Instantiate(materialSelectionButtonPrefab, materialSelectionContainer);
            Button btn = btnObj.GetComponent<Button>();

            Image btnImage = btn.GetComponent<Image>();
            if (btnImage != null && materialsToDisplay[i].HasProperty("_Color")) {
                btnImage.color = materialsToDisplay[i].color;
            }

            int matIndex = i;
            // Khi click chỉ chọn index, chưa đổi màu
            // btn.onClick.AddListener(() => {
            //     selectedMaterialIndex = matIndex;
            //     UpdateMaterialButtonSelection();
            //     // Không đổi màu ở đây, chỉ xác nhận chọn material
            // });
            btn.onClick.AddListener(() => {
                selectedMaterialIndex = matIndex;
                UpdateMaterialButtonSelection();

                // ✅ Gọi highlight
                SpawnOutlineForButton(btn, materialButtons);
            });

            materialButtons.Add(btn);
        }

        selectedMaterialIndex = 0;
        UpdateMaterialButtonSelection();

        // Phần thiết lập color buttons giữ nguyên...
        foreach (var btn in colorButtons) {
            if (btn != null) Destroy(btn.gameObject);
        }
        colorButtons.Clear();

        for (int i = 0; i < availableColors.Length; i++) {
            GameObject btnObj = Instantiate(colorButtonPrefab, colorButtonContainer);
            Button btn = btnObj.GetComponent<Button>();
            Image btnImage = btn.GetComponent<Image>();

            btnImage.color = availableColors[i];

            Color color = availableColors[i];
            btn.onClick.AddListener(() => OnSelectColor(color));

            colorButtons.Add(btn);
        }

        if (btnSelectCustom != null) {
            btnSelectCustom.onClick.RemoveAllListeners();
            btnSelectCustom.onClick.AddListener(OnApplyCustomColor);
        }
    }
    // Áp dụng màu custom
    private void OnApplyCustomColor() {
        if (!isCustomMode || DataManager.Ins == null) return;

        // Lưu màu custom
        GameObject weaponObj = wps[count];
        MeshRenderer displayRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (displayRenderer != null) {
            Material[] displayMaterials = displayRenderer.materials;
            for (int i = 0; i < displayMaterials.Length; i++) {
                if (displayMaterials[i].HasProperty("_Color")) {
                    DataManager.Ins.SaveWeaponCustomColor(count, i, displayMaterials[i].color);
                }
            }
        }

        // Lưu flag custom mode
        DataManager.Ins.SetWeaponCustomMode(count, true);

        // Trang bị weapon
        DataManager.Ins.SetEquippedWeapon(count);

        EquipWeapon(count);
        ApplyCustomColorToEquippedWeapon();

        customColorPanel.SetActive(false);
        isCustomMode = false;

        UpdateBuyBtnUI();
        isCustom = true;
        Debug.Log("IsCustom: " + isCustom);
    }

    // Chọn chế độ custom
    private void OnSelectCustomMode() {
        isCustomMode = true;
        customColorPanel.SetActive(true);
        tempSelectedSkin = 0;
        GameObject currentDisplayWeapon = wps[count];

        // Áp dụng skin cơ bản trước (index 0)
        ApplySkinToWeapon(currentDisplayWeapon, 0);

        // Sau đó áp dụng màu từ customWeaponObjects
        if (customWeaponObjects != null && count < customWeaponObjects.Length) {
            GameObject customObj = customWeaponObjects[count];
            if (customObj != null) {
                ApplyCustomWeaponColorsToDisplay(customObj, currentDisplayWeapon);
            }
        }

        // Áp dụng cho weapon đang trang bị nếu cần
        if (DataManager.Ins.GetEquippedWeapon() == count && currentWeapon != null) {
            ApplySkinToWeapon(currentWeapon, 0);
            if (customWeaponObjects != null && count < customWeaponObjects.Length) {
                GameObject customObj = customWeaponObjects[count];
                if (customObj != null) {
                    ApplyCustomWeaponColorsToDisplay(customObj, currentWeapon);
                }
            }
        }
    }

    // Method mới để áp dụng màu từ customWeaponObjects
    private void ApplyCustomWeaponColorsToDisplay(GameObject customObj, GameObject targetWeapon) {
        if (customObj == null || targetWeapon == null) return;

        MeshRenderer customRenderer = customObj.GetComponent<MeshRenderer>();
        MeshRenderer targetRenderer = targetWeapon.GetComponent<MeshRenderer>();

        if (customRenderer == null || targetRenderer == null) return;

        Material[] customMaterials = customRenderer.materials;
        Material[] targetMaterials = targetRenderer.materials;

        int maxMaterials = Mathf.Min(customMaterials.Length, targetMaterials.Length);

        for (int i = 0; i < maxMaterials; i++) {
            if (customMaterials[i] != null) {
                // Tạo material mới từ target material và áp dụng màu từ custom
                Material newMat = new Material(targetMaterials[i]);

                // Copy các thuộc tính từ custom material
                if (customMaterials[i].HasProperty("_Color")) {
                    newMat.color = customMaterials[i].color;
                }

                // Copy texture nếu có
                if (customMaterials[i].mainTexture != null) {
                    newMat.mainTexture = customMaterials[i].mainTexture;
                }

                targetMaterials[i] = newMat;
            }
        }

        targetRenderer.materials = targetMaterials;
    }

    // Chọn index material
    private void OnSelectMaterialIndex(int matIndex) {
        selectedMaterialIndex = matIndex;
        UpdateMaterialButtonSelection();
        PreviewCustomColor();
    }

    // Chọn màu
    private void OnSelectColor(Color color) {
        selectedCustomColor = color;
        PreviewCustomColor();
    }

    // Xem trước màu custom
    private void PreviewCustomColor() {
        if (!isCustomMode) return;

        // Đổi màu cho weapon hiển thị
        GameObject weaponObj = wps[count];
        if (weaponObj != null) {
            MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
            if (meshRenderer != null) {
                Material[] materials = meshRenderer.materials;
                if (selectedMaterialIndex < materials.Length) {
                    Material newMat = new Material(materials[selectedMaterialIndex]);
                    newMat.color = selectedCustomColor;
                    materials[selectedMaterialIndex] = newMat;
                    meshRenderer.materials = materials;
                }
            }
        }

        // Đổi màu cho weapon custom tương ứng
        if (customWeaponObjects != null && count < customWeaponObjects.Length) {
            GameObject customObj = customWeaponObjects[count];
            if (customObj != null) {
                MeshRenderer customRenderer = customObj.GetComponent<MeshRenderer>();
                if (customRenderer != null) {
                    Material[] customMaterials = customRenderer.materials;
                    if (selectedMaterialIndex < customMaterials.Length) {
                        Material newMat = new Material(customMaterials[selectedMaterialIndex]);
                        newMat.color = selectedCustomColor;
                        customMaterials[selectedMaterialIndex] = newMat;
                        customRenderer.materials = customMaterials;
                    }
                }
            }
        }

        // Đổi màu cho nút materialSelectionButtonPrefab tương ứng
        if (materialButtons != null && selectedMaterialIndex < materialButtons.Count) {
            Button matBtn = materialButtons[selectedMaterialIndex];
            Image btnImage = matBtn.GetComponent<Image>();
            if (btnImage != null) {
                btnImage.color = selectedCustomColor;
            }
        }
    }


    // Áp dụng màu custom cho weapon đang trang bị
    private void ApplyCustomColorToEquippedWeapon() {
        if (currentWeapon == null || DataManager.Ins == null) return;

        MeshRenderer meshRenderer = currentWeapon.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        Material[] materials = meshRenderer.materials;
        bool hasCustomColors = false;

        for (int i = 0; i < materials.Length; i++) {
            Color customColor;
            if (DataManager.Ins.LoadWeaponCustomColor(count, i, out customColor)) {
                Material newMat = new Material(materials[i]);
                newMat.color = customColor;
                materials[i] = newMat;
                hasCustomColors = true;
            }
        }

        if (hasCustomColors) {
            meshRenderer.materials = materials;
        }
    }

    // Cập nhật selection button material bật outline
    private void UpdateMaterialButtonSelection() {
        for (int i = 0; i < materialButtons.Count; i++) {
            Transform outline = materialButtons[i].transform.Find("Outline");
            if (outline != null) {
                outline.gameObject.SetActive(i == selectedMaterialIndex);
            }
        }
    }

    // Thiết lập material cho weapon
    public void SetMaterial() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        Weapon wp = weaponData.GetWeapon(count);
        if (DataManager.Ins.IsWeaponOwned(count)) {
            bool isCustom = DataManager.Ins.GetWeaponCustomMode(count);

            if (isCustom) {
                ApplyCustomColorToEquippedWeapon();
            }
            else {
                int indMaterial = DataManager.Ins.GetWeaponMaterial(count);
                if (currentWeapon != null) {
                    MeshRenderer meshRenderer = currentWeapon.GetComponent<MeshRenderer>();
                    if (meshRenderer != null) {
                        Material[] mats = meshRenderer.materials;
                        int max = Mathf.Min(mats.Length,
                            weaponData.listMaterials[count].materialOfHammer[indMaterial].materials.Length);

                        for (int i = 0; i < max; i++) {
                            mats[i] = weaponData.listMaterials[count].materialOfHammer[indMaterial].materials[i];
                        }
                        meshRenderer.materials = mats;
                    }
                }
            }
        }
    }

    // Chọn skin
    private void OnSelectSkin(int spriteIndex, Weapon weapon) {
        if (DataManager.Ins == null) return;

        weapon = weaponData.GetWeapon(count);
        GameObject currentDisplayWeapon = wps[count];

        if (DataManager.Ins.IsWeaponOwned(count)) {
            ApplySkinToWeapon(currentDisplayWeapon, spriteIndex);

            if (DataManager.Ins.GetEquippedWeapon() == count && currentWeapon != null) {
                ApplySkinToWeapon(currentWeapon, spriteIndex);
            }
        }

        tempSelectedSkin = spriteIndex;

        int lastIndex = btnSelect.Length - 1;
        if (spriteIndex == lastIndex) {
            isCustomMode = true;
            customColorPanel.SetActive(true);
            btnSelectCustom.gameObject.SetActive(true);
            // DataManager.Ins.SetWeaponCustomMode(count, true);
            // isCustom = true;
            // Debug.Log("Vo day");
        }
        else {
            isCustomMode = false;
            customColorPanel.SetActive(false);
            btnSelectCustom.gameObject.SetActive(false);
            // DataManager.Ins.SetWeaponCustomMode(count, false);
            // isCustom = false;
            // Debug.Log("Ko vo day");
        }

        // Cập nhật trạng thái nút mua
        if (isCustom) {
            btnBuyCoinImg.color = ownedColor;
            textBuyCoin.text = "    SELECT";
            if (imgCoin != null) imgCoin.gameObject.SetActive(false);
            isBought = true;
            // Debug.Log("Đang ở chế độ custom, không thay đổi nút mua");
        }
        else {
            // Debug.Log("Không ở chế độ custom, cập nhật nút mua");
            if (DataManager.Ins.GetEquippedWeapon() == count && DataManager.Ins.GetWeaponMaterial(count) == spriteIndex && !isCustomMode) {
                btnBuyCoinImg.color = equipColor;
                textBuyCoin.text = "    EQUIPPED";
                if (imgCoin != null) imgCoin.gameObject.SetActive(false);
                isBought = true;
            }
            else {
                btnBuyCoinImg.color = ownedColor;
                textBuyCoin.text = "    SELECT";
                if (imgCoin != null) imgCoin.gameObject.SetActive(false);
                isBought = true;
            }
        }
    }


    // Áp dụng skin cho weapon
    private void ApplySkinToWeapon(GameObject weaponObj, int skinIndex) {
        if (weaponObj == null) return;

        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        if (skinIndex >= weaponData.listMaterials[count].materialOfHammer.Length) {
            return;
        }

        Material[] newMaterials = weaponData.listMaterials[count].materialOfHammer[skinIndex].materials;
        Material[] currentMaterials = meshRenderer.materials;

        int maxMaterials = Mathf.Min(currentMaterials.Length, newMaterials.Length);

        for (int i = 0; i < maxMaterials; i++) {
            currentMaterials[i] = newMaterials[i];
        }

        meshRenderer.materials = currentMaterials;
    }

    // Load lại weapon hiện tại đã equipped cho player (dùng cho button exit)
    // Đảm bảo player luôn có weapon đã chọn khi thoát khỏi shop
    public void LoadEquippedWeapon() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            Debug.LogWarning("DataManager chưa sẵn sàng!");
            return;
        }

        // Lấy weapon index đã equipped
        int equippedWeaponIndex = DataManager.Ins.GetEquippedWeapon();

        // Trang bị lại weapon cho player
        EquipWeapon(equippedWeaponIndex);

        // Áp dụng skin/material đã lưu
        ApplyEquippedWeaponAppearance(equippedWeaponIndex);

        Debug.Log($"Đã load weapon đã equipped: {weaponData.GetWeapon(equippedWeaponIndex).nameWepon}");
    }


    // Áp dụng skin/material cho weapon đã equipped    
    private void ApplyEquippedWeaponAppearance(int weaponIndex) {
        if (currentWeapon == null || DataManager.Ins == null) return;

        bool isCustomMode = DataManager.Ins.GetWeaponCustomMode(weaponIndex);

        if (isCustomMode) {
            // Áp dụng màu custom đã lưu
            ApplyCustomColorToEquippedWeapon();
        }
        else {
            // Áp dụng material/skin đã lưu
            ApplySavedMaterialToEquippedWeapon(weaponIndex);
        }
    }


    // Áp dụng material đã lưu cho weapon equipped (không phải custom)    
    private void ApplySavedMaterialToEquippedWeapon(int weaponIndex) {
        if (currentWeapon == null || DataManager.Ins == null) return;

        MeshRenderer meshRenderer = currentWeapon.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        int materialIndex = DataManager.Ins.GetWeaponMaterial(weaponIndex);

        // Kiểm tra bounds
        if (weaponIndex < weaponData.listMaterials.Length &&
            materialIndex < weaponData.listMaterials[weaponIndex].materialOfHammer.Length) {

            Material[] newMaterials = weaponData.listMaterials[weaponIndex].materialOfHammer[materialIndex].materials;
            Material[] currentMaterials = meshRenderer.materials;

            int maxMaterials = Mathf.Min(currentMaterials.Length, newMaterials.Length);

            for (int i = 0; i < maxMaterials; i++) {
                currentMaterials[i] = newMaterials[i];
            }

            meshRenderer.materials = currentMaterials;
        }
    }

    // Trang bị weapon
    private void EquipWeapon(int index) {
        Weapon selectedWeapon = weaponData.GetWeapon(index);
        if (currentWeapon != null) {
            Destroy(currentWeapon);
        }
        currentWeapon = Instantiate(selectedWeapon.weaponPrefab, weaponHolder);
    }

    // Xử lý mua hoặc trang bị weapon
    public void OnBuyOrEquip() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        if (DataManager.Ins.IsWeaponOwned(count)) // Đã mua
        {
            isCustom = false;
            DataManager.Ins.SetEquippedWeapon(count);

            if (isCustomMode) {
                DataManager.Ins.SetWeaponCustomMode(count, true);
            }
            else {
                DataManager.Ins.SetWeaponMaterial(count, tempSelectedSkin);
                DataManager.Ins.SetWeaponCustomMode(count, false);
            }

            EquipWeapon(count);
            SetMaterial();

            UpdateBuyBtnUI();
            return;
        }

        // Chưa mua => trừ xu
        int price = weaponData.GetWeapon(count).coin;
        if (DataManager.Ins.SpendCoin(price)) {
            isCustom = false;
            DataManager.Ins.AddOwnedWeapon(count);

            tempSelectedSkin = 0;
            isCustomMode = false;

            DataManager.Ins.SetWeaponMaterial(count, 0); // Mặc định skin đầu tiên
            DataManager.Ins.SetEquippedWeapon(count);
            DataManager.Ins.SetWeaponCustomMode(count, false);

            EquipWeapon(count);
            SetMaterial();

            // Hiện panel skin sau khi mua
            panelItemSelect.SetActive(true);
            Weapon currentWp = weaponData.GetWeapon(count);
            SetupSkinButtons(currentWp);
            SetupCustomColorSystem(currentWp);

            customColorPanel.SetActive(false);
            btnSelectCustom.gameObject.SetActive(false);
            btnBuyCoin.gameObject.SetActive(true);

            OnSelectSkin(0, currentWp);

            // Spawn outlinePrefabSkin ở btnSelect[1] (vũ khí đầu tiên, không tính custom)
            if (btnSelect.Length > 1 && outlinePrefabSkin != null) {
                // Xóa outline cũ nếu có
                Transform oldOutline = btnSelect[1].transform.Find("OutlineSelectSkin(Clone)");
                if (oldOutline != null) Destroy(oldOutline.gameObject);
                GameObject outline = Instantiate(outlinePrefabSkin, btnSelect[1].transform);
                outline.transform.SetAsLastSibling();
            }
        }
    }

    // Cập nhật UI button mua/trang bị
    private void UpdateBuyBtnUI() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;
        int equippedWeapon = DataManager.Ins.GetEquippedWeapon();
        // Chỉ cho phép mua nếu vũ khí trước đã được mua
        if (btnBuyCoin != null) {
            if (count > 0 && !DataManager.Ins.IsWeaponOwned(count - 1)) {
                btnBuyCoin.interactable = false;
            }
            else {
                btnBuyCoin.interactable = true;
            }
        }
        if (equippedWeapon == count) {
            // Đã trang bị
            btnBuyCoinImg.color = equipColor;
            textBuyCoin.text = "    EQUIPPED";
            if (imgCoin != null) imgCoin.gameObject.SetActive(false);
            isBought = true;
        }
        else if (DataManager.Ins.IsWeaponOwned(count)) {
            // Đã mua nhưng chưa trang bị
            btnBuyCoinImg.color = ownedColor;
            textBuyCoin.text = "    SELECT";
            if (imgCoin != null) imgCoin.gameObject.SetActive(false);
            isBought = true;
        }
        else {
            // Chưa mua
            btnBuyCoinImg.color = Color.green;
            textBuyCoin.text = weaponData.GetWeapon(count).coin.ToString();
            if (imgCoin != null) imgCoin.gameObject.SetActive(true);
            isBought = false;
        }
    }

    //================= Outline ===================
    // Hàm spawn outline cho button group (Array)
    private void SpawnOutlineForButton(Button clickedBtn, Button[] buttonGroup) {
        // Xóa outline cũ của tất cả button trong nhóm
        foreach (var btn in buttonGroup) {
            Transform oldOutline = btn.transform.Find("OutlineSelectSkin(Clone)");
            if (oldOutline != null) Destroy(oldOutline.gameObject);
        }

        // Spawn outline mới vào button vừa click
        if (outlinePrefabSkin != null) {
            GameObject outline = Instantiate(outlinePrefabSkin, clickedBtn.transform);
            outline.transform.SetAsLastSibling();
        }
    }

    // Hàm spawn outline cho danh sách button (List<Button>)
    private void SpawnOutlineForButton(Button clickedBtn, List<Button> buttonGroup) {
        foreach (var btn in buttonGroup) {
            for (int i = btn.transform.childCount - 1; i >= 0; i--) {
                Transform child = btn.transform.GetChild(i);
                if (child.name.Contains("OutlineSelectMaterial")) {
                    Destroy(child.gameObject);
                }
            }
        }

        if (outlinePrefabMaterial != null) {
            GameObject outline = Instantiate(outlinePrefabMaterial, clickedBtn.transform);
            outline.name = "OutlineSelectMaterial";
            outline.transform.SetAsLastSibling();
        }
    }

    // Spawn outline cho skin đang được trang bị khi mở shop
    public void SpawnEquippedSkinOutline() {
        int equippedWeapon = DataManager.Ins.GetEquippedWeapon();
        int equippedMaterial = DataManager.Ins.GetWeaponMaterial(equippedWeapon);
        // Nếu đang ở custom mode thì không spawn outline cho skin thường
        if (DataManager.Ins.GetWeaponCustomMode(equippedWeapon)) return;

        // Tìm đúng button skin đang được trang bị
        int btnIndex = equippedMaterial + 1; // btnSelect[0] là custom, các skin thường bắt đầu từ index 1
        if (btnIndex >= 0 && btnIndex < btnSelect.Length) {
            // Xóa outline cũ
            foreach (var tmp in btnSelect) {
                Transform oldOutline = tmp.transform.Find("OutlineSelectSkin(Clone)");
                if (oldOutline != null) Destroy(oldOutline.gameObject);
            }
            // Spawn outline mới
            Button btn = btnSelect[btnIndex].GetComponent<Button>();
            if (btn != null && outlinePrefabSkin != null) {
                GameObject outline = Instantiate(outlinePrefabSkin, btn.transform);
                outline.transform.SetAsLastSibling();
            }
        }
    }
}