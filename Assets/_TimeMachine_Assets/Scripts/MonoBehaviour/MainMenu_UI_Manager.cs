using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Ares.Examples;
using UnityEditor;
using UnityEngine.Device;

public class MainMenu_UI_Manager : MonoBehaviour
{
    [SerializeField] private HeroesData heroesData;
    [SerializeField] private VillainsData villainsData;
    //[SerializeField] private World worldData;
    [SerializeField] private PlayerData playerData;

    [Space]

    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private GameObject useItemPrefab;
    [SerializeField] private GameObject levelWindowPrefab;
    [SerializeField] private Sprite UnlockedLevelWindowFrame;

    [SerializeField] private GameObject HeroesWindow;
    [SerializeField] private GameObject ItemWindowPrefab_Stat;
    [SerializeField] private GameObject ItemWindowPrefab_Con;

    [Space]
    [SerializeField] private GameObject Chamber;

    [Space]

    [SerializeField] private Material GrayScaledMaterial;

    [Space]
    
    public MainMenu_UI_Fields UI_Fields;

    private GameObject[] HerosArray;
    private GameObject[] heroItems;

    private int heroIndex = 0;
    private int villainIndex = 0;

    private GameObject[] VillainsArray;
    private List<VillainCharacter> bossVillains = new List<VillainCharacter>();

    private GameObject[] levelWindowPrefabsArray;

    private GameObject[] HerosToUnlockArray;
    private GameObject heroChar;

    private List<GameObject> InventoryItems_Stat = new List<GameObject>();
    private List<GameObject> InventoryItems_Con = new List<GameObject>();

    private List<GameObject> itemWindows_Stat = new List<GameObject>();
    private List<GameObject> itemWindows_Con = new List<GameObject>();

    private GameObject DefaultFocus;

    MapMaintainer mapMaintainer = new MapMaintainer();

    private void Start()
    {
        hero_Spawn();
        villains_Spawn();
        HeroItems();
        SpawnItems_Stat();
        SpawnItems_Con();
        SpawnHerosToUnlock();
        InstantiatelevelWindowPrefabs();
        SpawnItemsInShopPanel_Stat();
        SpawnItemsInShopPanel_Con();
        LevelInfo();
    }
    public void ShowScreen(GameObject screen)
    {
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
    }

    public void HideScreen(GameObject screen)
    {
        screen.SetActive(false);

        if(screen == UI_Fields.WorldDescriptionPanel)
        {
            heroChar.SetActive(false);
        }
        if (screen == UI_Fields.StatEnhancerPopup)
        {
            foreach (Transform child in UI_Fields.HeroWindowsParentObject) 
            {
                Destroy(child.gameObject);
            }
        }
        if(screen == UI_Fields.HeroItemInfoPopup)
        {
            HerosArray[heroIndex].SetActive(true);
        }
    }

    public void LoadScene(string world)
    {
        PlayerPrefsConfiguration.SetIsTransitionFromMap(false);
        SceneLoader.Instance.LoadScene(world, 2.0f);
    }

