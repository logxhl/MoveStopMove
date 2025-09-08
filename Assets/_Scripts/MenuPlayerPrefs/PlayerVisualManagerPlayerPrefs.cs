using System.Collections.Generic;
using UnityEngine;

public class PlayerVisualManagerPlayerPrefs : MonoBehaviour {
    [Header("------------Hair & Shield Prefabs------------")]
    public List<GameObject> hairPrefabs;
    public List<GameObject> shieldPrefabs;

    [Header("Attach Points")]
    public Transform hairParent;
    public Transform shieldParent;
    public Transform tailWingParent;

    private GameObject currentHair;
    private GameObject currentShield;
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

    [HideInInspector] public int savedHair = -1;
    [HideInInspector] public int savedShield = -1;
    [HideInInspector] public int savedPant = -1;

    [Header("------------Default Initial Material------------")]
    public Material defaultInitialMaterial;

    public static PlayerVisualManagerPlayerPrefs instance;

    private void Awake() {
        instance = this;
    }

    public void ApplyEquippedItems() {
        int equippedHair = DataManager.Ins.GetEquippedHair();
        int equippedShield = DataManager.Ins.GetEquippedShield();
        int equippedPant = DataManager.Ins.GetEquippedPant();
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();

        Debug.Log($"ApplyEquippedItems => hair:{equippedHair}, pant:{equippedPant}, shield:{equippedShield}, set:{equippedSetFull}");

        if (equippedSetFull >= 0 && equippedSetFull < fullSets.Count) {
            HideAllSingleItems();
            ShowFullSet(equippedSetFull);
        }
        else {
            ShowFullSet(-1);
            ShowHair(equippedHair);
            ShowShield(equippedShield);
            ShowPant(equippedPant);

            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null)
                setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    public void SaveCurrentState() {
        savedHair = DataManager.Ins.GetEquippedHair();
        savedShield = DataManager.Ins.GetEquippedShield();
        savedPant = DataManager.Ins.GetEquippedPant();
    }

    public void RestoreSavedState() {
        ShowHair(savedHair);
        ShowShield(savedShield);
        ShowPant(savedPant);

        if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null)
            setFullRenderers[1].material = defaultInitialMaterial;

        ClearFullSetSpawnedItems();
    }

    public void ShowFullSet(int equippedSetFull) {
        ClearFullSetSpawnedItems();

        if (equippedSetFull >= 0 && equippedSetFull < fullSets.Count) {
            SpawnFullSetItems(equippedSetFull);

            if (setFullRenderers.Length > 0 && setFullRenderers[0] != null)
                setFullRenderers[0].material = fullSets[equippedSetFull].pantFull;

            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = fullSets[equippedSetFull].initialFull;
        }
        else {
            if (setFullRenderers.Length > 1 && setFullRenderers[1] != null)
                setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    private void SpawnFullSetItems(int setIndex) {
        FullSetInfo setInfo = fullSets[setIndex];

        if (setInfo.hairFull != null && hairParent != null) {
            currentFullSetHair = Instantiate(setInfo.hairFull, hairParent);
        }

        if (setInfo.shieldFull != null && shieldParent != null) {
            currentFullSetShield = Instantiate(setInfo.shieldFull, shieldParent);
        }

        if (setInfo.tailFull != null && tailWingParent != null) {
            currentFullSetTail = Instantiate(setInfo.tailFull, tailWingParent);
        }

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
        if (currentHair != null) {
            Destroy(currentHair);
            currentHair = null;
        }

        if (index >= 0 && index < hairPrefabs.Count && hairParent != null) {
            currentHair = Instantiate(hairPrefabs[index], hairParent);
        }
    }

    private void ShowShield(int index) {
        if (currentShield != null) {
            Destroy(currentShield);
            currentShield = null;
        }

        if (index >= 0 && index < shieldPrefabs.Count && shieldParent != null) {
            currentShield = Instantiate(shieldPrefabs[index], shieldParent);
        }
    }

    public void ClearEquippedItems() {
        if (currentHair != null) {
            Destroy(currentHair);
            currentHair = null;
        }
        if (currentShield != null) {
            Destroy(currentShield);
            currentShield = null;
        }
    }

    public void HideAllSingleItems() {
        ClearEquippedItems();
        ShowPant(-1);

        if (setFullRenderers.Length > 1 && setFullRenderers[1] != null && defaultInitialMaterial != null) {
            setFullRenderers[1].material = defaultInitialMaterial;
        }
    }
}