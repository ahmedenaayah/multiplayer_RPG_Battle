
using UnityEditor;
using UnityEngine;
using Ares.Examples;

public class CreateItems : MonoBehaviour
{
    public Sprite frostfireShieldImage;
    public Sprite frostfireBootsImage;
    public Sprite frostfireRingImage;
    public Sprite sprite;

    void CreateConsumableItem(string itemName, string itemClass, string itemType, int uniqueItemID, string description)
    {
        Consumable_Item item = ScriptableObject.CreateInstance<Consumable_Item>();
        item.itemName = itemName;
        item.itemClass = itemClass;
        item.itemType = itemType;
        item.itemIcon = sprite; // Use the sprite you've assigned
        item.uniqueItemID = uniqueItemID;
        item.description = description;

        // Save the asset
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.CreateAsset(item, "Assets/_Time_Machine_Assets/_ScriptableObjects/ConsumableItems/" + itemName.Replace(" ", "") + ".asset");
        UnityEditor.AssetDatabase.SaveAssets();
#endif
    }

 
#if UNITY_EDITOR
    // Start is called before the first frame update
    void Start()
    {


        CreateConsumableItem("Fog of Doubt", "Mage", "Confusion Consumable", 28, "Applies confusion to all foes");
        CreateConsumableItem("Weary Curse", "Mage", "Energy Consumable", 29, "Reduces energy of all enemies");
        CreateConsumableItem("Crawl Glyph", "Mage", "Speed Consumable", 30, "Decreases speed of all enemies");
        CreateConsumableItem("Clarity Chant", "Healer", "Confusion Remedy", 31, "Removes confusion from all allies");
        CreateConsumableItem("Stamina Spirit", "Healer", "Energy Restorative", 32, "Removes exhaustion from all allies");
        CreateConsumableItem("Breeze Amulet", "Healer", "Speed Restorative", 33, "Removes slowness from all allies");
        CreateConsumableItem("Purity Sphere", "Healer", "Status Remedy", 34, "Removes all status effects from all allies");
        CreateConsumableItem("Total Cleanse", "Healer", "Status Remedy", 35, "Removes all status effects from all allies");
        CreateConsumableItem("Chaos Cloud", "Mage", "Confusion Consumable", 36, "Confuses all enemies, reducing attack precision");

        /* // Wisdom Elixir
         StatEnhancerItem wisdomElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         wisdomElixir.itemName = "Valor Elixir";
         wisdomElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         wisdomElixir.healthBoost = 15; // Boosts Health by 15%
         wisdomElixir.strengthBoost = 0;
         wisdomElixir.defensePowerBoost = 10; // Boosts Defense Power by 10%
         wisdomElixir.speedBoost = 0;
         wisdomElixir.uniqueItemID = 3;
         wisdomElixir.description = "Increases Health by 15% and Defense by 10%";
         AssetDatabase.CreateAsset(wisdomElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/WisdomElixir.asset");
         AssetDatabase.SaveAssets();

         // Charisma Elixir
         StatEnhancerItem charismaElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         charismaElixir.itemName = "Charisma Elixir";
         charismaElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         charismaElixir.healthBoost = 0;
         charismaElixir.strengthBoost = 0;
         charismaElixir.defensePowerBoost = 0;
         charismaElixir.speedBoost = 20;  // Enhances speed by 20%
         charismaElixir.uniqueItemID = 4;
         charismaElixir.description = "Boosts speed by 20%.";
         AssetDatabase.CreateAsset(charismaElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");
         AssetDatabase.SaveAssets();

         // Defense Elixir
         StatEnhancerItem defenseElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         defenseElixir.itemName = "Defense Elixir";
         defenseElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         defenseElixir.healthBoost = 0;
         defenseElixir.strengthBoost = 0;
         defenseElixir.defensePowerBoost = 20; // Boosts defense power by 20%
         defenseElixir.speedBoost = 0;
         defenseElixir.uniqueItemID = 5;
         defenseElixir.description = "Boosts defense by 20%.";
         AssetDatabase.CreateAsset(defenseElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/DefenseElixir.asset");
         AssetDatabase.SaveAssets();

         // Speed Elixir
         StatEnhancerItem speedElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         speedElixir.itemName = "Speed Elixir";
         speedElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         speedElixir.healthBoost = 0;
         speedElixir.strengthBoost = 0;
         speedElixir.defensePowerBoost = 0;
         speedElixir.speedBoost = 20; // Boosts speed by 20%
         speedElixir.uniqueItemID = 6;
         speedElixir.description = "Boosts speed by 20%.";
         AssetDatabase.CreateAsset(speedElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SpeedElixir.asset");
         AssetDatabase.SaveAssets();

         // Fire Resistance Elixir
         StatEnhancerItem fireResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         fireResistanceElixir.itemName = "Fire Resistance Elixir";
         fireResistanceElixir.itemClass = StatEnhancerItem.ItemClass.Healer;
         fireResistanceElixir.healthBoost = 10; // Boosts health by 10%
         fireResistanceElixir.strengthBoost = 0;
         fireResistanceElixir.defensePowerBoost = 0;
         fireResistanceElixir.speedBoost = 0;
         fireResistanceElixir.uniqueItemID = 7;
         fireResistanceElixir.description = "Boosts health by 10%.";
         AssetDatabase.CreateAsset(fireResistanceElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/FireResistanceElixir.asset");
         AssetDatabase.SaveAssets();

         // Defense Boost Elixir
         StatEnhancerItem electricResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         electricResistanceElixir.itemName = "Defense Boost Elixir";
         electricResistanceElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         electricResistanceElixir.healthBoost = 0;
         electricResistanceElixir.strengthBoost = 0;
         electricResistanceElixir.defensePowerBoost = 10; // Boosts defense power by 10%
         electricResistanceElixir.speedBoost = 0;
         electricResistanceElixir.uniqueItemID = 9;
         electricResistanceElixir.description = "Boosts defense by 10%.";
         AssetDatabase.CreateAsset(electricResistanceElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/DefenseBoostElixir.asset");
         AssetDatabase.SaveAssets();

         // Speed Boost Elixir
         StatEnhancerItem magicPowerElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         magicPowerElixir.itemName = "Speed Boost Elixir";
         magicPowerElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         magicPowerElixir.healthBoost = 0;
         magicPowerElixir.strengthBoost = 0;
         magicPowerElixir.defensePowerBoost = 0;
         magicPowerElixir.speedBoost = 20; // Boosts speed by 20%
         magicPowerElixir.uniqueItemID = 11;
         magicPowerElixir.description = "Boosts speed by 20%.";
         AssetDatabase.CreateAsset(magicPowerElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SpeedBoostElixir.asset");
         AssetDatabase.SaveAssets();

         // Strength Boost Elixir
         StatEnhancerItem criticalHitChanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         criticalHitChanceElixir.itemName = "Strength Boost Elixir";
         criticalHitChanceElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         criticalHitChanceElixir.healthBoost = 0;
         criticalHitChanceElixir.strengthBoost = 10; // Boosts strength by 10%
         criticalHitChanceElixir.defensePowerBoost = 0;
         criticalHitChanceElixir.speedBoost = 0;
         criticalHitChanceElixir.uniqueItemID = 12;
         criticalHitChanceElixir.description = "Boosts strength by 10%.";
         AssetDatabase.CreateAsset(criticalHitChanceElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/StrengthBoostElixir.asset");
         AssetDatabase.SaveAssets();

         // Dexterity Boost Elixir
         StatEnhancerItem accuracyElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         accuracyElixir.itemName = "Dexterity Boost Elixir";
         accuracyElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         accuracyElixir.healthBoost = 0;
         accuracyElixir.strengthBoost = 0;
         accuracyElixir.defensePowerBoost = 0;
         accuracyElixir.speedBoost = 10; // Boosts speed (dexterity) by 10%
         accuracyElixir.uniqueItemID = 14;
         accuracyElixir.description = "Boosts dexterity by 10%.";
         AssetDatabase.CreateAsset(accuracyElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/DexterityBoostElixir.asset");
         AssetDatabase.SaveAssets();

         // Defense Boost Elixir II
         StatEnhancerItem elementalResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         elementalResistanceElixir.itemName = "Defense Boost Elixir II";
         elementalResistanceElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         elementalResistanceElixir.healthBoost = 0;
         elementalResistanceElixir.strengthBoost = 0;
         elementalResistanceElixir.defensePowerBoost = 10; // Boosts defense power by 10%
         elementalResistanceElixir.speedBoost = 0;
         elementalResistanceElixir.uniqueItemID = 15;
         elementalResistanceElixir.description = "Boosts defense by 10%.";
         AssetDatabase.CreateAsset(elementalResistanceElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/DefenseBoostElixirII.asset");
         AssetDatabase.SaveAssets();

         // Swiftness Elixir
         StatEnhancerItem swiftnessElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         swiftnessElixir.itemName = "Swiftness Elixir";
         swiftnessElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         swiftnessElixir.healthBoost = 0;
         swiftnessElixir.strengthBoost = 0;
         swiftnessElixir.defensePowerBoost = 0;
         swiftnessElixir.speedBoost = 10;  // Boosts speed by 10%
         swiftnessElixir.uniqueItemID = 16;
         swiftnessElixir.description = "Boosts speed by 10%.";
         AssetDatabase.CreateAsset(swiftnessElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SwiftnessElixir.asset");
         AssetDatabase.SaveAssets();

         // Invisibility Elixir
         StatEnhancerItem invisibilityElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         invisibilityElixir.itemName = "Stealth Elixir";
         invisibilityElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         invisibilityElixir.healthBoost = 0;
         invisibilityElixir.strengthBoost = 0;
         invisibilityElixir.defensePowerBoost = 0;
         invisibilityElixir.speedBoost = 10;  // Boosts speed by 10%
         invisibilityElixir.uniqueItemID = 17;
         invisibilityElixir.description = "Boosts speed by 10%.";
         AssetDatabase.CreateAsset(invisibilityElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/InvisibilityElixir.asset");
         AssetDatabase.SaveAssets();

         // Super Strength Elixir
         StatEnhancerItem superStrengthElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         superStrengthElixir.itemName = "Super Strength Elixir";
         superStrengthElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         superStrengthElixir.healthBoost = 0;
         superStrengthElixir.strengthBoost = 20;  // Boosts strength by 20%
         superStrengthElixir.defensePowerBoost = 0;
         superStrengthElixir.speedBoost = 0;
         superStrengthElixir.uniqueItemID = 18;
         superStrengthElixir.description = "Boosts strength by 20%.";
         AssetDatabase.CreateAsset(superStrengthElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SuperStrengthElixir.asset");
         AssetDatabase.SaveAssets();

         // Super Intelligence Elixir
         StatEnhancerItem superIntelligenceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         superIntelligenceElixir.itemName = "Super Agility Elixir";  // Renamed to fit the stat boost
         superIntelligenceElixir.itemClass = StatEnhancerItem.ItemClass.Mage;
         superIntelligenceElixir.healthBoost = 0;
         superIntelligenceElixir.strengthBoost = 0;
         superIntelligenceElixir.defensePowerBoost = 0;
         superIntelligenceElixir.speedBoost = 20;  // Boosts speed by 20%
         superIntelligenceElixir.uniqueItemID = 19;
         superIntelligenceElixir.description = "Boosts speed by 20%.";
         AssetDatabase.CreateAsset(superIntelligenceElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SuperIntelligenceElixir.asset");
         AssetDatabase.SaveAssets();

         // Super Wisdom Elixir
         StatEnhancerItem superWisdomElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         superWisdomElixir.itemName = "Super Defense Elixir";  // Renamed to fit the stat boost
         superWisdomElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         superWisdomElixir.healthBoost = 0;
         superWisdomElixir.strengthBoost = 0;
         superWisdomElixir.defensePowerBoost = 20;  // Boosts defense by 20%
         superWisdomElixir.speedBoost = 0;
         superWisdomElixir.uniqueItemID = 20;
         superWisdomElixir.description = "Boosts defense by 20%.";
         AssetDatabase.CreateAsset(superWisdomElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SuperWisdomElixir.asset");
         AssetDatabase.SaveAssets();


         // Super Charisma Elixir - Adjusting to include allowed enhancements
         StatEnhancerItem superCharismaElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         superCharismaElixir.itemName = "Super Charisma Elixir";
         superCharismaElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         superCharismaElixir.healthBoost = 10; // Adjusted to include allowed health boost
         superCharismaElixir.strengthBoost = 10; // Adjusted to include allowed strength boost
         superCharismaElixir.defensePowerBoost = 0;
         superCharismaElixir.speedBoost = 10; // Adjusted to include allowed speed boost
         superCharismaElixir.uniqueItemID = 21;
         superCharismaElixir.description = "Boosts health, strength, and speed by 10%.";
         AssetDatabase.CreateAsset(superCharismaElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SuperCharismaElixir.asset");
         AssetDatabase.SaveAssets();

         // Invincibility Elixir - Adjusting to allowed attributes
         StatEnhancerItem invincibilityElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         invincibilityElixir.itemName = "Invincibility Elixir";
         invincibilityElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         invincibilityElixir.healthBoost = 30; // Enhances health boost
         invincibilityElixir.strengthBoost = 0;
         invincibilityElixir.defensePowerBoost = 30; // Enhances defense boost
         invincibilityElixir.speedBoost = 0;
         invincibilityElixir.uniqueItemID = 22;
         invincibilityElixir.description = "Boosts health and defense by 30%.";
         AssetDatabase.CreateAsset(invincibilityElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/InvincibilityElixir.asset");
         AssetDatabase.SaveAssets();

         // Speed Boost Elixir
         StatEnhancerItem speedBoostElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         speedBoostElixir.itemName = "Speed Boost Elixir";
         speedBoostElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         speedBoostElixir.healthBoost = 0;
         speedBoostElixir.strengthBoost = 0;
         speedBoostElixir.defensePowerBoost = 0;
         speedBoostElixir.speedBoost = 20; // Boosts speed by 20%
         speedBoostElixir.uniqueItemID = 23;
         speedBoostElixir.description = "Boosts speed by 20%.";
         AssetDatabase.CreateAsset(speedBoostElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SpeedBoostElixir.asset");
         AssetDatabase.SaveAssets();

         // Super Magic Power Elixir - Adjusting to include allowed enhancements
         StatEnhancerItem superMagicPowerElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
         superMagicPowerElixir.itemName = "Super Magic Power Elixir";
         superMagicPowerElixir.itemClass = StatEnhancerItem.ItemClass.Warrior;
         superMagicPowerElixir.healthBoost = 10; // Adjusted to include allowed health boost
         superMagicPowerElixir.strengthBoost = 10; // Adjusted to include allowed strength boost
         superMagicPowerElixir.defensePowerBoost = 10; // Adjusted to include allowed defense boost
         superMagicPowerElixir.speedBoost = 0;
         superMagicPowerElixir.uniqueItemID = 24;
         superMagicPowerElixir.description = "Boosts health, strength, and defense by 10%.";
         AssetDatabase.CreateAsset(superMagicPowerElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/SuperMagicPowerElixir.asset");
         AssetDatabase.SaveAssets();


         // Strength Potion - Focusing on strengthBoost as already correctly aligned
         StatEnhancerItem statEnhancerPotion = new StatEnhancerItem
         {
             itemName = "Strength potion",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,  // Already correctly boosting strength by 10%
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12345,
             description = "A potion that temporarily increases the drinker's strength by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerPotion, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion.asset");
         AssetDatabase.SaveAssets();

         // Wisdom Amulet - Adjusting to align with allowed stats (using defense as an example)
         StatEnhancerItem statEnhancerAmulet = new StatEnhancerItem
         {
             itemName = "Wisdom amulet",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 10,  // Boosting defense by 10% to align with allowed stats
             speedBoost = 0,
             uniqueItemID = 12346,
             description = "An amulet that temporarily increases the wearer's defense by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerAmulet, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmulet.asset");
         AssetDatabase.SaveAssets();

         // Charisma Ring - Adjusting to align with allowed stats (using speed as an example)
         StatEnhancerItem statEnhancerRing = new StatEnhancerItem
         {
             itemName = "Charisma ring",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10,  // Boosting speed by 10% to align with allowed stats
             uniqueItemID = 12347,
             description = "A ring that temporarily increases the wearer's speed by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerRing, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRing.asset");
         AssetDatabase.SaveAssets();

         // Divine Shield
         StatEnhancerItem statEnhancerShield = new StatEnhancerItem
         {
             itemName = "Divine Shield",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 10, // Boosts defense by 10%
             speedBoost = 0,
             uniqueItemID = 12348,
             description = "A shield imbued with divine energy, boosting the user's defense power by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerShield, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShield.asset");
         AssetDatabase.SaveAssets();

         // Holy Mace
         StatEnhancerItem statEnhancerMace = new StatEnhancerItem
         {
             itemName = "Holy Mace",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10, // Boosts strength by 10%
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12349,
             description = "A mace imbued with holy energy, increasing the user's strength by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerMace, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerMace.asset");
         AssetDatabase.SaveAssets();

         // Divine Helm
         StatEnhancerItem statEnhancerHelm = new StatEnhancerItem
         {
             itemName = "Divine Helm",
             itemIcon = sprite,
             healthBoost = 10, // Boosts health by 10%
             strengthBoost = 0,
             defensePowerBoost = 5, // Boosts defense by 5%
             speedBoost = 0,
             uniqueItemID = 12350,
             description = "A helm imbued with divine energy, boosting the user's health by 10% and defense power by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerHelm, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHelm.asset");
         AssetDatabase.SaveAssets();

         // Divine Plate Armor
         StatEnhancerItem statEnhancerPlateArmor = new StatEnhancerItem
         {
             itemName = "Divine Plate Armor",
             itemIcon = sprite,
             healthBoost = 15, // Boosts health by 15%
             strengthBoost = 5, // Boosts strength by 5%
             defensePowerBoost = 10, // Boosts defense by 10%
             speedBoost = 0,
             uniqueItemID = 12351,
             description = "Plate armor imbued with divine energy, increasing the user's health by 15%, strength by 5%, and defense power by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerPlateArmor, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPlateArmor.asset");
         AssetDatabase.SaveAssets();

         // Excalibur
         StatEnhancerItem statEnhancerSword = new StatEnhancerItem
         {
             itemName = "Excalibur",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15, // Boosts strength by 15%
             defensePowerBoost = 0,
             speedBoost = 5, // Boosts speed by 5%
             uniqueItemID = 12352,
             description = "The legendary sword Excalibur, boosting the user's strength by 15% and speed by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerSword, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSword.asset");
         AssetDatabase.SaveAssets();

         // Shield of Faith
         // Shield of Faith
         StatEnhancerItem statEnhancerShieldOfFaith = new StatEnhancerItem
         {
             itemName = "Shield of Faith",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 0,
             defensePowerBoost = 15,
             speedBoost = 0,
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Changed class to Warrior for defensive boost
             uniqueItemID = 12353,
             description = "A shield imbued with divine faith, boosting the user's health by 10% and defense power by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerShieldOfFaith, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShieldOfFaith.asset");
         AssetDatabase.SaveAssets();

         // Belt of Strength
         StatEnhancerItem statEnhancerBeltOfStrength = new StatEnhancerItem
         {
             itemName = "Belt of Strength",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,
             defensePowerBoost = 0,
             speedBoost = 0,
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Appropriate for a strength boost
             uniqueItemID = 12354,
             description = "A belt imbued with strength, boosting the user's strength by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerBeltOfStrength, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBeltOfStrength.asset");
         AssetDatabase.SaveAssets();

         // Boots of Speed
         StatEnhancerItem statEnhancerBootsOfSpeed = new StatEnhancerItem
         {
             itemName = "Boots of Speed",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 15,
             itemClass = StatEnhancerItem.ItemClass.Mage, // Speed often associated with agility and magic classes
             uniqueItemID = 12355,
             description = "Boots imbued with speed, enhancing the user's speed by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerBootsOfSpeed, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBootsOfSpeed.asset");
         AssetDatabase.SaveAssets();

         // Amulet of Charisma (Renamed to Amulet of Health)
         StatEnhancerItem statEnhancerAmuletOfCharisma = new StatEnhancerItem
         {
             itemName = "Amulet of Health",
             itemIcon = sprite,
             healthBoost = 15,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             itemClass = StatEnhancerItem.ItemClass.Healer, // Health boost aligns with Healer class
             uniqueItemID = 12356,
             description = "An amulet that boosts the user's health by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerAmuletOfCharisma, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmuletOfCharisma.asset");
         AssetDatabase.SaveAssets();

         // Shield of Protection
         StatEnhancerItem statEnhancerShieldOfProtection = new StatEnhancerItem
         {
             itemName = "Shield of Protection",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 0,
             defensePowerBoost = 15,
             speedBoost = 0,
             uniqueItemID = 12357,
             description = "A shield imbued with divine energy, enhancing the user's health by 20% and defense power by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerShieldOfProtection, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShieldOfProtection.asset");
         AssetDatabase.SaveAssets();

         // Amulet of Wisdom
         StatEnhancerItem statEnhancerAmuletOfWisdom = new StatEnhancerItem
         {
             itemName = "Amulet of Wisdom",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,  // Converting wisdom enhancement to strength
             defensePowerBoost = 0,
             speedBoost = 5,  // Adding a speed enhancement for added value
             uniqueItemID = 12358,
             description = "An amulet imbued with the power of strength, boosting the user's strength by 15% and speed by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerAmuletOfWisdom, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmuletOfWisdom.asset");
         AssetDatabase.SaveAssets();

         // Elven Boots
         StatEnhancerItem statEnhancerElvenBoots = new StatEnhancerItem
         {
             itemName = "Elven Boots",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 15,  // Already properly set to enhance speed
             uniqueItemID = 12359,
             description = "Boots crafted by skilled elven artisans, boosting the user's speed by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerElvenBoots, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerElvenBoots.asset");
         AssetDatabase.SaveAssets();

         // Ring of Charisma
         StatEnhancerItem statEnhancerRingOfCharisma = new StatEnhancerItem
         {
             itemName = "Ring of Charisma",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 15,  // Converting charisma boost to health
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12360,
             description = "A ring that boosts the user's health by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerRingOfCharisma, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRingOfCharisma.asset");
         AssetDatabase.SaveAssets();

         // Gauntlets of Power
         StatEnhancerItem statEnhancerGauntletsOfPower = new StatEnhancerItem
         {
             itemName = "Gauntlets of Power",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Focused on strength and defense enhancement
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 20, // Properly enhancing strength by 20%
             defensePowerBoost = 5, // Properly enhancing defense by 5%
             speedBoost = 0,
             uniqueItemID = 12361,
             description = "Gauntlets imbued with primal energy, boosting the user's strength by 20% and defense power by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerGauntletsOfPower, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGauntletsOfPower.asset");
         AssetDatabase.SaveAssets();

         // Divine Shield
         StatEnhancerItem statEnhancerDivineShield = new StatEnhancerItem
         {
             itemName = "Divine Shield",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Suitable for defense boost
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 15, // Properly enhancing defense by 15%
             speedBoost = 0,
             uniqueItemID = 12362,
             description = "A shield imbued with divine energy, boosting the user's defense power by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineShield, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineShield.asset");
         AssetDatabase.SaveAssets();

         // Healing Potion
         StatEnhancerItem statEnhancerHealingPotion = new StatEnhancerItem
         {
             itemName = "Healing Potion",
             itemClass = StatEnhancerItem.ItemClass.Healer, // Health restoration fits the Healer class
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 50, // Restoring 50% health
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12361,
             description = "A potion that restores 50% of health when consumed."
         };
         AssetDatabase.CreateAsset(statEnhancerHealingPotion, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHealingPotion.asset");
         AssetDatabase.SaveAssets();

         // Holy Water
         StatEnhancerItem statEnhancerHolyWater = new StatEnhancerItem
         {
             itemName = "Holy Water",
             itemClass = StatEnhancerItem.ItemClass.Healer, // Aligns with Healer class for thematic purposes
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12362,
             description = "A vial of holy water, typically used for ceremonial purposes,  providing Health boost by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerHolyWater, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHolyWater.asset");
         AssetDatabase.SaveAssets();

         // Divine Hammer
         StatEnhancerItem statEnhancerDivineHammer = new StatEnhancerItem
         {
             itemName = "Divine Hammer",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Assigning to Warrior class appropriate for strength enhancement
             itemType = "Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,  // Enhancing strength
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12363,
             description = "A hammer imbued with divine energy, increasing the user's strength by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineHammer, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineHammer.asset");
         AssetDatabase.SaveAssets();

         // Divine Sword
         StatEnhancerItem statEnhancerDivineSword = new StatEnhancerItem
         {
             itemName = "Divine Sword",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Strength enhancement suitable for Warrior class
             itemType = "Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,  // Enhancing strength
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12364,
             description = "A sword imbued with divine energy, increasing the user's strength by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineSword, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineSword.asset");
         AssetDatabase.SaveAssets();

         // Divine Helm
         StatEnhancerItem statEnhancerDivineHelm = new StatEnhancerItem
         {
             itemName = "Divine Helm",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Defense power enhancement suitable for Warrior class
             itemType = "Armor",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 5,  // Enhancing defense
             speedBoost = 0,
             uniqueItemID = 12366,
             description = "A helm imbued with divine energy, increasing the user's defense power by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineHelm, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineHelm.asset");
         AssetDatabase.SaveAssets();

         // Divine Armor
         StatEnhancerItem statEnhancerDivineArmor = new StatEnhancerItem
         {
             itemName = "Divine Armor",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Significant defense boost suitable for Warrior class
             itemType = "Armor",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 15,  // Enhancing defense
             speedBoost = 0,
             uniqueItemID = 12367,
             description = "Armor imbued with divine energy, increasing the user's defense power by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineArmor, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineArmor.asset");
         AssetDatabase.SaveAssets();

         // Divine Axe
         StatEnhancerItem statEnhancerDivineAxe = new StatEnhancerItem
         {
             itemName = "Divine Axe",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Paladin class, treated under Warrior for the context of melee strength enhancement
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10, // Properly enhancing strength
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12368,
             description = "An axe imbued with divine energy, boosting the user's strength by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineAxe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineAxe.asset");
         AssetDatabase.SaveAssets();

         // Divine Mace
         StatEnhancerItem statEnhancerDivineMace = new StatEnhancerItem
         {
             itemName = "Divine Mace",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Paladin class, treated under Warrior for simplicity and alignment with strength enhancement
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 8, // Enhancing strength
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12369,
             description = "A mace imbued with divine energy, increasing the user's strength by 8%."
         };
         AssetDatabase.CreateAsset(statEnhancerDivineMace, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineMace.asset");
         AssetDatabase.SaveAssets();

         // Spear of Truth
         StatEnhancerItem statEnhancerSpear = new StatEnhancerItem
         {
             itemName = "Spear of Truth",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Suitably a Warrior class item for strength and speed enhancement
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10, // Enhancing strength
             defensePowerBoost = 0,
             speedBoost = 5, // Enhancing speed
             uniqueItemID = 12371,
             description = "A spear imbued with the power of truth, boosting the user's strength by 10% and speed by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerSpear, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSpear.asset");
         AssetDatabase.SaveAssets();
         // Trident of the Seas
         StatEnhancerItem statEnhancerTrident = new StatEnhancerItem
         {
             itemName = "Trident of the Seas",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Maintaining Warrior for melee weapon focused on strength and speed
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 8,
             defensePowerBoost = 0,
             speedBoost = 4,
             uniqueItemID = 12372,
             description = "A trident imbued with the power of the seas, boosting the user's strength by 8% and speed by 4%."
         };
         AssetDatabase.CreateAsset(statEnhancerTrident, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTrident.asset");
         AssetDatabase.SaveAssets();

         // Pike of Lightning
         StatEnhancerItem statEnhancerPike = new StatEnhancerItem
         {
             itemName = "Pike of Lightning",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Warrior class due to focus on strength and speed
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 12,
             defensePowerBoost = 0,
             speedBoost = 6,
             uniqueItemID = 12373,
             description = "A pike imbued with the power of lightning, increasing the user's strength by 12% and speed by 6%."
         };
         AssetDatabase.CreateAsset(statEnhancerPike, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPike.asset");
         AssetDatabase.SaveAssets();

         // Halberd of Flame
         StatEnhancerItem statEnhancerHalberd = new StatEnhancerItem
         {
             itemName = "Halberd of Flame",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Suitable for a weapon enhancing strength and speed
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,
             defensePowerBoost = 0,
             speedBoost = 7,
             uniqueItemID = 12374,
             description = "A halberd imbued with the power of flame, boosting the user's strength by 15% and speed by 7%."
         };
         AssetDatabase.CreateAsset(statEnhancerHalberd, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHalberd.asset");
         AssetDatabase.SaveAssets();

         // Glaive of Ice
         StatEnhancerItem statEnhancerGlaive = new StatEnhancerItem
         {
             itemName = "Glaive of Ice",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Strength and speed enhancements fit the Warrior class
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 12,
             defensePowerBoost = 0,
             speedBoost = 6,
             uniqueItemID = 12375,
             description = "A glaive imbued with the power of ice, increasing the user's strength by 12% and speed by 6%."
         };
         AssetDatabase.CreateAsset(statEnhancerGlaive, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGlaive.asset");
         AssetDatabase.SaveAssets();

         // Naginata of Wind
         StatEnhancerItem statEnhancerNaginata = new StatEnhancerItem
         {
             itemName = "Naginata of Wind",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Emphasizing strength and speed enhancement
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12376,
             description = "A naginata imbued with the power of wind, boosting the user's strength by 10% and speed by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerNaginata, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerNaginata.asset");
         AssetDatabase.SaveAssets();



         // Fiery Javelin
         StatEnhancerItem statEnhancerJavelin = new StatEnhancerItem
         {
             itemName = "Fiery Javelin",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Maintaining Warrior for a weapon focused on strength and speed
             itemType = "Ranged Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,  // Adjusted to 10% enhancement
             defensePowerBoost = 0,
             speedBoost = 10,  // Adjusted to 10% enhancement, aligning with the min requirement
             uniqueItemID = 12379,
             description = "A javelin imbued with the power of fire, boosting the user's strength and speed by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerJavelin, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerJavelin.asset");
         AssetDatabase.SaveAssets();

         // Divine Lance
         StatEnhancerItem statEnhancerLance = new StatEnhancerItem
         {
             itemName = "Divine Lance",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Suitable for a weapon enhancing strength and speed
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,  // Adjusted to 15% enhancement
             defensePowerBoost = 0,
             speedBoost = 10,  // Adjusted to 10% enhancement
             uniqueItemID = 12380,
             description = "A lance imbued with the power of divinity, increasing the user's strength by 15% and speed by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerLance, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerLance.asset");
         AssetDatabase.SaveAssets();

         // Grim Reaper's Scythe
         StatEnhancerItem statEnhancerScythe = new StatEnhancerItem
         {
             itemName = "Grim Reaper's Scythe",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Melee Weapon",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 15,  // Adjusted to 15% enhancement
             defensePowerBoost = 0,
             speedBoost = 15,  // Adjusted to 15% enhancement
             uniqueItemID = 12381,
             description = "The legendary scythe of the Grim Reaper, boosting the user's strength and speed by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerScythe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScythe.asset");
         AssetDatabase.SaveAssets();

         // Quiver of Speed
         StatEnhancerItem statEnhancerQuiver = new StatEnhancerItem
         {
             itemName = "Quiver of Speed",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Assigning to Warrior for emphasis on physical enhancement, though Archer was used previously, which does not match the allowed classes.
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 15,  // Enhancing speed to fit within the allowed attributes, adjusted to 15% for greater emphasis
             uniqueItemID = 12835,
             description = "A magical quiver that boosts the user's speed by 15%, enhancing agility and reaction time."
         };
         AssetDatabase.CreateAsset(statEnhancerQuiver, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerQuiver.asset");
         AssetDatabase.SaveAssets();

         // Venomous Bolts
         StatEnhancerItem statEnhancerBolts = new StatEnhancerItem
         {
             itemName = "Venomous Bolts",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // While the name suggests an Archer's item, the compliance requires Warrior class assignment for physical combat enhancement.
             itemType = "Ammunition",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10,  // Adding speed boost to comply with the enhancement rule.
             uniqueItemID = 12836,
             specialPowers = "venom (ability to poison enemies with each shot)",
             description = "A set of bolts that boosts speed by 10% and is coated in a deadly venom, which poisons enemies upon contact."
         };
         AssetDatabase.CreateAsset(statEnhancerBolts, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts.asset");
         AssetDatabase.SaveAssets();


         // Precision Scope
         StatEnhancerItem statEnhancerScope = new StatEnhancerItem
         {
             itemName = "Precision Scope",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Adjusted to Warrior to comply with one of the three approved classes
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 20,  // Adjusting to enhance speed by 20% to comply with the allowed attributes
             uniqueItemID = 12837,
             description = "A high-tech scope that increases the user's speed by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerScope, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScope.asset");
         AssetDatabase.SaveAssets();

         // Explosive Bolts
         StatEnhancerItem statEnhancerBolts2 = new StatEnhancerItem
         {
             itemName = "Explosive Bolts",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Assigning to Warrior for compliance; Archer is not one of the approved classes
             itemType = "Ammunition",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10,  // Enhancing speed to comply with allowed attributes
             uniqueItemID = 12838,
             specialPowers = "explosion (ability to cause an explosion on impact)",
             description = "A set of bolts rigged to explode on impact, enhancing speed by 10% and providing explosive capabilities."
         };
         AssetDatabase.CreateAsset(statEnhancerBolts2, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts2.asset");
         AssetDatabase.SaveAssets();

         // Incendiary Bolts
         StatEnhancerItem statEnhancerBolts3 = new StatEnhancerItem
         {
             itemName = "Incendiary Bolts",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Adjusted to Warrior
             itemType = "Ammunition",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10,  // Enhancing speed
             uniqueItemID = 12839,
             specialPowers = "fire (ability to ignite enemies with each shot)",
             description = "A set of bolts that enhance speed by 10% and can ignite enemies, causing ongoing fire damage."
         };
         AssetDatabase.CreateAsset(statEnhancerBolts3, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts3.asset");
         AssetDatabase.SaveAssets();

         // Butterfly Knife
         StatEnhancerItem statEnhancerKnife = new StatEnhancerItem
         {
             itemName = "Butterfly Knife",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Chef is not an approved class, changed to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 20,  // Enhancing speed
             uniqueItemID = 12840,
             description = "A sleek and deadly butterfly knife that increases the user's speed by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerKnife, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerKnife.asset");
         AssetDatabase.SaveAssets();

         // Magical Cooking Ingredients
         StatEnhancerItem statEnhancerCookingIngredients = new StatEnhancerItem
         {
             itemName = "Magical Cooking Ingredients",
             itemClass = StatEnhancerItem.ItemClass.Healer,  // Adjusted to Healer to comply with one of the three classes and suit its restorative properties
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 20,  // Enhancing health
             uniqueItemID = 12841,
             specialPowers = "restoration (ability to restore health points to the user and allies)",
             description = "A rare and exotic set of cooking ingredients that boosts health by 20%, allowing the user to restore health points to themselves and their allies."
         };
         AssetDatabase.CreateAsset(statEnhancerCookingIngredients, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCookingIngredients.asset");
         AssetDatabase.SaveAssets();

         // Forbidden Cookbook
         StatEnhancerItem statEnhancerCookbook = new StatEnhancerItem
         {
             itemName = "Forbidden Cookbook",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Correcting class to Mage for knowledge/intelligence focus
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 20, // Enhancing intelligence equivalent as strength for game mechanics
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12842,
             specialPowers = "knowledge (ability to learn new recipes and cooking techniques)",
             description = "An ancient and forbidden cookbook filled with secret recipes that increase the user's cognitive capabilities by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerCookbook, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCookbook.asset");
         AssetDatabase.SaveAssets();

         // Magical Spices
         StatEnhancerItem statEnhancerSpices = new StatEnhancerItem
         {
             itemName = "Magical Spices",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Spices with magical properties, aligned as Mage for enhancing culinary magic
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10, // Enhancing culinary strength
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12843,
             specialPowers = "enhancement (ability to enhance the flavor and nutritional value of food)",
             description = "A rare blend of spices that boosts the culinary strength of dishes by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerSpices, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSpices.asset");
         AssetDatabase.SaveAssets();

         // Magical Herbs
         StatEnhancerItem statEnhancerHerbs = new StatEnhancerItem
         {
             itemName = "Magical Herbs",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Herbs align with Mage due to their medicinal and magical properties
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 10, // Enhancing health through medicinal properties
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12844,
             specialPowers = "restoration (ability to restore health points to the user and allies)",
             description = "Herbs that increase health restoration capabilities by 10%, imbued with magical properties."
         };
         AssetDatabase.CreateAsset(statEnhancerHerbs, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHerbs.asset");
         AssetDatabase.SaveAssets();

         // Magical Sauces
         StatEnhancerItem statEnhancerSauces = new StatEnhancerItem
         {
             itemName = "Magical Sauces",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Aligning sauces with Mage for their enchanting flavor enhancement
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10, // Enhancing culinary speed and efficiency
             uniqueItemID = 12845,
             specialPowers = "influence (ability to increase the charisma and charm of the user)",
             description = "Enchanting sauces that boost preparation speed by 10%, enhancing charisma in culinary presentations."
         };
         AssetDatabase.CreateAsset(statEnhancerSauces, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSauces.asset");
         AssetDatabase.SaveAssets();

         // Magical Meat
         StatEnhancerItem statEnhancerMeat = new StatEnhancerItem
         {
             itemName = "Magical Meat",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Assigning magical properties to meat, class aligned as Mage
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 10,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12846,
             specialPowers = "fortification (ability to increase the health and strength of the user)",
             description = "Exotic meat that fortifies the body, increasing health by 20% and physical strength by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerMeat, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerMeat.asset");
         AssetDatabase.SaveAssets();

         // Magical Fish
         StatEnhancerItem statEnhancerFish = new StatEnhancerItem
         {
             itemName = "Magical Fish",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Fish with enhancing properties for agility, aligned as Mage for their subtle magical enhancements
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 15, // Enhancing speed through consumption
             uniqueItemID = 12847,
             specialPowers = "agility (ability to increase the dexterity and speed of the user)",
             description = "Enchanted fish that enhances speed by 15%, promoting agility and quicker movements."
         };
         AssetDatabase.CreateAsset(statEnhancerFish, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFish.asset");
         AssetDatabase.SaveAssets();

         // Magical Poultry
         StatEnhancerItem statEnhancerPoultry = new StatEnhancerItem
         {
             itemName = "Magical Poultry",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Poultry with intelligence-boosting properties, suitable for Mage
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             intelligenceBoost = 20, // Enhancing intelligence by 20%
             uniqueItemID = 12848,
             specialPowers = "enlightenment (ability to increase the intelligence of the user)",
             description = "Poultry that enlightens the mind, increasing intelligence by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerPoultry, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPoultry.asset");
         AssetDatabase.SaveAssets();
         // Frenzy Potion
         StatEnhancerItem statEnhancerFrenzyPotion = new StatEnhancerItem
         {
             itemName = "Frenzy Potion",
             itemClass = StatEnhancerItem.ItemClass.Warrior,  // Assuming Warrior includes Berserker-like qualities
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 20,  // Enhancing strength by 20%
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12353,
             description = "A potion that drives the user into a frenzy, boosting their strength by 20% for a limited time."
         };
         AssetDatabase.CreateAsset(statEnhancerFrenzyPotion, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFrenzyPotion.asset");
         AssetDatabase.SaveAssets();

         // Bloodthirsty Axe
         StatEnhancerItem statEnhancerBloodThirstyAxe = new StatEnhancerItem
         {
             itemName = "Bloodthirsty Axe",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 20,  // Enhancing strength by 20%
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12354,
             description = "A powerful and deadly axe that boosts the user's strength by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerBloodThirstyAxe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBloodThirstyAxe.asset");
         AssetDatabase.SaveAssets();

         // Frenzy Axe
         StatEnhancerItem statEnhancerAxe = new StatEnhancerItem
         {
             itemName = "Frenzy Axe",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 15,
             strengthBoost = 25,  // Enhancing strength by 25%
             defensePowerBoost = 5,  // Enhancing defense power by 5%
             speedBoost = 5,  // Enhancing speed by 5%
             uniqueItemID = 12355,  // Ensure unique ID is correctly assigned; might be a typo since it's same as the axe above
             description = "An axe that fuels the user's inner fury, boosting health by 15 points, strength by 25 points, defense by 5 points, and speed by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerAxe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAxe.asset");
         AssetDatabase.SaveAssets();

         // Wrath Hammer
         StatEnhancerItem statEnhancerHammer = new StatEnhancerItem
         {
             itemName = "Wrath Hammer",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 30,  // Enhancing strength by 30%
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12356,  // Corrected to a unique ID for this item
             description = "A hammer imbued with the power of rage, boosting the user's health by 10 points and strength by 30 points."
         };
         AssetDatabase.CreateAsset(statEnhancerHammer, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHammer.asset");
         AssetDatabase.SaveAssets();


         // Frostfire Axe
         StatEnhancerItem berserkerAxe = new StatEnhancerItem
         {
             itemName = "Frostfire Axe",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted from Berserker to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 20,
             defensePowerBoost = 0,
             speedBoost = 10,
             uniqueItemID = 12356,
             description = "A powerful axe imbued with the elements of frost and fire, boosting the user's strength by 20% and speed by 10%."
         };
         AssetDatabase.CreateAsset(berserkerAxe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/berserkerAxe.asset");
         AssetDatabase.SaveAssets();

         // Venomous Dagger
         StatEnhancerItem statEnhancerDagger = new StatEnhancerItem
         {
             itemName = "Venomous Dagger",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted from Thief to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 5,
             defensePowerBoost = 0,
             speedBoost = 10,
             uniqueItemID = 12353,
             description = "A wickedly sharp dagger that enhances the user's strength by 5% and speed by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerDagger, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDagger.asset");
         AssetDatabase.SaveAssets();

         // Master Thief's Throwing Knives
         StatEnhancerItem statEnhancerThrowingKnives = new StatEnhancerItem
         {
             itemName = "Master Thief's Throwing Knives",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted from Thief to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10,
             uniqueItemID = 12354,
             description = "A set of finely crafted throwing knives that enhance the user's speed by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerThrowingKnives, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerThrowingKnives.asset");
         AssetDatabase.SaveAssets();

         // Master Lockpick Set
         StatEnhancerItem lockpickSet = new StatEnhancerItem
         {
             itemName = "Master Lockpick Set",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted from Thief to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12345,
             description = "A set of expertly crafted lockpicks that enhance the user's speed by 5%."
         };
         AssetDatabase.CreateAsset(lockpickSet, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/lockpickSet.asset");
         AssetDatabase.SaveAssets();

         // Shadow Cloak
         StatEnhancerItem shadowCloak = new StatEnhancerItem
         {
             itemName = "Shadow Cloak",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 5,
             speedBoost = 5,
             uniqueItemID = 12346,
             description = "A cloak made of shadow-infused fabric that increases the user's defense power by 5 points and speed by 5 points."
         };
         AssetDatabase.CreateAsset(shadowCloak, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/shadowCloak.asset");
         AssetDatabase.SaveAssets();

         // Thieves' Tools
         StatEnhancerItem thievesTools = new StatEnhancerItem
         {
             itemName = "Thieves' Tools",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Adjusted to Warrior
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12347,
             description = "A set of specialized tools used by thieves, enhancing the user's speed by 5 points."
         };
         AssetDatabase.CreateAsset(thievesTools, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/thievesTools.asset");
         AssetDatabase.SaveAssets();

         // Demonic Orb
         StatEnhancerItem statEnhancerOrb = new StatEnhancerItem
         {
             itemName = "Demonic Orb",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Adjusted to Mage
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12353,
             description = "A dark and mysterious orb imbued with demonic energy, increasing the user's speed by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerOrb, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerOrb.asset");
         AssetDatabase.SaveAssets();

         // Demonic Contract
         StatEnhancerItem statEnhancerDemonicContract = new StatEnhancerItem
         {
             itemName = "Demonic Contract",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Adjusted to Mage
             itemType = "Special Item",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12354,
             description = "A cursed document containing a pact with a powerful demon, granting access to forbidden knowledge and dark magic."
         };
         AssetDatabase.CreateAsset(statEnhancerDemonicContract, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicContract.asset");
         AssetDatabase.SaveAssets();

         // Demonic Amulet
         StatEnhancerItem statEnhancerDemonicAmulet = new StatEnhancerItem
         {
             itemName = "Demonic Amulet",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Adjusted to Mage
             itemType = "Defense",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 10,
             speedBoost = 0,
             uniqueItemID = 12355,
             description = "A wickedly ornate amulet imbued with demonic energy, enhancing the user's defense power by 10 points."
         };
         AssetDatabase.CreateAsset(statEnhancerDemonicAmulet, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicAmulet.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerDemonicTome = new StatEnhancerItem
         {
             itemName = "Demonic Tome",
             itemClass = StatEnhancerItem.ItemClass.Mage, // Changed to Mage class
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 10, // Enhancing healthBoost
             strengthBoost = 0,
             defensePowerBoost = 5, // Enhancing defensePowerBoost
             speedBoost = 0,
             uniqueItemID = 12356,
             description = "A dense and ancient tome filled with forbidden knowledge and dark magic spells, allowing the user to tap into the power of the abyss. Use with caution."
         };
         AssetDatabase.CreateAsset(statEnhancerDemonicTome, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicTome.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerDemonicFamiliar = new StatEnhancerItem
         {
             itemName = "Demonic Familiar",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Changed to Warrior class
             itemType = "Summon",
             itemIcon = sprite,
             healthBoost = 20, // Enhancing healthBoost
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 10, // Enhancing speedBoost
             uniqueItemID = 12357,
             description = "A small and mischievous demon bound to the user's will, aiding them in combat and serving as a source of dark magic. Be warned, these creatures are not to be trusted."
         };
         AssetDatabase.CreateAsset(statEnhancerDemonicFamiliar, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicFamiliar.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerInfernalChain = new StatEnhancerItem
         {
             itemName = "Infernal Chain",
             itemClass = StatEnhancerItem.ItemClass.Warrior, // Changed to Warlock class
             itemType = "Equipment",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12358,
             description = "A cursed and smoldering chain imbued with the power of the hellfire, increasing the user's magic power by 10 points, critical hit chance by 5%, and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerInfernalChain, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerInfernalChain.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerDemonHeart = new StatEnhancerItem
         {
             itemName = "Demon Heart",
             itemClass = StatEnhancerItem.ItemClass.Healer, // Changed to Healer class
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 50,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12359,
             description = "A pulsating and corrupted heart ripped from a demon's chest, offering a temporary boost in health to the user at the cost of their soul."
         };
         AssetDatabase.CreateAsset(statEnhancerDemonHeart, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonHeart.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerEagleEyeBow = new StatEnhancerItem
         {
             itemName = "Eagle Eye Bow",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Equipment",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12360,
             description = "A sleek and powerful bow imbued with the keen eyesight of an eagle, increasing the user's dexterity by 5 points, speed by 5 points, critical hit chance by 5%, critical hit damage by 5%, and accuracy by 10 points."
         };
         AssetDatabase.CreateAsset(statEnhancerEagleEyeBow, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerEagleEyeBow.asset");
         AssetDatabase.SaveAssets();
         StatEnhancerItem statEnhancerPhoenixFeatherArrows = new StatEnhancerItem
         {
             itemName = "Phoenix Feather Arrows",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 0,
             defensePowerBoost = 15,
             speedBoost = 10,
             uniqueItemID = 12361,
             description = "Arrows imbued with the fiery essence of a phoenix, increasing the user's critical hit chance by 10% and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerPhoenixFeatherArrows, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPhoenixFeatherArrows.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerShadowStealthArrows = new StatEnhancerItem
         {
             itemName = "Shadow Stealth Arrows",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 30,
             uniqueItemID = 12362,
             description = "Arrows coated in a special shadow-infused oil, allowing the user to strike with greater stealth and accuracy, increasing accuracy by 10 points."
         };
         AssetDatabase.CreateAsset(statEnhancerShadowStealthArrows, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShadowStealthArrows.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerBow = new StatEnhancerItem
         {
             itemName = "Elven Longbow",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 30,
             strengthBoost = 20,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12353,
             description = "A finely crafted elven longbow, increasing the user's strength by 10 points, dexterity by 15 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 15%, and accuracy by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerBow, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBow.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerFlameWand = new StatEnhancerItem
         {
             itemName = "Flame Wand",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 20,
             speedBoost = 10,
             uniqueItemID = 12354,
             description = "A wand imbued with the power of flames, increasing the user's dexterity by 10 points, speed by 10 points, magic power by 15 points, and critical hit chance and damage by 5% and 20% respectively."
         };
         AssetDatabase.CreateAsset(statEnhancerFlameWand, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFlameWand.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerFireRing = new StatEnhancerItem
         {
             itemName = "Fire Ring",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 30,
             speedBoost = 0,
             uniqueItemID = 12355,
             description = "A ring imbued with the power of flames, increasing the user's intelligence by 15 points, magic power by 20 points, critical hit chance by 10%, and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerFireRing, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFireRing.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerInfernoAmulet = new StatEnhancerItem
         {
             itemName = "Inferno Amulet",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 25,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 30,
             uniqueItemID = 12356,
             description = "An amulet imbued with the power of flames, increasing the user's charisma by 15 points, magic power by 25 points, and critical hit chance and damage by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerInfernoAmulet, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerInfernoAmulet.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerBoots = new StatEnhancerItem
         {
             itemName = "Boots of the Inferno",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 0,
             defensePowerBoost = 10,
             speedBoost = 20,
             uniqueItemID = 12357,
             description = "A pair of boots imbued with the power of the inferno, increasing the user's wisdom by 10 points, charisma by 5 points, and magic power by 15 points."
         };
         AssetDatabase.CreateAsset(statEnhancerBoots, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBoots.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem fireBeads = new StatEnhancerItem
         {
             itemName = "Fire Beads",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             healthBoost = 30,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 30,
             uniqueItemID = 12356,
             description = "Beads imbued with the power of fire, increasing the user's intelligence by 10 points and magic power by 15 points, as well as increasing critical hit chance by 5%."
         };
         AssetDatabase.CreateAsset(fireBeads, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/fireBeads.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem flameBeads = new StatEnhancerItem
         {
             itemName = "Flame Beads",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 30,
             uniqueItemID = 12357,
             description = "Beads imbued with the fierce flames of the phoenix, increasing the user's intelligence by 10 points, dexterity by 5 points, speed by 5 points, and magic power by 15 points, as well as increasing critical hit chance by 5%."
         };
         AssetDatabase.CreateAsset(flameBeads, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/flameBeads.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem infernoBeads = new StatEnhancerItem
         {
             itemName = "Inferno Beads",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 30,
             uniqueItemID = 12358,
             description = "Beads imbued with the intense heat of an inferno, increasing the user's intelligence by 15 points, dexterity by 5 points, speed by 5 points, magic power by 20 points, and critical hit chance by 10%."
         };
         AssetDatabase.CreateAsset(infernoBeads, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/infernoBeads.asset");
         AssetDatabase.SaveAssets();

         //StatEnhancerItem flameBeads = new StatEnhancerItem
         //{
         //    itemName = "Flame Beads",
         //    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
         //    itemType = "Stat Enhancer",
         //    healthBoost = 30,
         //    strengthBoost = 0,
         //    defensePowerBoost = 0,
         //    speedBoost = 30,
         //    uniqueItemID = 12357,
         //    description = "Beads imbued with the fierce flames of the phoenix, increasing the user's intelligence by 10 points, dexterity by 5 points, speed by 5 points, and magic power by 15 points, as well as increasing critical hit chance by 5%."
         //};
         AssetDatabase.CreateAsset(flameBeads, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/flameBeads.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerBroadsword = new StatEnhancerItem
         {
             itemName = "Demon Slayer",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             healthBoost = 30,
             strengthBoost = 30,
             defensePowerBoost = 30,
             speedBoost = 30,
             uniqueItemID = 12353,
             description = "A powerful broadsword imbued with the ability to slay demons, increasing the user's health by 10 points, strength by 10 points, dexterity by 10 points, speed by 10 points, and critical hit damage by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerBroadsword, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBroadsword.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerKatana = new StatEnhancerItem
         {
             itemName = "Kusanagi",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             healthBoost = 0,
             strengthBoost = 30,
             defensePowerBoost = 30,
             speedBoost = 30,
             uniqueItemID = 12354,
             description = "The legendary katana Kusanagi, increasing the user's strength by 10 points, dexterity by 10 points, speed by 10 points, critical hit chance by 10%, and critical hit damage by 15%."
         };
         AssetDatabase.CreateAsset(statEnhancerKatana, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerKatana.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerClaymore = new StatEnhancerItem
         {
             itemName = "Gram",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             healthBoost = 30,
             strengthBoost = 30,
             defensePowerBoost = 30,
             speedBoost = 30,
             uniqueItemID = 12355,
             description = "The massive claymore Gram, increasing the user's health by 10 points, strength by 15 points, dexterity by 5 points, speed by 5 points, and critical hit damage by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerClaymore, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerClaymore.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerRapier = new StatEnhancerItem
         {
             itemName = "Rapier of Finesse",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             healthBoost = 0,
             strengthBoost = 30,
             defensePowerBoost = 30,
             speedBoost = 30,
             uniqueItemID = 12354,
             description = "A slender and elegant rapier, favored by those who rely on speed and precision in combat. Increases the user's strength by 5 points, dexterity by 20 points, speed by 15 points, critical hit chance by 15%, and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerRapier, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRapier.asset");
         AssetDatabase.SaveAssets();






         StatEnhancerItem statEnhancerCutlass = new StatEnhancerItem
         {
             itemName = "Cutthroat's Cutlass",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,
             defensePowerBoost = 5,
             speedBoost = 5,
             uniqueItemID = 4567,
             description = "A sharp and deadly cutlass wielded by ruthless pirates, increasing the user's strength by 10 points, defense power by 5 points, and speed by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerCutlass, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCutlass.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPistol = new StatEnhancerItem
         {
             itemName = "Pirate's Pistol",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             speedBoost = 10,
             uniqueItemID = 7890,
             description = "A trusty pistol favored by pirates, increasing the user's speed by 10 points."
         };
         AssetDatabase.CreateAsset(statEnhancerPistol, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPistol.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerTreasureMap = new StatEnhancerItem
         {
             itemName = "Treasure Map",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Special",
             itemIcon = sprite,
             uniqueItemID = 7891,
             description = "A map leading to a hidden treasure, granting the user a chance to discover valuable loot on their adventures."
         };
         AssetDatabase.CreateAsset(statEnhancerTreasureMap, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTreasureMap.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerParrot = new StatEnhancerItem
         {
             itemName = "Pirate's Parrot",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Special",
             itemIcon = sprite,
             specialPowers = "Sneak Attack",
             description = "A loyal parrot companion that can distract enemies and allow the user to perform surprise attacks."
         };
         AssetDatabase.CreateAsset(statEnhancerParrot, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerParrot.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPirateEyePatch = new StatEnhancerItem
         {
             itemName = "Pirate's Eye Patch",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 10,
             uniqueItemID = 98765,
             description = "A rugged pirate's eye patch that increases the user's strength by 10 points."
         };
         AssetDatabase.CreateAsset(statEnhancerPirateEyePatch, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateEyePatch.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPirateHook = new StatEnhancerItem
         {
             itemName = "Pirate's Hook",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             strengthBoost = 15,
             criticalHitDamageBoost = 20,
             uniqueItemID = 67890,
             description = "A sharp pirate's hook that increases the user's strength by 15 points and critical hit damage by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerPirateHook, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateHook.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPirateParrot = new StatEnhancerItem
         {
             itemName = "Pirate's Parrot",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             charismaBoost = 20,
             accuracyBoost = 10,
             uniqueItemID = 12345,
             description = "A talkative pirate's parrot that increases the user's charisma by 20 points and accuracy by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerPirateParrot, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateParrot.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPoison = new StatEnhancerItem
         {
             itemName = "Poison Flask",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             dexterityBoost = 5,
             criticalHitChanceBoost = 10,
             uniqueItemID = 12354,
             description = "A flask filled with a deadly poison that increases the user's dexterity by 5 points and critical hit chance by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerPoison, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPoison.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerAntidote = new StatEnhancerItem
         {
             itemName = "Antidote Elixir",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             wisdomBoost = 10,
             accuracyBoost = 5,
             uniqueItemID = 12355,
             description = "An elixir that neutralizes any poison in the user's system and increases their wisdom by 10 points and accuracy by 5."
         };
         AssetDatabase.CreateAsset(statEnhancerAntidote, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAntidote.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPotion2 = new StatEnhancerItem
         {
             itemName = "Potion of Giant Strength",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             strengthBoost = 20,
             uniqueItemID = 12354,
             description = "A potion that grants the user an additional 20 points of strength."
         };
         AssetDatabase.CreateAsset(statEnhancerPotion2, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion2.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerPotion3 = new StatEnhancerItem
         {
             itemName = "Potion of Swiftness",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             dexterityBoost = 20,
             speedBoost = 20,
             uniqueItemID = 12355,
             description = "A potion that grants the user an additional 20 points of dexterity and speed."
         };
         AssetDatabase.CreateAsset(statEnhancerPotion3, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion3.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerElixir = new StatEnhancerItem
         {
             itemName = "Elixir of Life",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 50,
             strengthBoost = 5,
             dexterityBoost = 5,
             intelligenceBoost = 10,
             wisdomBoost = 10,
             charismaBoost = 5,
             defensePowerBoost = 5,
             speedBoost = 5,
             magicPowerBoost = 10,
             criticalHitChanceBoost = 5,
             criticalHitDamageBoost = 10,
             accuracyBoost = 5,
             uniqueItemID = 98765,
             description = "A rare and powerful elixir that increases the user's health by 50 points, intelligence and wisdom by 10 points, and all other stats by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerElixir.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerWand = new StatEnhancerItem
         {
             itemName = "Dragon's Claw Wand",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             intelligenceBoost = 15,
             wisdomBoost = 10,
             charismaBoost = 5,
             magicPowerBoost = 10,
             criticalHitChanceBoost = 5,
             criticalHitDamageBoost = 20,
             uniqueItemID = 12353,
             description = "A powerful wand imbued with the magic of a dragon's claw, increasing the user's intelligence by 15 points, wisdom by 10 points, charisma by 5 points, magic power by 10 points, critical hit chance by 5%, and critical hit damage by 20%."
         };
         AssetDatabase.CreateAsset(statEnhancerWand, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerWand.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerRobe = new StatEnhancerItem
         {
             itemName = "Sage's Robe",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             intelligenceBoost = 10,
             wisdomBoost = 15,
             charismaBoost = 5,
             defensePowerBoost = 5,
             magicPowerBoost = 10,
             accuracyBoost = 5,
             uniqueItemID = 12354,
             description = "A finely crafted robe worn by wise sages, increasing the user's intelligence by 10 points, wisdom by 15 points, charisma by 5 points, defense power by 5 points, magic power by 10 points, and accuracy by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerRobe, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRobe.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerBook = new StatEnhancerItem
         {
             itemName = "Book of Shadows",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             intelligenceBoost = 10,
             wisdomBoost = 10,
             charismaBoost = 10,
             magicPowerBoost = 20,
             criticalHitChanceBoost = 5,
             criticalHitDamageBoost = 5,
             accuracyBoost = 5,
             uniqueItemID = 12355,
             description = "An ancient tome filled with powerful spells and incantations, increasing the user's intelligence by 10 points, wisdom by 10 points, charisma by 10 points, magic power by 20 points, critical hit chance by 5%, and critical hit damage by 5%."
         };
         AssetDatabase.CreateAsset(statEnhancerBook, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBook.asset");
         AssetDatabase.SaveAssets();


         //// Healer Items
         //StatEnhancerItem statEnhancerPoison = new StatEnhancerItem
         //{
         //    itemName = "Poison Flask",
         //    itemClass = StatEnhancerItem.ItemClass.Healer,
         //    itemType = "Stat Enhancer",
         //    itemIcon = sprite,
         //    healthBoost = 0,
         //    strengthBoost = 0,
         //    defensePowerBoost = 0,
         //    speedBoost = 0,
         //    uniqueItemID = 12354,
         //    description = "A flask filled with a deadly poison that increases the user's dexterity by 5 points and critical hit chance by 10%."
         //};
         //AssetDatabase.CreateAsset(statEnhancerPoison, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPoison.asset");
         //AssetDatabase.SaveAssets();

         //StatEnhancerItem statEnhancerAntidote = new StatEnhancerItem
         //{
         //    itemName = "Antidote Elixir",
         //    itemClass = StatEnhancerItem.ItemClass.Healer,
         //    itemType = "Stat Enhancer",
         //    itemIcon = sprite,
         //    healthBoost = 0,
         //    strengthBoost = 0,
         //    defensePowerBoost = 0,
         //    speedBoost = 0,
         //    uniqueItemID = 12355,
         //    description = "An elixir that neutralizes any poison in the user's system and increases their wisdom by 10 points and accuracy by 5."
         //};
         //AssetDatabase.CreateAsset(statEnhancerAntidote, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAntidote.asset");
         //AssetDatabase.SaveAssets();

         //StatEnhancerItem statEnhancerPotion2 = new StatEnhancerItem
         //{
         //    itemName = "Potion of Giant Strength",
         //    itemClass = StatEnhancerItem.ItemClass.Healer,
         //    itemType = "Stat Enhancer",
         //    itemIcon = sprite,
         //    healthBoost = 0,
         //    strengthBoost = 20,
         //    defensePowerBoost = 0,
         //    speedBoost = 0,
         //    uniqueItemID = 12354,
         //    description = "A potion that grants the user an additional 20 points of strength."
         //};
         //AssetDatabase.CreateAsset(statEnhancerPotion2, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion2.asset");
         //AssetDatabase.SaveAssets();

         //StatEnhancerItem statEnhancerPotion3 = new StatEnhancerItem
         //{
         //    itemName = "Potion of Swiftness",
         //    itemClass = StatEnhancerItem.ItemClass.Healer,
         //    itemType = "Stat Enhancer",
         //    itemIcon = sprite,
         //    healthBoost = 0,
         //    strengthBoost = 0,
         //    defensePowerBoost = 0,
         //    speedBoost = 20,
         //    uniqueItemID = 12355,
         //    description = "A potion that grants the user an additional 20 points of dexterity and speed."
         //};
         //AssetDatabase.CreateAsset(statEnhancerPotion3, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion3.asset");
         //AssetDatabase.SaveAssets();

         //StatEnhancerItem statEnhancerElixir = new StatEnhancerItem
         //{
         //    itemName = "Elixir of Life",
         //    itemClass = StatEnhancerItem.ItemClass.Healer,
         //    itemType = "Stat Enhancer",
         //    itemIcon = sprite,
         //    healthBoost = 50,
         //    strengthBoost = 5,
         //    defensePowerBoost = 5,
         //    speedBoost = 5,
         //    uniqueItemID = 98765,
         //    description = "A rare and powerful elixir that increases the user's health by 50 points and all other stats by 5 points."
         //};
         AssetDatabase.CreateAsset(statEnhancerElixir, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerElixir.asset");
         AssetDatabase.SaveAssets();

         // Mage Items
         StatEnhancerItem statEnhancerScroll = new StatEnhancerItem
         {
             itemName = "Enchantment Scroll",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12355,
             description = "A rare and ancient scroll containing powerful enchantments, increasing the user's intelligence by 25 points, wisdom by 20 points, and magic power by 30 points."
         };
         AssetDatabase.CreateAsset(statEnhancerScroll, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScroll.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerWand1 = new StatEnhancerItem
         {
             itemName = "Voldemort's Wand",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 98765,
             description = "The infamous wand of the dark wizard Voldemort, increasing the user's intelligence by 15 points, wisdom by 10 points, and magic power by 15 points."
         };
         AssetDatabase.CreateAsset(statEnhancerWand1, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerWand1.asset");
         AssetDatabase.SaveAssets();

         // Warrior Items
         StatEnhancerItem statEnhancerGun = new StatEnhancerItem
         {
             itemName = "Six-Shooter",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             uniqueItemID = 12353,
             description = "A trusty six-shooter, increasing the user's dexterity by 10 points and speed by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerGun, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGun.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem statEnhancerRope = new StatEnhancerItem
         {
             itemName = "Lasso",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 5,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12354,
             description = "A trusty lasso, increasing the user's strength by 5 points and speed by 5 points."
         };
         AssetDatabase.CreateAsset(statEnhancerRope, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRope.asset");
         AssetDatabase.SaveAssets();





         StatEnhancerItem frostbiteGauntlets = new StatEnhancerItem
         {
             itemName = "Frostbite Gauntlets",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 5,
             defensePowerBoost = 0,
             speedBoost = 10,
             uniqueItemID = 12345,
             description = "These gauntlets imbued with frost magic increase the user's strength by 5 points and speed by 10 points."
         };
         AssetDatabase.CreateAsset(frostbiteGauntlets, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/frostbiteGauntlets.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem icicleScepter = new StatEnhancerItem
         {
             itemName = "Icicle Scepter",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             wisdomBoost = 10,
             charismaBoost = 5,
             defensePowerBoost = 5,
             speedBoost = 5,
             magicPowerBoost = 15,
             uniqueItemID = 12346,
             description = "This scepter imbued with ice magic increases the user's wisdom by 10 points, charisma by 5 points, defense power by 5 points, speed by 5 points, and magic power by 15 points."
         };
         AssetDatabase.CreateAsset(icicleScepter, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/icicleScepter.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem frozenHeartAmulet = new StatEnhancerItem
         {
             itemName = "Frozen Heart Amulet",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             charismaBoost = 10,
             defensePowerBoost = 10,
             uniqueItemID = 12347,
             description = "This amulet imbued with frost magic increases the user's health by 10 points, charisma by 10 points, and defense power by 10 points."
         };
         AssetDatabase.CreateAsset(frozenHeartAmulet, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/frozenHeartAmulet.asset");
         AssetDatabase.SaveAssets();

         // Continue with the rest of the objects...


         StatEnhancerItem statEnhancerTrap = new StatEnhancerItem
         {
             itemName = "Goblin Trap",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 5,
             uniqueItemID = 12355,
             description = "A cunning trap set by a goblin, increasing the user's speed by 5 points and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(statEnhancerTrap, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTrap.asset");
         AssetDatabase.SaveAssets();

         // Define the remaining objects similarly...

         StatEnhancerItem fairyDust = new StatEnhancerItem
         {
             itemName = "Fairy Dust",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 5,
             strengthBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 15,
             magicPowerBoost = 10,
             accuracyBoost = 10,
             uniqueItemID = 45689,
             description = "A vial of sparkling fairy dust, increasing the user's health by 5 points, speed by 15 points, magic power by 10 points, and accuracy by 10%."
         };
         AssetDatabase.CreateAsset(fairyDust, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/fairyDust.asset");
         AssetDatabase.SaveAssets();

         // Define the remaining objects similarly...

         // Remember to create and save assets for each object


         StatEnhancerItem fairyWand = new StatEnhancerItem
         {
             itemName = "Fairy Wand",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             defensePowerBoost = 5,
             speedBoost = 0,
             magicPowerBoost = 15,
             uniqueItemID = 45690,
             description = "A shimmering fairy wand, increasing the user's defense power by 5 points and magic power by 15 points."
         };
         AssetDatabase.CreateAsset(fairyWand, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/fairyWand.asset");
         AssetDatabase.SaveAssets();
         StatEnhancerItem fairyWings = new StatEnhancerItem
         {
             itemName = "Fairy Wings",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 5,
             defensePowerBoost = 10,
             speedBoost = 10,
             magicPowerBoost = 10,
             accuracyBoost = 5,
             uniqueItemID = 45691,
             description = "A pair of delicate fairy wings, increasing the user's health by 10 points, strength by 5 points, defense power by 10 points, speed by 10 points, magic power by 10 points, and accuracy by 5%."
         };
         AssetDatabase.CreateAsset(fairyWings, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/fairyWings.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem plasmaCannon = new StatEnhancerItem
         {
             itemName = "Plasma Cannon",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             dexterityBoost = 15,
             intelligenceBoost = 15,
             speedBoost = 10,
             criticalHitChanceBoost = 10,
             criticalHitDamageBoost = 10,
             accuracyBoost = 15,
             uniqueItemID = 83475,
             description = "A powerful plasma cannon, increasing the user's dexterity by 15 points, intelligence by 15 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 15 points."
         };
         AssetDatabase.CreateAsset(plasmaCannon, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/plasmaCannon.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem powerArmor = new StatEnhancerItem
         {
             itemName = "Power Armor",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 15,
             dexterityBoost = 10,
             defensePowerBoost = 20,
             speedBoost = 5,
             uniqueItemID = 56289,
             description = "A heavily fortified power armor, increasing the user's health by 20 points, strength by 15 points, dexterity by 10 points, defense power by 20 points, and speed by 5 points."
         };
         AssetDatabase.CreateAsset(powerArmor, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/powerArmor.asset");
         AssetDatabase.SaveAssets();

         // Define the remaining objects similarly...

         StatEnhancerItem laserGun = new StatEnhancerItem
         {
             itemName = "Laser Gun",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             strengthBoost = 10,
             dexterityBoost = 10,
             intelligenceBoost = 10,
             speedBoost = 10,
             criticalHitChanceBoost = 10,
             criticalHitDamageBoost = 10,
             accuracyBoost = 10,
             uniqueItemID = 12345,
             description = "A futuristic laser gun, increasing the user's strength by 10 points, dexterity by 10 points, intelligence by 10 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 10 points."
         };
         AssetDatabase.CreateAsset(laserGun, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/laserGun.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem spaceSuit = new StatEnhancerItem
         {
             itemName = "Space Suit",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             intelligenceBoost = 10,
             wisdomBoost = 10,
             defensePowerBoost = 10,
             magicPowerBoost = 10,
             criticalHitChanceBoost = 5,
             uniqueItemID = 54321,
             description = "A high-tech space suit, increasing the user's health by 10 points, intelligence by 10 points, wisdom by 10 points, defense power by 10 points, magic power by 10 points, and critical hit chance by 5%."
         };
         AssetDatabase.CreateAsset(spaceSuit, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/spaceSuit.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem cyberneticEnhancements = new StatEnhancerItem
         {
             itemName = "Cybernetic Enhancements",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 10,
             dexterityBoost = 10,
             intelligenceBoost = 10,
             wisdomBoost = 10,
             speedBoost = 10,
             criticalHitChanceBoost = 10,
             criticalHitDamageBoost = 10,
             accuracyBoost = 10,
             uniqueItemID = 23456,
             description = "Advanced cybernetic enhancements, increasing the user's health by 10 points, strength by 10 points, dexterity by 10 points, intelligence by 10 points, wisdom by 10 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 10 points."
         };
         AssetDatabase.CreateAsset(cyberneticEnhancements, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/cyberneticEnhancements.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem holyWater = new StatEnhancerItem
         {
             itemName = "Holy Water",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 10,
             strengthBoost = 5,
             wisdomBoost = 10,
             charismaBoost = 10,
             defensePowerBoost = 10,
             speedBoost = 5,
             magicPowerBoost = 10,
             criticalHitChanceBoost = 5,
             accuracyBoost = 5,
             uniqueItemID = 45692,
             description = "A vial of holy water, increasing the user's health by 10 points, strength by 5 points, wisdom by 10 points, charisma by 10 points, defense power by 10 points, speed by 5 points, magic power by 10 points, and accuracy by 5%."
         };
         AssetDatabase.CreateAsset(holyWater, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/holyWater.asset");
         AssetDatabase.SaveAssets();

         // Define the remaining objects similarly...

         StatEnhancerItem poisonDartStatEnhancerItem = new StatEnhancerItem
         {
             itemName = "Poison Dart",
             itemClass = StatEnhancerItem.ItemClass.Healer,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 5,
             strengthBoost = 5,
             dexterityBoost = 10,
             intelligenceBoost = 5,
             wisdomBoost = 5,
             charismaBoost = 5,
             defensePowerBoost = 5,
             speedBoost = 10,
             magicPowerBoost = 5,
             criticalHitChanceBoost = 10,
             criticalHitDamageBoost = 5,
             accuracyBoost = 10,
             uniqueItemID = 45693,
             description = "A poison dart, increasing the user's health by 5 points, strength by 5 points, dexterity by 10 points, intelligence by 5 points, wisdom by 5 points, charisma by 5 points, defense power by 5 points, speed by 10 points, magic power by 5 points, critical hit chance by 10%, and critical hit damage by 5%."
         };
         AssetDatabase.CreateAsset(poisonDartStatEnhancerItem, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/poisonDartStatEnhancerItem.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem laserGunStatEnhancerItem = new StatEnhancerItem
         {
             itemName = "Laser Gun",
             itemClass = StatEnhancerItem.ItemClass.Mage,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 5,
             strengthBoost = 5,
             dexterityBoost = 5,
             intelligenceBoost = 10,
             wisdomBoost = 5,
             charismaBoost = 5,
             defensePowerBoost = 5,
             speedBoost = 5,
             magicPowerBoost = 10,
             criticalHitChanceBoost = 5,
             criticalHitDamageBoost = 10,
             accuracyBoost = 10,
             uniqueItemID = 45694,
             description = "A laser gun, increasing the user's health by 5 points, strength by 5 points, dexterity by 5 points, intelligence by 10 points, wisdom by 5 points, charisma by 5 points, defense power by 5 points, speed by 5 points, magic power by 10 points, critical hit chance by 5%, and critical hit damage by 10%."
         };
         AssetDatabase.CreateAsset(laserGunStatEnhancerItem, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/laserGunStatEnhancerItem.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem holyAura = new StatEnhancerItem
         {
             itemName = "Holy Aura",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 20,
             strengthBoost = 10,
             dexterityBoost = 5,
             intelligenceBoost = 5,
             wisdomBoost = 10,
             charismaBoost = 5,
             defensePowerBoost = 20,
             speedBoost = 5,
             magicPowerBoost = 5,
             criticalHitChanceBoost = 5,
             criticalHitDamageBoost = 5,
             accuracyBoost = 5,
             uniqueItemID = 12345,
             description = "A glowing aura of divine energy, increasing the user's health by 20 points, strength by 10 points, dexterity by 5 points, intelligence by 5 points, wisdom by 10 points, charisma by 5 points, defense power by 20 points, speed by 5 points, magic power by 5 points, critical hit chance by 5%, and critical hit damage by 5%."
         };
         AssetDatabase.CreateAsset(holyAura, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/holyAura.asset");
         AssetDatabase.SaveAssets();

         StatEnhancerItem holyShield = new StatEnhancerItem
         {
             itemName = "Holy Shield",
             itemClass = StatEnhancerItem.ItemClass.Warrior,
             itemType = "Stat Enhancer",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             dexterityBoost = 0,
             intelligenceBoost = 0,
             wisdomBoost = 0,
             charismaBoost = 0,
             defensePowerBoost = 30,
             speedBoost = 0,
             magicPowerBoost = 0,
             criticalHitChanceBoost = 0,
             criticalHitDamageBoost = 0,
             accuracyBoost = 0,
             uniqueItemID = 12347,
             description = "A glowing shield imbued with holy magic, increasing the user's defense power by 30 points."
         };
         AssetDatabase.CreateAsset(holyShield, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/holyShield.asset");
         AssetDatabase.SaveAssets();











         Consumable_Item divineSmite = new Consumable_Item
         {
             itemName = "Divine Smite",
             itemClass = "Warrior", // Assuming "Warrior" is appropriate for divine smite
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 100,
             areaOfEffectRadius = 0,
             uniqueItemID = 12346,
             description = "A mighty strike infused with holy magic, dealing 100 points of damage to a single enemy."
         };
         AssetDatabase.CreateAsset(divineSmite, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/divineSmite.asset");
         AssetDatabase.SaveAssets();

         Consumable_Item healingPotion = new Consumable_Item
         {
             itemName = "Healing Potion",
             itemClass = "Healer", // Assuming "Healer" is appropriate for a healing potion
             itemType = "Consumable",
             itemIcon = sprite,
             healthBoost = 0,
             strengthBoost = 0,
             dexterityBoost = 0,
             intelligenceBoost = 0,
             wisdomBoost = 0,
             charismaBoost = 0,
             defensePowerBoost = 0,
             speedBoost = 0,
             magicPowerBoost = 0,
             criticalHitChanceBoost = 0,
             criticalHitDamageBoost = 0,
             accuracyBoost = 0,
             uniqueItemID = 12355,
             description = "A potion that restores 50% of the user's maximum health.",
             healingAmount = 50
         };
         AssetDatabase.CreateAsset(healingPotion, "Assets/_Time_Machine_Assets/_ScriptableObjects/StatEnhancerItems/healingPotion.asset");
         AssetDatabase.SaveAssets();


         Consumable_Item holyGrenade = new Consumable_Item
         {
             itemName = "Holy Grenade",
             itemClass = "Paladin",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 75,
             areaOfEffectRadius = 15,
             uniqueItemID = 12346,
             description = "A divine grenade imbued with holy magic, dealing 75 points of damage to enemies within a 15-unit radius."
         }; AssetDatabase.CreateAsset(holyGrenade, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/holyGrenade.asset"); AssetDatabase.SaveAssets();



         Consumable_Item iceSpear = new Consumable_Item
         {
             itemName = "Ice Spear",
             itemClass = "Pyromancer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,

             freezeDuration = 5,
             uniqueItemID = 12346,
             description = "A spear imbued with icy magic, dealing 40 points of damage and freezing enemies for 5 seconds."
         }; AssetDatabase.CreateAsset(iceSpear, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/iceSpear.asset"); AssetDatabase.SaveAssets();

         Consumable_Item holyLight = new Consumable_Item
         {
             itemName = "Holy Light",
             itemClass = "Priest",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 30,
             healingAmount = 20,
             uniqueItemID = 12347,
             description = "A burst of holy light, dealing 30 points of damage to enemies and healing allies for 20 points."
         }; AssetDatabase.CreateAsset(holyLight, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/holyLight.asset"); AssetDatabase.SaveAssets();

         Consumable_Item shadowClone = new Consumable_Item
         {
             itemName = "Shadow Clone",
             itemClass = "Assassin",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             uniqueItemID = 12348,
             description = "A shadowy clone of the user, dealing 50 points of damage and lasting for 10 seconds."
         }; AssetDatabase.CreateAsset(shadowClone, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/shadowClone.asset"); AssetDatabase.SaveAssets();

         Consumable_Item flameThrower = new Consumable_Item
         {
             itemName = "Flame Thrower",
             itemClass = "Pyromancer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 35,
             areaOfEffectRadius = 15,
             uniqueItemID = 12350,
             description = "A powerful flame thrower, dealing 35 points of damage to enemies within a 15-unit radius for 5 seconds."
         }; AssetDatabase.CreateAsset(flameThrower, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/flameThrower.asset"); AssetDatabase.SaveAssets();


         Consumable_Item iceBlast = new Consumable_Item
         {
             itemName = "Ice Blast",
             itemClass = "Pyromancer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffectRadius = 10,
             uniqueItemID = 12347,
             description = "A blast of freezing ice, capable of dealing 50 points of damage to enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(iceBlast, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/iceBlast.asset"); AssetDatabase.SaveAssets();

         Consumable_Item holyNova = new Consumable_Item
         {
             itemName = "Holy Nova",
             itemClass = "Priest",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffectRadius = 10,
             uniqueItemID = 12348,
             description = "A powerful burst of holy energy, capable of dealing 50 points of damage to enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(holyNova, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/holyNova.asset"); AssetDatabase.SaveAssets();
         Consumable_Item acidSpray = new Consumable_Item
         {
             itemName = "Acid Spray",
             itemClass = "Healer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffectRadius = 10,
             uniqueItemID = 12349,
             description = "A spray of corrosive acid, capable of dealing 50 points of damage to enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(acidSpray, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/acidSpray.asset"); AssetDatabase.SaveAssets();

         Consumable_Item shadowBolt = new Consumable_Item
         {
             itemName = "Shadow Bolt",
             itemClass = "Warlock",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffectRadius = 10,
             uniqueItemID = 12350,
             description = "A bolt of shadow magic, capable of dealing 50 points of damage to enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(shadowBolt, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/shadowBolt.asset"); AssetDatabase.SaveAssets();


         Consumable_Item holySmite = new Consumable_Item
         {
             itemName = "Holy Smite",
             itemClass = "Paladin",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 75,
             uniqueItemID = 12347,
             description = "A powerful blast of holy energy, dealing 75 points of damage to a single target and potentially stunning them for a short duration."
         }; AssetDatabase.CreateAsset(holySmite, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/holySmite.asset"); AssetDatabase.SaveAssets();

         Consumable_Item divineIntervention = new Consumable_Item
         {
             itemName = "Divine Intervention",
             itemClass = "Paladin",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 100,
             areaOfEffectRadius = 10,
             uniqueItemID = 12348,
             description = "A massive burst of divine energy, dealing 100 points of damage to enemies within a 10-unit radius and potentially stunning them for a long duration."
         }; AssetDatabase.CreateAsset(divineIntervention, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/divineIntervention.asset"); AssetDatabase.SaveAssets();


         Consumable_Item holySpear = new Consumable_Item
         {
             itemName = "Holy Spear",
             itemClass = "Warrior",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 75,
             areaOfEffectRadius = 5,
             uniqueItemID = 34521,
             description = "A holy spear imbued with divine energy, dealing 75 points of damage to enemies within a 5-unit radius."
         }; AssetDatabase.CreateAsset(holySpear, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/holySpear.asset"); AssetDatabase.SaveAssets();

         Consumable_Item lightningSpear = new Consumable_Item
         {
             itemName = "Lightning Spear",
             itemClass = "Warrior",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffectRadius = 8,
             uniqueItemID = 23456,
             description = "A spear imbued with lightning magic, dealing 50 points of damage to enemies within an 8-unit radius."
         }; AssetDatabase.CreateAsset(lightningSpear, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/lightningSpear.asset"); AssetDatabase.SaveAssets();

         Consumable_Item flamingSpear = new Consumable_Item
         {
             itemName = "Flaming Spear",
             itemClass = "Warrior",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 60,
             areaOfEffectRadius = 6,
             uniqueItemID = 45678,
             description = "A spear imbued with fiery magic, dealing 60 points of damage to enemies within a 6-unit radius."
         }; AssetDatabase.CreateAsset(flamingSpear, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/flamingSpear.asset"); AssetDatabase.SaveAssets();



         Consumable_Item explosiveBolts = new Consumable_Item
         {
             itemName = "Explosive Bolts",
             itemClass = "Archer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 30,
             areaOfEffectRadius = 5,
             uniqueItemID = 23456,
             description = "Special bolts imbued with explosive magic, dealing 30 points of damage to enemies within a 5-unit radius when shot from a crossbow."
         }; AssetDatabase.CreateAsset(explosiveBolts, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/explosiveBolts.asset"); AssetDatabase.SaveAssets();

         Consumable_Item poisonBolts = new Consumable_Item
         {
             itemName = "Poison Bolts",
             itemClass = "Archer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 20,
             uniqueItemID = 34567,
             description = "Bolts coated in a deadly poison, dealing 20 points of damage over a 10-second duration to enemies hit by them."
         }; AssetDatabase.CreateAsset(poisonBolts, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/poisonBolts.asset"); AssetDatabase.SaveAssets();

         Consumable_Item flamingBolts = new Consumable_Item
         {
             itemName = "Flaming Bolts",
             itemClass = "Archer",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 25,
             uniqueItemID = 45678,
             description = "Bolts set ablaze with fire magic, dealing 25 points of damage over a 5-second duration to enemies hit by them."
         }; AssetDatabase.CreateAsset(flamingBolts, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/flamingBolts.asset"); AssetDatabase.SaveAssets();




         Consumable_Item spicyStew = new Consumable_Item
         {
             itemName = "Spicy Stew",
             itemClass = "Chef",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 20,
             areaOfEffectRadius = 5,
             uniqueItemID = 56789,
             description = "A steaming hot pot of spicy stew, capable of dealing 20 points of damage to enemies within a 5-unit radius and causing them to become stunned for a short period of time."
         }; AssetDatabase.CreateAsset(spicyStew, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/spicyStew.asset"); AssetDatabase.SaveAssets();

         Consumable_Item poisonCake = new Consumable_Item
         {
             itemName = "Poison Cake",
             itemClass = "Chef",
             itemType = "Destructive Consumable",
             itemIcon = sprite,
             damage = 30,
             areaOfEffectRadius = 0,
             uniqueItemID = 34567,
             description = "A deceptively delicious cake laced with deadly poison, capable of dealing 30 points of damage to a single target."
         }; AssetDatabase.CreateAsset(poisonCake, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/poisonCake.asset"); AssetDatabase.SaveAssets();

         Consumable_Item explosivePie = new Consumable_Item
         {
             itemName = "Explosive Pie",
             itemClass = "Chef",
             itemType = "Destructive Consumable",
             itemIcon = sprite,

             areaOfEffectRadius = 10,
             uniqueItemID = 23456,
             description = "A pie packed with explosive filling, capable of dealing 40 points of damage to enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(explosivePie, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/explosivePie.asset"); AssetDatabase.SaveAssets();



         Consumable_Item fireBomb = new Consumable_Item
         {
             itemName = "Fire Bomb",
             itemClass = "Pyromancer",
             itemType = "Consumable",
             itemIcon = sprite,
             damage = 50,
             areaOfEffect = 10,
             uniqueItemID = 62781,
             description = "A bomb filled with fiery magic, dealing 50 points of damage to all enemies within a 10-unit radius."
         }; AssetDatabase.CreateAsset(fireBomb, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/fireBomb.asset"); AssetDatabase.SaveAssets();

         Consumable_Item iceShard = new Consumable_Item
         {
             itemName = "Ice Shard",
             itemClass = "Pyromancer",
             itemType = "Consumable",
             itemIcon = sprite,
             damage = 30,
             freezeDuration = 5,
             uniqueItemID = 17292,
             description = "A shard of ice imbued with frost magic, dealing 30 points of damage to a single enemy and freezing them for 5 seconds."
         }; AssetDatabase.CreateAsset(iceShard, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/iceShard.asset"); AssetDatabase.SaveAssets();

         Consumable_Item lightningBolt = new Consumable_Item
         {
             itemName = "Lightning Bolt",
             itemClass = "Aeromancer",
             itemType = "Consumable",
             itemIcon = sprite,

             stunDuration = 3,
             uniqueItemID = 84736,
             description = "A bolt of lightning summoned from the sky, dealing 40 points of damage to a single enemy and stunning them for 3 seconds."
         }; AssetDatabase.CreateAsset(lightningBolt, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/lightningBolt.asset"); AssetDatabase.SaveAssets();

         Consumable_Item poisonDart = new Consumable_Item
         {
             itemName = "Poison Dart",
             itemClass = "Assassin",
             itemType = "Consumable",
             itemIcon = sprite,
             damage = 20,
             poisonDuration = 8,
             uniqueItemID = 29487,
             description = "A dart coated in a deadly poison, dealing 20 points of damage to a single enemy and poisoning them for 8 seconds."
         }; AssetDatabase.CreateAsset(poisonDart, "Assets/_Time_Machine_Assets/_ScriptableObjects/Consumable_Items/poisonDart.asset"); AssetDatabase.SaveAssets();

         */


    }
#endif 
    // Update is called once per frame
    void Update()
    {
        
    }
}
