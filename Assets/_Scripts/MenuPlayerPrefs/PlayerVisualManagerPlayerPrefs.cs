using System.Collections.Generic;
using UnityEngine;

public class PlayerVisualManagerPlayerPrefs : MonoBehaviour {
    // ============ KHAI BÁO BIẾN ============

    [Header("------------Hair & Shield Prefabs------------")]
    public List<GameObject> list_hairPrefabs;          // Danh sách prefabs các kiểu tóc
    public List<GameObject> list_shieldPrefabs;        // Danh sách prefabs các loại khiên

    [Header("------------Attach Points------------")]
    public Transform trans_hairParent;                  // Transform để gắn tóc
    public Transform trans_shieldParent;                // Transform để gắn khiên
    public Transform trans_tailWingParent;              // Transform để gắn đuôi và cánh

    // Biến lưu trữ vật phẩm hiện tại
    private GameObject obj_currentHair;               // Tóc đang được trang bị
    private GameObject obj_currentShield;             // Khiên đang được trang bị

    // Biến lưu trữ vật phẩm từ set full
    private GameObject currentFullSetHair;        // Tóc từ set full
    private GameObject currentFullSetShield;      // Khiên từ set full
    private GameObject currentFullSetTail;        // Đuôi từ set full
    private GameObject currentFullSetWing;        // Cánh từ set full

    [Header("------------Pant Settings------------")]
    public Renderer pantRenderer;                 // Renderer cho phần quần
    public List<Material> list_pantMaterials;          // Danh sách materials cho các loại quần

    [Header("------------Full Set Settings------------")]
    public List<FullSetInfo> list_fullSets;            // Danh sách các set full
    public Renderer[] arr_setFullRenderers;           // Các renderers cho set full

    // Biến lưu trạng thái đã lưu
    [HideInInspector] public int savedHair = -1;      // ID tóc đã lưu
    [HideInInspector] public int savedShield = -1;    // ID khiên đã lưu
    [HideInInspector] public int savedPant = -1;      // ID quần đã lưu

    [Header("------------Default Initial Material------------")]
    public Material defaultInitialMaterial;       // Material mặc định ban đầu

    public static PlayerVisualManagerPlayerPrefs instance;  // Instance singleton

    private void Awake() {
        instance = this;  // Thiết lập instance singleton
    }

    /// <summary>
    /// Áp dụng tất cả vật phẩm đã được trang bị từ DataManager
    /// </summary>
    public void ApplyEquippedItems() {
        int equippedHair = DataManager.Ins.GetEquippedHair();
        int equippedShield = DataManager.Ins.GetEquippedShield();
        int equippedPant = DataManager.Ins.GetEquippedPant();
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();

        Debug.Log($"ApplyEquippedItems => hair:{equippedHair}, pant:{equippedPant}, shield:{equippedShield}, set:{equippedSetFull}");

        // Ưu tiên hiển thị set full nếu được trang bị
        if (equippedSetFull >= 0 && equippedSetFull < list_fullSets.Count) {
            HideAllSingleItems();
            ShowFullSet(equippedSetFull);
        }
        else {
            ShowFullSet(-1);
            ShowHair(equippedHair);
            ShowShield(equippedShield);
            ShowPant(equippedPant);

            // Áp dụng material mặc định nếu có
            if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null && defaultInitialMaterial != null)
                arr_setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    /// <summary>
    /// Lưu trạng thái hiện tại vào biến tạm
    /// </summary>
    public void SaveCurrentState() {
        // Kiểm tra DataManager đã sẵn sàng chưa
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;
        savedHair = DataManager.Ins.GetEquippedHair();
        savedShield = DataManager.Ins.GetEquippedShield();
        savedPant = DataManager.Ins.GetEquippedPant();
    }

    /// <summary>
    /// Khôi phục trạng thái đã lưu trước đó
    /// </summary>
    public void RestoreSavedState() {
        ShowHair(savedHair);
        ShowShield(savedShield);
        ShowPant(savedPant);

        // Áp dụng material mặc định
        if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null && defaultInitialMaterial != null)
            arr_setFullRenderers[1].material = defaultInitialMaterial;

        ClearFullSetSpawnedItems();
    }

