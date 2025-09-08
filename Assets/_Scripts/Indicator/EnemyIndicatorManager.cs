using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// EnemyIndicatorManager
/// Quản lý UI indicator để chỉ hướng enemy khi nằm ngoài màn hình.
/// </summary>
public class EnemyIndicatorManager : MonoBehaviour {
    [Header("------------ Setup ------------")]
    public Camera mainCam;                   // Camera chính
    public RectTransform indicatorsParent;   // Holder chứa indicator UI
    public GameObject indicatorPrefab;       // Prefab indicator

    [Header("------------ Settings ------------")]
    public float edgeOffset = 50f;           // Khoảng cách offset từ viền màn hình

    // Dictionary: enemyTransform -> IndicatorData
    private Dictionary<Transform, IndicatorData> enemyIndi = new Dictionary<Transform, IndicatorData>();

    [Header("------------ Debug / UI ------------")]
    public EnemyAI enemy;                    // Enemy tạm để debug coin
    public TextMeshProUGUI textCoinEnemy;    // Text coin enemy
    public Image indica;                     // Hình mũi tên
    public Image oval;                       // Hình oval viền
    public GameObject player;                // Player (để check die)

    /// <summary>
    /// Xóa toàn bộ indicator
    /// </summary>
    public void ClearAllIndicators() {
        foreach (var kvp in enemyIndi) {
            if (kvp.Value.indicatorUI != null) {
                Destroy(kvp.Value.indicatorUI.gameObject);
            }
        }
        enemyIndi.Clear();
    }

    /// <summary>
    /// Đăng ký enemy mới để tạo indicator
    /// </summary>
    public void RegisterEnemy(EnemyAI enemy) {
        if (enemyIndi.ContainsKey(enemy.transform)) return;

        // Tạo indicator mới
        GameObject ind = Instantiate(indicatorPrefab, indicatorsParent);
        ind.SetActive(true);

        // Nếu prefab có script EnemyIndicator → khởi tạo với coinText
        EnemyIndicator indScript = ind.GetComponent<EnemyIndicator>();
        if (indScript != null) {
            indScript.Init(enemy.coinText);
        }

        // Lưu vào dictionary
        IndicatorData indicatorData = new IndicatorData(ind.GetComponent<RectTransform>(), enemy);
        enemyIndi[enemy.transform] = indicatorData;
    }

    /// <summary>
    /// Update màu của indicator enemy
    /// </summary>
    public void UpdateEnemyColor(Transform enemyTransform, Color newColor) {
        if (enemyIndi.ContainsKey(enemyTransform)) {
            IndicatorData data = enemyIndi[enemyTransform];
            ApplyColorToIndicator(data, newColor);
        }
        else {
            Debug.LogWarning($"Enemy {enemyTransform.name} not found in indicator registry");
        }
    }

    /// <summary>
    /// Gán màu cho indicator
    /// </summary>
    private void ApplyColorToIndicator(IndicatorData data, Color enemyColor) {
        if (data.indica != null) {
            data.indica.color = enemyColor;
        }

        if (data.oval != null) {
            data.oval.color = enemyColor;
        }
    }

    /// <summary>
    /// Xóa indicator của 1 enemy
    /// </summary>
    public void UnregisterEnemy(Transform enemy) {
        if (!enemyIndi.ContainsKey(enemy)) return;
        Destroy(enemyIndi[enemy].indicatorUI.gameObject);
        enemyIndi.Remove(enemy);
    }

    private void Update() {
        // Nếu player bị Destroy hoặc inactive → xóa hết indicator
        if (player == null || !player.activeSelf) {
            ClearAllIndicators();
            return;
        }

        // Debug: cập nhật text coin của enemy
        if (enemy != null && textCoinEnemy != null) {
            textCoinEnemy.text = enemy.coinText.text;
        }

        // Cập nhật vị trí indicator cho từng enemy
        foreach (var kvp in enemyIndi) {
            Transform enemy = kvp.Key;
            IndicatorData arrowUI = kvp.Value;

            if (enemy == null) {
                Destroy(arrowUI.indicatorUI.gameObject);
                continue;
            }

            Vector3 viewportPos = mainCam.WorldToViewportPoint(enemy.position);

            // Nếu enemy trong màn hình → tắt indicator
            if (viewportPos.z > 0 &&
                viewportPos.x > 0 && viewportPos.x < 1 &&
                viewportPos.y > 0 && viewportPos.y < 1) {
                arrowUI.indicatorUI.gameObject.SetActive(false);
                continue;
            }

            arrowUI.indicatorUI.gameObject.SetActive(true);

            // Vector từ tâm màn hình đến enemy
            Vector2 fromCenter = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);

            // Nếu enemy nằm phía sau camera → đảo hướng
            if (viewportPos.z < 0) {
                fromCenter = -fromCenter;
                viewportPos.x = 1f - viewportPos.x;
                viewportPos.y = 1f - viewportPos.y;
            }

            // Góc quay của indicator
            float angle = Mathf.Atan2(fromCenter.y, fromCenter.x) * Mathf.Rad2Deg;
            arrowUI.indicatorUI.rotation = Quaternion.Euler(0, 0, angle - 90f);

            // Đặt indicator sát mép màn hình
            Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
            Vector2 screenPos = new Vector2(viewportPos.x * Screen.width, viewportPos.y * Screen.height);
            Vector2 dir = (screenPos - screenCenter).normalized;

            float slope = dir.y / dir.x;
            Vector2 edgePos = screenCenter;

            if (dir.x > 0)
                edgePos.x = Screen.width - edgeOffset;
            else
                edgePos.x = edgeOffset;
            edgePos.y = screenCenter.y + slope * (edgePos.x - screenCenter.x);

            if (edgePos.y > Screen.height - edgeOffset || edgePos.y < edgeOffset) {
                if (dir.y > 0)
                    edgePos.y = Screen.height - edgeOffset;
                else
                    edgePos.y = edgeOffset;

                edgePos.x = screenCenter.x + (edgePos.y - screenCenter.y) / slope;
            }
            arrowUI.indicatorUI.position = edgePos;
        }
    }
}
