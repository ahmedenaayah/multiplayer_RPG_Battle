using GoogleMobileAds.Api;
using UnityEngine;
using System.Collections;
using System;

public class GoogleAdsManager : MonoBehaviour
{
    [SerializeField] private GoogleAdsData googleAdsData;
    [SerializeField] private GameObject audiosHolder;

    private Ads_UI_Manager adsUIManager;
#if UNITY_ANDROID || UNITY_IOS

    private BannerViewController bannerView;
    private InterstitialAdController interstitial;
    private RewardedAdController rewardBasedVideo;
#endif

    private string canShowGamePlayAdsPlayerPref = "canshowads";
    private bool canShowGamePlayAds;
    private AdPosition bannerAdPosition;

    public static GoogleAdsManager Instance { get; private set; }

    public enum AdsType
    {
        Interstitial,
        Reward,
        Banner,
        None
    }

    private void Awake()
    {
        JCBridge.IS_ADS_REMOVED = "adsRemoved";
        JCBridge.isAdsRemovedVal = PlayerPrefs.GetInt(JCBridge.IS_ADS_REMOVED);

        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Instance.ShowBannerAd();
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
#if UNITY_ANDROID || UNITY_IOS
        MobileAds.Initialize(initStatus =>
        {
            LoadAds();
        });
#endif

        canShowGamePlayAds = CheckCanShowGamePlayAds();
    }

    /// <summary>
    /// Loads the ad controllers and initializes ad status listeners.
    /// </summary>
    private void LoadAds()
    {
        adsUIManager = new Ads_UI_Manager();
        adsUIManager.audiosHolder = audiosHolder;

        var adsID = googleAdsData.GetAdsIds();
        bannerAdPosition = googleAdsData.GetBannerAdPosition();

        if(JCBridge.isAdsRemovedVal == 0)
        {
#if UNITY_ANDROID || UNITY_IOS
            interstitial = new InterstitialAdController(adsID[1]);
            bannerView = new BannerViewController(adsID[0], bannerAdPosition);
            interstitial.adStatus.AddListener(adsUIManager.OnAdsOpenedClosed);
#endif
        }

#if UNITY_ANDROID || UNITY_IOS
        rewardBasedVideo = new RewardedAdController(adsID[2]);
        rewardBasedVideo.adStatus.AddListener(adsUIManager.OnAdsOpenedClosed);
#endif

        JCBridge.OnRemoveAds += DestroyBannerAd;
    }

    public void ShowGoogleAd(AdsType ad, Action onComplete = null)
    {
#if UNITY_ANDROID || UNITY_IOS
        StopAllCoroutines();
        StartCoroutine(AdsInvoke(ad, onComplete));
#else
        Debug.Log("Ads are not supported on this platform.");
        onComplete?.Invoke();
#endif
    }

    private IEnumerator AdsInvoke(AdsType ad, Action onComplete = null)
    {
        if(ad == AdsType.Banner)
        {
            ShowBannerAd();
        }
        else if(ad == AdsType.Interstitial)
        {
            ShowInterstitialAd(onComplete);
        }
        else if(ad == AdsType.Reward)
        {
            ShowRewardVideoAd(onComplete);
        }
        yield return null;
    }

    private void ShowInterstitialAd(Action onComplete)
    {
#if UNITY_ANDROID || UNITY_IOS
        var isAdPlaying = false;
        if (JCBridge.isAdsRemovedVal == 0 && canShowGamePlayAds && CheckInternet.isInternetConnected())
        {
            if (interstitial?.ShowAd() == true)
            {
                InterstitialAdCloseReference(onComplete);
                isAdPlaying = true;
            }
        }

        if (!isAdPlaying)
        {
            onComplete?.Invoke();
        }
#else
        Debug.Log("Interstitial ads are not supported on this platform.");
        onComplete?.Invoke();
#endif
    }

    private void InterstitialAdCloseReference(Action onComplete)
    {
#if UNITY_ANDROID || UNITY_IOS
        if (onComplete != null)
        {
            interstitial.OnAdClosed.RemoveAllListeners();
            interstitial.OnAdClosed.AddListener(() => onComplete.Invoke());
        }
#endif
    }

    private void ShowRewardVideoAd(Action onComplete)
    {
#if UNITY_ANDROID || UNITY_IOS
        if (CheckInternet.isInternetConnected())
        {
            if (rewardBasedVideo?.ShowAd() == true)
            {
                RewardReference(onComplete);
            }
        }
#else
        Debug.Log("Rewarded ads are not supported on this platform.");
        onComplete?.Invoke();
#endif
    }

    private void RewardReference(Action onComplete)
    {
#if UNITY_ANDROID || UNITY_IOS
        if (onComplete != null)
        {
            rewardBasedVideo.OnRewardVideoClosed.RemoveAllListeners();
            rewardBasedVideo.OnRewardVideoClosed.AddListener(() => onComplete.Invoke());
        }
#endif
    }

    private void ShowBannerAd()
    {
#if UNITY_ANDROID || UNITY_IOS
        if (JCBridge.isAdsRemovedVal == 0 && CheckInternet.isInternetConnected())
        {
            bannerView?.LoadBannerAd(bannerAdPosition);
        }
#else
        Debug.Log("Banner ads are not supported on this platform.");
#endif
    }

    public void DestroyBannerAd()
    {
#if UNITY_ANDROID || UNITY_IOS
        bannerView?.DestroyAd();
#endif
    }

    private void OnDestroy()
    {
        JCBridge.OnRemoveAds -= DestroyBannerAd;
    }

    private bool CheckCanShowGamePlayAds()
    {
        return PlayerPrefs.GetInt(canShowGamePlayAdsPlayerPref, 0) == 1;
    }

    public void EnableGamePlayAds()
    {
        if(!canShowGamePlayAds)
        {
            PlayerPrefs.SetInt(canShowGamePlayAdsPlayerPref, 1);
            canShowGamePlayAds = true;
        }
    }
}
