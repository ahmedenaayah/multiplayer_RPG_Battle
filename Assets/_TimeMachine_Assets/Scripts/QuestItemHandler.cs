using MalbersAnimations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
public class QuestItemHandler : MonoBehaviour
{
    public Sprite gemsIcon;
    public Sprite coinsIcon;
    public Consumable_Item[] consumable_Items;
    public StatEnhancerItem[] statEnhancer_Items;

    public GameObject questItemAccomplishedScreen;
    public Image iconImage;
    public TextMeshProUGUI questItemPopUpText;
    public TextMeshProUGUI questItemNameText;

    public GameObject bossQuestItemAccomplishedScreen;
    public Image bossIconImage;
    public TextMeshProUGUI bossPopUpText;

    public GameObject helpPopupScreen;
    public TextMeshProUGUI helpText;

    

    public List<LoadBattleScene> questItems = new List<LoadBattleScene>();

    public Button questItemAccomplishedContinueButton;
    public Button bossQuestItemAccomplishedContinueButton;
    public Button helpScreenContinueButton;


    private TreasureChestSpawner managerScript;

    public Slider sliderForOneBattle;
    public Slider sliderForTwoBattle;
    public Slider sliderForThreeBattle;
    public Slider sliderForFiveBattle;
    public Slider sliderForSixBattle;

    public Slider GetSlider(int questItemsCount)
    {
        switch(questItemsCount)
        {
            case 1:
                return sliderForOneBattle;
            case 2:
                return sliderForTwoBattle;
            case 3:
                return sliderForThreeBattle;
            case 5:
                return sliderForFiveBattle;
            case 6:
                return sliderForSixBattle;
            default:
                return null;
        }
    }


