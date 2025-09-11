using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeadSceneUI : MonoBehaviour {
    [Header("UI References")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI rankText;
    public Button btnRetry;

    [Header("Popup Prefab")]
    public GameObject retryPopupPrefab; // prefab popup
    //public Transform canvasParent;      // Canvas trong scene (gán ở Inspector)

    private void Awake() {
        if (btnRetry != null) {
            btnRetry.onClick.AddListener(OnRetryClicked);
        }
    }

    public void SetCoin(int coin) {
        if (coinText != null) coinText.text = SampleController.instance.player.GetCoin().ToString();
    }

    public void SetRank(string rank) {
        if (rankText != null) rankText.text = rank;
    }

    private void OnRetryClicked() {
        // Ẩn DeadSceneUI
        gameObject.SetActive(false);

        // Spawn prefab popup
        if (retryPopupPrefab != null) {
            Instantiate(retryPopupPrefab);
        }
        else {
            Debug.LogWarning("Chưa gán prefab hoặc canvasParent!");
        }
    }
}
