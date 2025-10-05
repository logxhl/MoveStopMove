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
    public Button btnAds;

    private void Start() {
        if (btnRetry != null) {
            btnRetry.onClick.AddListener(OnRetryClicked);
        }
        if(btnAds != null) {
            btnAds.onClick.AddListener(() => {
                // Debug.Log("Show inter ad");
                if (AdsController.Instance != null) {
                    AdsController.Instance.ShowInterstitial();
                }
            });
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
