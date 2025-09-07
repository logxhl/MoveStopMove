using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopSetFullManager : MonoBehaviour {
    [Header("UI Setup")]
    public List<Button> setFullBtns;
    public Button buyButton;

    [Header("Full Set Data")]
    public List<FullSetInfo> fullSets;

    [Header("Spawn Parents")]
    public Transform hairParent;
    public Transform shieldParent;
    public Transform tailWingParent;

    [Header("Renderer Targets")]
    public Renderer pantRenderer;   // quần
    public Renderer bodyRenderer;   // body/initial

    private int previewInd = -1;

    private GameObject currentHair;
    private GameObject currentShield;
    private GameObject currentTail;
    private GameObject currentWing;

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems();
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1);

        previewInd = -1;
        if (setFullBtns.Count > 0) {
            PreviewSetFull(0);
        }
    }

    private void OnDisable() {
        // Khi tắt shop fullset → xoá toàn bộ prefab preview
        ClearPreview();
    }


    private void Start() {
        for (int i = 0; i < setFullBtns.Count; i++) {
            int ind = i;
            setFullBtns[i].onClick.AddListener(() => PreviewSetFull(ind));
        }

        buyButton.onClick.AddListener(BuySetFull);
    }

    private void PreviewSetFull(int ind) {
        previewInd = ind;

        ClearPreview();

        if (ind >= 0 && ind < fullSets.Count) {
            FullSetInfo data = fullSets[ind];

            // Spawn hair
            if (data.hairFull && hairParent)
                currentHair = Instantiate(data.hairFull, hairParent);

            // Spawn shield
            if (data.shieldFull && shieldParent)
                currentShield = Instantiate(data.shieldFull, shieldParent);

            // Spawn tail
            if (data.tailFull && tailWingParent)
                currentTail = Instantiate(data.tailFull, tailWingParent);

            // Spawn wing
            if (data.wingFull && tailWingParent)
                currentWing = Instantiate(data.wingFull, tailWingParent);

            // Đổi material pant & body
            if (pantRenderer && data.pantFull)
                pantRenderer.material = data.pantFull;
            if (bodyRenderer && data.initialFull)
                bodyRenderer.material = data.initialFull;
        }

        HighlightSetFull(ind);
        Debug.Log("Preview setfull: " + ind);
    }

    private void ClearPreview() {
        if (currentHair) Destroy(currentHair);
        if (currentShield) Destroy(currentShield);
        if (currentTail) Destroy(currentTail);
        if (currentWing) Destroy(currentWing);

        currentHair = currentShield = currentTail = currentWing = null;
    }

    private void BuySetFull() {
        if (previewInd < 0) return;

        string key = "PurchasedSetFull_" + previewInd;
        if (PlayerPrefs.GetInt(key, 0) == 0) {
            PlayerPrefs.SetInt(key, 1);
            Debug.Log("Đã mua setfull: " + previewInd);
        }

        PlayerPrefs.SetInt("EquippedSetFull", previewInd);

        // gỡ các item lẻ khi đã chọn fullset
        PlayerPrefs.SetInt("EquippedHair", -1);
        PlayerPrefs.SetInt("EquippedPant", -1);
        PlayerPrefs.SetInt("EquippedShield", -1);

        PlayerPrefs.Save();

        //ClearPreview();
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
    }

    private void HighlightSetFull(int ind) {
        for (int i = 0; i < setFullBtns.Count; i++) {
            Outline outline = setFullBtns[i].GetComponent<Outline>();

            if (outline == null) {
                outline = setFullBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }

            outline.enabled = (i == ind);
        }
    }
}
