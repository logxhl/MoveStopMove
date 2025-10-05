using UnityEngine;
using UnityEngine.UI;

public class BtnAdsClick : MonoBehaviour
{
    public Button[] btnShowAd;
    
    private void Start()
    {
        if (btnShowAd != null)
        {
            foreach (var button in btnShowAd)
            {
                button.onClick.AddListener(OnShowAdClicked);
            }
        }
    }

    private void OnShowAdClicked()
    {
        // Show rewarded ad
        AdsController.Instance.ShowRewarded();
    }
}
          

  
