using UnityEngine;
using System;

public class JCBridge
{
	public static int isAdsRemovedVal;
	public static string IS_ADS_REMOVED;

	public static event Action OnRemoveAds = delegate { };

	public static void RemoveAds()
	{
		PlayerPrefs.SetInt(JCBridge.IS_ADS_REMOVED, 1);

		JCBridge.isAdsRemovedVal = 1;
		OnRemoveAds.Invoke();
	}

	public static void ShowGoogleAd(GoogleAdsManager.AdsType ad, Action onComplete = null)
	{
		GoogleAdsManager.Instance.ShowGoogleAd(ad, onComplete);
	}
}