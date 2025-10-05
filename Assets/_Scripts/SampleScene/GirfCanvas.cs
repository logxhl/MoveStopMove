using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GirfCanvas : MonoBehaviour
{
    public ItemDatabase freeItem;
    public Image iconSprite;
    public TextMeshProUGUI itemDes;
    public Button pressKey;
    public Button btnAds;
    private void Awake() {
        RandomItemGift();
        if(pressKey != null) {
            pressKey.onClick.AddListener(LoadScence);
        }
        if (btnAds != null) {
            btnAds.onClick.AddListener(OnAdsButtonClicked);
        }
    }

    private void OnAdsButtonClicked() {
        // Show interstitial ad
        AdsController.Instance.ShowInterstitial();
    }
    
    private void LoadScence() {
        SampleController.instance.LoadSceneMenu();
    }
    public void RandomItemGift() {
        if (freeItem.itemGift.Length != 0) {
            int ind = Random.Range(0, freeItem.itemGift.Length);
            iconSprite.sprite = freeItem.itemGift[ind].itemIcon;
            itemDes.text = freeItem.itemGift[ind].itemDescription;
        }
    }


}
