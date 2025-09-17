using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopShieldManagerPlayerPrefs : MonoBehaviour {
    [Header("------------UI Buttons------------")]
    public List<Button> list_shieldBtns; // Danh sách nút chọn shield
    public Button buyButton; // Nút mua shield

    [Header("------------Shield Prefabs------------")]
    public List<GameObject> list_shieldPrefabs; // Prefab các loại shield

    [Header("------------Attach Point------------")]
    public Transform trans_shieldParent; // Điểm gắn shield trên player

    private int int_previewIndex = -1; // Index đang preview
    private GameObject obj_currentPreviewShield; // Prefab shield đang preview

    private void OnEnable() {
        // Áp dụng trạng thái đã trang bị
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();
        int_previewIndex = -1;

        // Nếu có shieldBtn thì preview mặc định cái đầu tiên
        if (list_shieldBtns.Count > 0) {
            PreviewShield(0);
        }
        // Chỉ hiện Equipped cho item đang thực sự được trang bị
        int equippedShield = DataManager.Ins.GetEquippedShield();
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            GameObject equippedObj = list_shieldBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedShield);  // chỉ đúng khi đang trang bị
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    private void OnDisable() {
        // Lưu lại trạng thái khi tắt
        PlayerVisualManagerPlayerPrefs.instance.SaveCurrentState();
        ClearPreview();
    }

    private void Start() {
        // Gắn sự kiện click cho tất cả shieldBtns
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            int ind = i;
            list_shieldBtns[i].onClick.AddListener(() => PreviewShield(ind));
        }
        buyButton.onClick.AddListener(BuyShield);
    }

    // Preview một shield theo index    
    private void PreviewShield(int ind) {
        PlayerVisualManagerPlayerPrefs.instance.ShowFullSet(-1); // Tắt fullset
        PlayerVisualManagerPlayerPrefs.instance.HideAllSingleItems(); // Reset lại item đơn

        // Xoá tất cả shield hiện có trước khi preview
        PlayerVisualManagerPlayerPrefs.instance.ClearEquippedItems();

        // Xoá prefab cũ
        ClearPreview();

        int_previewIndex = ind;
        if (ind >= 0 && ind < list_shieldPrefabs.Count && trans_shieldParent != null) {
            obj_currentPreviewShield = Instantiate(list_shieldPrefabs[ind], trans_shieldParent);
        }

        HighlightShield(ind);
        Debug.Log("Preview shield: " + ind);
    }

    // Mua shield đang preview    
    private void BuyShield() {
        if (int_previewIndex < 0) return;

        // Đánh dấu là đã mua trong DataManager
        DataManager.Ins.SetPurchased("shield", int_previewIndex);
        Debug.Log("Đã mua shield: " + int_previewIndex);

        // Bỏ setfull khi mua item lẻ
        DataManager.Ins.SetEquippedSetFull(-1);

        // Trang bị shield
        DataManager.Ins.SetEquippedShield(int_previewIndex);

        // Áp dụng thay đổi
        PlayerVisualManagerPlayerPrefs.instance.ApplyEquippedItems();

        // Chỉ hiện Equipped cho item đang thực sự được trang bị
        int equippedShield = DataManager.Ins.GetEquippedShield();
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            GameObject equippedObj = list_shieldBtns[i].transform.Find("Equipped")?.gameObject;
            if (equippedObj != null) {
                bool isEquipped = (i == equippedShield);  // chỉ đúng khi đang trang bị
                equippedObj.SetActive(isEquipped);
            }
        }
    }

    // Xoá prefab preview hiện tại    
    private void ClearPreview() {
        if (obj_currentPreviewShield != null) {
            Destroy(obj_currentPreviewShield);
            obj_currentPreviewShield = null;
        }
    }

    // Highlight nút shield đang được chọn    
    private void HighlightShield(int ind) {
        for (int i = 0; i < list_shieldBtns.Count; i++) {
            Outline outline = list_shieldBtns[i].GetComponent<Outline>();
            if (outline == null) {
                outline = list_shieldBtns[i].gameObject.AddComponent<Outline>();
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
            outline.enabled = (i == ind);
        }
    }
}