    void Awake()   
    {
        print(questItems.Count + " .............");
        var slider = GetSlider(questItems.Count);
        slider.transform.parent.gameObject.SetActive(true);

        if (PlayerPrefsConfiguration.GetBattleWonStatus())
        {
            var battleQuestItemID = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID();
            for (int i = 0; i < questItems.Count; i++)
            {
                var questItem = questItems[i];
                if (questItem.questItemID == battleQuestItemID)
                {
                    PlayerPrefsConfiguration.SetCurrentWorldItemStatus(questItem.questItemID, true);

                    if (questItem.rewardType == Battle.RewardItem.consumable)
                    {
                        int randomVariant = UnityEngine.Random.Range(1, 4); // Generate a random number between 1 and 3

                        var item = RewardConsumableItem();
                        iconImage.sprite = consumable_Items[item].itemIcon;
                        questItemNameText.text = "You got <size=35 ><color=yellow>" + consumable_Items[item].itemName;
                        if (randomVariant == 1)
                            questItemPopUpText.text = "Congratulations!\n" + consumable_Items[item].itemName + " Consumable Item Unlocked\nVisit the Inventory Panel to access it\nEnhance your Battle Experience!";

                        else if (randomVariant == 2)
                            questItemPopUpText.text = "New Consumable Item Unlocked!\n" + consumable_Items[item].itemName + "\nHead to the Inventory Panel to use it\nPrepare for an Improved Battle Experience!";

                        else if (randomVariant == 3)
                            questItemPopUpText.text = "Unlocked: " + consumable_Items[item].itemName + " Consumable Item\nVisit the Inventory Panel to equip\nEnhance Your Battle Skills!";


                    }
                    else if (questItem.rewardType == Battle.RewardItem.StatEnhancer)
                    {
                        var item = RewardStatEnhancerItem();
                        iconImage.sprite = statEnhancer_Items[item].itemIcon;
                        questItemNameText.text = "Stat Enhancer unlocked <size=35><color=yellow>" + statEnhancer_Items[item].itemName;

                        string[] textVariants = new string[]
                        {
                            $"{statEnhancer_Items[item].itemName} StatEnhancer Item\nUnlocked\nCheck out the Hero Codex\nEnhance your heroes' stats for an immersive battle experience!",
                            $"Unleash the power of {statEnhancer_Items[item].itemName} StatEnhancer!\nUnlock now and explore the Hero Codex.\nElevate your heroes' stats for epic battles!",
                            $"{statEnhancer_Items[item].itemName} StatEnhancer is now at your disposal!\nVisit the Hero Codex and supercharge your heroes' stats for intense battles!",
                        };

                        // Randomly select one variant from the array
                        int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

                        // Display the randomly selected text variant
                        questItemPopUpText.text = textVariants[randomVariantIndex];

                    }
                    else if (questItem.rewardType == Battle.RewardItem.Coins)
                    {
                        iconImage.sprite = coinsIcon;

                        var rewardedCoins = RewardCoins();
                        questItemNameText.text = "You received <size=35><color=yellow>" + rewardedCoins + " coins</color></size> ";
                        string[] textVariants = new string[]
                        {
                            $"nYou can now increase the availability of consumable items in the Shop Panel.\nHead to the shop and enhance your inventory!",
                            $"Congratulations!\nYou've earned {rewardedCoins} Coins.\nVisit the Shop Panel to expand your consumable item selection.\nPrepare for new adventures!",
                            $"You've been rewarded with {rewardedCoins} Coins!\nUnlock more consumable items in the Shop Panel.\nExplore the shop for exciting new choices!",
                        };

                        // Randomly select one variant from the array
                        int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

                        // Display the randomly selected text variant
                        questItemPopUpText.text = textVariants[randomVariantIndex];
                    }
                    else if (questItem.rewardType == Battle.RewardItem.Gems)
                    {
                        iconImage.sprite = gemsIcon;

                        var rewardedGems = RewardGems();
                        questItemNameText.text = "You received <size=35><color=yellow>" + rewardedGems + " gems </color></size> ";
                        string[] textVariants = new string[]
                        {
                            $"You can now increase the availability of Stat Enhancer items in the Shop Panel.\nExplore the shop and empower your heroes!",
                            $"Great job!\nYou've earned {rewardedGems} Gems.\nVisit the Shop Panel to expand your Stat Enhancer item collection.\nPrepare for epic battles!",
                            $"You've been rewarded with {rewardedGems} Gems!\nUnlock more Stat Enhancer items in the Shop Panel.\nEmbark on a shopping spree for your heroes!",
                        };

                        // Randomly select one variant from the array
                        int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

                        // Display the randomly selected text variant
                        questItemPopUpText.text = textVariants[randomVariantIndex];
                    }
                    else if (questItem.rewardType == Battle.RewardItem.Hero)
                    {
                        bossIconImage.sprite = managerScript.heroesData.data[PlayerPrefsConfiguration.GetCurrentWorldID() - 1].icon;
                        var heroName = managerScript.Currentworld.HeroName;
                        var heroNameWithEffect = "<size=35><color=yellow> " + heroName + " </color></size>";
                        string[] textVariants = new string[]
                        {
                            $" {heroNameWithEffect} is now Unlocked.",
            
                        };

                        // Randomly select one variant from the array
                        int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

                        // Display the randomly selected text variant
                        bossPopUpText.text = textVariants[randomVariantIndex];

                        bossQuestItemAccomplishedContinueButton.onClick.RemoveAllListeners();
                        bossQuestItemAccomplishedContinueButton.onClick.AddListener(ContinueToMapSelection);
                    }
                }
            }
            Invoke("ShowQuestItemAccomplishedPopup", 3f);

            PlayerPrefsConfiguration.SetBattleWonStatus(false);
        }
         
        questItemAccomplishedContinueButton.onClick.RemoveAllListeners();
        questItemAccomplishedContinueButton.onClick.AddListener(ResumePlayerControls);

        helpScreenContinueButton.onClick.RemoveAllListeners();
        helpScreenContinueButton.onClick.AddListener(ResumePlayerControls);


   
        questItemAccomplishedScreen.SetActive(false);
        bossQuestItemAccomplishedScreen.SetActive(false);
        helpPopupScreen.SetActive(false);

        var currentQuestItemId = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID() - 1;

        if (currentQuestItemId < 0)
        {
            StopPlayerControls();
            helpPopupScreen.SetActive(true);
            string[] textVariants = new string[]
            {
            "Great job! \nClear all quest items to rescue the new Hero.",
            };

            // Randomly select one variant from the array
            int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

            // Display the randomly selected text variant
            helpText.text = textVariants[randomVariantIndex];
        }
    }
    private void ShowQuestItemAccomplishedPopup()
    {
        StopPlayerControls();
        if (PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            bossQuestItemAccomplishedScreen.SetActive(true);
        }
        else
        {
            questItemAccomplishedScreen.SetActive(true); 
        }
    }

