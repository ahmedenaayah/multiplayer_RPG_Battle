using System;
using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.Events;

namespace GoogleMobileAds
{
    /// <summary>
    /// Demonstrates how to use Google Mobile Ads rewarded ads.
    /// </summary>
    public class RewardedAdController
    {
        private string _adUnitId = "unused";
 
        private bool canGiveReward;
        public UnityEvent OnRewardVideoClosed;
        public UnityEvent<bool> adStatus;

        public RewardedAdController(string adUnitId)
        {
             _adUnitId = adUnitId;
             canGiveReward = false;
            OnRewardVideoClosed = new UnityEvent();
            adStatus = new UnityEvent<bool>();

            OnRewardVideoClosed.RemoveAllListeners();

            LoadAd();
        }
        private RewardedAd _rewardedAd;

        private bool rewardAdLoaded;

        private bool IsAdLoaded()
        {
            return _rewardedAd != null;
        }
        /// <summary>
        /// Loads the ad.
        /// </summary>
        private void LoadAd()
        {
            // Clean up the old ad before loading a new one.
            if (_rewardedAd != null)
            {
                DestroyAd();
            }


           // Debug.Log("Loading rewarded ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            RewardedAd.Load(_adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    rewardAdLoaded = false;
                    Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    rewardAdLoaded = false;

                    Debug.LogError("Unexpected error: Rewarded load event fired with null ad and null error.");
                    return;
                }
                rewardAdLoaded = true;

                // The operation completed successfully.
                Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
                _rewardedAd = ad;
                RegisterEventHandlers(_rewardedAd);
            });
        }

        /// <summary>
        /// Shows the ad.
        /// </summary>
        public bool ShowAd()
        {
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                adStatus.Invoke(true);
                canGiveReward = false;

                Debug.Log("Showing rewarded ad.");
                _rewardedAd.Show((Reward reward) =>
                {
                    Debug.Log(String.Format("Rewarded ad granted a reward: {0} {1}",
                                            reward.Amount,
                                            reward.Type));
#if UNITY_EDITOR
                    OnRewardVideoClosed.Invoke();
                    OnRewardVideoClosed.RemoveAllListeners();
#endif
                   canGiveReward = true;
                });
                return true;
            }
            else
            {
                LoadAd();
                Debug.LogError("Rewarded ad is not ready yet.");
                return false;
            }
        }


        /// <summary>
        /// Destroys the ad.
        /// </summary>
        private void DestroyAd()
        {
            if (_rewardedAd != null)
            {
                Debug.Log("Destroying rewarded ad.");
                _rewardedAd.Destroy();
                _rewardedAd = null;

                rewardAdLoaded = false;

            }
        }


        /// <summary>
        /// Logs the ResponseInfo.
        /// </summary>
        private void LogResponseInfo()
        {
            if (_rewardedAd != null)
            {
                var responseInfo = _rewardedAd.GetResponseInfo();
                UnityEngine.Debug.Log(responseInfo);
            }
        }

        private void RegisterEventHandlers(RewardedAd ad)
        {
            // Raised when the ad closed full screen content.
            // Raised when the ad closed full screen content.
            ad.OnAdFullScreenContentClosed += () =>
            {
                adStatus.Invoke(false);

                Debug.Log("Rewarded ad full screen content closed.");
                LoadAd();
#if (UNITY_IOS || UNITY_ANDROID)&& !UNITY_EDITOR

                if (canGiveReward)
                {
                     OnRewardVideoClosed.Invoke();
                    OnRewardVideoClosed.RemoveAllListeners();
                    canGiveReward = false;
                }
#endif

            };
            /*
            // Raised when the ad is estimated to have earned money.
            ad.OnAdPaid += (AdValue adValue) =>
            {
                Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                    adValue.Value,
                    adValue.CurrencyCode));
            };
            // Raised when an impression is recorded for an ad.
            ad.OnAdImpressionRecorded += () =>
            {
                Debug.Log("Rewarded ad recorded an impression.");
            };
            // Raised when a click is recorded for an ad.
            ad.OnAdClicked += () =>
            {
                Debug.Log("Rewarded ad was clicked.");
            };
            // Raised when the ad opened full screen content.
            ad.OnAdFullScreenContentOpened += () =>
            {
                Debug.Log("Rewarded ad full screen content opened.");
            };
           
            // Raised when the ad failed to open full screen content.
            ad.OnAdFullScreenContentFailed += (AdError error) =>
            {
                Debug.LogError("Rewarded ad failed to open full screen content with error : "
                    + error);
            };*/
        }
    }
}
