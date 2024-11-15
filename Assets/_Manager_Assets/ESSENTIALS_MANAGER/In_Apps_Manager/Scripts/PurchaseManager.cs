using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

/// <summary>
/// Manages in-app purchases and subscriptions using Unity's In-App Purchasing system.
/// </summary>
/// <remarks>
/// Developed by Mohd Sufeyan. Handles initialization, purchase, restoration, and processing of in-app purchases.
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

    private void Awake()
    {
        if(instance == null)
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
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("OnInitialized: PASS");
        m_StoreController = controller;
        m_StoreExtensionProvider = extensions;
    }

    /// <summary>
    /// Initializes the Unity Purchasing system if not already initialized.
    /// </summary>
    private void InitReference()
    {
        if(m_StoreController == null)
        {
            InitializePurchasing();
        }
    }

    /// <summary>
    /// Checks if Unity Purchasing is initialized.
    /// </summary>
    private bool IsInitialized() => m_StoreController != null && m_StoreExtensionProvider != null;

    /// <summary>
    /// Initializes Unity Purchasing with product configurations.
    /// </summary>
    private void InitializePurchasing()
    {
        if(IsInitialized()) return;

#if UNITY_IOS || UNITY_ANDROID
        productsDetails = inAppPurchaseData.product_Details;

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        foreach (var product in productsDetails)
        {
            builder.AddProduct(product.productId, product.productType);
        }

        builder.AddProduct(inAppPurchaseData.SubscriptionID, ProductType.Subscription, new IDs
        {
            { inAppPurchaseData.AppleBundleID, AppleAppStore.Name },
            { inAppPurchaseData.GoogleBundleID, GooglePlay.Name },
        });

        UnityPurchasing.Initialize(this, builder);
#else
        Debug.LogWarning("In-app purchases are only supported on iOS and Android platforms.");
#endif
    }

    /// <summary>
    /// Starts the purchase process for the specified product.
    /// </summary>
    public void BuyInAppNum(int productNum)
    {
#if UNITY_IOS || UNITY_ANDROID
        if (productNum > 0 && IsInitialized())
        {
            AlertManager.Instance.InAppLoadingStatus(true);
            StartCoroutine(BuyProductDelay(productsDetails[productNum - 1].productId));
        }
#else
        Debug.LogWarning("Purchases are not supported on this platform.");
#endif
    }

    private IEnumerator BuyProductDelay(string id)
    {
        BuyProductID(id);
        yield return null;
    }

    private void BuyProductID(string productId)
    {
        if(!CheckInternet.isInternetConnected())
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "No internet connection.");
            return;
        }

#if UNITY_IOS || UNITY_ANDROID
        if (!IsInitialized())
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
            return;
        }

        var product = m_StoreController.products.WithID(productId);
        if (product != null && product.availableToPurchase)
        {
            Debug.Log($"Purchasing product asynchronously: '{product.definition.id}'");
            m_StoreController.InitiatePurchase(product);
        }
        else
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "Product not available for purchase.");
        }
#else
        Debug.LogWarning("Purchase functionality is not supported on this platform.");
#endif
    }

    /// <summary>
    /// Restores previously purchased in-app products.
    /// </summary>
    public void RestorePurchases()
    {
#if UNITY_IOS
        if (!IsInitialized())
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
            return;
        }

        var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
        apple.RestoreTransactions(result =>
        {
            if (result)
            {
                Debug.Log("RestorePurchases completed successfully.");
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseSuccessful, "Restored successfully.");
            }
            else
            {
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed, "No purchases available to restore.");
            }
        });
#else
        Debug.LogWarning("RestorePurchases is only supported on iOS.");
#endif
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        foreach(var product in productsDetails)
        {
            if(purchaseEvent.purchasedProduct.definition.id == product.productId)
            {
                Debug.Log($"ProcessPurchase: PASS. Product: '{product.productId}'");
                OnInAppPurchasedCompleted?.Invoke(Array.IndexOf(productsDetails, product) + 1);
                AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseSuccessful, "Purchase successful.");
                return PurchaseProcessingResult.Complete;
            }
        }

        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.LogError($"ProcessPurchase: FAIL. Unrecognized product: '{purchaseEvent.purchasedProduct.definition.id}'");
        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.LogError($"OnPurchaseFailed: FAIL. Product: '{product.definition.id}', Reason: {failureReason}");
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.LogError($"OnInitializeFailed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.PurchaseFailed);
        Debug.LogError($"OnInitializeFailed: {error}, Message: {message}");
    }
}
