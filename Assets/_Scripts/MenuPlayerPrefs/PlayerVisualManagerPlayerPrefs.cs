using System.Collections.Generic;
using UnityEngine;

public class PlayerVisualManagerPlayerPrefs : MonoBehaviour {
    [Header("------------Hair & Shield Prefabs------------")]
    public List<GameObject> hairPrefabs;
    public List<GameObject> shieldPrefabs;

    [Header("Attach Points")]
    public Transform hairParent;   // vị trí gắn hair
    public Transform shieldParent; // vị trí gắn shield

    private GameObject currentHair;
    private GameObject currentShield;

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

        // tắt toàn bộ fullset
        for (int i = 0; i < fullSets.Count; i++) {
            if (fullSets[i].hairFull != null) fullSets[i].hairFull.SetActive(false);
            if (fullSets[i].shieldFull != null) fullSets[i].shieldFull.SetActive(false);
            if (fullSets[i].tailFull != null) fullSets[i].tailFull.SetActive(false);
            if (fullSets[i].wingFull != null) fullSets[i].wingFull.SetActive(false);
        }
    }

    public void ShowFullSet(int equippedSetFull) {
        // Bật/tắt toàn bộ fullset
        for (int i = 0; i < fullSets.Count; i++) {
            bool active = (i == equippedSetFull);
            if (fullSets[i].hairFull != null) fullSets[i].hairFull.SetActive(active);
            if (fullSets[i].shieldFull != null) fullSets[i].shieldFull.SetActive(active);
            if (fullSets[i].tailFull != null) fullSets[i].tailFull.SetActive(active);
            if (fullSets[i].wingFull != null) fullSets[i].wingFull.SetActive(active);
        }

        // Gán material pant & initial
        if (equippedSetFull >= 0 && equippedSetFull < fullSets.Count) {
            if (setFullRenderers.Length > 0 && setFullRenderers[0] != null)
                setFullRenderers[0].material = fullSets[equippedSetFull].pantFull;

            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = fullSets[equippedSetFull].initialFull;
        }
        else { // không chọn fullset
            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = defaultInitialMaterial;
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
