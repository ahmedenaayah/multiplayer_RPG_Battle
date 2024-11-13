using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Ares.Examples;
using UnityEditor;
using UnityEngine.Device;
using static World_Data;
using MalbersAnimations.Controller;
using System;
using UnityEngine.EventSystems;

public class MainMenu_UI_Manager : MonoBehaviour
{
    [SerializeField] private ScreenFlowConfig veryFirstScreen;
    [SerializeField] private ScreenFlowConfig mainMenuScreen;
    [SerializeField] private ScreenFlowConfig heroesScreen;
    [SerializeField] private ScreenFlowConfig villainsScreen;
    [SerializeField] private ScreenFlowConfig worldsScreen;

    [SerializeField] private EventSystem eventsystemObject;
    [SerializeField] private GameObject startButton;

    [Header("For Recording Session")]
    [SerializeField] private GameObject[] disableDuringRecord;

    [Header("Worlds")]
    [SerializeField] private float autoScrollWorldsTime = 15;
    [Header("Heroes")]
    [SerializeField] private float autoScrollHeroTime = 15;
    [SerializeField] private int autoScrollHeroStartIndex = 1;
    [Header("Villains")]
    [SerializeField] private float autoScrollVillainsTime = 15;
    [SerializeField] private int autoScrollVillainsStartIndex = 1;
    [Header("Consumable Shop")]
    [SerializeField] private float autoScrollTimeForConsumablesShop = 8;
    [Header("StatsEnhancer Shop")]
    [SerializeField] private float autoScrollTimeForStatsShop = 10;

    [Space]
    [Space]
    public GameObject finalBossBattleButton;

    [SerializeField] private GameObject[] mainMenuButtons;
    [SerializeField] private Button[] playButtons;
    [SerializeField] private Button storyButton;
    [SerializeField] private GameObject firstTimeGameStartButton;
    [SerializeField] private swipe swipeScript;

    [SerializeField] private HeroesData heroesData;
    [SerializeField] private VillainsData villainsData;
    //[SerializeField] private World worldData;
    [SerializeField] private PlayerData playerData;

    [Space]

    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private GameObject useItemPrefab;
    [SerializeField] private GameObject levelWindowPrefab;
    [SerializeField] private GameObject finalBattleLevelWindowPrefab;

    [SerializeField] private GameObject HeroesWindow;
    [SerializeField] private GameObject ItemWindowPrefab_Stat;
    [SerializeField] private GameObject ItemWindowPrefab_Con;

    [Space]
    [SerializeField] private GameObject lockStatus;
    [SerializeField] private RawImage lockIconImage;

    public Sprite lockSpriteForHealer;
    public Sprite lockSpriteForMage;
    public Sprite lockSpriteForWarrior;

    [Space]
    public MainMenu_UI_Fields UI_Fields;

    private GameObject[] HerosArray;
    private GameObject[] heroItems;

    private int heroIndex = 0;
    private int villainIndex = 0;

    private GameObject[] VillainsArray;
    private List<VillainCharacter> bossVillains = new List<VillainCharacter>();

    private GameObject[] HerosToUnlockArray;
    private GameObject heroChar;

    private List<GameObject> InventoryItems_Stat = new List<GameObject>();
    private List<GameObject> InventoryItems_Con = new List<GameObject>();

    private List<GameObject> itemWindows_Stat = new List<GameObject>();
    private List<GameObject> itemWindows_Con = new List<GameObject>();

    private GameObject DefaultFocus;

    MapMaintainer mapMaintainer = new MapMaintainer();

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip mainButtonsClickSound;

    private int hiddenButtonCount;


    public void DataLoad()
    {
        hiddenButtonCount++;
        if (hiddenButtonCount == 5)
        {
            hiddenButtonCount = 0;
            SceneLoader.Instance.LoadScene(Strings.DATA_LOADER);
        }
    }
    public void PlayClickSound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    private void Start()
    {
        hiddenButtonCount = 0;

        hero_Spawn();
        villains_Spawn();
        HeroItems();
        SpawnItems_Stat();
        SpawnItems_Con();
        InstantiatelevelWindowPrefabs();
        SpawnItemsInShopPanel_Stat();
        SpawnItemsInShopPanel_Con();
        LevelInfo();

        GoogleAdsManager.Instance.DestroyBannerAd();
        firstTimeGameStartButton.SetActive(false);

        if (LevelManager.isStoryPlayed && !PlayerPrefsConfiguration.IsStoryPlayedFirstTime())
        {
            LevelManager.isStoryPlayed = false;
            PlayerPrefsConfiguration.SetStoryPlayedFirstTime(true);

            HideScreen(UI_Fields.homeScreenPanel);
            UI_Fields.WorldSelectionPanel.SetActive(true);
            swipeScript.HighlightAndReferesh();

            ScreenFlowManager.SetScreen(worldsScreen);

        }
        else
        {
            if (!PlayerPrefsConfiguration.IsStoryPlayedFirstTime())
            {
                foreach (var obj in mainMenuButtons)
                {
                    obj.SetActive(false);
                }
                foreach (var btns in playButtons)
                {
                    btns.onClick.RemoveAllListeners();
                    btns.onClick.AddListener(() =>
                    {
                        SceneLoader.Instance.LoadScene(Strings.STORY_SCENE);
                    });
                }

                ScreenFlowManager.SetScreen(veryFirstScreen);

                firstTimeGameStartButton.SetActive(true);

                iTween.ScaleTo(firstTimeGameStartButton.gameObject, iTween.Hash(
         "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
         "time", 0.5f,
         "easeType", iTween.EaseType.easeInOutSine,
         "loopType", iTween.LoopType.pingPong
     ));
            }
            else
            {
                ScreenFlowManager.SetScreen(mainMenuScreen); 

                iTween.ScaleTo(startButton, iTween.Hash(
       "scale", new Vector3(0.95f, 0.95f, 1f), // Slightly larger scale for highlight
       "time", 0.7f,
       "easeType", iTween.EaseType.easeInOutSine,
       "loopType", iTween.LoopType.pingPong
    ));
            }
        }
        /*
                if(PlayerPrefsConfiguration.HasAllHeroesUnlocked() && !PlayerPrefsConfiguration.HasFinalBossDefeated())
                {
                    foreach (var btns in playButtons)
                    {
                        btns.onClick.RemoveAllListeners();
                        btns.onClick.AddListener(() =>
                        {
                            FinalBattleScene();
                        });
                    }
                }
                */

        storyButton.onClick.RemoveAllListeners();
        storyButton.onClick.AddListener(() => SceneLoader.Instance.LoadScene(Strings.STORY_SCENE));

        if (CSV_DATA_LOADER.isRecordModeEnabled)
        {
            foreach (var obj in disableDuringRecord)
            {
                obj.SetActive(false);
            }

            JCBridge.isAdsRemovedVal = 1;
            GoogleAdsManager.Instance.DestroyBannerAd();
        }
    }
    public void ShowScreen(GameObject screen)
    {
        PlayClickSound(mainButtonsClickSound);
        screen.SetActive(true);

        if (screen == UI_Fields.InventoryPanel)
        {
            if (UI_Fields.IP_StatEnhancersParent.parent.gameObject.activeInHierarchy == true)
            {
                UI_Fields.IP_StatEnhancers_ScrollRect.verticalNormalizedPosition = 1f;
                StatsButtonEvent(heroesData.itemsData[0], true);
                ShowFocus(UI_Fields.IP_StatEnhancersParent.transform.GetChild(0).gameObject.transform.GetChild(3).gameObject);
            }

            if (UI_Fields.IP_ConsumablesParent.parent.gameObject.activeInHierarchy == true)
            {
                ConsumableButtonEvent(heroesData.consumable_Items[0], true);
                ShowFocus(UI_Fields.IP_ConsumablesParent.transform.GetChild(0).gameObject.transform.GetChild(3).gameObject);
            }
            ShowConsumableItemsPanel();
        }

        if (screen == UI_Fields.ShopPanel)
        {
            if (UI_Fields.SP_StatEnhancersParent.parent.gameObject.activeInHierarchy == true)
            {
                UI_Fields.SP_StatEnhancers_ScrollRect.horizontalNormalizedPosition = 0f;
            }

            if (UI_Fields.SP_ConsumablesParent.parent.gameObject.activeInHierarchy == true)
            {
                UI_Fields.SP_Consumables_ScrollRect.horizontalNormalizedPosition = 0f;
            }
        }
        if (!PlayerPrefsConfiguration.HasFinalBossDefeated())
        {
            if (screen == UI_Fields.WorldSelectionPanel)
            {
                ScreenFlowManager.SetScreen(worldsScreen);
                swipeScript.HighlightAndReferesh();
            }
        }

        if (screen == UI_Fields.homeScreenPanel)
        {
            ScreenFlowManager.SetScreen(mainMenuScreen);
            AudioManager.Instance.PlayMainBgMusic();
            if (StatEnhancersItemsManager.heroesStatUpdated)
            {
                StatEnhancersItemsManager.heroesStatUpdated = false;
                foreach (GameObject g in heroItems)
                {
                    Destroy(g);
                }
                HeroItems();
                SetHeroData();
            }
        }
        if (screen == UI_Fields.heroesPanel)
        {
            ScreenFlowManager.SetScreen(heroesScreen);

            foreach (GameObject g in heroItems)
            {
                Destroy(g);
            }
            HeroItems();
            SetHeroData();
        }
        if(screen == UI_Fields.villainsPanel)
        {
            ScreenFlowManager.SetScreen(villainsScreen);  
        }

    }

