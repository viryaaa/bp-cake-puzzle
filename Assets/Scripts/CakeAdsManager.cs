using UnityEngine;
using UnityEngine.Advertisements;

public class CakeAdsManager : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public static CakeAdsManager Instance;

    // Reference only (for Unity Dashboard / Cloud APIs; not passed to Advertisement.Initialize)
    public const string ORGANIZATION_CORE_ID = "13470010647683";

    private const string ANDROID_GAME_ID = "800570858";
    private const string REWARDED_PLACEMENT_ID = "BP_Rewarded_Android";
    private const string INTERSTITIAL_PLACEMENT_ID = "BP_Interstitial_Android";
    private const string BANNER_PLACEMENT_ID = "BP_Banner_Android";

    [SerializeField] private bool testMode = false; // Real (Live) Ads ON
    [SerializeField] private BannerPosition bannerPosition = BannerPosition.BOTTOM_CENTER;

    private bool isRewardedLoaded = false;
    private bool isInterstitialLoaded = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitAds();
    }

    public void InitAds()
    {
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(ANDROID_GAME_ID, testMode, this);
        }
    }

    public void OnInitializationComplete()
    {
        LoadRewarded();
        LoadInterstitial();
        LoadBanner();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogError($"Unity Ads Init failed: {error} - {message}");
    }

    // --- Rewarded ---
    public void LoadRewarded()
    {
        isRewardedLoaded = false;
        Advertisement.Load(REWARDED_PLACEMENT_ID, this);
    }

    public void ShowRewardedAd()
    {
        if (isRewardedLoaded)
            Advertisement.Show(REWARDED_PLACEMENT_ID, this);
        else
            LoadRewarded();
    }

    // --- Interstitial ---
    public void LoadInterstitial()
    {
        isInterstitialLoaded = false;
        Advertisement.Load(INTERSTITIAL_PLACEMENT_ID, this);
    }

    public void ShowInterstitialAd()
    {
        if (isInterstitialLoaded)
            Advertisement.Show(INTERSTITIAL_PLACEMENT_ID, this);
        else
            LoadInterstitial();
    }

    // --- Banner ---
    public void LoadBanner()
    {
        Advertisement.Banner.SetPosition(bannerPosition);
        BannerLoadOptions options = new BannerLoadOptions
        {
            loadCallback = OnBannerLoaded,
            errorCallback = OnBannerError
        };
        Advertisement.Banner.Load(BANNER_PLACEMENT_ID, options);
    }

    private void OnBannerLoaded()
    {
        ShowBanner();
    }

    private void OnBannerError(string message)
    {
        Debug.LogWarning($"Banner load failed ({BANNER_PLACEMENT_ID}): {message}");
    }

    public void ShowBanner()
    {
        Advertisement.Banner.Show(BANNER_PLACEMENT_ID);
    }

    public void HideBanner()
    {
        Advertisement.Banner.Hide();
    }

    // --- Load Callbacks ---
    public void OnUnityAdsAdLoaded(string placementId)
    {
        if (placementId == REWARDED_PLACEMENT_ID) isRewardedLoaded = true;
        if (placementId == INTERSTITIAL_PLACEMENT_ID) isInterstitialLoaded = true;
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        if (placementId == REWARDED_PLACEMENT_ID) isRewardedLoaded = false;
        if (placementId == INTERSTITIAL_PLACEMENT_ID) isInterstitialLoaded = false;
        Debug.LogWarning($"Ad load failed ({placementId}): {message}");
    }

    // --- Show Callbacks ---
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState state)
    {
        if (placementId == REWARDED_PLACEMENT_ID)
        {
            if (state == UnityAdsShowCompletionState.COMPLETED)
            {
                CakePuzzleGame.Instance?.GrantRewardMoves(3);
            }
            LoadRewarded();
        }
        else if (placementId == INTERSTITIAL_PLACEMENT_ID)
        {
            LoadInterstitial();
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        if (placementId == REWARDED_PLACEMENT_ID) LoadRewarded();
        if (placementId == INTERSTITIAL_PLACEMENT_ID) LoadInterstitial();
    }

    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }
}