    private void ContinueToMapSelection()
    {
        SceneManager.LoadScene(Strings.MAIN_SCENE);
        PlayerPrefsConfiguration.NextWorldIncrement();
    }

    public void ContinueButton(GameObject popup)
    {
        popup.SetActive(false);
    }
    public void StopPlayerControls()
    {

    }
    public void ResumePlayerControls()
    { 
    
    }

    public int RewardConsumableItem()
    {
        var hasRewarded = false;
        for(int i=0;i<consumable_Items.Length;i++)
        {
            var itemID = consumable_Items[i].uniqueItemID;
            if (PlayerPrefsConfiguration.HasConsumableItemUnlocked(itemID) == false)
            {
                PlayerPrefsConfiguration.SetConsumableItemAvailablity(itemID,true);
                PlayerPrefsConfiguration.SetConsumableItemAmount(itemID, PlayerPrefsConfiguration.GetConsumableItemAmount(itemID) + 1);
                hasRewarded = true;
                return i;
                
            }
        }
        if(hasRewarded == false)
        {
            var randomItem = Random.Range(1, consumable_Items.Length);
            var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount(randomItem);
            itemAmount += 2;
            PlayerPrefsConfiguration.SetConsumableItemAmount(randomItem,itemAmount);
            return randomItem;
        }
        return 0;
    }

    public int RewardStatEnhancerItem()
    {
        var hasRewarded = false;
        for (int i = 0; i < statEnhancer_Items.Length; i++)
        {
            var itemID = statEnhancer_Items[i].uniqueItemID;
            if (PlayerPrefsConfiguration.HasStatItemUnlocked(itemID) == false)
            {
                PlayerPrefsConfiguration.SetStatItemAvailablity(itemID, true);
                PlayerPrefsConfiguration.SetStatItemAmount(itemID,PlayerPrefsConfiguration.GetStatItemAmount(itemID) + 1);
                hasRewarded = true;
                return i;

            }
        }
        if (hasRewarded == false)
        {
            var randomItem = Random.Range(1, statEnhancer_Items.Length);
            var itemAmount = PlayerPrefsConfiguration.GetStatItemAmount(randomItem);
            itemAmount += 2;
            PlayerPrefsConfiguration.SetStatItemAmount(randomItem, itemAmount);
            return randomItem;
        }
        return 0;
    }
    public int RewardCoins()
    {
        var rewardCoins = Random.Range(100,300);
        var coins = PlayerPrefsConfiguration.GetCoins(PlayerPrefsConfiguration.currentPlayerId);
        coins += rewardCoins;
        PlayerPrefsConfiguration.SetCoins(PlayerPrefsConfiguration.currentPlayerId,coins);
        return rewardCoins;
    }
    public int RewardGems()
    {
        var rewardGems= Random.Range(300, 500);

        var gems = PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId);
        gems += rewardGems;
        PlayerPrefsConfiguration.SetGems(PlayerPrefsConfiguration.currentPlayerId,gems);
        return rewardGems;
    }

    public void GetReferenceToManagerScript(TreasureChestSpawner managerScript)
    {
        this.managerScript = managerScript;
    }

    public void Testing_1()
    {
        for (int i = 0; i < questItems.Count; i++) 
        {
            PlayerPrefsConfiguration.SetCurrentWorldItemStatus(i, true);
        }
    }
    public void Testing()
    {
        PlayerPrefsConfiguration.SetCurrentWorldItemStatus(6, false);
    }
}
