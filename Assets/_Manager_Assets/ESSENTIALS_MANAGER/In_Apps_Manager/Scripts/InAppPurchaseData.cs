using UnityEngine;
using UnityEngine.Purchasing;

/// <summary>
/// Holds configuration data for in-app purchases, including product details and bundle IDs.
/// </summary>
/// <remarks>
/// This class provides access to product details for in-app purchases and stores bundle IDs for different platforms.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-08-02</date>
[CreateAssetMenu()]
public class InAppPurchaseData : ScriptableObject
{
    [SerializeField] private string appleBundleID;
    private string googleBundleID = "";
    private string subscriptionID = "";

    [SerializeField] private ProductDetails[] productsDetails;

    /// <summary>
    /// Gets the product details for in-app purchases.
    /// </summary>
    /// <value>An array of product details.</value>
    public ProductDetails[] product_Details => productsDetails;

    /// <summary>
    /// Gets the bundle ID for the Apple platform.
    /// </summary>
    /// <value>The bundle ID for Apple.</value>
    public string AppleBundleID => appleBundleID;

    /// <summary>
    /// Gets the bundle ID for the Google platform.
    /// </summary>
    /// <value>The bundle ID for Google.</value>
    public string GoogleBundleID => googleBundleID;

    /// <summary>
    /// Gets the subscription ID.
    /// </summary>
    /// <value>The subscription ID.</value>
    public string SubscriptionID => subscriptionID;

    /// <summary>
    /// Represents the details of an in-app product.
    /// </summary>
    [System.Serializable]
    public class ProductDetails
    {
        /// <summary>
        /// The product identifier for the in-app product.
        /// </summary>
        /// <value>The unique identifier for the product.</value>
        public string productId = "";

        /// <summary>
        /// The type of the product (e.g., Consumable, NonConsumable, Subscription).
        /// </summary>
        /// <value>The type of the product.</value>
        public ProductType productType;
    }
}
