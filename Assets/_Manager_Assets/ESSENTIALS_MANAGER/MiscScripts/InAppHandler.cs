using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class InAppHandler : MonoBehaviour {
	
	// Use this for initialization
	
	static InAppHandler instance;

	void Awake(){
		if (instance == null) {
			instance = this;
		}
	}
	void Start ()
    {
        PurchaseManager.OnInAppPurchasedCompleted += OnInAppPurchasedCompleted;
	}
	void OnInAppPurchasedCompleted(int num)
    {
        if(num == 1)
        {
			JCBridge.RemoveAds();
        }
	}

	void OnDestroy(){
		if (instance == this)
        {
            PurchaseManager.OnInAppPurchasedCompleted -= OnInAppPurchasedCompleted;
		}
	}
}
