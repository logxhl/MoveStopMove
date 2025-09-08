using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPantManagerPlayerPrefs : MonoBehaviour {
    public List<Button> pantBtns;
    public List<Material> pantMaterials;
    public Renderer pantRenderer;
    public Button buyButton;
    private int previewInd = -1;

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewInd = -1;
        if (pantBtns.Count > 0) {
            PreviewPant(0);
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
    }

    private void Start() {
        for (int i = 0; i < pantBtns.Count; i++) {
            int ind = i;
            pantBtns[i].onClick.AddListener(() => PreviewPant(ind));
        }
        buyButton.onClick.AddListener(BuyPant);
    }

    private void BuyPant() {
        if (previewInd < 0) return;

        // Mark as purchased using DataManager
        DataManager.Ins.SetPurchased("pant", previewInd);

        // Clear setfull when equipping single item
        DataManager.Ins.SetEquippedSetFull(-1);

        // Equip the pant
        DataManager.Ins.SetEquippedPant(previewInd);

        // Apply visual changes
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        Debug.Log("Đã mua và trang bị pant: " + previewInd);
    }

    private void PreviewPant(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1);
        previewInd = ind;
        ShowPant(ind);
        HighlightPant(ind);
        Debug.Log("Preview pant: " + ind);
    }

    private void ShowPant(int ind) {
        if (pantRenderer != null && ind >= 0 && ind < pantMaterials.Count) {
            pantRenderer.material = pantMaterials[ind];
        }
    }

    private void HighlightPant(int ind) {
        for (int i = 0; i < pantBtns.Count; i++) {
            Outline outline = pantBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = pantBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}