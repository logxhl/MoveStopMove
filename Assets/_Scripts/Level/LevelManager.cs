using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour {
    public static LevelManager instance;
    public GameObject[] levels;
    private int currentLevel;

    private void Awake() {
        if (instance == null) {
            instance = this;
            // Đăng ký lắng nghe sự kiện scene load
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else {
            Destroy(gameObject);
            return;
        }
    }

    private void OnDestroy() {
        // Hủy đăng ký để tránh memory leak
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        //  Lấy level từ DataManager thay vì PlayerPrefs
        if (DataManager.Ins != null) {
            currentLevel = DataManager.Ins.GetLevel();
        }
        else {
            // Fallback nếu DataManager chưa sẵn sàng
            currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        }
        ShowLevel(currentLevel);
    }

    private void Start() {
        LoadCurrentLevel();
        Debug.Log("level: " + currentLevel);
        ShowLevel(currentLevel);
    }
       
    //  Load level từ DataManager    
    private void LoadCurrentLevel() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            currentLevel = DataManager.Ins.GetLevel();

            // Đảm bảo level ít nhất là 1
            if (currentLevel <= 0) {
                currentLevel = 1;
                DataManager.Ins.SaveLevel(currentLevel);
            }
        }
        else {
            // Fallback nếu DataManager chưa sẵn sàng
            currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
            Debug.LogWarning("DataManager chưa sẵn sàng, sử dụng PlayerPrefs tạm thời");
        }
    }
   
    //  Tăng level và lưu vào DataManager    
    public void NextLevel() {
        currentLevel++;

        if (DataManager.Ins != null) {
            DataManager.Ins.SaveLevel(currentLevel);
            Debug.Log($"Level tăng lên {currentLevel} và đã lưu vào DataManager");
        }
        else {
            // Fallback lưu vào PlayerPrefs
            PlayerPrefs.SetInt("CurrentLevel", currentLevel);
            Debug.LogWarning("DataManager không khả dụng, lưu level vào PlayerPrefs");
        }
    }
    
    // Set level trực tiếp
    public void SetLevel(int level) {
        currentLevel = Mathf.Max(1, level); // Đảm bảo level >= 1

        if (DataManager.Ins != null) {
            DataManager.Ins.SaveLevel(currentLevel);
        }
        else {
            PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        }

        ShowLevel(currentLevel);
        Debug.Log($"Set level to {currentLevel}");
    }

   
    // Hiển thị level tương ứng
    public void ShowLevel(int level) {
        if (levels == null || levels.Length == 0) {
            Debug.LogError("Chưa gán mảng levels trong LevelManager!");
            return;
        }

        // Đảm bảo level >= 1
        if (level <= 0) {
            Debug.LogWarning($"Level {level} không hợp lệ, tự động set = 1");
            level = 1;
        }

        // Tắt tất cả levels
        foreach (GameObject lv in levels) {
            if (lv != null)
                lv.SetActive(false);
        }

        // Bật level tương ứng (cycle qua các level nếu vượt quá số lượng có sẵn)
        int ind = (level - 1) % levels.Length;
        if (levels[ind] != null) {
            levels[ind].SetActive(true);
            Debug.Log($"Hiển thị level {level} (index {ind})");
        }
        else {
            Debug.LogError($"Level GameObject tại index {ind} bị null!");
        }
    }


   
    // Lấy level hiện tại
    public int GetCurrentLevel() {
        return currentLevel;
    }
   
    // Reset level về 1    
    public void ResetLevel() {
        SetLevel(1);
    }
       
    // Kiểm tra có thể lên level tiếp theo không
    public bool CanAdvanceLevel() {
        // Có thể customize logic này tùy theo game design
        return true; // Hiện tại cho phép level vô hạn
    }
       
    // Đồng bộ level với DataManager    
    public void SyncWithDataManager() {
        if (DataManager.Ins != null && DataManager.Ins.isLoaded) {
            int savedLevel = DataManager.Ins.GetLevel();
            if (savedLevel != currentLevel) {
                currentLevel = savedLevel;
                ShowLevel(currentLevel);
                Debug.Log($"Đồng bộ level với DataManager: {currentLevel}");
            }
        }
    }
   
    // Lấy tổng số level có sẵn
    public int GetTotalLevels() {
        return levels != null ? levels.Length : 0;
    }
}