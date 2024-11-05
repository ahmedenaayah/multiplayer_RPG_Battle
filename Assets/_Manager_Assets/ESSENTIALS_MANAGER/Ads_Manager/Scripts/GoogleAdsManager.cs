using GoogleMobileAds.Api;
using UnityEngine;
using GoogleMobileAds;
using System.Collections;
using System;
/// <summary>
/// Manages Google Ads (Banner, Interstitial, and Rewarded) integration in Unity.
/// </summary>
/// <remarks>
/// Handles the initialization, loading, showing, and destruction of different types of ads.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-07-26</date>
public class GoogleAdsManager : MonoBehaviour
{
    [SerializeField] private GoogleAdsData googleAdsData;
    [SerializeField] private GameObject audiosHolder;

    private Ads_UI_Manager adsUIManager;
    private BannerViewController bannerView;
    private InterstitialAdController interstitial;
    private RewardedAdController rewardBasedVideo;

    private string canShowGamePlayAdsPlayerPref;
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
        canShowGamePlayAdsPlayerPref = "canshowads";
 
        JCBridge.IS_ADS_REMOVED = "adsRemoved";
        JCBridge.isAdsRemovedVal = PlayerPrefs.GetInt(JCBridge.IS_ADS_REMOVED);

        if (Instance == null)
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
        MobileAds.Initialize(initStatus =>
        {
            LoadAds();
        });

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

        if (JCBridge.isAdsRemovedVal == 0)
        {
            interstitial = new InterstitialAdController(adsID[1]);
            bannerView = new BannerViewController(adsID[0], bannerAdPosition);
            interstitial.adStatus.AddListener(adsUIManager.OnAdsOpenedClosed);
        }
        rewardBasedVideo = new RewardedAdController(adsID[2]);
        rewardBasedVideo.adStatus.AddListener(adsUIManager.OnAdsOpenedClosed);



        JCBridge.OnRemoveAds += DestroyBannerAd;
    }

    /// <summary>
    /// Shows the specified type of ad.
    /// </summary>
    /// <param name="ad">The type of ad to show.</param>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    public void ShowGoogleAd(AdsType ad, Action onComplete = null)
    {
        StopAllCoroutines();
        StartCoroutine(AdsInvoke(ad, onComplete));
    }

    /// <summary>
    /// Coroutine to invoke the display of ads based on the ad type.
    /// </summary>
    /// <param name="ad">The type of ad to show.</param>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    /// <returns>Enumerator for coroutine.</returns>
    private IEnumerator AdsInvoke(AdsType ad, Action onComplete = null)
    {
        if (ad == AdsType.Banner)
        {
            ShowBannerAd();
        }
        else if (ad == AdsType.Interstitial)
        {
            ShowInterstitialAd(onComplete);
        }
        else if (ad == AdsType.Reward)
        {
            ShowRewardVideoAd(onComplete);
        }
        yield return null;
    }

    /// <summary>
    /// Shows an interstitial ad and sets up a callback for when the ad is closed.
    /// </summary>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    private void ShowInterstitialAd(Action onComplete)
    {
        var isAdPlaying = false;
        if (JCBridge.isAdsRemovedVal == 0)
        {
            if (canShowGamePlayAds)
            {
                if (CheckInternet.isInternetConnected())
                {
                    if (interstitial != null)
                    {
                        if (interstitial.ShowAd())
                        {
                            InterstitialAdCloseReference(onComplete);
                            isAdPlaying = true;
                        }
                    }
                }
            }
        }

        if(!isAdPlaying)
        {
            if(onComplete!=null)
            {
                onComplete.Invoke();
            }
        }
    }

    /// <summary>
    /// Sets up a callback to be invoked when the interstitial ad is closed.
    /// </summary>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    private void InterstitialAdCloseReference(Action onComplete)
    {
        if (onComplete != null)
        {
            interstitial.OnAdClosed.RemoveAllListeners();
            interstitial.OnAdClosed.AddListener(() => onComplete.Invoke());
        }
    }

    /// <summary>
    /// Shows a rewarded video ad and sets up a callback for when the ad is closed.
    /// </summary>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    private void ShowRewardVideoAd(Action onComplete)
    {
        if (CheckInternet.isInternetConnected())
        {
            if (rewardBasedVideo != null)
            {
                if (rewardBasedVideo.ShowAd())
                {
                    RewardReference(onComplete);
                }
            }
        }
    }

    /// <summary>
    /// Sets up a callback to be invoked when the rewarded video ad is closed.
    /// </summary>
    /// <param name="onComplete">Callback invoked after the ad is closed.</param>
    private void RewardReference(Action onComplete)
    {
        if (onComplete != null)
        {
            rewardBasedVideo.OnRewardVideoClosed.RemoveAllListeners();
            rewardBasedVideo.OnRewardVideoClosed.AddListener(() => onComplete.Invoke());
        }
    }

    /// <summary>
    /// Shows a banner ad if ads are not removed and internet is connected.
    /// </summary>
    private void ShowBannerAd()
    {
        if (JCBridge.isAdsRemovedVal == 0)
        {
            if (CheckInternet.isInternetConnected())
            {
                if (bannerView != null)
                {
                    bannerView.LoadBannerAd(bannerAdPosition);
                }
            }
        }
    }

    /// <summary>
    /// Destroys the currently displayed banner ad.
    /// </summary>
    public void DestroyBannerAd()
    {
        if (bannerView != null)
        {
            bannerView.DestroyAd();
        }
    }

    private void OnDestroy()
    {
        JCBridge.OnRemoveAds -= DestroyBannerAd;
    }

    private bool CheckCanShowGamePlayAds()
    {
        return PlayerPrefs.GetInt(canShowGamePlayAdsPlayerPref,0)==0?false:true;
    }
    public void EnableGamePlayAds()
    {
        if(canShowGamePlayAds == false)
        {
            PlayerPrefs.SetInt(canShowGamePlayAdsPlayerPref, 1);
            canShowGamePlayAds = true;
        }
    }
}
