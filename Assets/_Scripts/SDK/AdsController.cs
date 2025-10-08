using System;
using System.Collections;
using UnityEngine;

public class AdsController : MonoBehaviour {
    public static AdsController Instance { get; private set; }

    [Header("-----------Ad Unit IDs-----------")]
#if UNITY_ANDROID
    private string interstitialAdUnitId = "08a4c2ee787148e7";
    private string rewardedAdUnitId = "cfce02e40fcc205d";
    private string bannerAdUnitId = "867edadc74688fae";
#elif UNITY_IOS
    private string interstitialAdUnitId = "d5e6f48cc57a3768";
    private string rewardedAdUnitId = "27d9b6b0a66055c4";
    private string bannerAdUnitId = "94a79256a48fa6a8";
#else
    private string interstitialAdUnitId = "08a4c2ee787148e7";
    private string rewardedAdUnitId = "cfce02e40fcc205d";
    private string bannerAdUnitId = "867edadc74688fae";
#endif

    [Header("-----------Options-----------")]
    [Tooltip("Hiện banner ngay khi init xong")]
    public bool showBannerOnInit = false;

    [Tooltip("Vị trí banner")]
    public MaxSdkBase.BannerPosition bannerPosition = MaxSdkBase.BannerPosition.BottomCenter;

    [Tooltip("Tạm dừng game khi hiện quảng cáo")]
    public bool pauseGameDuringAds = true;

    [Header("-----------Retry Settings-----------")]
    [Tooltip("Số lần retry tối đa khi load thất bại")]
    public int maxRetryCount = 3;

    // Events cho Rewarded Ads
    public event Action OnRewardedAdCompleted;
    public event Action OnRewardedAdFailed;

