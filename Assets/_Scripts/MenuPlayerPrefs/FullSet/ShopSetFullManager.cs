using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSetFullManager : MonoBehaviour {
    [Header("------------UI Setup------------")]
    public List<Button> list_setFullBtns;
    public Button buyButton;
    public TextMeshProUGUI textBuy;
    public GameObject obj_btnBuyAds;

    [Header("------------Full Set Data------------")]
    public List<FullSetInfo> fullSets;

    [Header("------------Spawn Parents------------")]
    public Transform hairParent;
    public Transform shieldParent;
    public Transform tailWingParent;

    [Header("------------Renderer Targets------------")]
    public Renderer pantRenderer;
    public Renderer bodyRenderer;

    private int previewInd = -1;
    private GameObject currentHair;
    private GameObject currentShield;
    private GameObject currentTail;
    private GameObject currentWing;

    private PriceSetFull priceSetFull;

    private void OnEnable() {
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        previewInd = -1;
        UpdateEquippedUI();

        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();
        if (equippedSetFull >= 0 && equippedSetFull < list_setFullBtns.Count) {
            PreviewSetFull(equippedSetFull); // Preview set full đang equipped
        }
        else {
            if (list_setFullBtns.Count > 0) {
                PreviewSetFull(0); // Preview item đầu tiên
            }
        }
    }

    private void OnDisable() {
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        priceSetFull = FindObjectOfType<PriceSetFull>();

        for (int i = 0; i < list_setFullBtns.Count; i++) {
            int ind = i;
            list_setFullBtns[i].onClick.AddListener(() => PreviewSetFull(ind));
        }
        buyButton.onClick.AddListener(BuySetFull);
    }

    // ====== Preview full set ======
    private void PreviewSetFull(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ClearAllEquippedItems();
        previewInd = ind;
        ClearPreview();

        if (ind >= 0 && ind < fullSets.Count) {
            FullSetInfo data = fullSets[ind];

            if (data.hairFull && hairParent)
                currentHair = Instantiate(data.hairFull, hairParent);
            if (data.shieldFull && shieldParent)
                currentShield = Instantiate(data.shieldFull, shieldParent);
            if (data.tailFull && tailWingParent)
                currentTail = Instantiate(data.tailFull, tailWingParent);
            if (data.wingFull && tailWingParent)
                currentWing = Instantiate(data.wingFull, tailWingParent);

            if (pantRenderer && data.pantFull)
                pantRenderer.material = data.pantFull;
            if (bodyRenderer && data.initialFull)
                bodyRenderer.material = data.initialFull;
        }

        HighlightSetFull(ind);
        UpdateBuyButtonState(ind);

        // Gọi PriceSetFull để cập nhật UI
        priceSetFull?.UpdateButtonState(ind);

        Debug.Log("Preview setfull: " + ind);
    }

    private void ClearPreview() {
        if (currentHair) Destroy(currentHair);
        if (currentShield) Destroy(currentShield);
        if (currentTail) Destroy(currentTail);
        if (currentWing) Destroy(currentWing);
        currentHair = currentShield = currentTail = currentWing = null;
    }

    // ====== Mua hoặc equip ======
    private void BuySetFull() {
        if (previewInd < 0) return;

        if (DataManager.Ins.IsPurchased("setfull", previewInd)) {
            // Trang bị set full
            DataManager.Ins.SetEquippedHair(-1);
            DataManager.Ins.SetEquippedPant(-1);
            DataManager.Ins.SetEquippedShield(-1);
            DataManager.Ins.SetEquippedSetFull(previewInd);

            Debug.Log("Trang bị setfull: " + previewInd);
            UpdateEquippedUI();
            UpdateBuyButtonState(previewInd);
            priceSetFull?.UpdateButtonState(previewInd);
        }
    }

    // ✅ Cập nhật trạng thái nút mua / ads
    private void UpdateBuyButtonState(int ind) {
        bool isPurchased = DataManager.Ins.IsPurchased("setfull", ind);
        int equippedIndex = DataManager.Ins.GetEquippedSetFull();

        if (isPurchased) {
            buyButton.gameObject.SetActive(true);
            obj_btnBuyAds.SetActive(false);

            if (textBuy != null) {
                if (equippedIndex == ind) {
                    textBuy.text = "EQUIPPED";
                    buyButton.interactable = false;
                }
                else {
                    textBuy.text = "SELECT";
                    buyButton.interactable = true;
                }
            }
        }
        else {
            buyButton.gameObject.SetActive(false);
            obj_btnBuyAds.SetActive(true);
        }
    }

    // ✅ Gọi từ PriceSetFull khi click item
    public void OnItemSelectedFromPriceManager(int index) {
        PreviewSetFull(index);
    }

    // ✅ Gọi từ PriceSetFull khi trang bị item
    public void OnItemEquippedFromPriceManager(int index) {
        UpdateEquippedUI();
        UpdateBuyButtonState(index);
    }

    private void UpdateEquippedUI() {
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();
        for (int i = 0; i < list_setFullBtns.Count; i++) {
            GameObject equippedObj = list_setFullBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                equippedObj.SetActive(i == equippedSetFull);
            }
        }
    }

    private void HighlightSetFull(int ind) {
        for (int i = 0; i < list_setFullBtns.Count; i++) {
            Outline outline = list_setFullBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = list_setFullBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}
