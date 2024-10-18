using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

/// <summary>
/// Manages in-app purchases and subscriptions using Unity's In-App Purchasing system.
/// Implements the IStoreListener interface to handle store events and purchase processes.
/// </summary>
/// <remarks>
/// Developed by Mohd Sufeyan. This class handles the initialization, purchase, restoration, and processing
/// of in-app purchases and subscriptions. It interacts with the Unity Purchasing system and integrates
/// with platform-specific store features such as Apple's App Store and Google Play Store.
/// </remarks>


public class PurchaseManager : MonoBehaviour, IStoreListener
{
    [SerializeField] private InAppPurchaseData inAppPurchaseData;
    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.  

    private InAppPurchaseData.ProductDetails[] productsDetails;

    public static PurchaseManager instance;
    public static Action<int> OnInAppPurchasedCompleted = delegate { };

    private List<string> purchasedInApps = new List<string>();

    /// <summary>
    /// Singleton pattern implementation. Ensures only one instance of PurchaseManager exists.
    /// Initializes references if necessary.
    /// </summary>
    [Obsolete]
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
            InitReference();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    /// <summary>
    /// Called when the Unity Purchasing system is initialized successfully.
    /// </summary>
    /// <param name="controller">The IStoreController instance for managing purchases.</param>
    /// <param name="extensions">The IExtensionProvider instance for accessing store-specific features.</param>
    void IStoreListener.OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("OnInitialized: PASS");