    public void LoadBattle()//for testing
    {
        SceneManager.LoadScene(Strings.BATTLE_SCENE);
    }
    private void LevelInfo()
    {
        UI_Fields.LevelInfo_Slider.value = 0.01666667f * playerData.levelsCompleted;
        UI_Fields.LevelInfo_Text.text = playerData.levelsCompleted + "/60";
        UI_Fields.LevelsCompleted.text = playerData.levelsCompleted.ToString();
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
        HerosArray = new GameObject[heroesData.data.Count];

        for (int i = 0; i < heroesData.data.Count; i++)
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

            if (!PlayerPrefsConfiguration.HasWorldAccomplished(heroesData.data[i].world.level - 1))
            {
                Instantiate(Chamber, HerosArray[i].transform);
            }

            HerosArray[i].SetActive(false);
        }
        HerosArray[0].SetActive(true);
        SetHeroData();
    }

    public void SpawnHerosToUnlock()
    {
        HerosToUnlockArray = new GameObject[heroesData.data.Count];

        for (int i = 0; i < heroesData.data.Count; i++)
        {
            HerosToUnlockArray[i] = Instantiate(heroesData.data[i].charaterPrefab,UI_Fields.WorldHeros_SpawningPoint.position,UI_Fields.WorldHeros_SpawningPoint.rotation,UI_Fields.WorldHeroes_Parent);
            HerosToUnlockArray[i].transform.localScale = new Vector3(7, 7, 7);

            if (HerosToUnlockArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                HerosToUnlockArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (HerosToUnlockArray[i].GetComponentInChildren<EffectPosition>() != null)
            {
                HerosToUnlockArray[i].GetComponentInChildren<EffectPosition>().gameObject.SetActive(false);
            }
            if (HerosToUnlockArray[i].GetComponent<ThrowAttack>() != null)
            {
                HerosToUnlockArray[i].GetComponent<ThrowAttack>().enabled = false;
            }

            HerosToUnlockArray[i].SetActive(false);
        }
    }

    public void NextButton()
    {
        if (heroIndex < HerosArray.Length - 1)
        {
            heroIndex++;
            HerosArray[heroIndex - 1].SetActive(false);
            HerosArray[heroIndex].SetActive(true);

            if (heroIndex == heroesData.data.Count - 1)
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

    public void SetHeroData()
    {
        Character heroData = heroesData.data[heroIndex];

        UI_Fields.Hero_Image.sprite = heroData.icon;
        UI_Fields.Hero_Name.text = heroData.characterName;
        UI_Fields.Hero_Class.text = heroData.characterClass.ToString();
        UI_Fields.Hero_Description.text = heroData.appearance;

        var currentHp = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);
        var maxHp = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroData.heroId);

        UI_Fields.Hero_healthText.text = ((int)heroData.health).ToString();
        UI_Fields.Hero_healthSlider.value = (int)heroData.health / 100;
        //UI_Fields.Hero_healthText.text = currentHp + "/" + maxHp;
        //UI_Fields.Hero_healthSlider.value = currentHp / maxHp;

        UI_Fields.Hero_strengthText.text = ((int)heroData.strength).ToString();
        UI_Fields.Hero_strengthSlider.value = heroData.strength / 10;

        UI_Fields.Hero_defensePowerText.text = ((int)heroData.defensePower).ToString();
        UI_Fields.Hero_defensePowerSlider.value = (int)heroData.defensePower / 10;

        UI_Fields.Hero_speedText.text = ((int)heroData.speed).ToString();
        UI_Fields.Hero_speedSlider.value = (int)heroData.speed / 10;

        //UI_Fields.Hero_dexterityText.text = ((int)heroData.dexterity).ToString();
        //UI_Fields.Hero_dexteritySlider.value = (int)heroData.dexterity / 10;

        //UI_Fields.Hero_intelligenceText.text = ((int)heroData.intelligence).ToString();
        //UI_Fields.Hero_intelligenceSlider.value = (int)heroData.intelligence / 10;

        //UI_Fields.Hero_wisdomText.text = ((int)heroData.wisdom).ToString();
        //UI_Fields.Hero_wisdomSlider.value = (int)heroData.wisdom / 10;

        //UI_Fields.Hero_charismaText.text = ((int)heroData.charisma).ToString();
        //UI_Fields.Hero_charismaSlider.value = (int)heroData.charisma / 10;

        //UI_Fields.Hero_magicPowerText.text = ((int)heroData.magicPower).ToString();
        //UI_Fields.Hero_magicPowerSlider.value = (int)heroData.magicPower / 10;

        //UI_Fields.Hero_criticalHitChanceText.text = ((int)heroData.criticalHitChance).ToString();
        //UI_Fields.Hero_criticalHitChanceSlider.value = (int)heroData.criticalHitChance / 10;

        //UI_Fields.Hero_criticalHitDamageText.text = ((int)heroData.criticalHitDamage).ToString();
        //UI_Fields.Hero_criticalHitDamageSlider.value = (int)heroData.criticalHitDamage / 10;

        //UI_Fields.Hero_accuracyText.text = ((int)heroData.accuracy).ToString();
        //UI_Fields.Hero_accuracySlider.value = (int)heroData.accuracy / 10;
    }

    public void PrevButton()
    {
        if (heroIndex > 0)
        {
            heroIndex--;
            HerosArray[heroIndex + 1].SetActive(false);
            HerosArray[heroIndex].SetActive(true);
            heroesData.data[heroIndex].charaterPrefab.GetComponent<Animator>();

            if (heroIndex == 0)
            {
                UI_Fields.Hero_PrevButton.interactable = false;
            }
            if (heroIndex < heroesData.data.Count - 1) 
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
           // textCount.gameObject.SetActive(false);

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
        else
        {
            UI_Fields.StatEnhancer_Image.sprite = statEnhancerItem.itemIcon;
            UI_Fields.StatEnhancer_Name.text = "You've unlocked " + "<size=35><color=" + "yellow>" + statEnhancerItem.itemName;
            UI_Fields.StatEnhancer_Description.text = statEnhancerItem.description;

            foreach (Character c in heroesData.data)
            {
                foreach (StatEnhancerItem s in c.enchancerItems)
                {
                    if (s == statEnhancerItem)
                    {
                        var window = Instantiate(HeroesWindow, UI_Fields.HeroWindowsParentObject);
                        var image = window.GetComponentInChildren<Image>();
                        image.sprite = c.icon;
                    }
                }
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
        else
        {
            UI_Fields.Consumable_Image.sprite = consumable_Item.itemIcon;
            UI_Fields.Consumable_Name.text = "You've unlocked " + "<size=35><color=" + "yellow>" + consumable_Item.itemName;
            UI_Fields.Consumable_Description.text = consumable_Item.description;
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

        UI_Fields.Villan_healthText.text = villainData.health.ToString();
        UI_Fields.Villan_healthSlider.value = villainData.health / 10;
        
        UI_Fields.Villan_strengthText.text = villainData.strength.ToString();
        UI_Fields.Villan_strengthSlider.value = villainData.strength / 10;
        
        UI_Fields.Villan_defensePowerText.text = villainData.defensePower.ToString();
        UI_Fields.Villan_defensePowerSlider.value = villainData.defensePower / 10;

        UI_Fields.Villan_speedText.text = villainData.speed.ToString();
        UI_Fields.Villan_speedSlider.value = villainData.speed / 10;

        //UI_Fields.Villan_dexterityText.text = villainData.dexterity.ToString();
        //UI_Fields.Villan_dexteritySlider.value = villainData.dexterity / 10;
        
        //UI_Fields.Villan_intelligenceText.text = villainData.intelligence.ToString();
        //UI_Fields.Villan_intelligenceSlider.value = villainData.intelligence / 10;
        
        //UI_Fields.Villan_wisdomText.text = villainData.wisdom.ToString();
        //UI_Fields.Villan_wisdomSlider.value = villainData.wisdom / 10;
        
        //UI_Fields.Villan_charismaText.text = villainData.charisma.ToString();
        //UI_Fields.Villan_charismaSlider.value = villainData.charisma / 10;
        
        //UI_Fields.Villan_magicPowerText.text = villainData.magicPower.ToString();
        //UI_Fields.Villan_magicPowerSlider.value = villainData.magicPower / 10;
        
        //UI_Fields.Villan_criticalHitChanceText.text = villainData.criticalHitChance.ToString();
        //UI_Fields.Villan_criticalHitChanceSlider.value = villainData.criticalHitChance / 10;
        
        //UI_Fields.Villan_criticalHitDamageText.text = villainData.criticalHitDamage.ToString();
        //UI_Fields.Villan_criticalHitDamageSlider.value = villainData.criticalHitDamage / 10;
        
        //UI_Fields.Villan_accuracyText.text = villainData.accuracy.ToString();
        //UI_Fields.Villan_accuracySlider.value = villainData.accuracy / 10;
    }

    private void InstantiatelevelWindowPrefabs()
    {
        mapMaintainer.mapReferences = new MapMaintainer.MapReference[heroesData.data.Count];

        levelWindowPrefabsArray = new GameObject[heroesData.data.Count];
        for (int i = 0; i < heroesData.data.Count; i++)
        {
            levelWindowPrefabsArray[i] = Instantiate(levelWindowPrefab, UI_Fields.LevelWindowsParentObject);
            LevelWindow levelWindow = levelWindowPrefabsArray[i].GetComponent<LevelWindow>();
            var button = levelWindow.selectButton;
            button.onClick.AddListener(delegate { ShowScreen(UI_Fields.WorldDescriptionPanel); });
            button.onClick.AddListener(delegate { HideScreen(UI_Fields.WorldSelectionPanel); });

            var world = heroesData.data[i].world;

            var hr = HerosToUnlockArray[i];
            button.onClick.AddListener(delegate
            {
                ShowDescription(world, hr);
                PlayerPrefsConfiguration.SetCurrentWorldID(world.level);
            });

            var windowImage = levelWindowPrefabsArray[i].GetComponentInChildren<Image>();
            levelWindow.levelImage.sprite = heroesData.data[i].icon;

            var levelText = levelWindowPrefabsArray[i].GetComponentInChildren<TMP_Text>();
            levelText.text = "Level " + (i + 1).ToString();//worldData.worlds[i].level.ToString();

            var detailsParent = levelWindowPrefabsArray[i].GetComponentInChildren<ReferenceHolder>().gameObject;

         //   var worldTitleText = detailsParent.transform.GetChild(1).GetComponent<TMP_Text>();
            levelWindow.levelName.text = heroesData.data[i].world.worldTitle;

           // var heroNameText = detailsParent.transform.GetChild(2).GetComponent<TMP_Text>();
            levelWindow.heroName.text = heroesData.data[i].characterName;
            
            var lockImageObject = levelWindow.lockImage.transform.parent.gameObject;
            var frame =levelWindow.OuterMostFrameOutline;
            var particleEffect = levelWindowPrefabsArray[i].GetComponentInChildren<ParticleSystem>();
            var accomplishedObject = levelWindow.levelAccomplishedImage.transform.parent.gameObject;
            MapMaintainer.MapReference mapReference = new MapMaintainer.MapReference(i + 1/*worldData.worlds[i].level*/, button, lockImageObject, windowImage, frame,
                UnlockedLevelWindowFrame, levelWindow.particleEffect, GrayScaledMaterial, accomplishedObject);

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
    }

    private void ShowDescription(World_Data world, GameObject heroON)
    {

        heroON.SetActive(true);
        heroChar = heroON;
        UI_Fields.WorldTitleText.text = world.worldTitle;
        UI_Fields.WorldDescriptionText.text = world.worldDescription + world.worldStory;
        UI_Fields.WorldBackground.sprite = world.worldBackgroundImage;

        var sceneName = world.scene.ToString();
        UI_Fields.playButton.onClick.RemoveAllListeners();
        UI_Fields.playButton.onClick.AddListener(delegate { LoadScene(sceneName); });

        UI_Fields.DescriptionPanel_ScrollRect.verticalNormalizedPosition = 1f;
    }

    private void SpawnItemsInShopPanel_Stat()
    {
        for (int i = 0; i < heroesData.itemsData.Count; i++)
        {
            //if (heroesData.itemsData[i].isGrayOut == true)
            {
                var item = heroesData.itemsData[i];
                var Item_Stat = Instantiate(ItemWindowPrefab_Stat, UI_Fields.SP_StatEnhancersParent).GetComponent<ShowItemsManager>();
                Item_Stat.SetStatItem(item.uniqueItemID,item.itemName,item.itemIcon,item.price);
                var itemIndex = i;
                Item_Stat.statItemPurchaseButton.onClick.AddListener(() => UpdateStatAmount(itemIndex, true));
                Item_Stat.statItemGetFreeButton.onClick.AddListener(() => UpdateStatAmount(itemIndex, true));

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
            Item_Con.SetConsumableItem(item.uniqueItemID,item.itemName,item.itemIcon,item.price);
            var itemIndex = i;
            Item_Con.consumableItemPurchaseButton.onClick.AddListener(() => UpdateConAmount(itemIndex));
            Item_Con.consumableItemGetFreeButton.onClick.AddListener(() => UpdateConAmount(itemIndex));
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

    private void AutoScroll(int levelIndex)
    {
        ScrollRect scrollRect = UI_Fields.worldSelectionScrollView;

        var HLG = scrollRect.content.GetComponent<HorizontalLayoutGroup>();
        float cellWidth = scrollRect.content.GetComponentInChildren<RectTransform>().rect.width + HLG.spacing;

        float totalWidth = levelWindowPrefabsArray.Length * cellWidth;

        float scrollToX = Mathf.Clamp(levelIndex * cellWidth, 0, totalWidth - scrollRect.viewport.rect.width);

        scrollRect.content.anchoredPosition = new Vector2(-scrollToX, scrollRect.content.anchoredPosition.y);
    }
}

