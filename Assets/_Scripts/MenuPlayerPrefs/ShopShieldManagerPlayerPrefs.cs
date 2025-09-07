using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    public List<Button> shieldBtns;
    public List<GameObject> shieldPrefabs;
    public Button buyButton;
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
        currentPreviewShield = Instantiate(shieldPrefabs[ind], shieldParent);

        HighlightShield(ind);
        Debug.Log("Preview shield: " + ind);
    }

    private void BuyShield() {
        if (previewIndex < 0) return;

        string key = "PurchasedShield_" + previewIndex;

        if (PlayerPrefs.GetInt(key, 0) == 0) {
            PlayerPrefs.SetInt(key, 1);
            Debug.Log("Đã mua shield: " + previewIndex);
        }

        // Gỡ setfull khi chọn item lẻ
        PlayerPrefs.SetInt("EquippedSetFull", -1);
        PlayerPrefs.SetInt("EquippedShield", previewIndex);
        PlayerPrefs.Save();

        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        // Sau khi mua thì xoá preview (để ApplyEquippedItems hiển thị cái đã equip)
        //ClearPreview();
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