        m_StoreController = controller;
        m_StoreExtensionProvider = extensions;
    }

    /// <summary>
    /// Initializes the Unity Purchasing system if it hasn't been initialized yet.
    /// </summary>
    [Obsolete]
    private void InitReference()
    {
        if (m_StoreController == null)
        {
            InitializePurchasing();
        }
    }

    /// <summary>
    /// Checks if the Unity Purchasing system is initialized.
    /// </summary>
    /// <returns>True if initialized; otherwise, false.</returns>
    private bool IsInitialized()
    {
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    /// <summary>
    /// Initializes Unity Purchasing with product configurations.
    /// </summary>
    [Obsolete]
    public void InitializePurchasing()
    {
        // If we have already connected to Purchasing ...
        if (IsInitialized())
        {
            // ... we are done here.
            return;
        }

        productsDetails = inAppPurchaseData.product_Details;

        // Create a builder, first passing in a suite of Unity provided stores.
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        for (int i = 0; i < productsDetails.Length; i++)
        {
            builder.AddProduct(productsDetails[i].productId,
                productsDetails[i].productType);
        }
        builder.AddProduct(inAppPurchaseData.SubscriptionID, ProductType.Subscription, new IDs(){
                { inAppPurchaseData.AppleBundleID, AppleAppStore.Name },
                { inAppPurchaseData.GoogleBundleID, GooglePlay.Name },
            });


        UnityPurchasing.Initialize(this, builder);
    }

    /// <summary>
    /// Starts the purchase process for the specified product.
    /// </summary>
    /// <param name="productNum">The index of the product in the productsDetails array (1-based).</param>
    [Obsolete]
    public void BuyInAppNum(int productNum)
    {
        if (productNum > 0)
        {
            purchasedInApps = new List<string>();
            AlertManager.Instance.InAppLoadingStatus(true);
            StartCoroutine(BuyProductDelay(productsDetails[productNum - 1].productId));
        }
    }

    /// <summary>
    /// Delays the purchase process for the specified product ID.
    /// </summary>
    /// <param name="id">The product ID to purchase.</param>
    /// <returns>An IEnumerator for coroutine support.</returns>
    [Obsolete]
    private IEnumerator BuyProductDelay(string id)
    {
        BuyProductID(id);
        yield return null;
    }

    /// <summary>
    /// Initiates the purchase of the product with the given ID.
    /// </summary>
    /// <param name="productId">The product ID to purchase.</param>
    [Obsolete]
    private void BuyProductID(string productId)
    {
        if (CheckInternet.isInternetConnected())
        {
            if (m_StoreController == null)
            {
                InitializePurchasing();
            }

            if (IsInitialized())
            {
                Product product = m_StoreController.products.WithID(productId);

                if (product != null && product.availableToPurchase)
                {
                    Debug.Log(string.Format("Purchasing product asynchronously: '{0}'", product.definition.id));
                    m_StoreController.InitiatePurchase(product);
                }
                else
                {
                    AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                    Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                }
            }
            else
            {
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
            }
        }
    }

    /// <summary>
    /// Restores previously purchased in-app products.
    /// </summary>
    public void RestorePurchases()
    {
        purchasedInApps = new List<string>();
#if UNITY_EDITOR
        RestoreUnityInApps();
#else
        StartCoroutine(RestoreDelay());
#endif
    }

    /// <summary>
    /// Restores in-app purchases in the Unity Editor.
    /// </summary>
    private void RestoreUnityInApps()
    {
        var inAppsStringPurchased = "";
        for (int i = 0; i < productsDetails.Length; i++)
        {
            print(productsDetails[i].productId + "  Restored Successfully");
            OnInAppPurchasedCompleted((i + 1));
            inAppsStringPurchased += productsDetails[i].productId + ", ";
        }
        inAppsStringPurchased += "Restored Successfully";
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseSuccessful, inAppsStringPurchased);
    }

    /// <summary>
    /// Delays the restore process of in-app purchases.
    /// </summary>
    /// <returns>An IEnumerator for coroutine support.</returns>
    [Obsolete]
    IEnumerator RestoreDelay()
    {
        AlertManager.Instance.InAppLoadingStatus(true);
        RestoreInApps();
        yield return null;
    }

    /// <summary>
    /// Restores in-app purchases on a non-editor platform.
    /// </summary>
    [Obsolete]
    private void RestoreInApps()
    {
        if (CheckInternet.isInternetConnected())
        {
            if (m_StoreController == null)
            {
                InitializePurchasing();
            }
            if (!IsInitialized())
            {
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
                return;
            }

            if (Application.platform == RuntimePlatform.IPhonePlayer ||
                Application.platform == RuntimePlatform.OSXPlayer)
            {
                Debug.Log("RestorePurchases started ...");

                var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
                apple.RestoreTransactions((result) =>
                {
                    Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
                   /* if (result)
                    {
                        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "No Purchases Available To Restore");
                    }*/
                });
            }
            else
            {
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
            }
        }
    }

    /// <summary>
    /// Processes a successful purchase event.
    /// </summary>
    /// <param name="purchaseEvent">The details of the purchase event.</param>
    /// <returns>The result of the purchase processing.</returns>
    PurchaseProcessingResult IStoreListener.ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        int purchaseFlag = -1;

        for (int i = 0; i < productsDetails.Length; i++)
        {
            if (String.Equals(purchaseEvent.purchasedProduct.definition.id, productsDetails[i].productId, StringComparison.Ordinal))
            {
                purchaseFlag = 0;
                Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", purchaseEvent.purchasedProduct.definition.id));

                OnInAppPurchasedCompleted((i + 1));
                purchasedInApps.Add(purchaseEvent.purchasedProduct.definition.id);
                break;
            }
        }
        if (purchaseFlag == -1)
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
            Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", purchaseEvent.purchasedProduct.definition.id));
        }
        else
        {
            var inAppsStringPurchased = "";
            if (purchasedInApps != null && purchasedInApps.Count > 0)
            {
                for (int i = 0; i < purchasedInApps.Count; i++)
                {
                    inAppsStringPurchased += purchasedInApps[i] + "\n";
                }
                inAppsStringPurchased += "Purchased Successfully";

                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseSuccessful, inAppsStringPurchased);
            }
        }

        return PurchaseProcessingResult.Complete;
    }

    /// <summary>
    /// Handles a failed purchase attempt.
    /// </summary>
    /// <param name="product">The product that failed to purchase.</param>
    /// <param name="failureReason">The reason for the purchase failure.</param>
    void IStoreListener.OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
    }

    /// <summary>
    /// Handles initialization failures for the Unity Purchasing system.
    /// </summary>
    /// <param name="error">The error that occurred during initialization.</param>
    void IStoreListener.OnInitializeFailed(InitializationFailureReason error)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.Log(error + "  OnInitializeFailed");
    }

    /// <summary>
    /// Handles initialization failures with additional error message.
    /// </summary>
    /// <param name="error">The error that occurred during initialization.</param>
    /// <param name="message">An additional message related to the initialization failure.</param>
    void IStoreListener.OnInitializeFailed(InitializationFailureReason error, string message)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.Log(error + "  OnInitializeFailed  " + message);
    }
}
