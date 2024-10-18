using System;
using UnityEngine;
using GoogleMobileAds.Api;

namespace GoogleMobileAds
{
    /// <summary>
    /// Demonstrates how to use Google Mobile Ads banner views.
    /// </summary> 
    public class BannerViewController
    {
        private string _adUnitId = "unused";
        private BannerView _bannerView;

        public BannerViewController(string adUnitId, AdPosition adPosition)
        {
            _adUnitId = adUnitId;
            CreateBannerView(adPosition,false);           
        }
        /// <summary>
        /// Creates a 320x50 banner at top of the screen.
        /// </summary>
        public void CreateBannerView(AdPosition adPosition ,bool load)
        {
            Debug.Log("Creating banner view. At "+adPosition);

            // If we already have a banner, destroy the old one.
            if (_bannerView != null)
            {
                DestroyAd();
            }

            // Create a 320x50 banner at top of the screen.
            _bannerView = new BannerView(_adUnitId, AdSize.Banner, adPosition);

            _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
            {
                Debug.LogError("Banner view failed to load an ad with error : " + error);
            };
            // Raised when an ad is loaded into the banner view.
            _bannerView.OnBannerAdLoaded += () =>
            {
                Debug.Log("Banner view loaded an ad with response : "
                    + _bannerView.GetResponseInfo());
            };

            if (load)
            {
                LoadBannerAd();
            }
        }

        /// <summary>
        /// Creates the banner view and loads a banner ad.
        /// </summary>
        public void LoadBannerAd(AdPosition adPosition = AdPosition.Bottom)
        { 
            if(_bannerView==null)
            {
                CreateBannerView(adPosition,true);
            }
            else
            {
                // Create our request used to load the ad.
                var adRequest = new AdRequest();
                _bannerView.LoadAd(adRequest);
             } 
        }


        /// <summary>
        /// Destroys the ad.
        /// When you are finished with a BannerView, make sure to call
        /// the Destroy() method before dropping your reference to it.
        /// </summary>
        public void DestroyAd()
        {
            if (_bannerView != null)
            {
                Debug.Log("**** Destroying banner view ****");
                _bannerView.Destroy();
                _bannerView = null;
            }
        }

       
        public bool IsAdLoaded()
        {
            return _bannerView != null;
        }
    }
}
