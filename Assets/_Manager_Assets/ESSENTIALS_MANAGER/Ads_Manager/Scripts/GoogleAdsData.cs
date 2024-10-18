using UnityEngine;
using GoogleMobileAds.Api;

/// <summary>
/// Holds Google Ads data (Banner, Interstitial, and Rewarded) for different environments.
/// </summary>
/// <remarks>
/// Handles the configuration and validation of ad IDs for live and test environments.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-08-02</date>
[CreateAssetMenu()]
public class GoogleAdsData : ScriptableObject
{
    // Enum to define ad types
    private enum AdType { Live, Test }

    // Header in the inspector for better organization
    [Header("Replace Respective App Open ID in\nAssets-GoogleMobileAds-Settings-GoogleMobileAdsAppId")]
    [SerializeField] private AdType adType = AdType.Live;
    [SerializeField] private AdPosition bannerAdPosition;

    [SerializeField] private AdsDataHolder LiveIOSAdsIds;
    [SerializeField] private AdsDataHolder LiveAndroidAdsIds;
    [SerializeField] private AdsDataHolder TestAdsIds_IOS;
    [SerializeField] private AdsDataHolder TestAdsIds_Android;

    /// <summary>
    /// Serializable class to hold ad data.
    /// </summary>
    [System.Serializable]
    public class AdsDataHolder
    {
        [SerializeField] [TextArea(0, 1)] private string appOpenId;
        [SerializeField] [TextArea(0, 1)] private string bannerId;
        [SerializeField] [TextArea(0, 1)] private string intersitialId;
        [SerializeField] [TextArea(0, 1)] private string rewardId;

        /// <summary>
        /// Gets the Banner ID.
        /// </summary>
        public string BannerID => bannerId;

        /// <summary>
        /// Gets the Interstitial ID.
        /// </summary>
        public string IntersitialID => intersitialId;

        /// <summary>
        /// Gets the Reward ID.
        /// </summary>
        public string RewardID => rewardId;

        /// <summary>
        /// Validates the ad IDs for the specified ad type.
        /// </summary>
        /// <param name="type">The type of ad being validated.</param>
        public void Validate(string type)
        {
            if (string.IsNullOrEmpty(appOpenId))
            {
                Debug.LogError(type + " AppOpenID is Missing....");
            }

            if (string.IsNullOrEmpty(bannerId))
            {
                Debug.LogError(type + " bannerId is Missing....");
            }
            if (string.IsNullOrEmpty(intersitialId))
            {
                Debug.LogError(type + " intersitialId is Missing....");
            }
            if (string.IsNullOrEmpty(rewardId))
            {
                Debug.LogError(type + " rewardId is Missing....");
            }
        }
    }

    /// <summary>
    /// Gets the position of the banner ad.
    /// </summary>
    /// <returns>The position of the banner ad.</returns>
    public AdPosition GetBannerAdPosition()
    {
        return bannerAdPosition;
    }

    /// <summary>
    /// Gets the advertisement Google Ad IDs.
    /// </summary>
    /// <returns>
    /// An array of advertisement IDs.
    /// <para>Index '0' is Banner ID</para>
    /// <para>Index '1' is Interstitial ID</para>
    /// <para>Index '2' is Reward ID</para>
    /// </returns>
    public string[] GetAdsIds()
    {
        ValidateGoogleAds();
        var strIds = new string[3];

        if (adType == AdType.Live)
        {
#if UNITY_IOS || UNITY_EDITOR
            strIds[0] = LiveIOSAdsIds.BannerID;
            strIds[1] = LiveIOSAdsIds.IntersitialID;
            strIds[2] = LiveIOSAdsIds.RewardID;
#elif UNITY_ANDROID || UNITY_EDITOR
            strIds[0] = LiveAndroidAdsIds.BannerID;
            strIds[1] = LiveAndroidAdsIds.IntersitialID;
            strIds[2] = LiveAndroidAdsIds.RewardID;
#endif
        }
        else if (adType == AdType.Test)
        {

#if UNITY_IOS || UNITY_EDITOR
            strIds[0] = TestAdsIds_IOS.BannerID;
            strIds[1] = TestAdsIds_IOS.IntersitialID;
            strIds[2] = TestAdsIds_IOS.RewardID;
#elif UNITY_ANDROID || UNITY_EDITOR
            strIds[0] = TestAdsIds_Android.BannerID;
            strIds[1] = TestAdsIds_Android.IntersitialID;
            strIds[2] = TestAdsIds_Android.RewardID;
#endif
        }
        return strIds;
    }

    /// <summary>
    /// Validates the Google Ads configurations for different environments.
    /// </summary>
    private void ValidateGoogleAds()
    {
        LiveIOSAdsIds.Validate("Live Ads");
        LiveIOSAdsIds.Validate("Android Ads");
        LiveIOSAdsIds.Validate("Test Ads");
    }
}