    /// <summary>
    /// Hiển thị set full theo index
    /// </summary>
    /// <param name="equippedSetFull">Index của set full (-1 để ẩn set full)</param>
    public void ShowFullSet(int equippedSetFull) {
        ClearFullSetSpawnedItems();

        if (equippedSetFull >= 0 && equippedSetFull < list_fullSets.Count) {
            SpawnFullSetItems(equippedSetFull);

            // Áp dụng materials cho set full
            if (arr_setFullRenderers.Length > 0 && arr_setFullRenderers[0] != null)
                arr_setFullRenderers[0].material = list_fullSets[equippedSetFull].pantFull;

            if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null)
                arr_setFullRenderers[1].material = list_fullSets[equippedSetFull].initialFull;
        }
        else {
            // Áp dụng material mặc định khi không có set full
            if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null)
                arr_setFullRenderers[1].material = defaultInitialMaterial;
        }
    }

    /// <summary>
    /// Tạo các vật phẩm từ set full
    /// </summary>
    /// <param name="setIndex">Index của set full</param>
    private void SpawnFullSetItems(int setIndex) {
        FullSetInfo setInfo = list_fullSets[setIndex];

        // Tạo tóc từ set full
        if (setInfo.hairFull != null && trans_hairParent != null) {
            currentFullSetHair = Instantiate(setInfo.hairFull, trans_hairParent);
        }

        // Tạo khiên từ set full
        if (setInfo.shieldFull != null && trans_shieldParent != null) {
            currentFullSetShield = Instantiate(setInfo.shieldFull, trans_shieldParent);
        }

        // Tạo đuôi từ set full
        if (setInfo.tailFull != null && trans_tailWingParent != null) {
            currentFullSetTail = Instantiate(setInfo.tailFull, trans_tailWingParent);
        }

        // Tạo cánh từ set full
        if (setInfo.wingFull != null && trans_tailWingParent != null) {
            currentFullSetWing = Instantiate(setInfo.wingFull, trans_tailWingParent);
        }
    }

    /// <summary>
    /// Xóa tất cả vật phẩm đã tạo từ set full
    /// </summary>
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

    /// <summary>
    /// Hiển thị quần theo index
    /// </summary>
    /// <param name="index">Index của quần (-1 để ẩn quần)</param>
    private void ShowPant(int index) {
        if (pantRenderer != null && index >= 0 && index < list_pantMaterials.Count) {
            pantRenderer.material = list_pantMaterials[index];
        }
    }

    /// <summary>
    /// Hiển thị tóc theo index
    /// </summary>
    /// <param name="index">Index của tóc (-1 để ẩn tóc)</param>
    private void ShowHair(int index) {
        if (obj_currentHair != null) {
            Destroy(obj_currentHair);
            obj_currentHair = null;
        }

        if (index >= 0 && index < list_hairPrefabs.Count && trans_hairParent != null) {
            obj_currentHair = Instantiate(list_hairPrefabs[index], trans_hairParent);
        }
    }

    /// <summary>
    /// Hiển thị khiên theo index
    /// </summary>
    /// <param name="index">Index của khiên (-1 để ẩn khiên)</param>
    private void ShowShield(int index) {
        if (obj_currentShield != null) {
            Destroy(obj_currentShield);
            obj_currentShield = null;
        }

        if (index >= 0 && index < list_shieldPrefabs.Count && trans_shieldParent != null) {
            obj_currentShield = Instantiate(list_shieldPrefabs[index], trans_shieldParent);
        }
    }

    /// <summary>
    /// Xóa tất cả vật phẩm đang trang bị (tóc và khiên)
    /// </summary>
    public void ClearEquippedItems() {
        if (obj_currentHair != null) {
            Destroy(obj_currentHair);
            obj_currentHair = null;
        }
        if (obj_currentShield != null) {
            Destroy(obj_currentShield);
            obj_currentShield = null;
        }
    }

    /// <summary>
    /// Ẩn tất cả vật phẩm đơn lẻ (tóc, khiên, quần)
    /// </summary>
    public void HideAllSingleItems() {
        ClearEquippedItems();
        ShowPant(-1);

        // Áp dụng material mặc định
        if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null && defaultInitialMaterial != null) {
            arr_setFullRenderers[1].material = defaultInitialMaterial;
        }
    }
}