using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class ShopHairManagerPlayerPrefs : MonoBehaviour {
    [Header("UI Buttons")]
    public List<Button> hairBtns;
    public Button buyButton;

    [Header("Hair Prefabs")]
    public List<GameObject> hairPrefabs;

    [Header("Attach Point")]
    public Transform hairParent;

    private int previewIndex = -1;
    private GameObject currentPreviewHair; // prefab hiện đang spawn

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewIndex = -1;
        if (hairBtns.Count > 0) {
            PreviewHair(0);
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        for (int i = 0; i < hairBtns.Count; i++) {
            int ind = i;
            hairBtns[i].onClick.AddListener(() => PreviewHair(ind));
        }
        buyButton.onClick.AddListener(BuyHair);
    }

    private void PreviewHair(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1); // tắt fullset
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems(); // reset lại prefab + material

        // Xoá toàn bộ hair / shield hiện tại trước khi preview
        PlayerVisualManagerPlayerPrefs.instance.ClearEquippedItems();

        // Xoá prefab cũ trước khi spawn mới
        ClearPreview();

        previewIndex = ind;
        if (ind >= 0 && ind < hairPrefabs.Count && hairParent != null) {
            currentPreviewHair = Instantiate(hairPrefabs[ind], hairParent);
        }

        HighlightHair(ind);
        Debug.Log("Preview hair: " + ind);
    }

    private void BuyHair() {
        if (previewIndex < 0) return;

        // Mark as purchased using DataManager
        DataManager.Ins.SetPurchased("hair", previewIndex);
        Debug.Log("Đã mua hair: " + previewIndex);

        // Clear setfull when equipping single item
        DataManager.Ins.SetEquippedSetFull(-1);

        // Equip the hair
        DataManager.Ins.SetEquippedHair(previewIndex);

        // Apply visual changes
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
    }

    private void ClearPreview() {
        if (currentPreviewHair != null) {
            Destroy(currentPreviewHair);
            currentPreviewHair = null;
        }
    }

    private void HighlightHair(int ind) {
        for (int i = 0; i < hairBtns.Count; i++) {
            Outline outline = hairBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = hairBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}