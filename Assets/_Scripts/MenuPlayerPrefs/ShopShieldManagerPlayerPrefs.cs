using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    [Header("UI Buttons")]
    public List<Button> shieldBtns;
    public Button buyButton;

    [Header("Shield Prefabs")]
    public List<GameObject> shieldPrefabs;

    [Header("Attach Point")]
    public Transform shieldParent;

    private int previewIndex = -1;
    private GameObject currentPreviewShield; // prefab đang preview

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewIndex = -1;
        if (shieldBtns.Count > 0) {
            PreviewShield(0);
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        for (int i = 0; i < shieldBtns.Count; i++) {
            int ind = i;
            shieldBtns[i].onClick.AddListener(() => PreviewShield(ind));
        }
        buyButton.onClick.AddListener(BuyShield);
    }

    private void PreviewShield(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1); // tắt fullset
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems(); // reset lại prefab + material

        // Xoá toàn bộ hair / shield hiện tại trước khi preview
        PlayerVisualManagerPlayerPrefs.instance.ClearEquippedItems();

        // Xoá prefab cũ trước khi spawn cái mới
        ClearPreview();

        previewIndex = ind;
        if (ind >= 0 && ind < shieldPrefabs.Count && shieldParent != null) {
            currentPreviewShield = Instantiate(shieldPrefabs[ind], shieldParent);
        }

        HighlightShield(ind);
        Debug.Log("Preview shield: " + ind);
    }

    private void BuyShield() {
        if (previewIndex < 0) return;

        // Mark as purchased using DataManager
        DataManager.Ins.SetPurchased("shield", previewIndex);
        Debug.Log("Đã mua shield: " + previewIndex);

        // Clear setfull when equipping single item
        DataManager.Ins.SetEquippedSetFull(-1);

        // Equip the shield
        DataManager.Ins.SetEquippedShield(previewIndex);

        // Apply visual changes
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
    }

    private void ClearPreview() {
        if (currentPreviewShield != null) {
            Destroy(currentPreviewShield);
            currentPreviewShield = null;
        }
    }

    private void HighlightShield(int ind) {
        for (int i = 0; i < shieldBtns.Count; i++) {
            Outline outline = shieldBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = shieldBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}