    // Tracking state
    public bool IsShowingAd { get; private set; }
    private bool _rewardGrantedThisAd;
    private int _interstitialRetryAttempt = 0;
    private int _rewardedRetryAttempt = 0;
    private int _bannerRetryAttempt = 0;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
            return;
        }
    }

    // ---------------- Initialization ----------------
    public void InitializeAds() {
        Debug.Log("[AdsController] Đang khởi tạo quảng cáo...");

        // Đăng ký callbacks trước khi load
        RegisterInterstitialCallbacks();
        RegisterRewardedCallbacks();
        RegisterBannerCallbacks();

        // Load quảng cáo lần đầu
        LoadInterstitial();
        LoadRewarded();
        LoadBanner();

        Debug.Log("[AdsController] Khởi tạo hoàn tất!");
    }

    // ---------------- Interstitial Callbacks ----------------
    private void RegisterInterstitialCallbacks() {
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoaded;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailed;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayed;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialDisplayFailed;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHidden;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClicked;
    }

    private void OnInterstitialLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] ✓ Interstitial load thành công!");
        _interstitialRetryAttempt = 0; // Reset retry count
    }

    private void OnInterstitialLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo) {
        _interstitialRetryAttempt++;
        Debug.LogWarning($"[AdsController] ✗ Interstitial load thất bại (Lần {_interstitialRetryAttempt}): {errorInfo.Message}");

        if (_interstitialRetryAttempt < maxRetryCount) {
            float retryDelay = Mathf.Pow(2, _interstitialRetryAttempt); // Exponential backoff: 2s, 4s, 8s...
            Debug.Log($"[AdsController] → Thử lại sau {retryDelay}s...");
            Invoke(nameof(LoadInterstitial), retryDelay);
        }
        else {
            Debug.LogError($"[AdsController] Đã đạt giới hạn retry ({maxRetryCount} lần) cho Interstitial!");
        }
    }

    private void OnInterstitialDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Interstitial đang hiển thị");
        IsShowingAd = true;
        if (pauseGameDuringAds) Time.timeScale = 0f;
    }

    private void OnInterstitialDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo) {
        Debug.LogWarning($"[AdsController] Interstitial hiển thị thất bại: {errorInfo.Message}");
        LoadInterstitial(); // Load lại ngay
    }

    private void OnInterstitialHidden(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Interstitial đã đóng");
        IsShowingAd = false;
        if (pauseGameDuringAds) Time.timeScale = 1f;
        LoadInterstitial(); // Preload cho lần sau
    }

    private void OnInterstitialClicked(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Interstitial được click");
    }

    // ---------------- Rewarded Callbacks ----------------
    private void RegisterRewardedCallbacks() {
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedLoaded;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedLoadFailed;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedDisplayed;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedDisplayFailed;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedHidden;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedClicked;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedReceived;
    }

    private void OnRewardedLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] ✓ Rewarded load thành công!");
        _rewardedRetryAttempt = 0;
    }

    private void OnRewardedLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo) {
        _rewardedRetryAttempt++;
        Debug.LogWarning($"[AdsController] ✗ Rewarded load thất bại (Lần {_rewardedRetryAttempt}): {errorInfo.Message}");

        if (_rewardedRetryAttempt < maxRetryCount) {
            float retryDelay = Mathf.Pow(2, _rewardedRetryAttempt);
            Debug.Log($"[AdsController] → Thử lại sau {retryDelay}s...");
            Invoke(nameof(LoadRewarded), retryDelay);
        }
        else {
            Debug.LogError($"[AdsController] Đã đạt giới hạn retry ({maxRetryCount} lần) cho Rewarded!");
        }
    }

    private void OnRewardedDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Rewarded đang hiển thị");
        _rewardGrantedThisAd = false;
        IsShowingAd = true;
        if (pauseGameDuringAds) Time.timeScale = 0f;
    }

    private void OnRewardedDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo) {
        Debug.LogWarning($"[AdsController] Rewarded hiển thị thất bại: {errorInfo.Message}");
        IsShowingAd = false;
        OnRewardedAdFailed?.Invoke();
        LoadRewarded();
    }

    private void OnRewardedReceived(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo) {
        Debug.Log($"[AdsController] 🎁 Người chơi nhận thưởng: {reward.Label} x{reward.Amount}");
        _rewardGrantedThisAd = true;
    }

    private void OnRewardedHidden(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Rewarded đã đóng");
        IsShowingAd = false;
        if (pauseGameDuringAds) Time.timeScale = 1f;

        // Chỉ invoke callback nếu người chơi đã nhận thưởng
        if (_rewardGrantedThisAd) {
            OnRewardedAdCompleted?.Invoke();
        }
        else {
            Debug.LogWarning("[AdsController] Người chơi đóng ad trước khi nhận thưởng!");
            OnRewardedAdFailed?.Invoke();
        }

        LoadRewarded(); // Preload cho lần sau
    }

    private void OnRewardedClicked(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Rewarded được click");
    }

    // ---------------- Banner Callbacks ----------------
    private void RegisterBannerCallbacks() {
        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerLoaded;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerLoadFailed;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerClicked;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerExpanded;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerCollapsed;
    }

    private void OnBannerLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] ✓ Banner load thành công!");
        _bannerRetryAttempt = 0;
    }

    private void OnBannerLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo) {
        _bannerRetryAttempt++;
        Debug.LogWarning($"[AdsController] ✗ Banner load thất bại (Lần {_bannerRetryAttempt}): {errorInfo.Message}");

        if (_bannerRetryAttempt < maxRetryCount) {
            float retryDelay = Mathf.Pow(2, _bannerRetryAttempt);
            Debug.Log($"[AdsController] → Thử lại sau {retryDelay}s...");
            Invoke(nameof(LoadBanner), retryDelay);
        }
    }

    private void OnBannerClicked(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Banner được click");
    }

    private void OnBannerExpanded(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Banner expanded");
    }

    private void OnBannerCollapsed(string adUnitId, MaxSdkBase.AdInfo adInfo) {
        Debug.Log("[AdsController] Banner collapsed");
    }

    // ---------------- Public Methods ----------------
    public void LoadInterstitial() {
        Debug.Log("[AdsController] Đang load Interstitial...");
        MaxSdk.LoadInterstitial(interstitialAdUnitId);
    }

    public void LoadRewarded() {
        Debug.Log("[AdsController] Đang load Rewarded...");
        MaxSdk.LoadRewardedAd(rewardedAdUnitId);
    }

    public void LoadBanner() {
        Debug.Log("[AdsController] Đang tạo Banner...");

        // Tạo banner với vị trí được chỉ định
        MaxSdk.CreateBanner(bannerAdUnitId, bannerPosition);

        // Set adaptive banner để tự điều chỉnh kích thước
        MaxSdk.SetBannerExtraParameter(bannerAdUnitId, "adaptive_banner", "true");

        // Set màu nền (tùy chọn)
        MaxSdk.SetBannerBackgroundColor(bannerAdUnitId, Color.black);

        // Ẩn hoặc hiện banner tùy theo setting
        if (showBannerOnInit) {
            MaxSdk.ShowBanner(bannerAdUnitId);
        }
        else {
            MaxSdk.HideBanner(bannerAdUnitId);
        }
    }

    public void ShowInterstitial() {
        // Không show nếu đang có ad khác hiển thị
        if (IsShowingAd) {
            Debug.LogWarning("[AdsController] Đang có quảng cáo khác hiển thị!");
            // return false;
        }

        if (MaxSdk.IsInterstitialReady(interstitialAdUnitId)) {
            Debug.Log("[AdsController] Đang show Interstitial...");
            MaxSdk.ShowInterstitial(interstitialAdUnitId);
            // return true;
        }
        else {
            Debug.LogWarning("[AdsController] Interstitial chưa sẵn sàng!");
            LoadInterstitial();
            // return false;
        }
    }

    public void ShowRewarded() {
        // Không show nếu đang có ad khác hiển thị
        if (IsShowingAd) {
            Debug.LogWarning("[AdsController] Đang có quảng cáo khác hiển thị!");
            // return false;
        }

        if (MaxSdk.IsRewardedAdReady(rewardedAdUnitId)) {
            Debug.Log("[AdsController] Đang show Rewarded...");
            MaxSdk.ShowRewardedAd(rewardedAdUnitId);
            // return true;
        }
        else {
            Debug.LogWarning("[AdsController] Rewarded chưa sẵn sàng!");
            OnRewardedAdFailed?.Invoke();
            LoadRewarded();
            // return false;
        }
    }

    public void ShowBanner() {
        Debug.Log("[AdsController] Hiện Banner");
        MaxSdk.ShowBanner(bannerAdUnitId);
    }

    public void HideBanner() {
        Debug.Log("[AdsController] Ẩn Banner");
        MaxSdk.HideBanner(bannerAdUnitId);
    }

    public void DestroyBanner() {
        Debug.Log("[AdsController] Hủy Banner");
        MaxSdk.DestroyBanner(bannerAdUnitId);
    }

    // ---------------- Utility Methods ----------------
    public bool IsInterstitialReady() {
        return MaxSdk.IsInterstitialReady(interstitialAdUnitId);
    }

    public bool IsRewardedReady() {
        return MaxSdk.IsRewardedAdReady(rewardedAdUnitId);
    }

    private void OnDestroy() {
        // Unregister callbacks khi destroy
        if (Instance == this) {
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= OnInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= OnInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnInterstitialDisplayFailed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= OnInterstitialClicked;

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= OnRewardedLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= OnRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= OnRewardedClicked;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnRewardedReceived;

            MaxSdkCallbacks.Banner.OnAdLoadedEvent -= OnBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= OnBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent -= OnBannerClicked;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent -= OnBannerExpanded;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent -= OnBannerCollapsed;
        }
    }
}