    private void Update()
    {
        if(swipeScript.gameObject.activeInHierarchy)
        {
            if(Input.GetButtonDown("Xbox_Y"))
            {
                var world = heroesData.data[swipeScript.currentCard].world;

                PlayClickSound(mainButtonsClickSound);
                LoadMap(world);
            }
        }
        if (CSV_DATA_LOADER.isRecordModeEnabled)
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                SceneManager.LoadScene(Strings.BATTLE_SCENE);
            }
            else if (Input.GetKeyDown(KeyCode.M))
            {
                PlayerPrefs.DeleteAll();
                TreasureChestSpawner.CurrentWorldRecordIndex = -100;
                SceneManager.LoadScene("Adventure_1");
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                UI_Fields.homeScreenPanel.SetActive(false);
                UI_Fields.InventoryPanel.SetActive(false);
                UI_Fields.ShopPanel.SetActive(false);
                UI_Fields.villainsPanel.SetActive(false);
                UI_Fields.heroesPanel.SetActive(false);
                UI_Fields.WorldSelectionPanel.SetActive(true);
                swipeScript.AutoScrollWorlds(autoScrollWorldsTime);
            }
            else if (Input.GetKeyDown(KeyCode.H))
            {
                UI_Fields.homeScreenPanel.SetActive(false);
                UI_Fields.InventoryPanel.SetActive(false);
                UI_Fields.ShopPanel.SetActive(false);
                UI_Fields.WorldSelectionPanel.SetActive(false);
                UI_Fields.villainsPanel.SetActive(false);
                UI_Fields.heroesPanel.SetActive(true);
                StopAllCoroutines();
                StartCoroutine(AutoScrollHeroes());
            }
            else if (Input.GetKeyDown(KeyCode.V))
            {
                UI_Fields.homeScreenPanel.SetActive(false);
                UI_Fields.InventoryPanel.SetActive(false);
                UI_Fields.ShopPanel.SetActive(false);
                UI_Fields.WorldSelectionPanel.SetActive(false);
                UI_Fields.heroesPanel.SetActive(false);
                UI_Fields.villainsPanel.SetActive(true);

                StopAllCoroutines();
                StartCoroutine(AutoScrollVillains());
            }
            else if (Input.GetKeyDown(KeyCode.C))
            {
                UI_Fields.homeScreenPanel.SetActive(false);
                UI_Fields.InventoryPanel.SetActive(false);
                UI_Fields.WorldSelectionPanel.SetActive(false);
                UI_Fields.heroesPanel.SetActive(false);
                UI_Fields.villainsPanel.SetActive(false);
                UI_Fields.ShopPanel.SetActive(true);

                ShowCon();

                StopAllCoroutines();
                StartCoroutine(AutoScrollConsumablesShop());
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                UI_Fields.homeScreenPanel.SetActive(false);
                UI_Fields.InventoryPanel.SetActive(false);
                UI_Fields.WorldSelectionPanel.SetActive(false);
                UI_Fields.heroesPanel.SetActive(false);
                UI_Fields.villainsPanel.SetActive(false);
                UI_Fields.ShopPanel.SetActive(true);

                ShowStat();
                StopAllCoroutines();
                StartCoroutine(AutoScrollStatsShop());
            }
            else if (Input.GetKeyDown(KeyCode.T))
            {
                StopAllCoroutines();
            }
        }
    }

    private IEnumerator AutoScrollConsumablesShop()
    {
        // Start at the beginning of the scroll
        UI_Fields.SP_Consumables_ScrollRect.horizontalNormalizedPosition = 0f;

        yield return new WaitForSeconds(0.7f);
        // Duration for the scroll
        float elapsedTime = 0f;

        while (elapsedTime < autoScrollTimeForConsumablesShop)
        {
            // Increment time
            elapsedTime += Time.deltaTime;

            // Calculate normalized scroll position (from 0 to 1)
            UI_Fields.SP_Consumables_ScrollRect.horizontalNormalizedPosition = Mathf.Lerp(0f, 1f, elapsedTime / autoScrollTimeForConsumablesShop);

            // Wait until the next frame
            yield return null;
        }

        // Ensure the scroll reaches the end position
        UI_Fields.SP_Consumables_ScrollRect.horizontalNormalizedPosition = 1f;
    }
    private IEnumerator AutoScrollStatsShop()
    {
        // Start at the beginning of the scroll
        UI_Fields.SP_StatEnhancers_ScrollRect.horizontalNormalizedPosition = 0f;

        yield return new WaitForSeconds(0.7f);
        // Duration for the scroll
        float elapsedTime = 0f;

        while (elapsedTime < autoScrollTimeForStatsShop)
        {
            // Increment time
            elapsedTime += Time.deltaTime;

            // Calculate normalized scroll position (from 0 to 1)
            UI_Fields.SP_StatEnhancers_ScrollRect.horizontalNormalizedPosition = Mathf.Lerp(0f, 1f, elapsedTime / autoScrollTimeForStatsShop);

            // Wait until the next frame
            yield return null;
        }

        // Ensure the scroll reaches the end position
        UI_Fields.SP_StatEnhancers_ScrollRect.horizontalNormalizedPosition = 1f;
    }
    private IEnumerator AutoScrollVillains()
    {
        float DisplayTime = autoScrollVillainsTime / VillainsArray.Length;


        villainIndex = autoScrollVillainsStartIndex = autoScrollVillainsStartIndex - 2;

        yield return new WaitForSeconds(0.7f);

        while (villainIndex < VillainsArray.Length - 1)
        {
            yield return new WaitForSeconds(DisplayTime);
            PlayClickSound(buttonClickSound);

            villainIndex++;
            if (villainIndex - 1 >= 0) VillainsArray[villainIndex - 1].SetActive(false);
            VillainsArray[villainIndex].SetActive(true);
            setVillainData();
        }
    }
    private IEnumerator AutoScrollHeroes()
    {
        float heroDisplayTime = autoScrollHeroTime / HerosArray.Length;
        heroIndex = autoScrollHeroStartIndex = autoScrollHeroStartIndex - 2;
        yield return new WaitForSeconds(0.7f);

        while (heroIndex < HerosArray.Length - 1)
        {
            yield return new WaitForSeconds(heroDisplayTime);
            PlayClickSound(buttonClickSound);
            heroIndex++;
            if (heroIndex - 1 >= 0) HerosArray[heroIndex - 1].SetActive(false);
            HerosArray[heroIndex].SetActive(true);

            if (heroIndex == LevelManager.TotalWorlds - 1)
            {
                UI_Fields.Hero_NextButton.interactable = false;
            }
            if (heroIndex > 0)
            {
                UI_Fields.Hero_PrevButton.interactable = true;
            }

            foreach (GameObject g in heroItems)
            {
                Destroy(g);
            }
            HeroItems();
            SetHeroData();

        }
    }

    public void AccomplishWorld()
    {
        HideScreen(UI_Fields.homeScreenPanel);
        UI_Fields.WorldSelectionPanel.SetActive(true);
        Invoke(nameof(DelayAccomplish), 0f);
    }
    public void ScrollAndOpenCurrentPlayer()
    {
        HideScreen(UI_Fields.homeScreenPanel);
        UI_Fields.WorldSelectionPanel.SetActive(true);
        Invoke(nameof(DelayScrollToCurrentPlayer), 0f);

    }
    private void DelayScrollToCurrentPlayer()
    {
        ScreenFlowManager.SetScreen(worldsScreen);
        swipeScript.HighlightAndReferesh();
    }
    private void DelayAccomplish()
    {
        swipeScript.AccomplishWorld();
    }
    public void HideScreen(GameObject screen)
    {
        screen.SetActive(false);

        if (screen == UI_Fields.HeroItemInfoPopup)
        {
            HerosArray[heroIndex].SetActive(true);
        }
    }

    public void LoadScene(string world)
    {
        PlayerPrefsConfiguration.SetIsTransitionFromMap(false);
        SceneLoader.Instance.LoadScene(world);
    }

    public void LoadBattle()//for testing
    {
        SceneManager.LoadScene(Strings.BATTLE_SCENE);
    }
    private void LevelInfo()
    {

    }

    public void HeroItems()
    {
        heroItems = new GameObject[heroesData.data[heroIndex].enchancerItems.Count];

        for (int i = 0; i < heroesData.data[heroIndex].enchancerItems.Count; i++)
        {
            heroItems[i] = Instantiate(useItemPrefab, UI_Fields.HeroItemsParentObject.transform);

            var itemManager = heroItems[i].GetComponent<StatEnhancerItemManager>();
            itemManager.itemIcon.sprite = heroesData.data[heroIndex].enchancerItems[i].itemIcon;
            itemManager.itemButton.onClick.RemoveAllListeners();
            var index = i;
            itemManager.itemButton.onClick.AddListener(() => HeroItemButtonsListner(index, itemManager));
            itemManager.InitReferences(heroesData.data[heroIndex].enchancerItems[i].uniqueItemID, this,
                HerosArray[heroIndex].GetComponent<Animator>(), heroesData.data[heroIndex]);
        }
    }

    private void HeroItemButtonsListner(int itemId, StatEnhancerItemManager itemManager)
    {
        print("Heroes Item Clicked");
        return;
        var item = heroesData.data[heroIndex].enchancerItems[itemId];
        UI_Fields.HeroPanelPopupIcon.sprite = item.itemIcon;
        UI_Fields.HeroPanelPopupName.text = item.name;
        UI_Fields.HeroPanelPopupInfo.text = item.description;
        SetUseButtonListner(itemManager);

        HerosArray[heroIndex].SetActive(false);

        UI_Fields.HeroItemInfoPopup.SetActive(true);
    }

    public void SetUseButtonListner(StatEnhancerItemManager itemManager)
    {
        var itemCount = PlayerPrefsConfiguration.GetStatItemAmount(itemManager.itemID);
        itemManager.itemCountText.text = (itemCount < 10 && itemCount != 0) ? "0" + itemCount.ToString() : itemCount.ToString();
        UpdateStatAmount(itemManager.itemID - 1, false);
        if (PlayerPrefsConfiguration.HasStatItemUnlocked(itemManager.itemID) && itemCount > 0)
        {
            UI_Fields.HeroPanelPopupUseButton.onClick.RemoveAllListeners();
            UI_Fields.HeroPanelPopupUseButton.onClick.AddListener(itemManager.UseItem);

            UI_Fields.HeroPanelPopupBuyButton.gameObject.SetActive(false);
            UI_Fields.HeroPanelPopupUseButton.gameObject.SetActive(true);
        }
        else
        {
            UI_Fields.HeroPanelPopupBuyButton.gameObject.SetActive(true);
            UI_Fields.HeroPanelPopupUseButton.gameObject.SetActive(false);
        }
    }

    public void hero_Spawn()
    {
        HerosArray = new GameObject[LevelManager.TotalWorlds];

        for (int i = 0; i < LevelManager.TotalWorlds; i++)
        {
            HerosArray[i] = Instantiate(heroesData.data[i].charaterPrefab, UI_Fields.HeroSpawningTransform.position, UI_Fields.HeroSpawningTransform.rotation, UI_Fields.HeroParentObject);
            HerosArray[i].transform.localScale = new Vector3(3f, 3f, 3f);

            if (HerosArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                HerosArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (HerosArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                HerosArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (HerosArray[i].GetComponent<ThrowAttack>() != null)
            {
                HerosArray[i].GetComponent<ThrowAttack>().enabled = false;
            }

            HerosArray[i].SetActive(false);
        }
        HerosArray[0].SetActive(true);
        SetHeroData();
    }


    public void NextButton()
    {
        if (heroIndex < HerosArray.Length - 1)
        {
            PlayClickSound(buttonClickSound);
            heroIndex++;
            HerosArray[heroIndex - 1].SetActive(false);
            HerosArray[heroIndex].SetActive(true);

            if (heroIndex == LevelManager.TotalWorlds - 1)
            {
                UI_Fields.Hero_NextButton.interactable = false;
            }
            if (heroIndex > 0)
            {
                UI_Fields.Hero_PrevButton.interactable = true;
            }

            foreach (GameObject g in heroItems)
            {
                Destroy(g);
            }
            HeroItems();
            SetHeroData();

        }
    }

    private void SetHeroStatus()
    {
        if (!PlayerPrefsConfiguration.HasWorldAccomplished(heroesData.data[heroIndex].world.level - 1))
        {
            lockStatus.SetActive(true);
            lockIconImage.gameObject.SetActive(true);
            switch (heroesData.data[heroIndex].actor_Type)
            {
                case ActorTypeMap.ActorType.Healer:
                    lockIconImage.texture = lockSpriteForHealer.texture;
                    break;

                case ActorTypeMap.ActorType.Mage:
                    lockIconImage.texture = lockSpriteForMage.texture;
                    break;

                case ActorTypeMap.ActorType.Warrior:
                    lockIconImage.texture = lockSpriteForWarrior.texture;
                    break;
            }
        }
        else
        {
            lockStatus.SetActive(false);
        }
    }

    public void SetHeroData()
    {
        Character heroData = heroesData.data[heroIndex];

        UI_Fields.Hero_Image.sprite = heroData.icon;
        UI_Fields.Hero_Name.text = heroData.characterName;
        UI_Fields.Hero_Class.text = heroData.characterClass.ToString();
        UI_Fields.Hero_Description.text = heroData.appearance;

        var currentHp = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);
        var attackStrength = PlayerPrefsConfiguration.GetAttackStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);
        var defence = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);
        var speed = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);

        //  print(heroData.characterName +"  "+heroData.heroId+"   .. "+ heroData.maxHP+ " stats Updating with - " + currentHp);

        UI_Fields.Hero_healthText.text = ((int)currentHp).ToString();
        UI_Fields.Hero_healthSlider.maxValue = currentHp + UnityEngine.Random.Range(100, 150);
        UI_Fields.Hero_healthSlider.value = currentHp;

        UI_Fields.Hero_strengthText.text = ((int)attackStrength).ToString();
        UI_Fields.Hero_strengthSlider.maxValue = attackStrength + UnityEngine.Random.Range(100, 250);
        UI_Fields.Hero_strengthSlider.value = attackStrength;

        UI_Fields.Hero_defensePowerText.text = ((int)defence).ToString();
        UI_Fields.Hero_defensePowerSlider.maxValue = defence + UnityEngine.Random.Range(50, 250);
        UI_Fields.Hero_defensePowerSlider.value = defence;


        UI_Fields.Hero_speedText.text = ((int)speed).ToString();
        UI_Fields.Hero_speedSlider.value = (int)heroData.speed / 10;
        UI_Fields.Hero_speedSlider.maxValue = speed + UnityEngine.Random.Range(30, 50);
        UI_Fields.Hero_speedSlider.value = speed;

        SetHeroStatus();
    }

    public void PrevButton()
    {
        if (heroIndex > 0)
        {
            PlayClickSound(buttonClickSound);

            heroIndex--;
            HerosArray[heroIndex + 1].SetActive(false);
            HerosArray[heroIndex].SetActive(true);
            heroesData.data[heroIndex].charaterPrefab.GetComponent<Animator>();

            if (heroIndex == 0)
            {
                UI_Fields.Hero_PrevButton.interactable = false;
            }
            if (heroIndex < LevelManager.TotalWorlds - 1)
            {
                UI_Fields.Hero_NextButton.interactable = true;
            }

            foreach (GameObject g in heroItems)
            {
                Destroy(g);
            }

            HeroItems();
            SetHeroData();
        }
    }

    private void SpawnItems_Stat()
    {
        for (int i = 0; i < heroesData.itemsData.Count; i++)
        {
            var itemStat = Instantiate(itemPrefab, UI_Fields.IP_StatEnhancersParent);
            var itemImage = itemStat.GetComponentInChildren<Shadow>().gameObject.GetComponent<Image>();
            itemImage.sprite = heroesData.itemsData[i].itemIcon;
            var item_Btn = itemStat.GetComponent<Button>();

            var prameterObject = heroesData.itemsData[i];
            item_Btn.onClick.AddListener(delegate { StatsButtonEvent(prameterObject, true); });

            item_Btn.onClick.AddListener(delegate { ShowFocus(itemStat.transform.GetChild(3).gameObject); });

            var textCount = itemStat.GetComponentInChildren<TMP_Text>().gameObject;
            textCount.gameObject.SetActive(false);

            if (i == 0)
            {
                DefaultFocus = itemStat.transform.GetChild(3).gameObject;
                ShowFocus(DefaultFocus);
            }

            //if (heroesData.consumable_Items[i].available == 0) 
            //{
            //    itemImage.material = GrayScaledMaterial;
            //}
            //else
            {
                var available = PlayerPrefsConfiguration.GetStatItemAmount(heroesData.itemsData[i].uniqueItemID);

                if (available < 10 && available != 0)
                {
                    var textComponent = textCount.GetComponent<TMP_Text>();
                    textComponent.text = "0" + available.ToString();
                }
                else
                {
                    var textComponent = textCount.GetComponent<TMP_Text>();
                    textComponent.text = available.ToString();
                }
            }

            var itemUnlocked = PlayerPrefsConfiguration.HasStatItemUnlocked(heroesData.itemsData[i].uniqueItemID);
            itemImage.color = itemUnlocked ? Color.white : new Color(0.537f, 0.537f, 0.537f, 0.5f); // #898989 with 50% alpha
            //if (heroesData.itemsData[i].isGrayOut == true)
            //{
            //    itemImage.material = GrayScaledMaterial;
            //}
            InventoryItems_Stat.Add(itemStat);


            /*
                        // Assuming you have a reference to the locked item's UI Image component and the grayscale texture
                        UnityEngine.UI.Image lockedItemImage;
                        Texture2D grayscaleTexture;

                        // When an item is locked
                        void LockItem()
                        {
                            // Create a copy of the grayscale texture
                            Texture2D modifiedTexture = new Texture2D(grayscaleTexture.width, grayscaleTexture.height);
                            modifiedTexture.SetPixels32(grayscaleTexture.GetPixels32());
                            modifiedTexture.Apply();

                            // Assign the modified texture to the locked item's UI Image component
                            lockedItemImage.sprite = Sprite.Create(modifiedTexture, lockedItemImage.sprite.rect, new Vector2(0.5f, 0.5f));
                        }

                        // When an item is unlocked
                        void UnlockItem()
                        {
                            // Assign the original color texture to the locked item's UI Image component
                            lockedItemImage.sprite = originalColorSprite;
                        }

             */

        }
    }

    private void ImageGrayOut()
    {
        for (int i = 0; i < heroesData.itemsData.Count; i++)
        {
            var image = InventoryItems_Stat[i].GetComponentInChildren<Shadow>().gameObject.GetComponent<Image>();
            if (heroesData.itemsData[i].isGrayOut == false)
            {
                image.material = null;
            }
        }
        foreach (GameObject g in heroItems)
        {
            DestroyImmediate(g);
        }
        HeroItems();
    }

    private void SpawnItems_Con()
    {
        for (int i = 0; i < heroesData.consumable_Items.Count; i++)
        {
            var itemCon = Instantiate(itemPrefab, UI_Fields.IP_ConsumablesParent);
            itemCon.transform.GetChild(3).gameObject.SetActive(false);
            var itemImage = itemCon.GetComponentInChildren<Shadow>().gameObject.GetComponent<Image>();
            itemImage.sprite = heroesData.consumable_Items[i].itemIcon;
            var item_Btn = itemCon.GetComponent<Button>();

            var prameterObject_consumable = heroesData.consumable_Items[i];
            item_Btn.onClick.AddListener(delegate { ConsumableButtonEvent(prameterObject_consumable, true); });

            //change => item_Btn.onClick.AddListener(delegate { ShowFocus_Consumable(item.transform.GetChild(3).gameObject); });
            item_Btn.onClick.AddListener(delegate { ShowFocus(itemCon.transform.GetChild(3).gameObject); });

            var textCount = itemCon.GetComponentInChildren<TMP_Text>().gameObject;
            textCount.gameObject.SetActive(false);

            //if (heroesData.consumable_Items[i].available == 0) 
            //{
            //    itemImage.material = GrayScaledMaterial;
            //}
            //else
            {
                var available = PlayerPrefsConfiguration.GetConsumableItemAmount(heroesData.consumable_Items[i].uniqueItemID);

                if (available < 10 && available != 0)
                {
                    var textComponent = textCount.GetComponent<TMP_Text>();
                    textComponent.text = "0" + available.ToString();
                }
                else
                {
                    var textComponent = textCount.GetComponent<TMP_Text>();
                    textComponent.text = available.ToString();
                }
            }
            var itemUnlocked = PlayerPrefsConfiguration.HasConsumableItemUnlocked(heroesData.consumable_Items[i].uniqueItemID);
            itemImage.color = itemUnlocked ? Color.white : new Color(0.537f, 0.537f, 0.537f, 0.5f); // #898989 with 50% alpha 

            InventoryItems_Con.Add(itemCon);
        }
    }

    private void TextAvailable()
    {
        for (int i = 0; i < heroesData.consumable_Items.Count; i++)
        {
            var Text = InventoryItems_Con[i].GetComponentInChildren<TMP_Text>();
            var itemImage = InventoryItems_Con[i].GetComponentInChildren<Shadow>().gameObject.GetComponent<Image>();

            if (heroesData.consumable_Items[i].available != 0)
            {
                var available = heroesData.consumable_Items[i].available;

                if (available < 10)
                {
                    itemImage.material = null;
                    Text.text = "0" + available.ToString();
                }
                else
                {
                    itemImage.material = null;
                    Text.text = available.ToString();
                }
            }
        }
    }

    public void StatsButtonEvent(StatEnhancerItem statEnhancerItem, bool isInventory)
    {
        if (isInventory == true)
        {
            UI_Fields.itemIcon.sprite = statEnhancerItem.itemIcon;
            UI_Fields.itemName.text = statEnhancerItem.itemName;
            UI_Fields.healthBoost.text = "+" + statEnhancerItem.healthBoost.ToString();
            UI_Fields.strengthBoost.text = "+" + statEnhancerItem.strengthBoost.ToString();
            UI_Fields.dexterityBoost.text = "+" + statEnhancerItem.dexterityBoost.ToString();
            UI_Fields.intelligenceBoost.text = "+" + statEnhancerItem.intelligenceBoost.ToString();
            UI_Fields.wisdomBoost.text = "+" + statEnhancerItem.wisdomBoost.ToString();
            UI_Fields.charismaBoost.text = "+" + statEnhancerItem.charismaBoost.ToString();
            UI_Fields.defensePowerBoost.text = "+" + statEnhancerItem.defensePowerBoost.ToString();
            UI_Fields.speedBoost.text = "+" + statEnhancerItem.speedBoost.ToString();
            UI_Fields.magicPowerBoost.text = "+" + statEnhancerItem.magicPowerBoost.ToString();
            UI_Fields.criticalHitChanceBoost.text = "+" + statEnhancerItem.criticalHitChanceBoost.ToString();
            UI_Fields.criticalHitDamageBoost.text = "+" + statEnhancerItem.criticalHitDamageBoost.ToString();
            UI_Fields.accuracyBoost.text = "+" + statEnhancerItem.accuracyBoost.ToString();
            UI_Fields.description.text = statEnhancerItem.description;

            if (statEnhancerItem.healthBoost > 0)
            {
                UI_Fields.healthBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.healthBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.strengthBoost > 0)
            {
                UI_Fields.strengthBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.strengthBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.dexterityBoost > 0)
            {
                UI_Fields.dexterityBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.dexterityBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.intelligenceBoost > 0)
            {
                UI_Fields.intelligenceBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.intelligenceBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.wisdomBoost > 0)
            {
                UI_Fields.wisdomBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.wisdomBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.charismaBoost > 0)
            {
                UI_Fields.charismaBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.charismaBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.defensePowerBoost > 0)
            {
                UI_Fields.defensePowerBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.defensePowerBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.speedBoost > 0)
            {
                UI_Fields.speedBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.speedBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.magicPowerBoost > 0)
            {
                UI_Fields.magicPowerBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.magicPowerBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.criticalHitChanceBoost > 0)
            {
                UI_Fields.criticalHitChanceBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.criticalHitChanceBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.criticalHitDamageBoost > 0)
            {
                UI_Fields.criticalHitDamageBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.criticalHitDamageBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
            if (statEnhancerItem.accuracyBoost > 0)
            {
                UI_Fields.accuracyBoost.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                UI_Fields.accuracyBoost.gameObject.transform.parent.gameObject.SetActive(false);
            }
        }

    }
    public void ConsumableButtonEvent(Consumable_Item consumable_Item, bool isInventory)
    {
        if (isInventory == true)
        {
            UI_Fields.itemIcon.sprite = consumable_Item.itemIcon;
            UI_Fields.itemName.text = consumable_Item.itemName;
            UI_Fields.description.text = consumable_Item.description;
        }

    }

    public void ShowStatItemsPanel()
    {
        if (UI_Fields.IP_ConsumablesParent.gameObject)
        {
            UI_Fields.IP_StatEnhancers_ScrollRect.verticalNormalizedPosition = 1f;

            UI_Fields.IP_ConsumablesParent.parent.gameObject.SetActive(false);
            UI_Fields.IP_StatEnhancersParent.parent.gameObject.SetActive(true);
            UI_Fields.IP_StatEnhancers_TabFocus.SetActive(true);
            UI_Fields.IP_Consumables_TabFocus.SetActive(false);
            StatsButtonEvent(heroesData.itemsData[0], true);
            ShowFocus(UI_Fields.IP_StatEnhancersParent.transform.GetChild(0).gameObject.transform.GetChild(3).gameObject);
        }
    }

    public void ShowConsumableItemsPanel()
    {
        if (UI_Fields.IP_StatEnhancersParent.gameObject)
        {
            UI_Fields.healthBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.strengthBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.dexterityBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.intelligenceBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.wisdomBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.charismaBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.defensePowerBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.speedBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.magicPowerBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.criticalHitChanceBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.criticalHitDamageBoost.gameObject.transform.parent.gameObject.SetActive(false);
            UI_Fields.accuracyBoost.gameObject.transform.parent.gameObject.SetActive(false);

            UI_Fields.IP_StatEnhancersParent.parent.gameObject.SetActive(false);
            UI_Fields.IP_ConsumablesParent.parent.gameObject.SetActive(true);
            UI_Fields.IP_Consumables_TabFocus.SetActive(true);
            UI_Fields.IP_StatEnhancers_TabFocus.SetActive(false);
            ConsumableButtonEvent(heroesData.consumable_Items[0], true);
            ShowFocus(UI_Fields.IP_ConsumablesParent.transform.GetChild(0).gameObject.transform.GetChild(3).gameObject);
        }
    }

    private void ShowFocus(GameObject focus)
    {
        DefaultFocus.SetActive(false);
        focus.SetActive(true);
        DefaultFocus = focus;
    }

    private void villains_Spawn()
    {
        for (int i = 0; i < villainsData.Data.Count; i++)
        {
            //if (villainsData.Data[i].isBoss == true)
            //{
            bossVillains.Add(villainsData.Data[i]);
            //}
        }

        VillainsArray = new GameObject[bossVillains.Count];

        for (int i = 0; i < bossVillains.Count; i++)
        {
            VillainsArray[i] = Instantiate(bossVillains[i].characterPrefab, UI_Fields.villainSpawningPoint.position, UI_Fields.villainSpawningPoint.rotation, UI_Fields.villainParentTransform);
            VillainsArray[i].transform.localScale = new Vector3(3f, 3f, 3f);

            if (VillainsArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                VillainsArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (VillainsArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                VillainsArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (VillainsArray[i].GetComponent<ThrowAttack>() != null)
            {
                VillainsArray[i].GetComponent<ThrowAttack>().enabled = false;
            }

            if (i == 6)
            {
                VillainsArray[i].transform.localScale = new Vector3(2.7f, 2.7f, 2.7f);
            }
            VillainsArray[i].SetActive(false);
        }
        VillainsArray[0].SetActive(true);
        setVillainData();
    }

    public void Villain_Next()
    {
        if (villainIndex < VillainsArray.Length - 1)
        {
            PlayClickSound(buttonClickSound);

            villainIndex++;
            VillainsArray[villainIndex - 1].SetActive(false);
            VillainsArray[villainIndex].SetActive(true);
            setVillainData();
        }
    }

    public void Villain_Prev()
    {
        if (villainIndex > 0)
        {
            PlayClickSound(buttonClickSound);

            villainIndex--;
            VillainsArray[villainIndex + 1].SetActive(false);
            VillainsArray[villainIndex].SetActive(true);
            setVillainData();
        }
    }

    private void setVillainData()
    {
        VillainCharacter villainData = bossVillains[villainIndex];
        UI_Fields.villainImage.sprite = villainData.icon;
        UI_Fields.villainName.text = villainData.villainName;
        UI_Fields.villainDescription.text = villainData.appearance;

        UI_Fields.Villan_healthText.text = villainData.maxHP.ToString();
        UI_Fields.Villan_healthSlider.maxValue = villainData.maxHP + UnityEngine.Random.Range(100, 200);
        UI_Fields.Villan_healthSlider.value = villainData.maxHP;

        UI_Fields.Villan_strengthText.text = villainData.strength.ToString();
        UI_Fields.Villan_strengthSlider.maxValue = villainData.strength + UnityEngine.Random.Range(50, 200);
        UI_Fields.Villan_strengthSlider.value = villainData.strength;

        UI_Fields.Villan_defensePowerText.text = villainData.defensePower.ToString();
        UI_Fields.Villan_defensePowerSlider.maxValue = villainData.defensePower + UnityEngine.Random.Range(50, 100);
        UI_Fields.Villan_defensePowerSlider.value = villainData.defensePower;

        UI_Fields.Villan_speedText.text = villainData.speed.ToString();
        UI_Fields.Villan_speedSlider.maxValue = villainData.speed + UnityEngine.Random.Range(30, 100);
        UI_Fields.Villan_speedSlider.value = villainData.speed;
    }

    private void InstantiatelevelWindowPrefabs()
    {
        mapMaintainer.mapReferences = new MapMaintainer.MapReference[LevelManager.TotalWorlds];

        for (int i = 0; i < LevelManager.TotalWorlds; i++)
        {
            var levelWindowPrefabsArray = Instantiate(levelWindowPrefab, UI_Fields.LevelWindowsParentObject);
            var levelWindow = levelWindowPrefabsArray.GetComponent<LevelWindow>();
            var button = levelWindow.selectButton;
            // button.onClick.AddListener(delegate { ShowScreen(UI_Fields.WorldDescriptionPanel); });
            // button.onClick.AddListener(delegate { HideScreen(UI_Fields.WorldSelectionPanel); });

            var world = heroesData.data[i].world;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(delegate
            {
                var lvlWindow = levelWindow.transform.GetChild(0).gameObject;
                PlayClickSound(mainButtonsClickSound);
                AnimationUtility.PlayPressEffect(lvlWindow, () => LoadMap(world), eventsystemObject, this);
            });

            var windowImage = levelWindowPrefabsArray.GetComponentInChildren<Image>();
            levelWindow.levelImage.sprite = heroesData.data[i].icon;

            var levelText = levelWindowPrefabsArray.GetComponentInChildren<Text>();
            levelText.text = "Level " + (i + 1).ToString();//worldData.worlds[i].level.ToString();

            var detailsParent = levelWindowPrefabsArray.GetComponentInChildren<ReferenceHolder>().gameObject;

            //   var worldTitleText = detailsParent.transform.GetChild(1).GetComponent<TMP_Text>();
            levelWindow.levelName.text = heroesData.data[i].world.worldTitle;

            // var heroNameText = detailsParent.transform.GetChild(2).GetComponent<TMP_Text>();
            levelWindow.heroName.text = heroesData.data[i].characterName;

            var lockImageObject = levelWindow.lockImage.transform.parent.gameObject;
            var frame = levelWindow.OuterMostFrameOutline;
            var particleEffect = levelWindowPrefabsArray.GetComponentInChildren<ParticleSystem>();
            var accomplishedObject = levelWindow.levelAccomplishedImage.transform.parent.gameObject;
            MapMaintainer.MapReference mapReference = new MapMaintainer.MapReference(i + 1, button, lockImageObject, windowImage, frame,
                 levelWindow.particleEffect, accomplishedObject);

            mapMaintainer.mapReferences[i] = mapReference;

            switch (heroesData.data[i].actor_Type)
            {
                case ActorTypeMap.ActorType.Healer:

                    levelWindow.classImage.sprite = levelWindow.classIconSpriteForHealer;
                    levelWindow.lockImage.sprite = levelWindow.lockSpriteForHealer;
                    levelWindow.levelAccomplishedImage.sprite = levelWindow.unlockedSpriteForHealer;

                    Color darkColorHealer;
                    Color lightColorHealer;
                    ColorUtility.TryParseHtmlString(levelWindow.classColorDarkHealer.ToHexString(), out darkColorHealer);
                    if (darkColorHealer != null)
                    {
                        levelWindow.OuterMostFrameOutline.color = darkColorHealer;
                        levelWindow.textBGImage.color = darkColorHealer;
                        levelWindow.outerFrameOutline1.color = darkColorHealer;

                    }

                    ColorUtility.TryParseHtmlString(levelWindow.classColorLightHealer.ToHexString(), out lightColorHealer);
                    if (lightColorHealer != null)
                    {
                        levelWindow.outerFrameOutline.color = lightColorHealer;
                        levelWindow.classFrameOutline.color = lightColorHealer;


                    }
                    break;

                case ActorTypeMap.ActorType.Mage:
                    levelWindow.classImage.sprite = levelWindow.classIconSpriteForMage;
                    levelWindow.lockImage.sprite = levelWindow.lockSpriteForMage;
                    levelWindow.levelAccomplishedImage.sprite = levelWindow.unlockedSpriteForMage;

                    Color darkColorMage;
                    Color lightColorMage;
                    ColorUtility.TryParseHtmlString(levelWindow.classColorDarkMage.ToHexString(), out darkColorMage);
                    if (darkColorMage != null)
                    {
                        levelWindow.OuterMostFrameOutline.color = darkColorMage;
                        levelWindow.textBGImage.color = darkColorMage;
                        levelWindow.outerFrameOutline1.color = darkColorMage;

                    }

                    ColorUtility.TryParseHtmlString(levelWindow.classColorLightMage.ToHexString(), out lightColorMage);
                    if (lightColorMage != null)
                    {
                        levelWindow.outerFrameOutline.color = lightColorMage;
                        levelWindow.classFrameOutline.color = lightColorMage;

                    }

                    break;

                case ActorTypeMap.ActorType.Warrior:

                    levelWindow.classImage.sprite = levelWindow.classIconSpriteForWarrior;
                    levelWindow.lockImage.sprite = levelWindow.lockSpriteForWarrior;
                    levelWindow.levelAccomplishedImage.sprite = levelWindow.unlockedSpriteForWarrior;

                    Color darkColorWarrior;
                    Color lightColorWarrior;
                    ColorUtility.TryParseHtmlString(levelWindow.classColorDarkWarrior.ToHexString(), out darkColorWarrior);
                    if (darkColorWarrior != null)
                    {
                        levelWindow.OuterMostFrameOutline.color = darkColorWarrior;
                        levelWindow.textBGImage.color = darkColorWarrior;
                        levelWindow.outerFrameOutline1.color = darkColorWarrior;

                    }

                    ColorUtility.TryParseHtmlString(levelWindow.classColorLightWarrior.ToHexString(), out lightColorWarrior);
                    if (lightColorWarrior != null)
                    {
                        levelWindow.outerFrameOutline.color = lightColorWarrior;
                        levelWindow.classFrameOutline.color = lightColorWarrior;

                    }
                    break;
            }

        }
        mapMaintainer.SetMapStatus();

        var finalBattleTab = Instantiate(finalBattleLevelWindowPrefab, UI_Fields.LevelWindowsParentObject);
        var levelWindowScript = finalBattleTab.GetComponent<LevelWindow>();
        levelWindowScript.selectButton.onClick.AddListener(delegate
        {
            PlayClickSound(mainButtonsClickSound);
            AnimationUtility.PlayPressEffect(levelWindowScript.transform.GetChild(0).gameObject, FinalBattleScene, eventsystemObject, this);
        });


    }

    private void LoadMap(World_Data world)
    {
        PlayerPrefsConfiguration.SetCurrentWorldID(world.level);
        TreasureChestSpawner.CurrentWorldRecordIndex = world.level;
        OpenWorld(world);
    }


    public void FinalBattleScene()
    {
        if (PlayerPrefsConfiguration.HasAllHeroesUnlocked())
        {
            BattleManager2D.IsFinalBattle = true;
            LoadScene(Strings.POST_FINAL_BOSS_BATTLE_SCENE);
        }
        else
        {
            LoadScene(Strings.PRE_FINAL_BOSS_BATTLE_SCENE);

        }
    }
    private void OpenWorld(World_Data world)
    {
        var sceneName = world.scene.ToString();
        LoadScene(sceneName);
    }

    private void SpawnItemsInShopPanel_Stat()
    {
        for (int i = 0; i < heroesData.itemsData.Count; i++)
        {
            //if (heroesData.itemsData[i].isGrayOut == true)
            {
                var item = heroesData.itemsData[i];
                var Item_Stat = Instantiate(ItemWindowPrefab_Stat, UI_Fields.SP_StatEnhancersParent).GetComponent<ShowItemsManager>();
                Item_Stat.SetStatItem(item, item.uniqueItemID, item.itemName, item.itemIcon, item.price);
                var itemIndex = i;
                // Item_Stat.statItemPurchaseButton.onClick.AddListener(() => UpdateStatAmount(itemIndex, true));
                // Item_Stat.statItemGetFreeButton.onClick.AddListener(() => UpdateStatAmount(itemIndex, true));

                itemWindows_Stat.Add(Item_Stat.gameObject);

            }
            if (i == heroesData.itemsData.Count - 1)
            {
                //var coinsWindow = Instantiate(ItemWindowPrefab_Stat, UI_Fields.SP_StatEnhancersParent);

                //var text = coinsWindow.transform.GetChild(1).gameObject.GetComponent<TMP_Text>();
                //text.text = "500 Coins";

                //var image = coinsWindow.GetComponentInChildren<ReferenceHolder>().gameObject.GetComponent<Image>();
                //image.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(-40, 40);
                //image.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 500);

                //var priceText = coinsWindow.transform.GetChild(3).gameObject.GetComponentInChildren<TMP_Text>();
                //priceText.text = "100";

                //var button = coinsWindow.GetComponentInChildren<Button>();
                //button.onClick.AddListener(delegate { ShowScreen(UI_Fields.ChestPopup); });
                //button.onClick.AddListener(delegate { BuyButtonEventCoins(); });

                //itemWindows_Stat.Add(coinsWindow);
            }
        }
    }

    private void SpawnItemsInShopPanel_Con()
    {
        for (int i = 0; i < heroesData.consumable_Items.Count; i++)
        {
            var item = heroesData.consumable_Items[i];
            var Item_Con = Instantiate(ItemWindowPrefab_Con, UI_Fields.SP_ConsumablesParent).GetComponent<ShowItemsManager>();
            Item_Con.SetConsumableItem(item.uniqueItemID, item.itemName, item.itemIcon, item.price);
            var itemIndex = i;
            //  Item_Con.consumableItemPurchaseButton.onClick.AddListener(() => UpdateConAmount(itemIndex));
            //   Item_Con.consumableItemGetFreeButton.onClick.AddListener(() => UpdateConAmount(itemIndex));
            itemWindows_Con.Add(Item_Con.gameObject);
        }
    }

    public void ShowStat()
    {
        UI_Fields.SP_StatEnhancers_ScrollRect.horizontalNormalizedPosition = 0f;

        UI_Fields.SP_ConsumablesParent.parent.gameObject.SetActive(false);
        UI_Fields.SP_Consumables_TabFocus.SetActive(false);
        UI_Fields.SP_StatEnhancersParent.parent.gameObject.SetActive(true);
        UI_Fields.SP_StatEnhancers_TabFocus.SetActive(true);
    }

    public void ShowCon()
    {
        UI_Fields.SP_Consumables_ScrollRect.horizontalNormalizedPosition = 0f;

        UI_Fields.SP_StatEnhancersParent.parent.gameObject.SetActive(false);
        UI_Fields.SP_StatEnhancers_TabFocus.SetActive(false);
        UI_Fields.SP_ConsumablesParent.parent.gameObject.SetActive(true);
        UI_Fields.SP_Consumables_TabFocus.SetActive(true);
    }

    public void UpdateStatAmount(int itemIndex, bool resetHeroItems)
    {
        var amount = PlayerPrefsConfiguration.GetStatItemAmount(heroesData.itemsData[itemIndex].uniqueItemID);
        InventoryItems_Stat[itemIndex].GetComponentInChildren<TMP_Text>().text = (amount < 10 && amount != 0) ? "0" + amount : amount.ToString();

        itemWindows_Stat[itemIndex].GetComponent<ShowItemsManager>().SetStatItemAmount();
        if (resetHeroItems)
        {
            foreach (GameObject g in heroItems)
            {
                Destroy(g);
            }
            HeroItems();
        }
    }

    public void UpdateConAmount(int itemIndex)
    {
        var amount = PlayerPrefsConfiguration.GetConsumableItemAmount(heroesData.consumable_Items[itemIndex].uniqueItemID);
        InventoryItems_Con[itemIndex].GetComponentInChildren<TMP_Text>().text = (amount < 10 && amount != 0) ? "0" + amount : amount.ToString();
        itemWindows_Con[itemIndex].GetComponent<ShowItemsManager>().SetConsumbaleItemAmount();
    }


    public static class AnimationUtility
    {

        public static void PlayPressEffect(GameObject effectObject, Action onCompleteAction, EventSystem eventSystem, MonoBehaviour coroutineHost)
        {
            // Disable the event system during the animation to prevent other interactions
            if (eventSystem != null) eventSystem.enabled = false;

            // Start the coroutine to handle the animation sequence
            coroutineHost.StartCoroutine(PressEffectCoroutine(effectObject, onCompleteAction, eventSystem));
        }

        private static IEnumerator PressEffectCoroutine(GameObject effectObject, Action onCompleteAction, EventSystem eventSystem)
        {
            iTween.Stop(effectObject);
            // Scale down for the press effect
            iTween.ScaleTo(effectObject, iTween.Hash(
                "scale", new Vector3(0.85f, 0.85f, 0.85f), // Scale down by 10%
                "time", 0.1f,
                "easetype", iTween.EaseType.easeOutQuad
            ));

            // Wait for the downscale animation to complete
            yield return new WaitForSeconds(0.1f);

            // Scale back up with a bounce effect
            iTween.ScaleTo(effectObject, iTween.Hash(
                "scale", Vector3.one,  // Return to original scale
                "time", 0.2f,
                "easetype", iTween.EaseType.easeOutBounce
            ));

            // Wait for the upscale animation to complete
            yield return new WaitForSeconds(0.25f);

            // Re-enable the event system after the animation completes
            if (eventSystem != null) eventSystem.enabled = true;

            // Invoke the onComplete action
            onCompleteAction?.Invoke();
        }
    }
}


