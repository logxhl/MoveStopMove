using System.Collections.Generic;
using UnityEngine;

public class PlayerVisualManagerPlayerPrefs : MonoBehaviour {
    [Header("------------Hair & Shield Prefabs------------")]
    public List<GameObject> hairPrefabs;
    public List<GameObject> shieldPrefabs;

    [Header("Attach Points")]
    public Transform hairParent;   // vị trí gắn hair
    public Transform shieldParent; // vị trí gắn shield
    public Transform tailWingParent; // vị trí gắn tail & wing cho fullset

    private GameObject currentHair;
    private GameObject currentShield;

    // Thêm variables cho fullset spawning
    private GameObject currentFullSetHair;
    private GameObject currentFullSetShield;
    private GameObject currentFullSetTail;
    private GameObject currentFullSetWing;

    [Header("------------Pant Settings------------")]
    public Renderer pantRenderer;
    public List<Material> pantMaterials;

    [Header("------------Full Set Settings------------")]
    public List<FullSetInfo> fullSets;
    public Renderer[] setFullRenderers;

    // Lưu trạng thái ban đầu
    [HideInInspector] public int savedHair = -1;
    [HideInInspector] public int savedShield = -1;
    [HideInInspector] public int savedPant = -1;

    [Header("------------Default Initial Material------------")]
    public Material defaultInitialMaterial;

    public static PlayerVisualManagerPlayerPrefs instance;

    private void Awake() {
        instance = this;
    }

    // Gọi khi mở shop hoặc load game
    public void ApplyEquippedItems() {
        int equippedHair = PlayerPrefs.GetInt("EquippedHair", -1);
        int equippedShield = PlayerPrefs.GetInt("EquippedShield", -1);
        int equippedPant = PlayerPrefs.GetInt("EquippedPant", -1);
        int equippedSetFull = PlayerPrefs.GetInt("EquippedSetFull", -1);

        Debug.Log($"ApplyEquippedItems => hair:{equippedHair}, pant:{equippedPant}, shield:{equippedShield}, set:{equippedSetFull}");

        if (equippedSetFull >= 0 && equippedSetFull < fullSets.Count) {
            HideAllSingleItems();
            ShowFullSet(equippedSetFull);
        }
        else {
            ShowFullSet(-1); // tắt fullset
            ShowHair(equippedHair);
            ShowShield(equippedShield);
            ShowPant(equippedPant);

            // reset lại initial material
            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null)
                setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    public void SaveCurrentState() {
        savedHair = PlayerPrefs.GetInt("EquippedHair", -1);
        savedShield = PlayerPrefs.GetInt("EquippedShield", -1);
        savedPant = PlayerPrefs.GetInt("EquippedPant", -1);
    }

    public void RestoreSavedState() {
        ShowHair(savedHair);
        ShowShield(savedShield);
        ShowPant(savedPant);

        if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null)
            setFullRenderers[1].material = defaultInitialMaterial;

        // Tắt toàn bộ fullset spawned items
        ClearFullSetSpawnedItems();
    }

    public void ShowFullSet(int equippedSetFull) {
        // Clear các fullset spawned items cũ trước
        ClearFullSetSpawnedItems();

        // Spawn fullset items nếu có
        if (equippedSetFull >= 0 && equippedSetFull < fullSets.Count) {
            SpawnFullSetItems(equippedSetFull);

            // Gán material pant & initial
            if (setFullRenderers.Length > 0 && setFullRenderers[0] != null)
                setFullRenderers[0].material = fullSets[equippedSetFull].pantFull;

            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = fullSets[equippedSetFull].initialFull;
        }
        else {
            // không chọn fullset - reset material về default
            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    private void SpawnFullSetItems(int setIndex) {
        FullSetInfo setInfo = fullSets[setIndex];

        // Spawn Hair
        if (setInfo.hairFull != null && hairParent != null) {
            currentFullSetHair = Instantiate(setInfo.hairFull, hairParent);
        }

        // Spawn Shield
        if (setInfo.shieldFull != null && shieldParent != null) {
            currentFullSetShield = Instantiate(setInfo.shieldFull, shieldParent);
        }

        // Spawn Tail
        if (setInfo.tailFull != null && tailWingParent != null) {
            currentFullSetTail = Instantiate(setInfo.tailFull, tailWingParent);
        }

        // Spawn Wing
        if (setInfo.wingFull != null && tailWingParent != null) {
            currentFullSetWing = Instantiate(setInfo.wingFull, tailWingParent);
        }
    }

    private void ClearFullSetSpawnedItems() {
        if (currentFullSetHair != null) {
            Destroy(currentFullSetHair);
            currentFullSetHair = null;
        }

        if (currentFullSetShield != null) {
            Destroy(currentFullSetShield);
            currentFullSetShield = null;
        }

        if (currentFullSetTail != null) {
            Destroy(currentFullSetTail);
            currentFullSetTail = null;
        }

        if (currentFullSetWing != null) {
            Destroy(currentFullSetWing);
            currentFullSetWing = null;
        }
    }

    private void ShowPant(int index) {
        if (pantRenderer != null && index >= 0 && index < pantMaterials.Count) {
            pantRenderer.material = pantMaterials[index];
        }
    }

    private void ShowHair(int index) {
        // Xoá hair cũ
        if (currentHair != null) { Destroy(currentHair); currentHair = null; }

        if (index >= 0 && index < hairPrefabs.Count && hairParent != null) {
            currentHair = Instantiate(hairPrefabs[index], hairParent);
        }
    }

    private void ShowShield(int index) {
        // Xoá shield cũ
        if (currentShield != null) { Destroy(currentShield); currentShield = null; }

        if (index >= 0 && index < shieldPrefabs.Count && shieldParent != null) {
            currentShield = Instantiate(shieldPrefabs[index], shieldParent);
        }
    }

    // Hàm này shop gọi trước khi Preview
    public void ClearEquippedItems() {
        if (currentHair != null) { Destroy(currentHair); currentHair = null; }
        if (currentShield != null) { Destroy(currentShield); currentShield = null; }
    }

    public void HideAllSingleItems() {
        ClearEquippedItems();
        ShowPant(-1); // reset pant

        // Reset lại initial material về mặc định
        if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null) {
            setFullRenderers[1].material = defaultInitialMaterial;
        }
    }
}