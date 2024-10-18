using System;
using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.Events;

namespace GoogleMobileAds
{
    /// <summary>
    /// Demonstrates how to use Google Mobile Ads interstitial ads.
    /// </summary>
    public class InterstitialAdController
    {
       
        private  string _adUnitId = "unused";
        private InterstitialAd _interstitialAd;
        public UnityEvent<bool> adStatus;
        public UnityEvent OnAdClosed;


        public InterstitialAdController(string adUnitId)
        {
            _adUnitId = adUnitId;
            adStatus = new UnityEvent<bool>();
            OnAdClosed = new UnityEvent();

            LoadAd();
        }

        /// <summary>
        /// Loads the ad.
        /// </summary>
        private void LoadAd()
        {
            // Clean up the old ad before loading a new one.
            if (_interstitialAd!=null)
            {
                DestroyAd(); 
            } 

            Debug.Log("Loading interstitial ad.");

            // Create our request used to load the ad.
            var adRequest = new AdRequest();

            // Send the request to load the ad.
            InterstitialAd.Load(_adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    return;
                }

                // The operation completed successfully.
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                _interstitialAd = ad;
                RegisterEventHandlers(_interstitialAd);

             });
        }

        /// <summary>
        /// Shows the ad.
        /// </summary>
        public bool ShowAd()
        {
            if (_interstitialAd != null && _interstitialAd.CanShowAd())
            {
                adStatus.Invoke(true);
                Debug.Log("Showing interstitial ad.");
                _interstitialAd.Show();
                return true;
            }
            else
            {
                LoadAd();
                Debug.LogError("Interstitial ad is not ready yet.");
                return false;
            } 
        }

        /// <summary>
        /// Destroys the ad.
        /// </summary>
        private void DestroyAd()
        {
            if (_interstitialAd != null)
            {
                Debug.Log("Destroying interstitial ad.");
                _interstitialAd.Destroy();
                _interstitialAd = null;
            }
             
        }


        private bool IsAdLoaded()
        {
            return _interstitialAd != null;
        }
        private void RegisterEventHandlers(InterstitialAd ad)
        {
            // Raised when the ad closed full screen content.
            ad.OnAdFullScreenContentClosed += () =>
            {
                adStatus.Invoke(false);
                OnAdClosed.Invoke();
                OnAdClosed.RemoveAllListeners();
                Debug.Log("******* InterstitialAd Closed *******");
                LoadAd();
            };
        }
      
    }
}
