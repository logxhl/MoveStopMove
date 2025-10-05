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

    // Áp dụng tất cả vật phẩm đã được trang bị từ DataManager
    // Với cơ chế mới: chỉ được trang bị 1 thứ duy nhất
    public void ApplyEquippedItems() {
        int equippedHair = DataManager.Ins.GetEquippedHair();
        int equippedShield = DataManager.Ins.GetEquippedShield();
        int equippedPant = DataManager.Ins.GetEquippedPant();
        int equippedSetFull = DataManager.Ins.GetEquippedSetFull();

        // Debug.Log($"ApplyEquippedItems => hair:{equippedHair}, pant:{equippedPant}, shield:{equippedShield}, set:{equippedSetFull}");

        // Ưu tiên hiển thị set full nếu được trang bị
        if (equippedSetFull >= 0 && equippedSetFull < list_fullSets.Count) {
            ClearAllEquippedItems();
            ShowFullSet(equippedSetFull);
        }
        // Nếu có hair được trang bị
        else if (equippedHair >= 0) {
            ClearAllEquippedItems();
            ShowHair(equippedHair);
            ApplyDefaultMaterial();
        }
        // Nếu có shield được trang bị
        else if (equippedShield >= 0) {
            ClearAllEquippedItems();
            ShowShield(equippedShield);
            ApplyDefaultMaterial();
        }
        // Nếu có pant được trang bị
        else if (equippedPant >= 0) {
            ClearAllEquippedItems();
            ShowPant(equippedPant);
            ApplyDefaultMaterial();
        }
        // Nếu không có gì được trang bị
        else {
            ClearAllEquippedItems();
            ApplyDefaultMaterial();
        }
    }

    // Áp dụng material mặc định
    public void ApplyDefaultMaterial() {
        if (arr_setFullRenderers.Length > 1 && arr_setFullRenderers[1] != null && defaultInitialMaterial != null)
            arr_setFullRenderers[1].material = defaultInitialMaterial;
    }

    // Lưu trạng thái hiện tại vào biến tạm    
    public void SaveCurrentState() {
        // Kiểm tra DataManager đã sẵn sàng chưa
        if (DataManager.Ins == null || !DataManager.Ins.isLoaded) return;
        savedHair = DataManager.Ins.GetEquippedHair();
        savedShield = DataManager.Ins.GetEquippedShield();
        savedPant = DataManager.Ins.GetEquippedPant();
    }

    // Khôi phục trạng thái đã lưu trước đó    
    public void RestoreSavedState() {
        // Với cơ chế mới, chỉ hiển thị 1 item duy nhất
        if (DataManager.Ins.GetEquippedSetFull() >= 0) {
            // Nếu có setfull được trang bị, ưu tiên hiển thị setfull
            ApplyEquippedItems();
        }
        else if (savedHair >= 0) {
            ClearAllEquippedItems();
            ShowHair(savedHair);
            ApplyDefaultMaterial();
        }
        else if (savedShield >= 0) {
            ClearAllEquippedItems();
            ShowShield(savedShield);
            ApplyDefaultMaterial();
        }
        else if (savedPant >= 0) {
            ClearAllEquippedItems();
            ShowPant(savedPant);
            ApplyDefaultMaterial();
        }
        else {
            ClearAllEquippedItems();
            ApplyDefaultMaterial();
        }
    }

    // Hiển thị set full theo index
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
            ApplyDefaultMaterial();
        }
    }

    // Tạo các vật phẩm từ set full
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

    // Xóa tất cả vật phẩm đã tạo từ set full    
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

    // Hiển thị quần theo index
    private void ShowPant(int index) {
        if (pantRenderer != null && index >= 0 && index < list_pantMaterials.Count) {
            pantRenderer.material = list_pantMaterials[index];
        }
        else if (pantRenderer != null && defaultInitialMaterial != null) {
            // Nếu không có pant hoặc index không hợp lệ, dùng material mặc định
            pantRenderer.material = defaultInitialMaterial;
        }
    }

    // Hiển thị tóc theo index
    private void ShowHair(int index) {
        if (obj_currentHair != null) {
            Destroy(obj_currentHair);
            obj_currentHair = null;
        }

        if (index >= 0 && index < list_hairPrefabs.Count && trans_hairParent != null) {
            obj_currentHair = Instantiate(list_hairPrefabs[index], trans_hairParent);
        }
    }

    // Hiển thị khiên theo index
    private void ShowShield(int index) {
        if (obj_currentShield != null) {
            Destroy(obj_currentShield);
            obj_currentShield = null;
        }

        if (index >= 0 && index < list_shieldPrefabs.Count && trans_shieldParent != null) {
            obj_currentShield = Instantiate(list_shieldPrefabs[index], trans_shieldParent);
        }
    }

    // Xóa tất cả vật phẩm đang trang bị (tóc và khiên)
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

    // Xóa tất cả vật phẩm đang trang bị (bao gồm cả pant và setfull)
    public void ClearAllEquippedItems() {
        ClearEquippedItems(); // Xóa hair và shield
        ClearFullSetSpawnedItems(); // Xóa setfull items

        // Reset pant về material mặc định
        if (pantRenderer != null && defaultInitialMaterial != null) {
            pantRenderer.material = defaultInitialMaterial;
        }
    }

    // Ẩn tất cả vật phẩm đơn lẻ (tóc, khiên, quần) - deprecated, dùng ClearAllEquippedItems thay thế
    public void HideAllSingleItems() {
        ClearAllEquippedItems();
    }
}