using UnityEngine;
using UnityEngine.UI;


[CreateAssetMenu(fileName = "StatEnhancerItem", menuName = "TimeMachine/StatEnhancer")]
public class StatEnhancerItem : ScriptableObject
{
    [SerializeField]
    public string itemName;

    [SerializeField]
    public int price;

    [SerializeField]
    public bool isGrayOut;

    [SerializeField]
    public ItemClass itemClass;
    [SerializeField]
    public string itemType;
    [SerializeField]
    public Sprite itemIcon;
    [SerializeField]
    public int healthBoost;
    [SerializeField]
    public int strengthBoost;
    [SerializeField]
    public int dexterityBoost;
    [SerializeField]
    public int intelligenceBoost;
    [SerializeField]
    public int wisdomBoost;
    [SerializeField]
    public int charismaBoost;
    [SerializeField]
    public int defensePowerBoost;
    [SerializeField]
    public int speedBoost;
    [SerializeField]
    public int magicPowerBoost;
    [SerializeField]
    public float criticalHitChanceBoost;
    [SerializeField]
    public float criticalHitDamageBoost;
    [SerializeField]
    public int accuracyBoost;
    [SerializeField]
    public int uniqueItemID;
    [TextArea]
    [SerializeField]
    public string description;

    [SerializeField]
    public string specialPowers;

    public StatEnhancerItem(string name, Sprite icon, int healthBoost, int strengthBoost, int dexterityBoost, int intelligenceBoost, int wisdomBoost, int charismaBoost, int defensePowerBoost, int speedBoost, int magicPowerBoost, float criticalHitChanceBoost, float criticalHitDamageBoost, int accuracyBoost, int uniqueItemID, string description)
    {
        itemName = name;
        itemIcon = icon;
        this.healthBoost = healthBoost;
        this.strengthBoost = strengthBoost;
        this.dexterityBoost = dexterityBoost;
        this.intelligenceBoost = intelligenceBoost;
        this.wisdomBoost = wisdomBoost;
        this.charismaBoost = charismaBoost;
        this.defensePowerBoost = defensePowerBoost;
        this.speedBoost = speedBoost;
        this.magicPowerBoost = magicPowerBoost;
        this.criticalHitChanceBoost = criticalHitChanceBoost;
        this.criticalHitDamageBoost = criticalHitDamageBoost;
        this.accuracyBoost = accuracyBoost;
        this.uniqueItemID = uniqueItemID;
        this.description = description;
    }

    public StatEnhancerItem()
    {
      
    }

    public enum ItemClass
    {
        Blacksmith, Tanner, Pyromancer, Alchemist, Druid, Berserker, Shooter, Scifi, Bard, Archer, Knight, Soldier, Pirate, Paladin, Healer, Warrior, Wizard, Priest, Mage, Rogue, Thief, Chef, Warlock, None,
        Enum
    }
}
