using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using System.ComponentModel;

public class StatEnhancerItemManager : MonoBehaviour
{
    public Image itemFrame;
    public Image itemIcon;
    public Button itemButton;
    public TextMeshProUGUI itemCountText;

    [SerializeField] private ItemType[] itemType;


    public int itemID;
    public MainMenu_UI_Manager mainMenu_UI_Manager;
    public Animator heroAnimator;
    public Character heroData;

    public enum ItemType
    {
        Health,Strength,Dextirity,Intelligence,Wisdom,Charisma,DefencePower,Speed,MagicPower,HitChance,HitDamage,Accuracy,
    }

    public void InitReferences(int itemID, MainMenu_UI_Manager mainMenu_UI_Manager,Animator heroAnimator, Character heroData)
    {
        
        this.itemID = itemID;
        this.mainMenu_UI_Manager = mainMenu_UI_Manager;
        this.heroAnimator = heroAnimator;
        this.heroData = heroData;

        itemType = new ItemType[Random.Range(1, 3)];
        for (int i = 0; i < itemType.Length; i++) 
        {
            itemType[i] = (ItemType)Random.Range(0, 12);
        }

        var itemCount = PlayerPrefsConfiguration.GetStatItemAmount(itemID);
      
        itemCountText.text = (itemCount < 10 && itemCount != 0) ? "0" + itemCount.ToString() : itemCount.ToString();
        itemCountText.gameObject.SetActive(true);

        if(!PlayerPrefsConfiguration .HasStatItemUnlocked(itemID))
        {
            itemFrame.color = new Color32(0x31, 0x2F, 0x2F, 0xFF); // RGB: 49, 47, 47
            itemIcon.color = new Color32(0x31, 0x2F, 0x2F, 0xFF); // RGB: 49, 47, 47 
        }
        else
        {
            itemFrame.color = Color.white;
            itemIcon.color = Color.white;
        }
    }

    public void UseItem()
    {
        var itemCount = PlayerPrefsConfiguration.GetStatItemAmount(itemID);
        itemCount--;
        PlayerPrefsConfiguration.SetStatItemAmount(itemID,itemCount);

        
        UpdateHeroData();
        mainMenu_UI_Manager.SetHeroData();

        mainMenu_UI_Manager.SetUseButtonListner(this);
        heroAnimator.SetTrigger("Attack");
    }
    public void UpdateHeroData()
    {
        for (int i = 0; i < itemType.Length; i++)
        {
            var itemType = this.itemType[i];
            if (itemType == ItemType.Health)
            {
                heroData.health = (int)heroData.health * 1.5f;
            }
            else if (itemType == ItemType.Strength)
            {
                heroData.strength = (int)heroData.strength*1.5f;
            }
            else if (itemType == ItemType.Dextirity)
            {
                heroData.dexterity = (int)heroData.dexterity * 1.5f;
            }
            else if (itemType == ItemType.Intelligence)
            {
                heroData.intelligence = (int)heroData.intelligence * 1.5f;
            }
            else if (itemType == ItemType.Wisdom)
            {
                heroData.wisdom = (int)heroData.wisdom * 1.5f;
            }
            else if (itemType == ItemType.Charisma)
            {
                heroData.charisma = (int)heroData.charisma * 1.5f;
            }
            else if (itemType == ItemType.DefencePower)
            {
                heroData.defensePower = (int)heroData.defensePower * 1.5f;
            }
            else if (itemType == ItemType.Speed)
            {
                heroData.speed = (int)heroData.speed * 1.5f;
            }
            else if (itemType == ItemType.MagicPower)
            {
                heroData.magicPower = (int)heroData.magicPower * 1.5f;
            }
            else if (itemType == ItemType.HitChance)
            {
                heroData.criticalHitChance = (int)heroData.criticalHitChance * 1.5f;
            }
            else if (itemType == ItemType.HitDamage)
            {
                heroData.criticalHitDamage = (int)heroData.criticalHitDamage * 1.5f;
            }
            else if (itemType == ItemType.Accuracy)
            {
                heroData.accuracy = (int)heroData.accuracy * 1.5f;
            }
        }
    }

}
