using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseWepon : MonoBehaviour {
    public static ChooseWepon instance; // Singleton

    [Header("------------Weapon Data------------")]
    public WeaponTableObject weaponData; // Data ScriptableObject chứa thông tin weapon
    public GameObject[] wps;             // Danh sách weapon hiển thị trong UI
    public int count;                    // Index weapon hiện tại
    public TextMeshProUGUI nameWeapon;   // Text tên vũ khí
    public TextMeshProUGUI unLock;       // Text yêu cầu unlock
    public TextMeshProUGUI damage;       // Text damage
    public TextMeshProUGUI coin;         // Text số coin

    [Header("------------Weapon Holder (Right Hand)------------")]
    public Transform weaponHolder;       // Holder chứa weapon hiện tại
    private GameObject currentWeapon;    // Weapon đang được trang bị

    [Header("------------UI Buy Button------------")]
    public Button btnBuyCoin;            // Button mua weapon
    public Image btnBuyCoinImg;          // Image của button
    public TextMeshProUGUI textBuyCoin;  // Text trên button
    public Color equipColor = Color.yellow * 0.8f; // Màu button khi đã equip
    public Color buyColor = Color.green;           // Màu button khi mua
    public Color ownedColor = Color.yellow;        // Màu button khi owned
    public Image imgCoin;                // Icon coin

    [Header("------------UI Item Select------------")]
    public GameObject panelItemSelect;   // Panel chọn skin
    public GameObject[] btnSelect;       // Danh sách nút chọn skin
    private bool isBought = false;       // Đã mua weapon chưa
    public int indexWp;                  // Index weapon trong list
    private int tempSelectedSkin = 0;    // Skin tạm thời đang chọn

    [Header("------------Custom Color System------------")]
    public GameObject customColorPanel;  // Panel custom màu
    public Transform colorButtonContainer; // Container chứa button màu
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
    public Transform materialSelectionContainer;     // Container chứa button chọn material
    public GameObject materialSelectionButtonPrefab; // Prefab button chọn material

    private List<Button> colorButtons = new List<Button>();   // Danh sách button màu
    private List<Button> materialButtons = new List<Button>(); // Danh sách button material
    private int selectedMaterialIndex = 0;            // Index material đang chọn
    private Color selectedCustomColor = Color.white;  // Màu custom đang chọn
    private bool isCustomMode = false;                // Có đang custom mode không

    [Header("------------UI References------------")]
    public Button btnWeapon;              // Nút chọn weapon chính

    #region Unity Methods
    /// <summary>
    /// Khởi tạo instance + setup listener
    /// </summary>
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

    /// <summary>
    /// Khởi tạo vũ khí sau khi DataManager đã load
    /// </summary>
    private void Start() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            StartCoroutine(WaitForDataManager());
            return;
        }
        InitializeWeapons();
    }
    #endregion

    #region Init Methods
    /// <summary>
    /// Chờ DataManager load xong
    /// </summary>
    private IEnumerator WaitForDataManager() {
        while (DataManager.Ins == null || !DataManager.Ins.isLoaded) {
            yield return null;
        }
        InitializeWeapons();
    }

    /// <summary>
    /// Khởi tạo danh sách weapon và setup UI
    /// </summary>
    private void InitializeWeapons() {
        foreach (GameObject wp in wps)
            wp.SetActive(false);

        count = DataManager.Ins.GetEquippedWeapon();
        UpdateWeapon(count);

        // Clear weapon cũ trong holder
        if (weaponHolder != null) {
            for (int i = weaponHolder.childCount - 1; i >= 0; i--) {
                Destroy(weaponHolder.GetChild(i).gameObject);
            }
        }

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

    public void LoadCurrentWp() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        foreach (GameObject wp in wps)
            wp.SetActive(false);

        count = DataManager.Ins.GetEquippedWeapon();
        wps[count].SetActive(true);

        ApplySavedSkinToWeapon(wps[count], count);
    }

    private void ApplySavedSkinToWeapon(GameObject weaponObj, int weaponIndex) {
        if (weaponObj == null || DataManager.Ins == null) return;

        bool isCustomMode = DataManager.Ins.GetWeaponCustomMode(weaponIndex);

        if (isCustomMode) {
            ApplySavedCustomColorsToWeapon(weaponObj, weaponIndex);
        }
        else {
            ApplySavedMaterialToWeapon(weaponObj, weaponIndex);
        }
    }

    private void ApplySavedMaterialToWeapon(GameObject weaponObj, int weaponIndex) {
        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null || DataManager.Ins == null) return;

        int materialIndex = DataManager.Ins.GetWeaponMaterial(weaponIndex);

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

    public void SetActiveWp(bool active) {
        foreach (GameObject wp in wps)
            wp.SetActive(active);
    }

    public void NextButton() {
        wps[count].SetActive(false);
        count++;
        if (count > (weaponData.GetCountWeapon() - 1)) {
            count = 0;
        }
        wps[count].SetActive(true);
        UpdateWeapon(count);
    }

    public void BackButton() {
        wps[count].SetActive(false);
        count--;
        if (count < 0) {
            count = weaponData.GetCountWeapon() - 1;
        }
        wps[count].SetActive(true);
        UpdateWeapon(count);
    }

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
                Debug.Log("Tự động kích hoạt chế độ custom cho weapon: " + currentWp.nameWepon);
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

    private void SetupSkinButtons(Weapon currentWp) {
        int lastIndex = btnSelect.Length - 1;

        for (int i = 0; i < btnSelect.Length; i++) {
            if (i == lastIndex) {
                btnSelect[i].gameObject.SetActive(true);
                var childImg = btnSelect[i].transform.Find("Image").GetComponent<Image>();
                childImg.sprite = currentWp.spite[0];

                btnSelect[i].GetComponent<Button>().onClick.RemoveAllListeners();
                btnSelect[i].GetComponent<Button>().onClick.AddListener(() => {
                    OnSelectCustomMode();
                });
            }
            else if (i < currentWp.spite.Length) {
                btnSelect[i].gameObject.SetActive(true);
                Image childImg = btnSelect[i].transform.Find("Image").GetComponent<Image>();
                childImg.sprite = currentWp.spite[i];

                int skinIndex = i;
                btnSelect[i].GetComponent<Button>().onClick.RemoveAllListeners();
                btnSelect[i].GetComponent<Button>().onClick.AddListener(() => {
                    OnSelectSkin(skinIndex, currentWp);
                    isCustomMode = false;
                    customColorPanel.SetActive(false);
                });
            }
            else {
                btnSelect[i].gameObject.SetActive(false);
            }
        }
    }

    private void SetupCustomColorSystem(Weapon weapon) {
        SetupMaterialSelectionButtons(weapon);
        SetupColorButtons();

        if (btnSelectCustom != null) {
            btnSelectCustom.onClick.RemoveAllListeners();
            btnSelectCustom.onClick.AddListener(OnApplyCustomColor);
        }
    }

    private void SetupMaterialSelectionButtons(Weapon weapon) {
        foreach (var btn in materialButtons) {
            if (btn != null) Destroy(btn.gameObject);
        }
        materialButtons.Clear();

        GameObject weaponObj = wps[count];
        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        Material[] materials = meshRenderer.materials;

        for (int i = 0; i < materials.Length; i++) {
            GameObject btnObj = Instantiate(materialSelectionButtonPrefab, materialSelectionContainer);
            Button btn = btnObj.GetComponent<Button>();

            Image btnImage = btn.GetComponent<Image>();
            if (btnImage != null && materials[i].HasProperty("_Color")) {
                btnImage.color = materials[i].color;
            }

            int matIndex = i;
            btn.onClick.AddListener(() => OnSelectMaterialIndex(matIndex));

            materialButtons.Add(btn);
        }

        selectedMaterialIndex = 0;
        UpdateMaterialButtonSelection();
    }

    private void SetupColorButtons() {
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
    }

    private void OnSelectCustomMode() {
        isCustomMode = true;
        customColorPanel.SetActive(true);

        tempSelectedSkin = 0;

        GameObject currentDisplayWeapon = wps[count];
        ApplySkinToWeapon(currentDisplayWeapon, 0);

        if (DataManager.Ins.GetEquippedWeapon() == count && currentWeapon != null) {
            ApplySkinToWeapon(currentWeapon, 0);
        }
        Debug.Log("Đã vào custom mode cho weapon: " + weaponData.GetWeapon(count).nameWepon);
    }

    private void OnSelectMaterialIndex(int matIndex) {
        selectedMaterialIndex = matIndex;
        Debug.Log("Đã chọn material index: " + matIndex);
        UpdateMaterialButtonSelection();
        PreviewCustomColor();
    }

    private void OnSelectColor(Color color) {
        selectedCustomColor = color;
        Debug.Log("Đã chọn màu: " + color);
        PreviewCustomColor();
    }

    private void PreviewCustomColor() {
        if (!isCustomMode) return;

        GameObject weaponObj = wps[count];
        ApplyCustomColorToWeapon(weaponObj, selectedMaterialIndex, selectedCustomColor);
    }

    private void ApplyCustomColorToWeapon(GameObject weaponObj, int materialIndex, Color color) {
        if (weaponObj == null) return;

        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) return;

        Material[] materials = meshRenderer.materials;
        if (materialIndex < materials.Length) {
            Material newMat = new Material(materials[materialIndex]);
            newMat.color = color;
            materials[materialIndex] = newMat;
            meshRenderer.materials = materials;
        }
    }

    private void OnApplyCustomColor() {
        if (!isCustomMode || DataManager.Ins == null) return;

        // Lưu custom colors sử dụng DataManager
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

        // Equip weapon
        DataManager.Ins.SetEquippedWeapon(count);

        EquipWeapon(count);
        ApplyCustomColorToEquippedWeapon();

        customColorPanel.SetActive(false);
        isCustomMode = false;

        UpdateBuyBtnUI();
        Debug.Log("Đã apply custom color cho currentWeapon: " + weaponData.GetWeapon(count).nameWepon);
    }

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

    private void UpdateMaterialButtonSelection() {
        for (int i = 0; i < materialButtons.Count; i++) {
            Transform outline = materialButtons[i].transform.Find("Outline");
            if (outline != null) {
                outline.gameObject.SetActive(i == selectedMaterialIndex);
            }
        }
    }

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
            DataManager.Ins.SetWeaponCustomMode(count, true);
        }
        else {
            isCustomMode = false;
            customColorPanel.SetActive(false);
            btnSelectCustom.gameObject.SetActive(false);
            DataManager.Ins.SetWeaponCustomMode(count, false);
        }

        var txt = btnBuyCoin.GetComponentInChildren<TextMeshProUGUI>();
        if (txt != null)
            txt.text = "    SELECT";
    }

    private void ApplySkinToWeapon(GameObject weaponObj, int skinIndex) {
        if (weaponObj == null) return;

        MeshRenderer meshRenderer = weaponObj.GetComponent<MeshRenderer>();
        if (meshRenderer == null) {
            Debug.LogError("Không tìm thấy MeshRenderer trên weapon: " + weaponObj.name);
            return;
        }

        if (skinIndex >= weaponData.listMaterials[count].materialOfHammer.Length) {
            Debug.LogError("Skin index vượt quá số lượng material có sẵn!");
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

    private void EquipWeapon(int index) {
        Weapon selectedWeapon = weaponData.GetWeapon(index);
        if (currentWeapon != null) {
            Destroy(currentWeapon);
        }
        currentWeapon = Instantiate(selectedWeapon.weaponPrefab, weaponHolder);
    }

    public void OnBuyOrEquip() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        if (DataManager.Ins.IsWeaponOwned(count)) // đã mua
        {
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
            Debug.Log("Đã trang bị weapon: " + weaponData.GetWeapon(count).nameWepon);
            return;
        }

        // Chưa mua => trừ xu
        int price = weaponData.GetWeapon(count).coin;
        if (DataManager.Ins.SpendCoin(price)) {
            DataManager.Ins.AddOwnedWeapon(count);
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

            // Hiện item skin sau khi mua thành công
            panelItemSelect.SetActive(true);
            Weapon currentWp = weaponData.GetWeapon(count);
            SetupSkinButtons(currentWp);
            SetupCustomColorSystem(currentWp);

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

            UpdateBuyBtnUI();
            Debug.Log("Mua thanh cong, coin con lai: " + DataManager.Ins.GetCoin());
        }
        else {
            Debug.Log("Khong du xu de mua");
        }
    }

    private void UpdateBuyBtnUI() {
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;

        int equippedWeapon = DataManager.Ins.GetEquippedWeapon();
        if (equippedWeapon == count) {
            // Vũ khí đã được trang bị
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
            // Vũ khí chưa mua
            btnBuyCoinImg.color = Color.green;
            textBuyCoin.text = weaponData.GetWeapon(count).coin.ToString();
            if (imgCoin != null) imgCoin.gameObject.SetActive(true);
            isBought = false;
        }
    }
}