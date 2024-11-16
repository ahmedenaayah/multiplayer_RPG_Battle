using MalbersAnimations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class QuestItemHandler : MonoBehaviour
{
    [SerializeField]  private ScreenFlowConfig itemCollectedScreenFlow;
    [SerializeField]  private ScreenFlowConfig bossPopUpScreenFlow;
    [SerializeField]  private ScreenFlowConfig helpPopupScreenFlow;
    [SerializeField]  public ScreenFlowConfig descriptionScreenFlow;
    public GameObject pauseButton;
    public Sprite gemsIcon;
    public Sprite coinsIcon;
    public Consumable_Item[] consumable_Items;
    public StatEnhancerItem[] statEnhancer_Items;

    public GameObject questItemAccomplishedScreen;
    public GameObject questPopUpPanel;

    public Image iconImage;
    public TextMeshProUGUI questItemPopUpText;
    public TextMeshProUGUI questItemNameText;

    public GameObject bossQuestItemAccomplishedScreen;
    public GameObject bossQuestPopUpPanel;
    public Image bossIconImage;
    public TextMeshProUGUI bossPopUpText;

    [SerializeField] private GameObject helpPopupScreen;
    public GameObject helpPopup;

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

    private GameObject popup;
    private GameObject contButton;

    [Header("Hero Description UI")]
    public GameObject descriptionPopup;
    public GameObject descriptionPopupEffectParent; 
  
    public TMPro.TextMeshProUGUI WorldTitleText;

    public TMPro.TextMeshProUGUI WorldDescriptionText;
    public Button continueButton;
    public TMPro.TextMeshProUGUI continueButtonText;

    public ScrollRect DescriptionPanel_ScrollRect;
    public Button[] showDescriptionButtons;
    public Image imageComponent;
    public GameObject imagePopup;

    public Sprite questSprite;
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
        var sts = PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID() - 1);
        if ( PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID()-1))
        {
            return;
        }
        var slider = GetSlider(questItems.Count);
        if(slider)
        {
            slider.transform.parent.gameObject.SetActive(true);
        }
        if (PlayerPrefsConfiguration.GetBattleWonStatus())
        {
            pauseButton.SetActive(false);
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
                        PlayerPrefsConfiguration.NextWorldIncrement();
                        bossQuestItemAccomplishedContinueButton.onClick.RemoveAllListeners();
                        bossQuestItemAccomplishedContinueButton.onClick.AddListener(ContinueToMapSelection);
                    }
                }
            }
            Invoke("ShowQuestItemAccomplishedPopup", 1.5f);

            PlayerPrefsConfiguration.SetBattleWonStatus(false);
        }
        else
        {
            if(AudioManager.Instance)
            AudioManager.Instance.PlayMapMusic();
        }

        questItemAccomplishedContinueButton.onClick.RemoveAllListeners();
        questItemAccomplishedContinueButton.onClick.AddListener(ResumePlayerControls);

        helpScreenContinueButton.onClick.RemoveAllListeners();
        helpScreenContinueButton.onClick.AddListener(ResumePlayerControls);


   
        questItemAccomplishedScreen.SetActive(false);
        bossQuestItemAccomplishedScreen.SetActive(false);
        helpPopupScreen.SetActive(false);

        bossQuestPopUpPanel.SetActive(false);

        var currentQuestItemId = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID() - 1;

        if (currentQuestItemId < 0)
        {
            /* StopPlayerControls();
             helpPopupScreen.SetActive(true);
             string[] textVariants = new string[]
             {
             "Great job! \nClear all quest items to rescue the new Hero.",
             };

             // Randomly select one variant from the array
             int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

             // Display the randomly selected text variant
             helpText.text = textVariants[randomVariantIndex];

             popup = helpPopup;
             contButton = helpScreenContinueButton.gameObject;

             OpenPopup(2);*/

            if(managerScript)
            {
                managerScript.ShowDescription(true);
            }
        }
    }
    public void OpenHelpPopUp()
    {
        ScreenFlowManager.SetScreen(helpPopupScreenFlow);
        helpPopupScreen.SetActive(true);

        popup = helpPopup;
        contButton = helpScreenContinueButton.gameObject;

        OpenPopup(1);
    }

    private void ShowQuestItemAccomplishedPopup()
    {
        helpPopupScreen.SetActive(false);
        StopPlayerControls();
        if (PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            ScreenFlowManager.SetScreen(bossPopUpScreenFlow);
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(3);
        }
        else
        {
            ScreenFlowManager.SetScreen(itemCollectedScreenFlow);
            questItemAccomplishedScreen.SetActive(true);

            popup = questPopUpPanel;
            contButton = questItemAccomplishedContinueButton.gameObject;

            OpenPopup(4);
        }
    }

   /* private void Update()
    {
        if(Input.GetKeyDown( KeyCode.Alpha1))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(6);
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(7);
        }
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            bossQuestItemAccomplishedScreen.SetActive(true);

            popup = bossQuestPopUpPanel;
            contButton = bossQuestItemAccomplishedContinueButton.gameObject;

            OpenPopup(8);
        }

    }
   */
    private void ContinueToMapSelection()
    {
      
        SceneManager.LoadScene(Strings.MAIN_SCENE);
    }

    public void ContinueButton(GameObject popup)
    {
        popup.SetActive(false);
        pauseButton.SetActive(true);
    }
    public void StopPlayerControls()
    {

    }
    public void ResumePlayerControls()
    {
        AudioManager.Instance.PlayMapMusic();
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
                StatEnhancersItemsManager.onStatUpdates.Invoke(statEnhancer_Items[i]);

                return i;

            }
        }
        if (hasRewarded == false)
        {
            var randomItem = Random.Range(1, statEnhancer_Items.Length);
            var itemAmount = PlayerPrefsConfiguration.GetStatItemAmount(randomItem);
            itemAmount += 2;
            PlayerPrefsConfiguration.SetStatItemAmount(randomItem, itemAmount);
           // StatEnhancersItemsManager.onStatUpdates.Invoke(statEnhancer_Items[i]);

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

    public void OpenPopup(int effect)
    {
        contButton.gameObject.SetActive(true);
        popup.SetActive(true);

        if (effect == 1)
        {
            popup.transform.localScale = Vector3.zero;
            iTween.ScaleTo(popup, iTween.Hash(
                 "scale", Vector3.one,
                 "time", 0.8f,
                 "easeType", iTween.EaseType.easeOutElastic,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
             ));
        }
        else if (effect == 2)
        {
            popup.transform.localScale = Vector3.one;
            popup.transform.localPosition = new Vector3(0, 500, 0); // Adjust as needed

            // Animate the popup bouncing into place
            iTween.MoveTo(popup, iTween.Hash(
                "position", Vector3.zero,
                "islocal", true,
                "time", 0.7f,
                "easeType", iTween.EaseType.easeOutBounce,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));
        }
        else if (effect == 3)
        {
            popup.transform.localScale = Vector3.zero;
            popup.transform.localRotation = Quaternion.Euler(0, 0, -45); // Rotate slightly for entry

            // Animate the popup scale and rotation
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", Vector3.one,
                "time", 1.2f,
                "easeType", iTween.EaseType.easeOutElastic
            ));

            iTween.RotateTo(popup, iTween.Hash(
                "rotation", Vector3.zero,
                "time", 1.2f,
                "easeType", iTween.EaseType.easeOutBack,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));
        }
        else if (effect == 4)//4. Flip and Scale Up Effect
        {
            popup.transform.localScale = Vector3.zero;
            popup.transform.localRotation = Quaternion.Euler(0, 90, 0); // Start rotated along the Y-axis

            // Animate the popup scale and rotation
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", Vector3.one,
                "time", 0.8f,
                "easeType", iTween.EaseType.easeOutElastic
            ));

            iTween.RotateTo(popup, iTween.Hash(
                "rotation", Vector3.zero,
                "time", 0.8f,
                "easeType", iTween.EaseType.easeOutBounce,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));
        }
        else if (effect == 5)// Zoom In with Spiral Rotation
        {
            popup.transform.localScale = Vector3.zero;
            popup.transform.localRotation = Quaternion.Euler(0, 0, 360); // Start rotated for a spiral effect

            // Animate the popup scale and rotation
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", Vector3.one,
                "time", 0.9f,
                "easeType", iTween.EaseType.easeOutElastic
            ));

            iTween.RotateTo(popup, iTween.Hash(
                "rotation", Vector3.zero,
                "time", 0.9f,
                "easeType", iTween.EaseType.easeOutExpo,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));
        }
        else if (effect == 6)// Zoom In with Spiral Rotation
        {
            popup.transform.localScale = Vector3.zero;
            popup.transform.localRotation = Quaternion.Euler(0, 0, 360); // Start rotated for a spiral effect

            // Animate the popup scale and rotation
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", Vector3.one,
                "time", 0.9f,
                "easeType", iTween.EaseType.easeOutElastic
            ));

            iTween.RotateTo(popup, iTween.Hash(
                "rotation", Vector3.zero,
                "time", 0.9f,
                "easeType", iTween.EaseType.easeOutExpo,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));
        }
        else if (effect == 7)// Pop Up with Pulsating Effect
        {
            popup.transform.localScale = Vector3.zero;

            // Animate the popup scale with a pop effect
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", new Vector3(1.2f, 1.2f, 1.2f), // Scale slightly larger for the pop effect
                "time", 0.5f,
                "easeType", iTween.EaseType.easeOutBack,
                "oncomplete", "ShowContinueButton",
                "oncompletetarget", gameObject
            ));

        }
        else if (effect == 8)//  Slide In with Rotation and Scale Up
        {
            popup.transform.localScale = Vector3.zero;
            popup.transform.localPosition = new Vector3(-800, 0, 0); // Start off-screen to the left
            popup.transform.localRotation = Quaternion.Euler(0, 0, -45); // Rotate slightly for entry

            // Animate the popup scale, position, and rotation
            iTween.ScaleTo(popup, iTween.Hash(
                "scale", Vector3.one,
                "time", 0.8f,
                "easeType", iTween.EaseType.easeOutElastic
            ));

            iTween.MoveTo(popup, iTween.Hash(
                "position", Vector3.zero,
                "islocal", true,
                "time", 0.8f,
                "easeType", iTween.EaseType.easeOutBack
            ));

            iTween.RotateTo(popup, iTween.Hash(
                "rotation", Vector3.zero,
                "time", 0.8f,
                "easeType", iTween.EaseType.easeOutBack,
                 "oncomplete", "ShowContinueButton",
                 "oncompletetarget", gameObject
            ));

        }
    }
    void PulsateEffect()
    {
        iTween.ScaleTo(popup, iTween.Hash(
            "scale", Vector3.one,
            "time", 0.3f,
            "easeType", iTween.EaseType.easeInOutSine,
            "looptype", iTween.LoopType.pingPong
        ));
    }
    private void ShowContinueButton()
    {
        return;
        contButton.gameObject.SetActive(true);
        contButton.transform.localScale = Vector3.zero;

        iTween.ScaleTo(contButton.gameObject, iTween.Hash(
            "scale", Vector3.one,
            "time", 0.5f,
            "easeType", iTween.EaseType.easeOutBack
        ));
    }

}
