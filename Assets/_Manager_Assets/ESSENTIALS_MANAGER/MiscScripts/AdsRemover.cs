using UnityEngine;
using System.Collections;

public class AdsRemover : MonoBehaviour {

    // Use this for initialization
    void OnEnable()
	{
		if(JCBridge.isAdsRemovedVal!=0)
		{
			OnAdsRemoved();
		}
	}

	void Start ()
	{
		JCBridge.OnRemoveAds += OnAdsRemoved;

		if (JCBridge.isAdsRemovedVal != 0)
		{
			OnAdsRemoved();
		}

	}
	public void RemoveAdReq()
	{
		//PurchaseManager.instance.BuyInAppNum(1);
		//temp
		PurchaseManager.OnInAppPurchasedCompleted(1);
		AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseSuccessful, "Purchased Successfully");

	}

	public void OnAdsRemoved()
	{
		Debug.Log("Removed ADS  buttons deactived");
		transform.gameObject.SetActive(false);
	}

	void OnDestroy(){
		
		JCBridge.OnRemoveAds -= OnAdsRemoved;

	}
}
