using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopSetFullManager : MonoBehaviour {
    [Header("------------UI Setup------------")]
    public List<Button> list_setFullBtns; // Danh sách nút chọn fullset
    public Button buyButton; // Nút mua fullset

    [Header("------------Full Set Data------------")]
    public List<FullSetInfo> fullSets; // Dữ liệu các fullset

    [Header("------------Spawn Parents------------")]
    public Transform hairParent;   // Điểm gắn hair
    public Transform shieldParent; // Điểm gắn shield
    public Transform tailWingParent; // Điểm gắn tail + wing

    [Header("------------Renderer Targets------------")]
    public Renderer pantRenderer;  // Renderer quần
    public Renderer bodyRenderer;  // Renderer body

    private int previewInd = -1; // Index fullset đang preview

    private GameObject currentHair;   // Prefab hair đang preview
    private GameObject currentShield; // Prefab shield đang preview
    private GameObject currentTail;   // Prefab tail đang preview
    private GameObject currentWing;   // Prefab wing đang preview

    private void OnEnable() {
        // Lưu trạng thái trước khi mở shop
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems();
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1);

        previewInd = -1;
        if (list_setFullBtns.Count > 0) {
            PreviewSetFull(0);
        }
        // Chỉ hiện Equipped cho item đang thực sự được trang bị
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();
        for (int i = 0; i < list_setFullBtns.Count; i++) {
            GameObject equippedObj = list_setFullBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedSetFull);  // chỉ đúng khi đang trang bị
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    private void OnDisable() {
        // Khi tắt shop xoá toàn bộ preview
        ClearPreview();
    }

    private void Start() {
        // Gắn sự kiện click cho các nút setfull
        for (int i = 0; i < list_setFullBtns.Count; i++) {
            int ind = i;
            list_setFullBtns[i].onClick.AddListener(() => PreviewSetFull(ind));
        }

        buyButton.onClick.AddListener(BuySetFull);
    }

    // Preview một fullset theo index    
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

    // Xoá toàn bộ prefab đang preview    
    private void ClearPreview() {
        if (currentHair) Destroy(currentHair);
        if (currentShield) Destroy(currentShield);
        if (currentTail) Destroy(currentTail);
        if (currentWing) Destroy(currentWing);

        currentHair = currentShield = currentTail = currentWing = null;
    }

    // Mua fullset đang preview    
    private void BuySetFull() {
        if (previewInd < 0) return;

        // Đánh dấu đã mua trong DataManager
        DataManager.Ins.SetPurchased("setfull", previewInd);
        Debug.Log("Đã mua setfull: " + previewInd);

        // Trang bị setfull
        DataManager.Ins.SetEquippedSetFull(previewInd);

        // Clear item lẻ khi trang bị setfull
        DataManager.Ins.SetEquippedHair(-1);
        DataManager.Ins.SetEquippedPant(-1);
        DataManager.Ins.SetEquippedShield(-1);

        // Áp dụng thay đổi
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        // Chỉ hiện Equipped cho item đang thực sự được trang bị
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();
        for (int i = 0; i < list_setFullBtns.Count; i++) {
            GameObject equippedObj = list_setFullBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedSetFull);  // chỉ đúng khi đang trang bị
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // Highlight nút fullset đang chọn    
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
