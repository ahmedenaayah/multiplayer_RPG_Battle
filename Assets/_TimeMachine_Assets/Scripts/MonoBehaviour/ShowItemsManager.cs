using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ShowItemsManager : MonoBehaviour
{
    [Header("Stat Enhancer Item Data")]
    [SerializeField] private Image statItemImage;
    [SerializeField] private GameObject statItemLock;
    [SerializeField] private TextMeshProUGUI statItemAmount;
    [SerializeField] private TextMeshProUGUI statItemNameText;

    [SerializeField] private TextMeshProUGUI statItemPriceText;
    public Button statItemPurchaseButton;
    public Button statItemGetFreeButton;
    [SerializeField] private int statItemID;
    [SerializeField] private int statItemPrice;

    [Space]
    [Space]
    [Header("Consumable Item Data")]
    [SerializeField] private Image consumableItemImage;
    [SerializeField] private GameObject conusmableItemLock;
    [SerializeField] private TextMeshProUGUI consumableItemNameText;
    [SerializeField] private TextMeshProUGUI consumableItemAmount;
    [SerializeField] private TextMeshProUGUI consumableItemPriceText;
    public Button consumableItemPurchaseButton;
    public Button consumableItemGetFreeButton;
    [SerializeField] private int consumbaleItemID;
    [SerializeField] private int consumableItemPrice;

    private StatEnhancerItem item;

    private MainMenu_UI_Manager mainMenuManager;

    public void SetStatItem(StatEnhancerItem item, int itemID,string itemName, Sprite itemImage, int price)
    {
        this.item = item;   
        statItemID = itemID;
        statItemImage.sprite = itemImage;
        statItemPrice = price;
        statItemPriceText.text = price.ToString();
        statItemNameText.text = itemName;
        statItemPurchaseButton.onClick.RemoveAllListeners();
        statItemPurchaseButton.onClick.AddListener(PurchaseStatItemAmount);

        statItemGetFreeButton.onClick.RemoveAllListeners();
        statItemGetFreeButton.onClick.AddListener(()=>
        {
            GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Reward, IncreseStatItemAmount);
        });

        SetStatItemAmount();
        SetStatItemStatus();
        SetStatItemPurchaseStatus();

        HomeSceneManager.Instance.showStatsItemsManagers.Add(this);

        CheckPurchaseStatus();
    }
    private void CheckPurchaseStatus()
    {
        var currentAmount = PlayerPrefsConfiguration.GetStatItemPurchaseCount(statItemID);
        if (currentAmount > 5)
        {
            statItemPurchaseButton.gameObject.SetActive(false);
            statItemGetFreeButton.gameObject.SetActive(false);
        }
    }
    public void SetStatItemPurchaseStatus()
    {
        var gems = PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId);
        var balanceGems = gems - statItemPrice;

        statItemPurchaseButton.interactable = balanceGems >= 0;
    }
    private void SetStatItemStatus()
    {
        var hasItemUnlocked = PlayerPrefsConfiguration.HasStatItemUnlocked(statItemID);

        if (hasItemUnlocked == false)
        {
            statItemLock.SetActive(true);

            statItemPurchaseButton.gameObject.SetActive(false);
            statItemGetFreeButton.gameObject.SetActive(false);
        }
        else
        {
            statItemLock.SetActive(false);

            statItemPurchaseButton.gameObject.SetActive(true);
            statItemGetFreeButton.gameObject.SetActive(true);
        }
    }

    public void SetStatItemAmount()
    {
        var amount = PlayerPrefsConfiguration.GetStatItemAmount(statItemID);


        if (amount < 10 && amount != 0)
        {
            statItemAmount.text = "Available :  " + 0 + amount.ToString();
        }
        else
        {
            statItemAmount.text = "Available :  " + amount.ToString();
        }
    }

    private void PurchaseStatItemAmount()
    {
        var gems = PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId);
        var balanceGems = gems - statItemPrice;

        PlayerPrefsConfiguration.SetGems(PlayerPrefsConfiguration.currentPlayerId,balanceGems);
        HomeSceneManager.Instance.SetGems();
        HomeSceneManager.Instance.UpdateGemPurshase();
        IncreseStatItemAmount();
    }
    private void IncreseStatItemAmount()
    {
        var itemAmount = PlayerPrefsConfiguration.GetStatItemAmount(statItemID);
        itemAmount++;
        PlayerPrefsConfiguration.SetStatItemAmount(statItemID, itemAmount);

        SetStatItemAmount();

        var itemPurchaseCount = PlayerPrefsConfiguration.GetStatItemPurchaseCount(statItemID);
        itemPurchaseCount++;
        PlayerPrefsConfiguration.SetStatItemPurchaseCount(statItemID, itemPurchaseCount); 
        CheckPurchaseStatus();

        StatEnhancersItemsManager.onStatUpdates.Invoke(item);
    }




    public void SetConsumableItem(int itemID,string itemName ,Sprite itemImage,int price)
    {
        consumbaleItemID = itemID;
        consumableItemImage.sprite = itemImage;
        consumableItemPrice = price;
        consumableItemPriceText.text = price.ToString();
        consumableItemNameText.text = itemName;

        consumableItemPurchaseButton.onClick.RemoveAllListeners();
        consumableItemPurchaseButton.onClick.AddListener(PurchaseItemAmount);

        consumableItemGetFreeButton.onClick.RemoveAllListeners();
        consumableItemGetFreeButton.onClick.AddListener(()=>
        {
            GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Reward,IncreseItemAmount);
        });

        SetConsumbaleItemAmount();
        SetItemStatus();
        SetConsumableItemPurchaseStatus();

        HomeSceneManager.Instance.showItemsManagers.Add(this);
     }
   
    public void SetConsumableItemPurchaseStatus()
    {
        var coins = PlayerPrefsConfiguration.GetCoins(PlayerPrefsConfiguration.currentPlayerId);
        var balanceCoins = coins - consumableItemPrice;
         
        consumableItemPurchaseButton.interactable = balanceCoins >= 0;
    

    }
    private void SetItemStatus()
    {
        var hasItemUnlocked = PlayerPrefsConfiguration.HasConsumableItemUnlocked(consumbaleItemID);

        if (hasItemUnlocked == false)
        {
            conusmableItemLock.SetActive(true);

            consumableItemPurchaseButton.gameObject.SetActive(false);
            consumableItemGetFreeButton.gameObject.SetActive(false);
        }
        else
        {
            conusmableItemLock.SetActive(false);

            consumableItemPurchaseButton.gameObject.SetActive(true);
            consumableItemGetFreeButton.gameObject.SetActive(true);
        }
    }

    public void SetConsumbaleItemAmount()
    {
        var amount = PlayerPrefsConfiguration.GetConsumableItemAmount(consumbaleItemID);


        if (amount < 10 && amount != 0) 
        { 
            consumableItemAmount.text = "Available :  "+0 + amount.ToString();
        }
        else
        { 
            consumableItemAmount.text = "Available :  " + amount.ToString();
        }
    }

    private void PurchaseItemAmount()
    {
        var coins = PlayerPrefsConfiguration.GetCoins(PlayerPrefsConfiguration.currentPlayerId);
        var balanceCoins = coins - consumableItemPrice;

        PlayerPrefsConfiguration.SetCoins(PlayerPrefsConfiguration.currentPlayerId,balanceCoins);
        HomeSceneManager.Instance.SetCoins();
        HomeSceneManager.Instance.UpdateCoinPurshase();
        IncreseItemAmount();                
    }
    private void IncreseItemAmount()
    {
        var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount(consumbaleItemID);
        itemAmount++;
        PlayerPrefsConfiguration.SetConsumableItemAmount(consumbaleItemID,itemAmount);

        SetConsumbaleItemAmount(); 
    }
}
