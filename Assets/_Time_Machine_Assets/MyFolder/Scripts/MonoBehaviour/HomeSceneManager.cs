using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class HomeSceneManager : MonoBehaviour
{
    [SerializeField] private MainMenu_UI_Fields menuReferences;
    public static HomeSceneManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI[] coinsText;
    [SerializeField] private TextMeshProUGUI[] gemsText;

    public List<ShowItemsManager> showItemsManagers = new List<ShowItemsManager>();
    public List<ShowItemsManager> showStatsItemsManagers = new List<ShowItemsManager>();

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        SetButtonReferences();
    }
    private void Start()
    {
        SetCoins();
        SetGems();
    }
    public void SetCoins()
    {
        var coins = PlayerPrefsConfiguration.GetUserCoins();
        foreach (var coinText in coinsText)
        {
            coinText.text = coins.ToString();
        }
    }
    public void SetGems()
    {
        var gems = PlayerPrefsConfiguration.GetUserGems();
        foreach (var gemText in gemsText)
        {
            gemText.text = gems.ToString();
        }
    }
    public void UpdateCoinPurshase()
    {
        foreach(var manager in showItemsManagers)
        {
            manager.SetConsumableItemPurchaseStatus();
        }
    }
    public void UpdateGemPurshase()
    {
        foreach (var manager in showStatsItemsManagers)
        {
            manager.SetStatItemPurchaseStatus();
        }
    }
    private void SetButtonReferences()
    {
       
    }
    public void SwitchToWorldScreen()
    {
        menuReferences.WorldSelectionPanel.SetActive(true);
        menuReferences.homeScreenPanel.SetActive(false);

    }


}
