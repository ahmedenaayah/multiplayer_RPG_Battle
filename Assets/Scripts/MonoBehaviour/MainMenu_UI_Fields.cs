using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu_UI_Fields : MonoBehaviour
{
    //UI PANELS
    public GameObject homeScreenPanel;
    public GameObject InventoryPanel;
    public GameObject WorldSelectionPanel;
    public GameObject WorldDescriptionPanel;
    public GameObject ShopPanel;
    public GameObject StatEnhancerPopup;
    public GameObject ConsumablePopup;
    public GameObject ChestPopup;

    [Space]
    [Space]

    //HEROS PANEL FIELDS

    public Image Hero_Image;
    public TMP_Text Hero_Name;
    public TMP_Text Hero_Description;
    public TMP_Text Hero_Class;

    public Transform HeroParentObject;
    public Transform HeroSpawningTransform;
    public Transform HeroItemsParentObject;

    public Button Hero_NextButton;
    public Button Hero_PrevButton;

    public GameObject HeroItemInfoPopup;
    public Image HeroPanelPopupIcon;
    public TMP_Text HeroPanelPopupName;
    public TMP_Text HeroPanelPopupInfo;
    public Button HeroPanelPopupUseButton;
    public Button HeroPanelPopupBuyButton;

    public Slider Hero_healthSlider;
    public TMP_Text Hero_healthText;

    public Slider Hero_strengthSlider;
    public TMP_Text Hero_strengthText;

    public Slider Hero_dexteritySlider;
    public TMP_Text Hero_dexterityText;

    public Slider Hero_intelligenceSlider;
    public TMP_Text Hero_intelligenceText;

    public Slider Hero_wisdomSlider;
    public TMP_Text Hero_wisdomText;

    public Slider Hero_charismaSlider;
    public TMP_Text Hero_charismaText;

    public Slider Hero_defensePowerSlider;
    public TMP_Text Hero_defensePowerText;

    public Slider Hero_speedSlider;
    public TMP_Text Hero_speedText;

    public Slider Hero_magicPowerSlider;
    public TMP_Text Hero_magicPowerText;

    public Slider Hero_criticalHitChanceSlider;
    public TMP_Text Hero_criticalHitChanceText;

    public Slider Hero_criticalHitDamageSlider;
    public TMP_Text Hero_criticalHitDamageText;

    public Slider Hero_accuracySlider;
    public TMP_Text Hero_accuracyText;

    [Space]
    [Space]

    //VILLAINS PANEL FIELDS

    public Image villainImage;
    public TMP_Text villainName;
    public TMP_Text villainDescription;

    public Transform villainParentTransform;
    public Transform villainSpawningPoint;

    public Slider Villan_healthSlider;
    public TMP_Text Villan_healthText;

    public Slider Villan_strengthSlider;
    public TMP_Text Villan_strengthText;

    public Slider Villan_dexteritySlider;
    public TMP_Text Villan_dexterityText;

    public Slider Villan_intelligenceSlider;
    public TMP_Text Villan_intelligenceText;

    public Slider Villan_wisdomSlider;
    public TMP_Text Villan_wisdomText;

    public Slider Villan_charismaSlider;
    public TMP_Text Villan_charismaText;

    public Slider Villan_defensePowerSlider;
    public TMP_Text Villan_defensePowerText;

    public Slider Villan_speedSlider;
    public TMP_Text Villan_speedText;

    public Slider Villan_magicPowerSlider;
    public TMP_Text Villan_magicPowerText;

    public Slider Villan_criticalHitChanceSlider;
    public TMP_Text Villan_criticalHitChanceText;

    public Slider Villan_criticalHitDamageSlider;
    public TMP_Text Villan_criticalHitDamageText;

    public Slider Villan_accuracySlider;
    public TMP_Text Villan_accuracyText;

    [Space]
    [Space]

    //INVENTORY PANEL FIELDS

    public Transform IP_StatEnhancersParent;
    public Transform IP_ConsumablesParent;

    public GameObject IP_StatEnhancers_TabFocus;
    public GameObject IP_Consumables_TabFocus;

    public ScrollRect IP_StatEnhancers_ScrollRect;
    public ScrollRect IP_ItemInfo_ScrollRect;

    public Image itemIcon;
    public TMP_Text itemName;
    public TMP_Text healthBoost;
    public TMP_Text strengthBoost;
    public TMP_Text dexterityBoost;
    public TMP_Text intelligenceBoost;
    public TMP_Text wisdomBoost;
    public TMP_Text charismaBoost;
    public TMP_Text defensePowerBoost;
    public TMP_Text speedBoost;
    public TMP_Text magicPowerBoost;
    public TMP_Text criticalHitChanceBoost;
    public TMP_Text criticalHitDamageBoost;
    public TMP_Text accuracyBoost;
    public TMP_Text description;

    [Space]
    [Space]

    //DESCRIPTION PANEL FIELDS

    public Transform LevelWindowsParentObject;
    public TMP_Text WorldTitleText;
    public TMP_Text WorldDescriptionText;

    public Transform WorldHeroes_Parent;
    public Transform WorldHeros_SpawningPoint;

    public Image WorldBackground;
    public Button playButton;
    public ScrollRect DescriptionPanel_ScrollRect;

    [Space]
    [Space]

    //SHOP PANEL FIELDS
    public Transform SP_StatEnhancersParent;
    public Transform SP_ConsumablesParent;

    public GameObject SP_StatEnhancers_TabFocus;
    public GameObject SP_Consumables_TabFocus;

    public ScrollRect SP_StatEnhancers_ScrollRect;
    public ScrollRect SP_Consumables_ScrollRect;

    [Space]
    [Space]

    //STATENHANCER POPUP FIELDS

    public TMP_Text StatEnhancer_Name;
    public TMP_Text StatEnhancer_Description;
    public Image StatEnhancer_Image;
    public Transform HeroWindowsParentObject;

    [Space]
    [Space]

    //CONSUMABLES POPUP FIELDS

    public TMP_Text Consumable_Name;
    public TMP_Text Consumable_Description;
    public Image Consumable_Image;

    [Space]
    [Space]

    //HOME PANLE FIELDS

    public Slider LevelInfo_Slider;
    public TMP_Text LevelInfo_Text;
    public TMP_Text LevelsCompleted;

    //WORLD SELECTION PANEL
    public ScrollRect worldSelectionScrollView;

    [HideInInspector]
    public bool setSlider = false;
    public void UpDateHp()
    {
        if (!setSlider)
        {
            return;
        }

    }
    public void UpDateDefence()
    {
        if (!setSlider)
        {
            return;
        }

    }
    public void UpDateAttack()
    {
        if (!setSlider)
        {
            return;
        }


    }
}

