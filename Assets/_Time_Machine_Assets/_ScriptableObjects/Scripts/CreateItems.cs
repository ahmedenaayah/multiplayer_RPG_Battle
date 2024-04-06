
using UnityEditor;
using UnityEngine;
using Ares.Examples;

public class CreateItems : MonoBehaviour
{
    public Sprite frostfireShieldImage;
    public Sprite frostfireBootsImage;
    public Sprite frostfireRingImage;
    public Sprite sprite;

#if UNITY_EDITOR
    // Start is called before the first frame update
    void Start()
    {  
        // Wisdom Elixir
        StatEnhancerItem wisdomElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        wisdomElixir.itemName = "Wisdom Elixir";
        // wisdomElixir.itemIcon = wisdomElixirIcon;

        wisdomElixir.itemClass = StatEnhancerItem.ItemClass.Healer;       
        wisdomElixir.healthBoost = 0;
        wisdomElixir.strengthBoost = 0;
        wisdomElixir.dexterityBoost = 0;
        wisdomElixir.intelligenceBoost = 0;
        wisdomElixir.wisdomBoost = 20;
        wisdomElixir.charismaBoost = 0;
        wisdomElixir.defensePowerBoost = 0;
        wisdomElixir.speedBoost = 0;
        wisdomElixir.magicPowerBoost = 0;
        wisdomElixir.criticalHitChanceBoost = 0;
        wisdomElixir.criticalHitDamageBoost = 0;
        wisdomElixir.accuracyBoost = 0;
        wisdomElixir.uniqueItemID = 3;
        wisdomElixir.description = "An elixir that increases wisdom by 20 points when consumed.";
        AssetDatabase.CreateAsset(wisdomElixir, "Assets/_ScriptableObjects/StatEnhancerItems/WisdomElixir.asset");
        AssetDatabase.SaveAssets();

        // Charisma Elixir
        StatEnhancerItem charismaElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        charismaElixir.itemName = "Charisma Elixir";
 //       charismaElixir.itemIcon = charismaElixirIcon;
        charismaElixir.itemClass = StatEnhancerItem.ItemClass.Archer;
        charismaElixir.healthBoost = 0;
        charismaElixir.strengthBoost = 0;
        charismaElixir.dexterityBoost = 0;
        charismaElixir.intelligenceBoost = 0;
        charismaElixir.wisdomBoost = 0;
        charismaElixir.charismaBoost = 20;
        charismaElixir.defensePowerBoost = 0;
        charismaElixir.speedBoost = 0;
        charismaElixir.magicPowerBoost = 0;
        charismaElixir.criticalHitChanceBoost = 0;
        charismaElixir.criticalHitDamageBoost = 0;
        charismaElixir.accuracyBoost = 0;
        charismaElixir.uniqueItemID = 4;
        charismaElixir.description = "An elixir that increases charisma by 20 points when consumed.";
        AssetDatabase.CreateAsset(charismaElixir, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");
        AssetDatabase.SaveAssets();
        // Defense Elixir
        StatEnhancerItem defenseElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        defenseElixir.itemName = "Defense Elixir";
   //     defenseElixir.itemIcon = defenseElixirIcon;
        defenseElixir.itemClass = StatEnhancerItem.ItemClass.None;
        defenseElixir.healthBoost = 0;
        defenseElixir.strengthBoost = 0;
        defenseElixir.dexterityBoost = 0;
        defenseElixir.intelligenceBoost = 0;
        defenseElixir.wisdomBoost = 0;
        defenseElixir.charismaBoost = 0;
        defenseElixir.defensePowerBoost = 20;
        defenseElixir.speedBoost = 0;
        defenseElixir.magicPowerBoost = 0;
        defenseElixir.criticalHitChanceBoost = 0;
        defenseElixir.criticalHitDamageBoost = 0;
        defenseElixir.accuracyBoost = 0;
        defenseElixir.uniqueItemID = 5;
        defenseElixir.description = "An elixir that increases defense power by 20 points when consumed.";
        AssetDatabase.CreateAsset(defenseElixir, "Assets/_ScriptableObjects/StatEnhancerItems/DefenseElixir.asset");
        AssetDatabase.SaveAssets();
        // Speed Elixir
        StatEnhancerItem speedElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        speedElixir.itemName = "Speed Elixir";
  //      speedElixir.itemIcon = speedElixirIcon;
    speedElixir.itemClass = StatEnhancerItem.ItemClass.None;
        speedElixir.healthBoost = 0;
        speedElixir.strengthBoost = 0;
        speedElixir.dexterityBoost = 0;
        speedElixir.intelligenceBoost = 0;
        speedElixir.wisdomBoost = 0;
        speedElixir.charismaBoost = 0;
        speedElixir.defensePowerBoost = 0;
        speedElixir.speedBoost = 20;
        speedElixir.magicPowerBoost = 0;
        speedElixir.criticalHitChanceBoost = 0;
        speedElixir.criticalHitDamageBoost = 0;
        speedElixir.accuracyBoost = 0;
        speedElixir.uniqueItemID = 6;
        speedElixir.description = "An elixir that increases speed by 20 points when consumed.";
        AssetDatabase.CreateAsset(speedElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SpeedElixir.asset");
        AssetDatabase.SaveAssets();
        // Fire Resistance Elixir
        StatEnhancerItem fireResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        fireResistanceElixir.itemName = "Fire Resistance Elixir";
     //   fireResistanceElixir.itemIcon = fireResistanceElixirIcon;
     fireResistanceElixir.itemClass = StatEnhancerItem.ItemClass.None;
        fireResistanceElixir.healthBoost = 0;
        fireResistanceElixir.strengthBoost = 0;
        fireResistanceElixir.dexterityBoost = 0;
        fireResistanceElixir.intelligenceBoost = 0;
        fireResistanceElixir.wisdomBoost = 0;
        fireResistanceElixir.charismaBoost = 0;
        fireResistanceElixir.defensePowerBoost = 10;
        fireResistanceElixir.speedBoost = 0;
        fireResistanceElixir.magicPowerBoost = 0;
        fireResistanceElixir.criticalHitChanceBoost = 0;
        fireResistanceElixir.criticalHitDamageBoost = 0;
        fireResistanceElixir.accuracyBoost = 0;
        fireResistanceElixir.uniqueItemID = 7;
        fireResistanceElixir.description = "An elixir that increases fire resistance by 10 points when consumed.";
        AssetDatabase.CreateAsset(fireResistanceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/FireResistanceElixir.asset");
        AssetDatabase.SaveAssets();

        // Electric Resistance Elixir
        StatEnhancerItem electricResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        electricResistanceElixir.itemName = "Electric Resistance Elixir";
    //    electricResistanceElixir.itemIcon = electricResistanceElixirIcon;
    electricResistanceElixir.itemClass = StatEnhancerItem.ItemClass.None;
        electricResistanceElixir.healthBoost = 0;
        electricResistanceElixir.strengthBoost = 0;
        electricResistanceElixir.dexterityBoost = 0;
        electricResistanceElixir.intelligenceBoost = 0;
        electricResistanceElixir.wisdomBoost = 0;
        electricResistanceElixir.charismaBoost = 0;
        electricResistanceElixir.defensePowerBoost = 10;
        electricResistanceElixir.speedBoost = 0;
        electricResistanceElixir.magicPowerBoost = 0;
        electricResistanceElixir.criticalHitChanceBoost = 0;
        electricResistanceElixir.criticalHitDamageBoost = 0;
        electricResistanceElixir.accuracyBoost = 0;
        electricResistanceElixir.uniqueItemID = 9;
        electricResistanceElixir.description = "An elixir that increases electric resistance by 10 points when consumed.";
        AssetDatabase.CreateAsset(electricResistanceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/ElectricResistanceElixir.asset");
        AssetDatabase.SaveAssets();

        //// Poison Resistance Elixir
        //StatEnhancerItem poisonResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        //poisonResistanceElixir.itemName = "Poison Resistance Elixir";
        //poisonResistanceElixir.itemIcon = poisonResistanceElixirIcon;
        //poisonResistanceElixir.healthBoost = 0;
        //poisonResistanceElixir.strengthBoost = 0;
        //poisonResistanceElixir.dexterityBoost = 0;
        //poisonResistanceElixir.intelligenceBoost = 0;
        //poisonResistanceElixir.wisdomBoost = 0;
        //poisonResistanceElixir.charismaBoost = 0;
        //poisonResistanceElixir.defensePowerBoost = 10;
        //poisonResistanceElixir.speedBoost = 0;
        //poisonResistanceElixir.magicPowerBoost = 0;
        //poisonResistanceElixir.criticalHitChanceBoost = 0;
        //poisonResistanceElixir.criticalHitDamageBoost = 0;
        //poisonResistanceElixir.accuracyBoost = 0;
        //poisonResistanceElixir.uniqueItemID = 10;
        //poisonResistanceElixir.description = "An elixir that increases poison resistance by 10 points when consumed.";
        //AssetDatabase.CreateAsset(poisonResistanceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/PoisonRes

        // Magic Power Elixir
        StatEnhancerItem magicPowerElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        magicPowerElixir.itemName = "Magic Power Elixir";
      //  magicPowerElixir.itemIcon = magicPowerElixirIcon;
      magicPowerElixir.itemClass = StatEnhancerItem.ItemClass.None;
        magicPowerElixir.healthBoost = 0;
        magicPowerElixir.strengthBoost = 0;
        magicPowerElixir.dexterityBoost = 0;
        magicPowerElixir.intelligenceBoost = 0;
        magicPowerElixir.wisdomBoost = 0;
        magicPowerElixir.charismaBoost = 0;
        magicPowerElixir.defensePowerBoost = 0;
        magicPowerElixir.speedBoost = 0;
        magicPowerElixir.magicPowerBoost = 20;
        magicPowerElixir.criticalHitChanceBoost = 0;
        magicPowerElixir.criticalHitDamageBoost = 0;
        magicPowerElixir.accuracyBoost = 0;
        magicPowerElixir.uniqueItemID = 11;
        magicPowerElixir.description = "An elixir that increases magic power by 20 points when consumed.";
        AssetDatabase.CreateAsset(magicPowerElixir, "Assets/_ScriptableObjects/StatEnhancerItems/MagicPowerElixir.asset");
        AssetDatabase.SaveAssets();

        // Critical Hit Chance Elixir
        StatEnhancerItem criticalHitChanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        criticalHitChanceElixir.itemName = "Critical Hit Chance Elixir";
     //   criticalHitChanceElixir.itemIcon = criticalHitChanceElixirIcon;
     criticalHitChanceElixir.itemClass = StatEnhancerItem.ItemClass.None;
        criticalHitChanceElixir.healthBoost = 0;
        criticalHitChanceElixir.strengthBoost = 0;
        criticalHitChanceElixir.dexterityBoost = 0;
        criticalHitChanceElixir.intelligenceBoost = 0;
        criticalHitChanceElixir.wisdomBoost = 0;
        criticalHitChanceElixir.charismaBoost = 0;
        criticalHitChanceElixir.defensePowerBoost = 0;
        criticalHitChanceElixir.speedBoost = 0;
        criticalHitChanceElixir.magicPowerBoost = 0;
        criticalHitChanceElixir.criticalHitChanceBoost = 10;
        criticalHitChanceElixir.criticalHitDamageBoost = 0;
        criticalHitChanceElixir.accuracyBoost = 0;
        criticalHitChanceElixir.uniqueItemID = 12;
        criticalHitChanceElixir.description = "An elixir that increases critical hit chance by 10% when consumed.";
        AssetDatabase.CreateAsset(criticalHitChanceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/CriticalHitChanceElixir.asset");
        AssetDatabase.SaveAssets();

        //// Critical Hit Damage Elixir
        //StatEnhancerItem criticalHitDamageElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        //criticalHitDamageElixir.itemName = "Critical Hit Damage Elixir";
        //criticalHitDamageElixir.itemIcon = criticalHitDamageElixirIcon;
        //criticalHitDamageElixir.healthBoost = 0;
        //criticalHitDamageElixir.strengthBoost = 0;
        //criticalHitDamageElixir.dexterityBoost = 0;
        //criticalHitDamageElixir.intelligenceBoost = 0;
        //criticalHitDamageElixir.wisdomBoost = 0;
        //criticalHitDamageElixir.charismaBoost = 0;
        //criticalHitDamageElixir.

        // Accuracy Elixir
        StatEnhancerItem accuracyElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        accuracyElixir.itemName = "Accuracy Elixir";
      //  accuracyElixir.itemIcon = accuracyElixirIcon;
      accuracyElixir.itemClass = StatEnhancerItem.ItemClass.None;
        accuracyElixir.healthBoost = 0;
        accuracyElixir.strengthBoost = 0;
        accuracyElixir.dexterityBoost = 0;
        accuracyElixir.intelligenceBoost = 0;
        accuracyElixir.wisdomBoost = 0;
        accuracyElixir.charismaBoost = 0;
        accuracyElixir.defensePowerBoost = 0;
        accuracyElixir.speedBoost = 0;
        accuracyElixir.magicPowerBoost = 0;
        accuracyElixir.criticalHitChanceBoost = 0;
        accuracyElixir.criticalHitDamageBoost = 0;
        accuracyElixir.accuracyBoost = 10;
        accuracyElixir.uniqueItemID = 14;
        accuracyElixir.description = "An elixir that increases accuracy by 10 points when consumed.";
        AssetDatabase.CreateAsset(accuracyElixir, "Assets/_ScriptableObjects/StatEnhancerItems/AccuracyElixir.asset");
        AssetDatabase.SaveAssets();


        // Elemental Resistance Elixir
        StatEnhancerItem elementalResistanceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        elementalResistanceElixir.itemName = "Elemental Resistance Elixir";
      //  elementalResistanceElixir.itemIcon = elementalResistanceElixirIcon;
      electricResistanceElixir.itemClass = StatEnhancerItem.ItemClass.None;
        elementalResistanceElixir.healthBoost = 0;
        elementalResistanceElixir.strengthBoost = 0;
        elementalResistanceElixir.dexterityBoost = 0;
        elementalResistanceElixir.intelligenceBoost = 0;
        elementalResistanceElixir.wisdomBoost = 0;
        elementalResistanceElixir.charismaBoost = 0;
        elementalResistanceElixir.defensePowerBoost = 10;
        elementalResistanceElixir.speedBoost = 0;
        elementalResistanceElixir.magicPowerBoost = 0;
        elementalResistanceElixir.criticalHitChanceBoost = 0;
        elementalResistanceElixir.criticalHitDamageBoost = 0;
        elementalResistanceElixir.accuracyBoost = 0;
        elementalResistanceElixir.uniqueItemID = 15;
        elementalResistanceElixir.description = "An elixir that increases resistance to all elements by 10 points when consumed.";
        AssetDatabase.CreateAsset(elementalResistanceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/ElementalResistanceElixir.asset");
        AssetDatabase.SaveAssets();
        // Swiftness Elixir
        StatEnhancerItem swiftnessElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        swiftnessElixir.itemName = "Swiftness Elixir";
   //     swiftnessElixir.itemIcon = swiftnessElixirIcon;
   swiftnessElixir.itemClass = StatEnhancerItem.ItemClass.None;
        swiftnessElixir.healthBoost = 0;
        swiftnessElixir.strengthBoost = 0;
        swiftnessElixir.dexterityBoost = 0;
        swiftnessElixir.intelligenceBoost = 0;
        swiftnessElixir.wisdomBoost = 0;
        swiftnessElixir.charismaBoost = 0;
        swiftnessElixir.defensePowerBoost = 0;
        swiftnessElixir.speedBoost = 10;
        swiftnessElixir.magicPowerBoost = 0;
        swiftnessElixir.criticalHitChanceBoost = 0;
        swiftnessElixir.criticalHitDamageBoost = 0;
        swiftnessElixir.accuracyBoost = 0;
        swiftnessElixir.uniqueItemID = 16;
        swiftnessElixir.description = "An elixir that increases speed and agility by 10 points when consumed.";
        AssetDatabase.CreateAsset(swiftnessElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SwiftnessElixir.asset");
        AssetDatabase.SaveAssets();
        // Invisibility Elixir
        StatEnhancerItem invisibilityElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        invisibilityElixir.itemName = "Invisibility Elixir";
    //    invisibilityElixir.itemIcon = invisibilityElixirIcon;
    invisibilityElixir.itemClass = StatEnhancerItem.ItemClass.None;
        invisibilityElixir.healthBoost = 0;
        invisibilityElixir.strengthBoost = 0;
        invisibilityElixir.dexterityBoost = 0;
        invisibilityElixir.intelligenceBoost = 0;
        invisibilityElixir.wisdomBoost = 0;
        invisibilityElixir.charismaBoost = 0;
        invisibilityElixir.defensePowerBoost = 0;
        invisibilityElixir.speedBoost = 0;
        invisibilityElixir.magicPowerBoost = 0;
        invisibilityElixir.criticalHitChanceBoost = 0;
        invisibilityElixir.criticalHitDamageBoost = 0;
        invisibilityElixir.accuracyBoost = 0;
        invisibilityElixir.uniqueItemID = 17;
        invisibilityElixir.description = "An elixir that grants temporary invisibility when consumed.";
        AssetDatabase.CreateAsset(invisibilityElixir, "Assets/_ScriptableObjects/StatEnhancerItems/InvisibilityElixir.asset");
        AssetDatabase.SaveAssets();

        // Super Strength Elixir
        StatEnhancerItem superStrengthElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        superStrengthElixir.itemName = "Super Strength Elixir";
      //  superStrengthElixir.itemIcon = superStrengthElixirIcon;
      superStrengthElixir.itemClass = StatEnhancerItem.ItemClass.None;
        superStrengthElixir.healthBoost = 0;
        superStrengthElixir.strengthBoost = 20;
        superStrengthElixir.dexterityBoost = 0;
        superStrengthElixir.intelligenceBoost = 0;
        superStrengthElixir.wisdomBoost = 0;
        superStrengthElixir.charismaBoost = 0;
        superStrengthElixir.defensePowerBoost = 0;
        superStrengthElixir.speedBoost = 0;
        superStrengthElixir.magicPowerBoost = 0;
        superStrengthElixir.criticalHitChanceBoost = 0;
        superStrengthElixir.criticalHitDamageBoost = 0;
        superStrengthElixir.accuracyBoost = 0;
        superStrengthElixir.uniqueItemID = 18;
        superStrengthElixir.description = "An elixir that increases strength by 20 points when consumed.";
        AssetDatabase.CreateAsset(superStrengthElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SuperStrengthElixir.asset");
        AssetDatabase.SaveAssets();

        // Super Intelligence Elixir
        StatEnhancerItem superIntelligenceElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        superIntelligenceElixir.itemName = "Super Intelligence Elixir";
      //  superIntelligenceElixir.itemIcon = superIntelligenceElixirIcon;
      superStrengthElixir.itemClass = StatEnhancerItem.ItemClass.None;
        superIntelligenceElixir.healthBoost = 0;
        superIntelligenceElixir.strengthBoost = 0;
        superIntelligenceElixir.dexterityBoost = 0;
        superIntelligenceElixir.intelligenceBoost = 20;
        superIntelligenceElixir.wisdomBoost = 0;
        superIntelligenceElixir.charismaBoost = 0;
        superIntelligenceElixir.defensePowerBoost = 0;
        superIntelligenceElixir.speedBoost = 0;
        superIntelligenceElixir.magicPowerBoost = 0;
        superIntelligenceElixir.criticalHitChanceBoost = 0;
        superIntelligenceElixir.criticalHitDamageBoost = 0;
        superIntelligenceElixir.accuracyBoost = 0;
        superIntelligenceElixir.uniqueItemID = 19;
        superIntelligenceElixir.description = "An elixir that increases intelligence by 20 points when consumed.";
        AssetDatabase.CreateAsset(superIntelligenceElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SuperIntelligenceElixir.asset");
        AssetDatabase.SaveAssets();

        //// Super Wisdom Elixir
        //StatEnhancerItem superWisdomElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        //superWisdomElixir.itemName = "Super Wisdom Elixir";
        //superWisdomElixir.itemIcon = superWisdomElixirIcon;
        //superWisdomElixir.healthBoost = 0;
        //superWisdomElixir.strengthBoost = 0;
        //superWisdomElixir.dexterityBoost = 0;
        //superWisdomElixir.intelligenceBoost = 0;
        //superWisdomElixir.wisdomBoost = 20;
        //superWisdomElixir.charismaBoost = 0;
        //superWisdomElixir.defensePowerBoost = 0;
        //superWisdomElixir.speedBoost =

        // Super Wisdom Elixir
        StatEnhancerItem superWisdomElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        superWisdomElixir.itemName = "Super Wisdom Elixir";
    //    superWisdomElixir.itemIcon = superWisdomElixirIcon;
    superWisdomElixir.itemClass = StatEnhancerItem.ItemClass.None;
        superWisdomElixir.healthBoost = 0;
        superWisdomElixir.strengthBoost = 0;
        superWisdomElixir.dexterityBoost = 0;
        superWisdomElixir.intelligenceBoost = 0;
        superWisdomElixir.wisdomBoost = 20;
        superWisdomElixir.charismaBoost = 0;
        superWisdomElixir.defensePowerBoost = 0;
        superWisdomElixir.speedBoost = 0;
        superWisdomElixir.magicPowerBoost = 0;
        superWisdomElixir.criticalHitChanceBoost = 0;
        superWisdomElixir.criticalHitDamageBoost = 0;
        superWisdomElixir.accuracyBoost = 0;
        superWisdomElixir.uniqueItemID = 20;
        superWisdomElixir.description = "An elixir that increases wisdom by 20 points when consumed.";
        AssetDatabase.CreateAsset(superWisdomElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SuperWisdomElixir.asset");
        AssetDatabase.SaveAssets();

        // Super Charisma Elixir
        StatEnhancerItem superCharismaElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        superCharismaElixir.itemName = "Super Charisma Elixir";
      //  superCharismaElixir.itemIcon = superCharismaElixirIcon;
      superCharismaElixir.itemClass = StatEnhancerItem.ItemClass.None;
        superCharismaElixir.healthBoost = 0;
        superCharismaElixir.strengthBoost = 0;
        superCharismaElixir.dexterityBoost = 0;
        superCharismaElixir.intelligenceBoost = 0;
        superCharismaElixir.wisdomBoost = 0;
        superCharismaElixir.charismaBoost = 20;
        superCharismaElixir.defensePowerBoost = 0;
        superCharismaElixir.speedBoost = 0;
        superCharismaElixir.magicPowerBoost = 0;
        superCharismaElixir.criticalHitChanceBoost = 0;
        superCharismaElixir.criticalHitDamageBoost = 0;
        superCharismaElixir.accuracyBoost = 0;
        superCharismaElixir.uniqueItemID = 21;
        superCharismaElixir.description = "An elixir that increases charisma by 20 points when consumed.";
        AssetDatabase.CreateAsset(superCharismaElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SuperCharismaElixir.asset");
        AssetDatabase.SaveAssets();

    
       
        // Invincibility Elixir
        StatEnhancerItem invincibilityElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        invincibilityElixir.itemName = "Invincibility Elixir";
        //invincibilityElixir.itemIcon = invincibilityElixirIcon;
        invincibilityElixir.itemClass = StatEnhancerItem.ItemClass.None;
        invincibilityElixir.healthBoost = 50;
        invincibilityElixir.strengthBoost = 0;
        invincibilityElixir.dexterityBoost = 0;
        invincibilityElixir.intelligenceBoost = 0;
        invincibilityElixir.wisdomBoost = 0;
        invincibilityElixir.charismaBoost = 0;
        invincibilityElixir.defensePowerBoost = 0;
        invincibilityElixir.speedBoost = 0;
        invincibilityElixir.magicPowerBoost = 0;
        invincibilityElixir.criticalHitChanceBoost = 0;
        invincibilityElixir.criticalHitDamageBoost = 0;
        invincibilityElixir.accuracyBoost = 0;
        invincibilityElixir.uniqueItemID = 22;
        invincibilityElixir.description = "An elixir that increases health by 50 points and makes the user temporarily invulnerable when consumed.";
        AssetDatabase.CreateAsset(invincibilityElixir, "Assets/_ScriptableObjects/StatEnhancerItems/InvincibilityElixir.asset");
        AssetDatabase.SaveAssets();

        // Speed Boost Elixir
        StatEnhancerItem speedBoostElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        speedBoostElixir.itemName = "Speed Boost Elixir";
        //speedBoostElixir.itemIcon = speedBoostElixirIcon;
        speedBoostElixir.itemClass = StatEnhancerItem.ItemClass.None;
        speedBoostElixir.healthBoost = 0;
        speedBoostElixir.strengthBoost = 0;
        speedBoostElixir.dexterityBoost = 0;
        speedBoostElixir.intelligenceBoost = 0;
        speedBoostElixir.wisdomBoost = 0;
        speedBoostElixir.charismaBoost = 0;
        speedBoostElixir.defensePowerBoost = 0;
        speedBoostElixir.speedBoost = 20;
        speedBoostElixir.magicPowerBoost = 0;
        speedBoostElixir.criticalHitChanceBoost = 0;
        speedBoostElixir.criticalHitDamageBoost = 0;
        speedBoostElixir.accuracyBoost = 0;
        speedBoostElixir.uniqueItemID = 23;
        speedBoostElixir.description = "An elixir that increases speed by 20 points when consumed.";
        AssetDatabase.CreateAsset(speedBoostElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SpeedBoostElixir.asset");
        AssetDatabase.SaveAssets();

        // Super Magic Power Elixir
        StatEnhancerItem superMagicPowerElixir = ScriptableObject.CreateInstance<StatEnhancerItem>();
        superMagicPowerElixir.itemName = "Super Magic Power Elixir";
        //superMagicPowerElixir.itemIcon = superMagicPowerElixirIcon;
        superMagicPowerElixir.itemClass = StatEnhancerItem.ItemClass.None;
        superMagicPowerElixir.healthBoost = 0;
        superMagicPowerElixir.strengthBoost = 0;
        superMagicPowerElixir.dexterityBoost = 0;
        superMagicPowerElixir.intelligenceBoost = 0;
        superMagicPowerElixir.wisdomBoost = 0;
        superMagicPowerElixir.charismaBoost = 0;
        superMagicPowerElixir.defensePowerBoost = 0;
        superMagicPowerElixir.speedBoost = 0;
        superMagicPowerElixir.magicPowerBoost = 20;
        superMagicPowerElixir.criticalHitChanceBoost = 0;
        superMagicPowerElixir.criticalHitDamageBoost = 0;
        superMagicPowerElixir.accuracyBoost = 0;
        superMagicPowerElixir.uniqueItemID = 24;
        superMagicPowerElixir.description = "An elixir that increases magic power by 20 points when consumed.";
        AssetDatabase.CreateAsset(superMagicPowerElixir, "Assets/_ScriptableObjects/StatEnhancerItems/SuperMagicPowerElixir.asset");
        AssetDatabase.SaveAssets();

 
        StatEnhancerItem statEnhancerPotion = new StatEnhancerItem
        {
            itemName = "Strength potion",
            itemIcon = sprite,
            healthBoost = 0,
            strengthBoost = 10,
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
            uniqueItemID = 12345,
            description = "A potion that temporarily increases the drinker's strength by 10 points."
           };AssetDatabase.CreateAsset(statEnhancerPotion, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerAmulet = new StatEnhancerItem
        {
            itemName = "Wisdom amulet",
            itemIcon = sprite,
            healthBoost = 0,
            strengthBoost = 0,
            dexterityBoost = 0,
            intelligenceBoost = 0,
            wisdomBoost = 10,
            charismaBoost = 0,
            defensePowerBoost = 0,
            speedBoost = 0,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 0,
            criticalHitDamageBoost = 0,
            accuracyBoost = 0,
            uniqueItemID = 12346,
            description = "An amulet that permanently increases the wearer's wisdom by 10 points."
           };AssetDatabase.CreateAsset(statEnhancerAmulet, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmulet.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerRing = new StatEnhancerItem
        {
            itemName = "Charisma ring",
            itemIcon = sprite,
            healthBoost = 0,
            strengthBoost = 0,
            dexterityBoost = 0,
            intelligenceBoost = 0,
            wisdomBoost = 0,
            charismaBoost = 10,
            defensePowerBoost = 0,
            speedBoost = 0,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 0,
            criticalHitDamageBoost = 0,
            accuracyBoost = 0,
            uniqueItemID = 12347,
            description = "A ring that permanently increases the wearer's charisma by 10 points."
           };AssetDatabase.CreateAsset(statEnhancerRing, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRing.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerShield = new StatEnhancerItem
{
    itemName = "Divine Shield",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 10,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12348,
    description = "A shield imbued with divine energy, increasing the user's defense power by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerShield, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShield.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerMace = new StatEnhancerItem
{
    itemName = "Holy Mace",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12349,
    description = "A mace imbued with holy energy, increasing the user's strength by 10 points and critical hit chance by 5% and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerMace, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerMace.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerHelm = new StatEnhancerItem
        {
            itemName = "Divine Helm",
            itemIcon = sprite,
            healthBoost = 10,
            strengthBoost = 0,
            dexterityBoost = 0,
            intelligenceBoost = 0,
            wisdomBoost = 0,
            charismaBoost = 0,
            defensePowerBoost = 5,
            speedBoost = 0,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 0,
            criticalHitDamageBoost = 0,
            accuracyBoost = 0,
            uniqueItemID = 12350,
            description = "A helm imbued with divine energy, increasing the user's health by 10 points and defense power by 5 points."
           };AssetDatabase.CreateAsset(statEnhancerHelm, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHelm.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerPlateArmor = new StatEnhancerItem
{
    itemName = "Divine Plate Armor",
    itemIcon = sprite,
    healthBoost = 15,
    strengthBoost = 5,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 10,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12351,
    description = "A plate armor imbued with divine energy, increasing the user's health by 15 points, strength by 5 points, and defense power by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerPlateArmor, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPlateArmor.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerSword = new StatEnhancerItem
        {
            itemName = "Excalibur",
            itemIcon = sprite,
            healthBoost = 0,
            strengthBoost = 15,
            dexterityBoost = 5,
            intelligenceBoost = 0,
            wisdomBoost = 0,
            charismaBoost = 0,
            defensePowerBoost = 0,
            speedBoost = 5,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 5,
            criticalHitDamageBoost = 20,
            accuracyBoost = 0,
            uniqueItemID = 12352,
            description = "The legendary sword Excalibur, increasing the user's strength by 15 points, dexterity by 5 points, speed by 5 points, critical hit chance by 5%, and critical hit damage by 20%."
           };AssetDatabase.CreateAsset(statEnhancerSword, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSword.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerShieldOfFaith = new StatEnhancerItem
        {
            itemName = "Shield of Faith",
            itemIcon = sprite,
            healthBoost = 10,
            strengthBoost = 0,
            dexterityBoost = 0,
            intelligenceBoost = 0,
            wisdomBoost = 0,
            charismaBoost = 0,
            defensePowerBoost = 15,
            speedBoost = 0,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 0,
            criticalHitDamageBoost = 0,
            accuracyBoost = 0,
            uniqueItemID = 12353,
            description = "A shield imbued with divine faith, increasing the user's health by 10 points and defense power by 15 points."
           };AssetDatabase.CreateAsset(statEnhancerShieldOfFaith, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShieldOfFaith.asset");         AssetDatabase.SaveAssets();





StatEnhancerItem statEnhancerBeltOfStrength = new StatEnhancerItem
{
    itemName = "Belt of Strength",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 15,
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
    uniqueItemID = 12354,
    description = "A belt imbued with strength, increasing the user's strength by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerBeltOfStrength, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBeltOfStrength.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBootsOfSpeed = new StatEnhancerItem
{
    itemName = "Boots of Speed",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 5,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 15,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "Boots imbued with speed, increasing the user's dexterity by 5 points and speed by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerBootsOfSpeed, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBootsOfSpeed.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerAmuletOfCharisma = new StatEnhancerItem
{
    itemName = "Amulet of Charisma",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 15,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12356,
    description = "An amulet imbued with charisma, increasing the user's charisma by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerAmuletOfCharisma, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmuletOfCharisma.asset");         AssetDatabase.SaveAssets();

        StatEnhancerItem statEnhancerShieldOfProtection = new StatEnhancerItem
        {
            itemName = "Shield of Protection",
            itemClass = StatEnhancerItem.ItemClass.Paladin,
            itemType = "Stat Enhancer",
            itemIcon = sprite,
            healthBoost = 20,
            strengthBoost = 0,
            dexterityBoost = 0,
            intelligenceBoost = 0,
            wisdomBoost = 0,
            charismaBoost = 0,
            defensePowerBoost = 15,
            speedBoost = 0,
            magicPowerBoost = 0,
            criticalHitChanceBoost = 0,
            criticalHitDamageBoost = 0,
            accuracyBoost = 0,
            uniqueItemID = 12353,
    description = "A shield imbued with divine energy, increasing the user's health by 20 points and defense power by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerShieldOfProtection, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShieldOfProtection.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerAmuletOfWisdom = new StatEnhancerItem
{
    itemName = "Amulet of Wisdom",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 15,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "An amulet imbued with the power of wisdom, increasing the user's intelligence by 10 points, wisdom by 15 points, and magic power by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerAmuletOfWisdom, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAmuletOfWisdom.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerElvenBoots = new StatEnhancerItem
{
    itemName = "Elven Boots",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12356,
    description = "Boots crafted by skilled elven artisans, increasing the user's dexterity by 15 points, speed by 10 points, and accuracy by 5 points."
   };AssetDatabase.CreateAsset(statEnhancerElvenBoots, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerElvenBoots.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerRingOfCharisma = new StatEnhancerItem
{
    itemName = "Ring of Charisma",
    itemClass = StatEnhancerItem.ItemClass.Tanner,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 15,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12357,
    description = "A ring imbued with the power of charisma, increasing the user's charisma by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerRingOfCharisma, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRingOfCharisma.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerGauntletsOfPower = new StatEnhancerItem
{
    itemName = "Gauntlets of Power",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 20,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 5,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12358,
    description = "Gauntlets imbued with primal energy, increasing the user's strength by 20 points and defense power by 5 points."
   };AssetDatabase.CreateAsset(statEnhancerGauntletsOfPower, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGauntletsOfPower.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerDivineShield = new StatEnhancerItem
{
    itemName = "Divine Shield",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 15,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12360,
    description = "A shield imbued with divine energy, increasing the user's defense power by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineShield, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineShield.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerHealingPotion = new StatEnhancerItem
{
    itemName = "Healing Potion",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 50,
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
    uniqueItemID = 12361,
    description = "A potion that restores 50 percent of health when consumed."
   };AssetDatabase.CreateAsset(statEnhancerHealingPotion, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHealingPotion.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerHolyWater = new StatEnhancerItem
{
    itemName = "Holy Water",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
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
    uniqueItemID = 12362,
    description = "A vial of holy water, which can be used to banish undead creatures or evil spirits."
   };AssetDatabase.CreateAsset(statEnhancerHolyWater, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHolyWater.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDivineHammer = new StatEnhancerItem
{
    itemName = "Divine Hammer",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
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
    uniqueItemID = 12363,
    description = "A hammer imbued with divine energy, increasing the user's strength by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineHammer, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineHammer.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDivineSword = new StatEnhancerItem
{
    itemName = "Divine Sword",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 15,
    dexterityBoost = 5,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 12364,
    description = "A sword imbued with divine energy, increasing the user's strength by 15 points, dexterity by 5 points, and critical hit chance by 5%."
   };AssetDatabase.CreateAsset(statEnhancerDivineSword, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineSword.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerDivineHelm = new StatEnhancerItem
{
    itemName = "Divine Helm",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Armor",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 5,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12366,
    description = "A helm imbued with divine energy, increasing the user's defense power by 5 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineHelm, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineHelm.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDivineArmor = new StatEnhancerItem
{
    itemName = "Divine Armor",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Armor",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 15,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12367,
    description = "Armor imbued with divine energy, increasing the user's defense power by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineArmor, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineArmor.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerDivineAxe = new StatEnhancerItem
{
    itemName = "Divine Axe",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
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
    uniqueItemID = 12368,
    description = "An axe imbued with divine energy, increasing the user's strength by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineAxe, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineAxe.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDivineMace = new StatEnhancerItem
{
    itemName = "Divine Mace",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 8,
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
    uniqueItemID = 12369,
    description = "A mace imbued with divine energy, increasing the user's strength by 8 points."
   };AssetDatabase.CreateAsset(statEnhancerDivineMace, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDivineMace.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerSpear = new StatEnhancerItem
{
    itemName = "Spear of Truth",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 10,
    uniqueItemID = 12371,
    description = "A spear imbued with the power of truth, increasing the user's strength by 10 points, dexterity by 10 points, speed by 5 points, critical hit chance by 5%, and accuracy by 10%."
   };AssetDatabase.CreateAsset(statEnhancerSpear, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSpear.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerTrident = new StatEnhancerItem
{
    itemName = "Trident of the Seas",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 8,
    dexterityBoost = 8,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 4,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 4,
    criticalHitDamageBoost = 0,
    accuracyBoost = 8,
    uniqueItemID = 12372,
    description = "A trident imbued with the power of the seas, increasing the user's strength by 8 points, dexterity by 8 points, speed by 4 points, critical hit chance by 4%, and accuracy by 8%."
   };AssetDatabase.CreateAsset(statEnhancerTrident, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTrident.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPike = new StatEnhancerItem
{
    itemName = "Pike of Lightning",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 12,
    dexterityBoost = 12,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 6,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 6,
    criticalHitDamageBoost = 0,
    accuracyBoost = 12,
    uniqueItemID = 12373,
    description = "A pike imbued with the power of lightning, increasing the user's strength by 12 points, dexterity by 12 points, speed by 6 points, critical hit chance by 6%, and accuracy by 12%."
   };AssetDatabase.CreateAsset(statEnhancerPike, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPike.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerHalberd = new StatEnhancerItem
{
    itemName = "Halberd of Flame",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 15,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 7,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 7,
    criticalHitDamageBoost = 0,
    accuracyBoost = 15,
    uniqueItemID = 12374,
    description = "A halberd imbued with the power of flame, increasing the user's strength by 15 points, dexterity by 15 points, speed by 7 points, critical hit chance by 7%, and accuracy by 15%."
   };AssetDatabase.CreateAsset(statEnhancerHalberd, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHalberd.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerGlaive = new StatEnhancerItem
{
    itemName = "Glaive of Ice",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 12,
    dexterityBoost = 12,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 6,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 6,
    criticalHitDamageBoost = 0,
    accuracyBoost = 12,
    uniqueItemID = 12375,
    description = "A glaive imbued with the power of ice, increasing the user's strength by 12 points, dexterity by 12 points, speed by 6 points, critical hit chance by 6%, and accuracy by 12%."
   };AssetDatabase.CreateAsset(statEnhancerGlaive, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGlaive.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerNaginata = new StatEnhancerItem
{
    itemName = "Naginata of Wind",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 10,
    uniqueItemID = 12376,
    description = "A naginata imbued with the power of wind, increasing the user's strength by 10 points, dexterity by 10 points, speed by 5 points, critical hit chance by 5%, and accuracy by 10%."
   };AssetDatabase.CreateAsset(statEnhancerNaginata, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerNaginata.asset");         AssetDatabase.SaveAssets();





StatEnhancerItem statEnhancerJavelin = new StatEnhancerItem
{
    itemName = "Fiery Javelin",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Ranged Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 6,
    dexterityBoost = 6,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 3,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 3,
    criticalHitDamageBoost = 0,
    accuracyBoost = 6,
    uniqueItemID = 12379,
    specialPowers = "fireball (ability to throw a ball of fire), flame strike (ability to unleash a column of flame)",
    description = "A javelin imbued with the power of fire, increasing the user's strength by 6 points, dexterity by 6 points, speed by 3 points, critical hit chance by 3%, and accuracy by 6%. It also grants the abilities of fireball and flame strike."
   };AssetDatabase.CreateAsset(statEnhancerJavelin, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerJavelin.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerLance = new StatEnhancerItem
{
    itemName = "Divine Lance",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 12,
    dexterityBoost = 12,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 6,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 6,
    criticalHitDamageBoost = 0,
    accuracyBoost = 12,
    uniqueItemID = 12380,
    specialPowers = "holy smite (ability to strike an enemy with a burst of holy energy), divine shield (ability to create a shield of divine energy to protect oneself)",
    description = "A lance imbued with the power of divinity, increasing the user's strength by 12 points, dexterity by 12 points, speed by 6 points, critical hit chance by 6%, and accuracy by 12%. It also grants the abilities of holy smite and divine shield."
   };AssetDatabase.CreateAsset(statEnhancerLance, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerLance.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerScythe = new StatEnhancerItem
{
    itemName = "Grim Reaper's Scythe",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Melee Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 10,
    uniqueItemID = 12381,
    specialPowers = "death strike (ability to strike an enemy with a fatal blow), soul drain (ability to drain the life force of an enemy)",
    description = "The legendary scythe of the Grim Reaper, increasing the user's strength by 10 points, dexterity by 10 points, speed by 5 points, critical hit chance by 5%, and accuracy by 10%. It also grants the abilities of death strike and soul drain."
   };AssetDatabase.CreateAsset(statEnhancerScythe, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScythe.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerCrossbow = new StatEnhancerItem
{
    itemName = "Elven Crossbow",
    itemClass = StatEnhancerItem.ItemClass.Archer,
    itemType = "Ranged Weapon",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 10,
    uniqueItemID = 12834,
    description = "A finely crafted crossbow made by the elves, increasing the user's dexterity by 10 points, critical hit chance by 10%, and accuracy by 10%."
   };AssetDatabase.CreateAsset(statEnhancerCrossbow, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCrossbow.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerQuiver = new StatEnhancerItem
{
    itemName = "Quiver of Speed",
    itemClass = StatEnhancerItem.ItemClass.Archer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 5,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12835,
    description = "A magical quiver that increases the speed and agility of the user, boosting their dexterity by 5 points, speed by 10 points, and accuracy by 5%."
   };AssetDatabase.CreateAsset(statEnhancerQuiver, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerQuiver.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBolts = new StatEnhancerItem
{
    itemName = "Venomous Bolts",
    itemClass = StatEnhancerItem.ItemClass.Archer,
    itemType = "Ammunition",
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
    uniqueItemID = 12836,
    specialPowers = "venom (ability to poison enemies with each shot)",
    description = "A set of bolts coated in a deadly venom that grants the ability to poison enemies with each shot."
   };AssetDatabase.CreateAsset(statEnhancerBolts, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerScope = new StatEnhancerItem
                                     {
                                         itemName = "Precision Scope",
                                         itemClass = StatEnhancerItem.ItemClass.Archer,
                                         itemType = "Stat Enhancer",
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
                                         accuracyBoost = 20,
                                         uniqueItemID = 12837,
                                         description = "A high-tech scope that increases the user's accuracy by 20%."
                                        };AssetDatabase.CreateAsset(statEnhancerScope, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScope.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBolts2 = new StatEnhancerItem
{
    itemName = "Explosive Bolts",
    itemClass = StatEnhancerItem.ItemClass.Archer,
    itemType = "Ammunition",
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
    uniqueItemID = 12838,
    specialPowers = "explosion (ability to cause an explosion on impact)",
    description = "A set of bolts that are rigged to explode on impact, causing an explosion."
   };AssetDatabase.CreateAsset(statEnhancerBolts2, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts2.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBolts3 = new StatEnhancerItem
{
    itemName = "Incendiary Bolts",
    itemClass = StatEnhancerItem.ItemClass.Archer,
    itemType = "Ammunition",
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
    uniqueItemID = 12839,
    specialPowers = "fire (ability to ignite enemies with each shot)",
    description = "A set of bolts coated in a flammable substance that grants the ability to ignite enemies with each shot."
   };AssetDatabase.CreateAsset(statEnhancerBolts3, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBolts3.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerKnife = new StatEnhancerItem
{
    itemName = "Butterfly Knife",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12840,
    description = "A sleek and deadly butterfly knife that increases the user's dexterity by 15 points, speed by 10 points, and critical hit chance by 10%."
   };AssetDatabase.CreateAsset(statEnhancerKnife, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerKnife.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerCookingIngredients = new StatEnhancerItem
{
    itemName = "Magical Cooking Ingredients",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 20,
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
    uniqueItemID = 12841,
    specialPowers = "restoration (ability to restore health points to the user and allies)",
    description = "A rare and exotic set of cooking ingredients that have been imbued with magical properties, allowing the user to restore health points to themselves and their allies."
   };AssetDatabase.CreateAsset(statEnhancerCookingIngredients, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCookingIngredients.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerCookbook = new StatEnhancerItem
{
    itemName = "Forbidden Cookbook",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 20,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12842,
    specialPowers = "knowledge (ability to learn new recipes and cooking techniques)",
    description = "An ancient and forbidden cookbook filled with secret recipes and cooking techniques that increase the user's intelligence by 20 points and grant the ability to learn new recipes and cooking techniques."
   };AssetDatabase.CreateAsset(statEnhancerCookbook, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCookbook.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerSpices = new StatEnhancerItem
{
    itemName = "Magical Spices",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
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
    uniqueItemID = 12843,
    specialPowers = "enhancement (ability to enhance the flavor and nutritional value of food)",
    description = "A rare and exotic blend of spices that have been imbued with magical properties, allowing the user to enhance the flavor and nutritional value of their food."
   };AssetDatabase.CreateAsset(statEnhancerSpices, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSpices.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerHerbs = new StatEnhancerItem
{
    itemName = "Magical Herbs",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 10,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12844,
    specialPowers = "restoration (ability to restore health points to the user and allies)",
    description = "A rare and exotic collection of herbs that have been imbued with magical properties, allowing the user to restore health points to themselves and their allies."
   };AssetDatabase.CreateAsset(statEnhancerHerbs, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHerbs.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerSauces = new StatEnhancerItem
{
    itemName = "Magical Sauces",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 10,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12845,
    specialPowers = "influence (ability to increase the charisma and charm of the user)",
    description = "A rare and exotic collection of sauces that have been imbued with magical properties, allowing the user to increase their charisma and charm."
   };AssetDatabase.CreateAsset(statEnhancerSauces, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSauces.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerMeat = new StatEnhancerItem
{
    itemName = "Magical Meat",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 20,
    strengthBoost = 10,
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
    uniqueItemID = 12846,
    specialPowers = "fortification (ability to increase the health and strength of the user)",
    description = "A rare and exotic type of meat that has been imbued with magical properties, allowing the user to increase their health and strength."
   };AssetDatabase.CreateAsset(statEnhancerMeat, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerMeat.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerFish = new StatEnhancerItem
{
    itemName = "Magical Fish",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12847,
    specialPowers = "agility (ability to increase the dexterity and speed of the user)",
    description = "A rare and exotic type of fish that has been imbued with magical properties, allowing the user to increase their dexterity and speed."
   };AssetDatabase.CreateAsset(statEnhancerFish, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFish.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPoultry = new StatEnhancerItem
{
    itemName = "Magical Poultry",
    itemClass = StatEnhancerItem.ItemClass.Chef,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12848,
    specialPowers = "enlightenment (ability to increase the intelligence of the user)",
    description = "A rare and exotic type of poultry that has been imbued with magical properties, allowing the user to increase their intelligence."
   };AssetDatabase.CreateAsset(statEnhancerPoultry, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPoultry.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerFrenzyPotion = new StatEnhancerItem
{
    itemName = "Frenzy Potion",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 20,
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
    uniqueItemID = 12353,
    description = "A potion that drives the user into a frenzy, increasing their strength by 20 points for a limited time."
   };AssetDatabase.CreateAsset(statEnhancerFrenzyPotion, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFrenzyPotion.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBloodThirstyAxe = new StatEnhancerItem
{
    itemName = "Bloodthirsty Axe",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 20,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A powerful and deadly axe that increases the user's strength by 20 points and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerBloodThirstyAxe, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBloodThirstyAxe.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem specialAbilityItemRage = new SpecialAbilityItem
//{
//    itemName = "Rage",
//    itemClass = StatEnhancerItem.ItemClass.Berserker,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    uniqueItemID = 12355,
//    description = "Grants the user the ability to enter a state of rage, increasing their strength and attack power at the cost of reduced defense and accuracy."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem specialAbilityItemBerserk = new SpecialAbilityItem
//{
//    itemName = "Berserk",
//    itemClass = StatEnhancerItem.ItemClass.Berserker,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    uniqueItemID = 12356,
//    description = "Grants the user the ability to enter a state of berserk, greatly increasing their strength and attack power at the cost of reduced defense, accuracy, and self-control."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerAxe = new StatEnhancerItem
{
    itemName = "Frenzy Axe",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 15,
    strengthBoost = 25,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 5,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 35,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "An axe that fuels the user's inner fury and increases their strength to devastating levels, increasing the user's health by 15 points, strength by 25 points, defense power by 5 points, speed by 5 points, critical hit chance by 15%, and critical hit damage by 35%."
   };AssetDatabase.CreateAsset(statEnhancerAxe, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAxe.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerHammer = new StatEnhancerItem
{
    itemName = "Wrath Hammer",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 30,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 20,
    criticalHitDamageBoost = 40,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A hammer imbued with the power of rage and destruction, increasing the user's health by 10 points, strength by 30 points, critical hit chance by 20%, and critical hit damage by 40%."
   };AssetDatabase.CreateAsset(statEnhancerHammer, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHammer.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem berserkerAxe = new StatEnhancerItem
{
    itemName = "Frostfire Axe",
    itemClass = StatEnhancerItem.ItemClass.Berserker,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 20,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 30,
    accuracyBoost = 0,
    uniqueItemID = 12356,
    description = "A powerful axe imbued with the elements of frost and fire. Increases the user's strength by 20 points, dexterity by 10 points, speed by 10 points, critical hit chance by 10%, and critical hit damage by 30%."
   };AssetDatabase.CreateAsset(berserkerAxe, "Assets/_ScriptableObjects/StatEnhancerItems/berserkerAxe.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem berserkerRagePotion = new SpecialAbilityItem
//{
//    itemName = "Rage Elixir",
//    itemClass = StatEnhancerItem.ItemClass.Berserker,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    abilityName = "Berserker Rage",
//    abilityDescription = "Grants the user temporary increased strength, speed, and critical hit chance, but also reduces defense power and accuracy. Lasts for 5 turns.",
//    uniqueItemID = 12357,
//    description = "A potent potion that unleashes the inner berserker within the user, increasing their strength, speed, and critical hit chance for a limited time, but also decreasing their defense power and accuracy."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//ArmorItem berserkerChainmail = new ArmorItem
//{
//    itemName = "Berserker Chainmail",
//    itemClass = StatEnhancerItem.ItemClass.Berserker,
//    itemType = "Armor",
//    itemIcon = sprite,
//    armorType = "Chainmail",
//    physicalDamageReduction = 20,
//    magicalDamageReduction = 10,
//    uniqueItemID = 12358,
//    description = "Heavy chainmail armor specifically designed for berserkers, providing increased protection against physical and magical attacks."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//Consumable_Item berserkerStimulant = new Consumable_Item
//{
//    itemName = "Berserker Stimulant",
//    itemClass = StatEnhancerItem.ItemClass.Berserker,
//    itemType = "Consumable",
//    itemIcon = sprite,
//    healthRestoration = 0,
//    manaRestoration = 0,
//    buff = "Increased Strength and Speed",
//    debuff = "Decreased Defense Power",
//    duration = 3,
//    uniqueItemID = 12359,
//    description = "A powerful stimulant that temporarily increases the user's strength and speed, but also decreases their defense power."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerDagger = new StatEnhancerItem
{
    itemName = "Venomous Dagger",
    itemClass = StatEnhancerItem.ItemClass.Thief,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 5,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12353,
    description = "A wickedly sharp dagger coated in deadly poison, increasing the user's strength by 5 points, dexterity by 10 points, speed by 10 points, and critical hit chance by 10%."
   };AssetDatabase.CreateAsset(statEnhancerDagger, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDagger.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerThrowingKnives = new StatEnhancerItem
{
    itemName = "Master Thief's Throwing Knives",
    itemClass = StatEnhancerItem.ItemClass.Thief,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A set of finely crafted throwing knives favored by skilled thieves, increasing the user's dexterity by 15 points, speed by 10 points, and critical hit chance by 15%."
   };AssetDatabase.CreateAsset(statEnhancerThrowingKnives, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerThrowingKnives.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem stealthPotion = new SpecialAbilityItem
//{
//    itemName = "Stealth Potion",
//    itemClass = StatEnhancerItem.ItemClass.Thief,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    uniqueItemID = 12355,
//    description = "A potion that grants the user temporary invisibility, allowing them to sneak past enemies and steal without being noticed.",
//    specialAbilityName = "Invisibility",
//    specialAbilityDuration = 10,
//    specialAbilityCooldown = 60
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem lockpickKit = new SpecialAbilityItem
//{
//    itemName = "Master Lockpick Kit",
//    itemClass = StatEnhancerItem.ItemClass.Thief,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    uniqueItemID = 12356,
//    description = "A specialized kit containing an array of tools and gadgets used to pick locks and bypass security measures.",
//    specialAbilityName = "Lockpicking",
//    specialAbilityDuration = 5,
//    specialAbilityCooldown = 30
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialAbilityItem smokeBomb = new SpecialAbilityItem
//{
//    itemName = "Smoke Bomb",
//    itemClass = StatEnhancerItem.ItemClass.Thief,
//    itemType = "Special Ability",
//    itemIcon = sprite,
//    uniqueItemID = 12357,
//    description = "A bomb that releases a thick cloud of smoke upon detonation, providing cover for the user to escape or attack enemies unseen.",
//    specialAbilityName = "Smoke Screen",
//    specialAbilityDuration = 5,
//    specialAbilityCooldown = 15
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem lockpickSet = new StatEnhancerItem
{
    itemName = "Master Lockpick Set",
    itemClass = StatEnhancerItem.ItemClass.Thief,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12345,
    description = "A set of expertly crafted lockpicks that increases the user's dexterity by 10 points, speed by 5 points, and accuracy by 5 points."
   };AssetDatabase.CreateAsset(lockpickSet, "Assets/_ScriptableObjects/StatEnhancerItems/lockpickSet.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem shadowCloak = new StatEnhancerItem
{
    itemName = "Shadow Cloak",
    itemClass = StatEnhancerItem.ItemClass.Thief,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 5,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12346,
    description = "A cloak made of shadow-infused fabric that increases the user's dexterity by 10 points, defense power by 5 points, speed by 5 points, and accuracy by 5 points."
   };AssetDatabase.CreateAsset(shadowCloak, "Assets/_ScriptableObjects/StatEnhancerItems/shadowCloak.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem thievesTools = new StatEnhancerItem
{
    itemName = "Thieves' Tools",
    itemClass = StatEnhancerItem.ItemClass.Thief,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12347,
    description = "A set of specialized tools used by thieves, including lockpicks, a grappling hook, and a set of daggers. Increases the user's dexterity by 10 points, speed by 5 points, and accuracy by 5 points."
   };AssetDatabase.CreateAsset(thievesTools, "Assets/_ScriptableObjects/StatEnhancerItems/thievesTools.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerOrb = new StatEnhancerItem
                   {
                       itemName = "Demonic Orb",
                       itemClass = StatEnhancerItem.ItemClass.Warlock,
                        itemType = "Stat Enhancer",
                                       itemIcon = sprite,
                                       healthBoost = 0,
                                       strengthBoost = 0,
                                       dexterityBoost = 10,
                                       intelligenceBoost = 15,
                                       wisdomBoost = 0,
                                       charismaBoost = 0,
                                       defensePowerBoost = 0,
                                       speedBoost = 5,
                                       magicPowerBoost = 20,
                                       criticalHitChanceBoost = 5,
                                       criticalHitDamageBoost = 0,
                                       accuracyBoost = 0,
                                       uniqueItemID = 12353,
                                       description = "A dark and mysterious orb imbued with demonic energy, increasing the user's dexterity by 10 points, intelligence by 15 points, speed by 5 points, magic power by 20 points, and critical hit chance by 5%."
                                      };AssetDatabase.CreateAsset(statEnhancerOrb, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerOrb.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDemonicContract = new StatEnhancerItem
{
    itemName = "Demonic Contract",
    itemClass =StatEnhancerItem.ItemClass.Warlock,
    itemType = "Special Item",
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
    uniqueItemID = 12354,
    description = "A cursed document containing a pact with a powerful demon, granting the user access to forbidden knowledge and dark magic. However, be warned, such power comes with a heavy price."
   };AssetDatabase.CreateAsset(statEnhancerDemonicContract, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicContract.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDemonicAmulet = new StatEnhancerItem
{
    itemName = "Demonic Amulet",
    itemClass =StatEnhancerItem.ItemClass.Warlock,
    itemType = "Defense",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 10,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A twisted and wickedly ornate amulet imbued with demonic energy, increasing the user's defense power by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerDemonicAmulet, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicAmulet.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerDemonicTome = new StatEnhancerItem
                                           {
                       itemName = "Demonic Tome",
                            itemClass =StatEnhancerItem.ItemClass.Warlock,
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
                                               uniqueItemID = 12356,
                                               description = "A dense and ancient tome filled with forbidden knowledge and dark magic spells, allowing the user to tap into the power of the abyss. Use with caution."
                                              };AssetDatabase.CreateAsset(statEnhancerDemonicTome, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicTome.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDemonicFamiliar = new StatEnhancerItem
{
    itemName = "Demonic Familiar",
    itemClass =StatEnhancerItem.ItemClass.Warlock,
    itemType = "Summon",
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
    uniqueItemID = 12357,
    description = "A small and mischievous demon bound to the user's will, aiding them in combat and serving as a source of dark magic. Be warned, these creatures are not to be trusted."
   };AssetDatabase.CreateAsset(statEnhancerDemonicFamiliar, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonicFamiliar.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerInfernalChain = new StatEnhancerItem
                                             {
                           itemName = "Infernal Chain",
                             itemClass =StatEnhancerItem.ItemClass.Warlock,
                                                 itemType = "Equipment",
                                                 itemIcon = sprite,
                                                 healthBoost = 0,
                                                 strengthBoost = 0,
                                                 dexterityBoost = 0,
                                                 intelligenceBoost = 0,
                                                 wisdomBoost = 0,
                                                 charismaBoost = 0,
                                                 defensePowerBoost = 0,
                                                 speedBoost = 0,
                                                 magicPowerBoost = 10,
                                                 criticalHitChanceBoost = 5,
                                                 criticalHitDamageBoost = 10,
                                                 accuracyBoost = 0,
                                                 uniqueItemID = 12358,
                                                 description = "A cursed and smoldering chain imbued with the power of the hellfire, increasing the user's magic power by 10 points, critical hit chance by 5%, and critical hit damage by 10%."
                                                };AssetDatabase.CreateAsset(statEnhancerInfernalChain, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerInfernalChain.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerDemonHeart = new StatEnhancerItem
{
    itemName = "Demon Heart",
    itemClass =StatEnhancerItem.ItemClass.Warlock,
    itemType = "Consumable",
    itemIcon = sprite,
    healthBoost = 50,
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
    uniqueItemID = 12359,
    description = "A pulsating and corrupted heart ripped from a demon's chest, offering a temporary boost in health to the user at the cost of their soul."
   };AssetDatabase.CreateAsset(statEnhancerDemonHeart, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerDemonHeart.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerEagleEyeBow = new StatEnhancerItem
                                           {
                                               itemName = "Eagle Eye Bow",
                                               itemClass = StatEnhancerItem.ItemClass.Archer,
                                               itemType = "Equipment",
                                               itemIcon = sprite,
                                               healthBoost = 0,
                                               strengthBoost = 0,
                                               dexterityBoost = 5,
                                               intelligenceBoost = 0,
                                               wisdomBoost = 0,
                                               charismaBoost = 0,
                                               defensePowerBoost = 0,
                                               speedBoost = 5,
                                               magicPowerBoost = 0,
                                               criticalHitChanceBoost = 5,
                                               criticalHitDamageBoost = 5,
                                               accuracyBoost = 10,
                                               uniqueItemID = 12360,
                                               description = "A sleek and powerful bow imbued with the keen eyesight of an eagle, increasing the user's dexterity by 5 points, speed by 5 points, critical hit chance by 5%, critical hit damage by 5%, and accuracy by 10 points."
                                              };AssetDatabase.CreateAsset(statEnhancerEagleEyeBow, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerEagleEyeBow.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPhoenixFeatherArrows = new StatEnhancerItem
{
    itemName = "Phoenix Feather Arrows",
    itemClass = StatEnhancerItem.ItemClass.Archer,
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
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 12361,
    description = "Arrows imbued with the fiery essence of a phoenix, increasing the user's critical hit chance by 10% and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(statEnhancerPhoenixFeatherArrows, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPhoenixFeatherArrows.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerShadowStealthArrows = new StatEnhancerItem
                                                   {
                                                       itemName = "Shadow Stealth Arrows",
                                                       itemClass = StatEnhancerItem.ItemClass.Archer,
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
                                                       accuracyBoost = 10,
                                                       uniqueItemID = 12362,
                                                       description = "Arrows coated in a special shadow-infused oil, allowing the user to strike with greater stealth and accuracy, increasing accuracy by 10 points."
                                                      };AssetDatabase.CreateAsset(statEnhancerShadowStealthArrows, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerShadowStealthArrows.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem specialPowerQuiverOfInfiniteArrows = new SpecialPowerItem
//{
//    itemName = "Quiver of Infinite Arrows",
//    itemClass = StatEnhancerItem.ItemClass.Archer,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 0,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 0,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12363,
//    description = "A magical quiver that never runs out of arrows, allowing the user to rain down a never-ending barrage of shots on their enemies."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem specialPowerArrowOfSlaying = new SpecialPowerItem
//{
//    itemName = "Arrow of Slaying",
//    itemClass = StatEnhancerItem.ItemClass.Archer,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 0,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 0,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12364,
//    description = "A rare and powerful arrow imbued with ancient magic, capable of slaying even the most formidable of foes with a single shot."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerBow = new StatEnhancerItem
                                   {
                                       itemName = "Elven Longbow",
                                       itemClass = StatEnhancerItem.ItemClass.Archer,
                                       itemType = "Stat Enhancer",
                                       itemIcon = sprite,
                                       healthBoost = 0,
                                       strengthBoost = 10,
                                       dexterityBoost = 15,
                                       intelligenceBoost = 0,
                                       wisdomBoost = 0,
                                       charismaBoost = 0,
                                       defensePowerBoost = 0,
                                       speedBoost = 10,
                                       magicPowerBoost = 0,
                                       criticalHitChanceBoost = 10,
                                       criticalHitDamageBoost = 15,
                                       accuracyBoost = 10,
                                       uniqueItemID = 12353,
                                       description = "A finely crafted elven longbow, increasing the user's strength by 10 points, dexterity by 15 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 15%, and accuracy by 10%."
                                      };AssetDatabase.CreateAsset(statEnhancerBow, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBow.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem poisonArrows = new SpecialPowerItem
//{
//    itemName = "Poison Arrows",
//    itemClass = StatEnhancerItem.ItemClass.Archer,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 0,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 0,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12354,
//    description = "A quiver of poison-tipped arrows, inflicting poison damage to enemies on hit. Lasts for 3 turns."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem rapidFire = new SpecialPowerItem
//{
//    itemName = "Rapid Fire",
//    itemClass = StatEnhancerItem.ItemClass.Archer,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 0,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 0,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12355,
//    description = "A special technique allowing the user to fire multiple arrows in rapid succession, dealing additional damage to enemies."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerFlameWand = new StatEnhancerItem
                                         {
                                             itemName = "Flame Wand",
                                             itemClass = StatEnhancerItem.ItemClass.Pyromancer,
                                             itemType = "Stat Enhancer",
                                             itemIcon = sprite,
                                             healthBoost = 0,
                                             strengthBoost = 0,
                                             dexterityBoost = 10,
                                             intelligenceBoost = 0,
                                             wisdomBoost = 0,
                                             charismaBoost = 0,
                                             defensePowerBoost = 0,
                                             speedBoost = 10,
                                             magicPowerBoost = 15,
                                             criticalHitChanceBoost = 5,
                                             criticalHitDamageBoost = 20,
                                             accuracyBoost = 0,
                                             uniqueItemID = 12353,
                                             description = "A wand imbued with the power of flames, increasing the user's dexterity by 10 points, speed by 10 points, magic power by 15 points, and critical hit chance and damage by 5% and 20% respectively."
                                            };AssetDatabase.CreateAsset(statEnhancerFlameWand, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFlameWand.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerFireRing = new StatEnhancerItem
{
    itemName = "Fire Ring",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 15,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 20,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A ring imbued with the power of flames, increasing the user's intelligence by 15 points, magic power by 20 points, critical hit chance by 10%, and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(statEnhancerFireRing, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerFireRing.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerInfernoAmulet = new StatEnhancerItem
{
    itemName = "Inferno Amulet",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 15,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 25,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 15,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "An amulet imbued with the power of flames, increasing the user's charisma by 15 points, magic power by 25 points, and critical hit chance and damage by 15%."
   };AssetDatabase.CreateAsset(statEnhancerInfernoAmulet, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerInfernoAmulet.asset");         AssetDatabase.SaveAssets();





StatEnhancerItem statEnhancerBoots = new StatEnhancerItem
{
    itemName = "Boots of the Inferno",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A pair of boots imbued with the power of the inferno, increasing the user's wisdom by 10 points, charisma by 5 points, and magic power by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerBoots, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBoots.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem fireBeads = new StatEnhancerItem
{
    itemName = "Fire Beads",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12356,
    description = "Beads imbued with the power of fire, increasing the user's intelligence by 10 points and magic power by 15 points, as well as increasing critical hit chance by 5%."
   };AssetDatabase.CreateAsset(fireBeads, "Assets/_ScriptableObjects/StatEnhancerItems/fireBeads.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem flameBeads = new StatEnhancerItem
{
    itemName = "Flame Beads",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 5,
    intelligenceBoost = 10,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12357,
    description = "Beads imbued with the fierce flames of the phoenix, increasing the user's intelligence by 10 points, dexterity by 5 points, speed by 5 points, and magic power by 15 points, as well as increasing critical hit chance by 5%."
   };AssetDatabase.CreateAsset(flameBeads, "Assets/_ScriptableObjects/StatEnhancerItems/flameBeads.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem infernoBeads = new StatEnhancerItem
{
    itemName = "Inferno Beads",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 5,
    intelligenceBoost = 15,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 20,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12358,
    description = "Beads imbued with the intense heat of an inferno, increasing the user's intelligence by 15 points, dexterity by 5 points, speed by 5 points, magic power by 20 points, and critical hit chance by 10%."
   };AssetDatabase.CreateAsset(infernoBeads, "Assets/_ScriptableObjects/StatEnhancerItems/infernoBeads.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerBroadsword = new StatEnhancerItem
{
    itemName = "Demon Slayer",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12353,
    description = "A powerful broadsword imbued with the ability to slay demons, increasing the user's health by 10 points, strength by 10 points, dexterity by 10 points, speed by 10 points, and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerBroadsword, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBroadsword.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerKatana = new StatEnhancerItem
{
    itemName = "Kusanagi",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 15,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "The legendary katana Kusanagi, increasing the user's strength by 10 points, dexterity by 10 points, speed by 10 points, critical hit chance by 10%, and critical hit damage by 15%."
   };AssetDatabase.CreateAsset(statEnhancerKatana, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerKatana.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerClaymore = new StatEnhancerItem
{
    itemName = "Gram",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 15,
    dexterityBoost = 5,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "The massive claymore Gram, increasing the user's health by 10 points, strength by 15 points, dexterity by 5 points, speed by 5 points, and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerClaymore, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerClaymore.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerRapier = new StatEnhancerItem
{
    itemName = "Rapier of Finesse",
    itemClass = StatEnhancerItem.ItemClass.Warrior,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 5,
    dexterityBoost = 20,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 15,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A slender and elegant rapier, favored by those who rely on speed and precision in combat. Increases the user's strength by 5 points, dexterity by 20 points, speed by 15 points, critical hit chance by 15%, and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(statEnhancerRapier, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRapier.asset");         AssetDatabase.SaveAssets();



//SpecialPowerItem specialPowerKatana = new SpecialPowerItem
//{
//    itemName = "Demonbane",
//    itemClass = "Swordsman",
//    itemType = "Special Power",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 0,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 0,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12354,
//    description = "A powerful katana with the ability to banish demonic foes back to the abyss. Can be used once per battle.",
//    specialPowerName = "Demon Banishment",
//    specialPowerDescription = "Banish a single demon-type enemy back to the abyss, removing them from the battle."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

Consumable_Item healingPotion = new Consumable_Item
{
    itemName = "Healing Potion",
    itemClass ="swordman",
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
   };AssetDatabase.CreateAsset(healingPotion, "Assets/_ScriptableObjects/StatEnhancerItems/healingPotion.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerCutlass = new StatEnhancerItem
                                       {
                                           itemName = "Cutthroat's Cutlass",
                                           itemClass =StatEnhancerItem.ItemClass.Pirate,
                                           itemType = "Stat Enhancer",
                                           itemIcon = sprite,
                                           healthBoost = 0,
                                           strengthBoost = 10,
                                           dexterityBoost = 10,
                                           intelligenceBoost = 0,
                                           wisdomBoost = 0,
                                           charismaBoost = 0,
                                           defensePowerBoost = 5,
                                           speedBoost = 5,
                                           magicPowerBoost = 0,
                                           criticalHitChanceBoost = 10,
                                           criticalHitDamageBoost = 15,
                                           accuracyBoost = 0,
                                           uniqueItemID = 4567,
                                           description = "A sharp and deadly cutlass wielded by ruthless pirates, increasing the user's strength by 10 points, dexterity by 10 points, defense power by 5 points, speed by 5 points, critical hit chance by 10%, and critical hit damage by 15%."
                                          };AssetDatabase.CreateAsset(statEnhancerCutlass, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCutlass.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPistol = new StatEnhancerItem
{
    itemName = "Pirate's Pistol",
    itemClass =StatEnhancerItem.ItemClass.Pirate,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 7890,
    description = "A trusty pistol favored by pirates, increasing the user's dexterity by 15 points, speed by 10 points, critical hit chance by 15%, and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(statEnhancerPistol, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPistol.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerTreasureMap = new StatEnhancerItem
{
    itemName = "Treasure Map",
    itemClass =StatEnhancerItem.ItemClass.Pirate,
    itemType = "Special",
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
    uniqueItemID = 7891,
    description = "A map leading to a hidden treasure, granting the user a chance to discover valuable loot on their adventures."
   };AssetDatabase.CreateAsset(statEnhancerTreasureMap, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTreasureMap.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerParrot = new StatEnhancerItem
{
    itemName = "Pirate's Parrot",
    itemClass =StatEnhancerItem.ItemClass.Pirate,
    itemType = "Special",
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
    specialPowers = "Sneak Attack",
    description = "A loyal parrot companion that can distract enemies and allow the user to perform surprise attacks."
   };AssetDatabase.CreateAsset(statEnhancerParrot, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerParrot.asset");         AssetDatabase.SaveAssets();



//SpecialPowerItem specialPowerParryingDagger = new SpecialPowerItem
//{
//    itemName = "Parrying Dagger",
//    itemClass =StatEnhancerItem.ItemClass.Pirate,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    uniqueItemID = 12354,
//    description = "A small, yet deadly dagger that allows the user to parry enemy attacks and counter with a powerful strike."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem specialPowerGhostShip = new SpecialPowerItem
//{
//    itemName = "Ghost Ship",
//    itemClass =StatEnhancerItem.ItemClass.Pirate,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    uniqueItemID = 12355,
//    description = "A magical ship that can turn invisible and pass through enemy defenses, allowing the user to launch surprise attacks."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();

//SpecialPowerItem specialPowerPirateShipCannon = new SpecialPowerItem
//{
//    itemName = "Pirate Ship Cannon",
//    itemClass =StatEnhancerItem.ItemClass.Pirate,
//    itemType = "Special Power",
//    itemIcon = sprite,
//    uniqueItemID = 12356,
//    description = "A powerful cannon mounted on a pirate ship, capable of devastating enemy ships with a single shot."
//   };AssetDatabase.CreateAsset(charismaElixir1, "Assets/_ScriptableObjects/StatEnhancerItems/CharismaElixir.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerPirateEyePatch = new StatEnhancerItem
                                              {
                                                  itemName = "Pirate's Eye Patch",
                                                  itemClass =StatEnhancerItem.ItemClass.Pirate,
                                                  itemType = "Stat Enhancer",
                                                  itemIcon = sprite,
                                                  healthBoost = 0,
                                                  strengthBoost = 10,
                                                  dexterityBoost = 5,
                                                  intelligenceBoost = 0,
                                                  wisdomBoost = 0,
                                                  charismaBoost = 0,
                                                  defensePowerBoost = 0,
                                                  speedBoost = 0,
                                                  magicPowerBoost = 0,
                                                  criticalHitChanceBoost = 10,
                                                  criticalHitDamageBoost = 0,
                                                  accuracyBoost = 0,
                                                  uniqueItemID = 98765,
                                                  description = "A rugged pirate's eye patch that increases the user's strength by 10 points and critical hit chance by 10%."
                                                 };AssetDatabase.CreateAsset(statEnhancerPirateEyePatch, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateEyePatch.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPirateHook = new StatEnhancerItem
{
    itemName = "Pirate's Hook",
    itemClass =StatEnhancerItem.ItemClass.Pirate,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 15,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 67890,
    description = "A sharp pirate's hook that increases the user's strength by 15 points and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerPirateHook, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateHook.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPirateParrot = new StatEnhancerItem
{
    itemName = "Pirate's Parrot",
    itemClass =StatEnhancerItem.ItemClass.Pirate,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 20,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 10,
    uniqueItemID = 12345,
    description = "A talkative pirate's parrot that increases the user's charisma by 20 points and accuracy by 10%."
   };AssetDatabase.CreateAsset(statEnhancerPirateParrot, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPirateParrot.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerPoison = new StatEnhancerItem
{
    itemName = "Poison Flask",
    itemClass = StatEnhancerItem.ItemClass.Healer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 5,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A flask filled with a deadly poison that increases the user's dexterity by 5 points and critical hit chance by 10%."
   };AssetDatabase.CreateAsset(statEnhancerPoison, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPoison.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerAntidote = new StatEnhancerItem
{
    itemName = "Antidote Elixir",
    itemClass = StatEnhancerItem.ItemClass.Healer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 10,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12355,
    description = "An elixir that neutralizes any poison in the user's system and increases their wisdom by 10 points and accuracy by 5."
   };AssetDatabase.CreateAsset(statEnhancerAntidote, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerAntidote.asset");         AssetDatabase.SaveAssets();


StatEnhancerItem statEnhancerPotion2 = new StatEnhancerItem
{
    itemName = "Potion of Giant Strength",
    itemClass = StatEnhancerItem.ItemClass.Healer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 20,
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
    uniqueItemID = 12354,
    description = "A potion that grants the user an additional 20 points of strength."
   };AssetDatabase.CreateAsset(statEnhancerPotion2, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion2.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerPotion3 = new StatEnhancerItem
{
    itemName = "Potion of Swiftness",
    itemClass = StatEnhancerItem.ItemClass.Healer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 20,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 20,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A potion that grants the user an additional 20 points of dexterity and speed."
   };AssetDatabase.CreateAsset(statEnhancerPotion3, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerPotion3.asset");         AssetDatabase.SaveAssets();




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
   };AssetDatabase.CreateAsset(statEnhancerElixir, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerElixir.asset");         AssetDatabase.SaveAssets();



//StatEnhancerItem statEnhancerTractor = new StatEnhancerItem
//{
//    itemName = "Tractor of the Gods",
//    itemClass = "Farmer",
//    itemType = "Stat Enhancer",
//    itemIcon = sprite,
//    healthBoost = 0,
//    strengthBoost = 10,
//    dexterityBoost = 5,
//    intelligenceBoost = 0,
//    wisdomBoost = 10,
//    charismaBoost = 0,
//    defensePowerBoost = 5,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 10,
//    uniqueItemID = 12352,
//    description = "A enchanted tractor imbued with the strength and wisdom of the gods. Increases the user's strength by 10 points, dexterity by 5 points, wisdom by 10 points, defense power by 5 points, and accuracy by 10%."
//   };AssetDatabase.CreateAsset(statEnhancerTractor, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTractor.asset");         AssetDatabase.SaveAssets();

//StatEnhancerItem statEnhancerHarvestBasket = new StatEnhancerItem
//{
//    itemName = "Basket of the Harvest",
//    itemClass = "Farmer",
//    itemType = "Stat Enhancer",
//    itemIcon = sprite,
//    healthBoost = 10,
//    strengthBoost = 5,
//    dexterityBoost = 0,
//    intelligenceBoost = 0,
//    wisdomBoost = 0,
//    charismaBoost = 0,
//    defensePowerBoost = 5,
//    speedBoost = 0,
//    magicPowerBoost = 0,
//    criticalHitChanceBoost = 0,
//    criticalHitDamageBoost = 0,
//    accuracyBoost = 0,
//    uniqueItemID = 12352,
//    description = "A magical basket that increases the user's health by 10 points, strength by 5 points, and defense power by 5 points. It also has the ability to magically store and preserve any food placed inside it."
//   };AssetDatabase.CreateAsset(statEnhancerHarvestBasket, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerHarvestBasket.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerWand = new StatEnhancerItem
{
    itemName = "Dragon's Claw Wand",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 15,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12353,
    description = "A powerful wand imbued with the magic of a dragon's claw, increasing the user's intelligence by 15 points, wisdom by 10 points, charisma by 5 points, magic power by 10 points, critical hit chance by 5%, and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerWand, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerWand.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerRobe = new StatEnhancerItem
{
    itemName = "Sage's Robe",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 15,
    charismaBoost = 5,
    defensePowerBoost = 5,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12354,
    description = "A finely crafted robe worn by wise sages, increasing the user's intelligence by 10 points, wisdom by 15 points, charisma by 5 points, defense power by 5 points, magic power by 10 points, and accuracy by 5 points."
   };AssetDatabase.CreateAsset(statEnhancerRobe, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRobe.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBook = new StatEnhancerItem
{
    itemName = "Book of Shadows",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 10,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 20,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 5,
    accuracyBoost = 5,
    uniqueItemID = 12355,
    description = "An ancient tome filled with powerful spells and incantations, increasing the user's intelligence by 10 points, wisdom by 10 points, charisma by 10 points, magic power by 20 points, critical hit chance by 5%, and critical hit damage by 5%."
   };AssetDatabase.CreateAsset(statEnhancerBook, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBook.asset");         AssetDatabase.SaveAssets();





StatEnhancerItem statEnhancerScroll = new StatEnhancerItem
{
    itemName = "Enchantment Scroll",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 25,
    wisdomBoost = 20,
    charismaBoost = 15,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 30,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A rare and ancient scroll containing powerful enchantments, increasing the user's intelligence by 25 points, wisdom by 20 points, charisma by 15 points, magic power by 30 points, critical hit chance by 15%, and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerScroll, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerScroll.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerWand1 = new StatEnhancerItem
{
    itemName = "Voldemort's Wand",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 15,
    wisdomBoost = 10,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 20,
    accuracyBoost = 0,
    uniqueItemID = 98765,
    description = "The infamous wand of the dark wizard Voldemort, increasing the user's intelligence by 15 points, wisdom by 10 points, magic power by 15 points, critical hit chance by 10%, and critical hit damage by 20%."
   };AssetDatabase.CreateAsset(statEnhancerWand1, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerWand1.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerCrystalBall = new StatEnhancerItem
{
    itemName = "Crystal Ball of Prophecy",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 15,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 15,
    accuracyBoost = 5,
    uniqueItemID = 56789,
    description = "A rare and powerful crystal ball that grants the user glimpses into the future, increasing their intelligence by 10 points, wisdom by 15 points, magic power by 10 points, critical hit chance by 5%, critical hit damage by 15%, and accuracy by 5%."
   };AssetDatabase.CreateAsset(statEnhancerCrystalBall, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerCrystalBall.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerBook1 = new StatEnhancerItem
{
    itemName = "The Book of the Dead",
    itemClass = StatEnhancerItem.ItemClass.Wizard,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 20,
    wisdomBoost = 20,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 20,
    criticalHitChanceBoost = 15,
    criticalHitDamageBoost = 25,
    accuracyBoost = 10,
    uniqueItemID = 12345,
    description = "An ancient and forbidden tome containing powerful necromantic spells, increasing the user's intelligence by 20 points, wisdom by 20 points, magic power by 20 points, critical hit chance by 15%, critical hit damage by 25%, and accuracy by 10%."
   };AssetDatabase.CreateAsset(statEnhancerBook1, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerBook1.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerGun = new StatEnhancerItem
                                   {
                                       itemName = "Six-Shooter",
                                       itemClass = StatEnhancerItem.ItemClass.Rogue,
                                       itemType = "Stat Enhancer",
                                       itemIcon = sprite,
                                       healthBoost = 0,
                                       strengthBoost = 0,
                                       dexterityBoost = 10,
                                       intelligenceBoost = 0,
                                       wisdomBoost = 0,
                                       charismaBoost = 0,
                                       defensePowerBoost = 0,
                                       speedBoost = 5,
                                       magicPowerBoost = 0,
                                       criticalHitChanceBoost = 5,
                                       criticalHitDamageBoost = 20,
                                       accuracyBoost = 5,
                                       uniqueItemID = 12353,
                                       description = "A trusty six-shooter, increasing the user's dexterity by 10 points, speed by 5 points, critical hit chance by 5%, critical hit damage by 20%, and accuracy by 5%."
                                      };AssetDatabase.CreateAsset(statEnhancerGun, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerGun.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerRope = new StatEnhancerItem
{
    itemName = "Lasso",
    itemClass = StatEnhancerItem.ItemClass.Rogue,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 5,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 0,
    accuracyBoost = 5,
    uniqueItemID = 12354,
    description = "A trusty lasso, increasing the user's strength by 5 points, dexterity by 10 points, speed by 5 points, critical hit chance by 5%, and accuracy by 5%."
   };AssetDatabase.CreateAsset(statEnhancerRope, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRope.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerSpurs = new StatEnhancerItem
{
    itemName = "Spurs of Swiftness",
    itemClass = StatEnhancerItem.ItemClass.Rogue,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 15,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "The magical spurs of swiftness, increasing the user's dexterity by 15 points and speed by 15 points."
   };AssetDatabase.CreateAsset(statEnhancerSpurs, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerSpurs.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem statEnhancerRevolver = new StatEnhancerItem
{
    itemName = "Never-Missing Revolver",
    itemClass = StatEnhancerItem.ItemClass.Rogue,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 0,
    accuracyBoost = 20,
    uniqueItemID = 12355,
    description = "The cursed never-missing revolver, increasing the user's dexterity by 10 points, critical hit chance by 10%, and accuracy by 20%."
   };AssetDatabase.CreateAsset(statEnhancerRevolver, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRevolver.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem statEnhancerTome = new StatEnhancerItem
{
    itemName = "Divine Tome",
    itemClass = StatEnhancerItem.ItemClass.Priest,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12354,
    description = "A tome filled with ancient knowledge and divine magic, increasing the user's intelligence by 10 points, wisdom by 10 points, and magic power by 10 points."
   };AssetDatabase.CreateAsset(statEnhancerTome, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTome.asset");         AssetDatabase.SaveAssets();




        StatEnhancerItem statEnhancerRod = new StatEnhancerItem
        {
            itemName = "Rod of Righteousness",
            itemClass = StatEnhancerItem.ItemClass.Priest,
            itemType = "Stat Enhancer",
            itemIcon = sprite,
                                       healthBoost = 5,
                                       strengthBoost = 0,
                                       dexterityBoost = 0,
                                       intelligenceBoost = 10,
                                       wisdomBoost = 10,
                                       charismaBoost = 5,
                                       defensePowerBoost = 0,
                                       speedBoost = 0,
                                       magicPowerBoost = 10,
                                       criticalHitChanceBoost = 0,
                                       criticalHitDamageBoost = 0,
                                       accuracyBoost = 5,
                                       uniqueItemID = 12353,
                                       description = "The holy rod of righteousness, increasing the user's health by 5 points, intelligence by 10 points, wisdom by 10 points, charisma by 5 points, magic power by 10 points, and accuracy by 5 points."
                                      };AssetDatabase.CreateAsset(statEnhancerRod, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerRod.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem holyTome = new StatEnhancerItem
{
    itemName = "The Holy Tome",
    itemClass = StatEnhancerItem.ItemClass.Priest,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 5,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 102351,
    description = "A sacred book filled with knowledge and divine magic, increasing the user's intelligence by 10 points, wisdom by 10 points, charisma by 5 points, and magic power by 5 points."
   };AssetDatabase.CreateAsset(holyTome, "Assets/_ScriptableObjects/StatEnhancerItems/holyTome.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem holyRelic = new StatEnhancerItem
{
    itemName = "The Holy Relic",
    itemClass = StatEnhancerItem.ItemClass.Priest,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 5,
    charismaBoost = 5,
    defensePowerBoost = 5,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 102352,
    description = "A powerful and holy artifact imbued with divine energy, increasing the user's health by 10 points, wisdom by 5 points, charisma by 5 points, and defense power by 5 points."
   };AssetDatabase.CreateAsset(holyRelic, "Assets/_ScriptableObjects/StatEnhancerItems/holyRelic.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem holyGrail = new StatEnhancerItem
{
    itemName = "The Holy Grail",
    itemClass = StatEnhancerItem.ItemClass.Priest,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 10,
    charismaBoost = 10,
    defensePowerBoost = 0,
    speedBoost = 0,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 102353,
    description = "The legendary and holy grail, increasing the user's wisdom by 10 points, charisma by 10 points, and magic power by 10 points."
   };AssetDatabase.CreateAsset(holyGrail, "Assets/_ScriptableObjects/StatEnhancerItems/holyGrail.asset");         AssetDatabase.SaveAssets();






StatEnhancerItem frostbiteGauntlets = new StatEnhancerItem
                                      {
                                          itemName = "Frostbite Gauntlets",
                                          itemClass = StatEnhancerItem.ItemClass.Pyromancer,
                                          itemType = "Stat Enhancer",
                                          itemIcon = sprite,
                                          healthBoost = 0,
                                          strengthBoost = 5,
                                          dexterityBoost = 10,
                                          intelligenceBoost = 0,
                                          wisdomBoost = 0,
                                          charismaBoost = 0,
                                          defensePowerBoost = 0,
                                          speedBoost = 10,
                                          magicPowerBoost = 10,
                                          criticalHitChanceBoost = 10,
                                          criticalHitDamageBoost = 10,
                                          accuracyBoost = 0,
                                          uniqueItemID = 12345,
                                          description = "These gauntlets imbued with frost magic increase the user's strength by 5 points, dexterity by 10 points, speed by 10 points, magic power by 10 points, critical hit chance by 10%, and critical hit damage by 10%."
                                         };AssetDatabase.CreateAsset(frostbiteGauntlets, "Assets/_ScriptableObjects/StatEnhancerItems/frostbiteGauntlets.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem icicleScepter = new StatEnhancerItem
{
    itemName = "Icicle Scepter",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 5,
    speedBoost = 5,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 5,
    accuracyBoost = 5,
    uniqueItemID = 12346,
    description = "This scepter imbued with ice magic increases the user's intelligence by 10 points, wisdom by 10 points, charisma by 5 points, defense power by 5 points, speed by 5 points, magic power by 15 points, critical hit chance by 5%, critical hit damage by 5%, and accuracy by 5%."
   };AssetDatabase.CreateAsset(icicleScepter, "Assets/_ScriptableObjects/StatEnhancerItems/icicleScepter.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem frozenHeartAmulet = new StatEnhancerItem
{
    itemName = "Frozen Heart Amulet",
    itemClass = StatEnhancerItem.ItemClass.Pyromancer,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 10,
    defensePowerBoost = 10,
    speedBoost = 0,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 12347,
    description = "This amulet imbued with frost magic increases the user's health by 10 points, charisma by 10 points, and defense power by 10 points."
   };AssetDatabase.CreateAsset(frozenHeartAmulet, "Assets/_ScriptableObjects/StatEnhancerItems/frozenHeartAmulet.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem statEnhancerTrap = new StatEnhancerItem
{
    itemName = "Goblin Trap",
    itemClass = StatEnhancerItem.ItemClass.Rogue,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 10,
    intelligenceBoost = 0,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 12355,
    description = "A cunning trap set by a goblin, increasing the user's dexterity by 10 points, speed by 5 points, critical hit chance by 5%, and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(statEnhancerTrap, "Assets/_ScriptableObjects/StatEnhancerItems/statEnhancerTrap.asset");         AssetDatabase.SaveAssets();




StatEnhancerItem fairyDust = new StatEnhancerItem
                             {
                                 itemName = "Fairy Dust",
                                 itemClass = StatEnhancerItem.ItemClass.Paladin,
                                 itemType = "Stat Enhancer",
                                 itemIcon = sprite,
                                 healthBoost = 5,
                                 strengthBoost = 0,
                                 dexterityBoost = 10,
                                 intelligenceBoost = 5,
                                 wisdomBoost = 5,
                                 charismaBoost = 10,
                                 defensePowerBoost = 0,
                                 speedBoost = 15,
                                 magicPowerBoost = 10,
                                 criticalHitChanceBoost = 10,
                                 criticalHitDamageBoost = 0,
                                 accuracyBoost = 10,
                                 uniqueItemID = 45689,
                                 description = "A vial of sparkling fairy dust, increasing the user's dexterity by 10 points, intelligence by 5 points, wisdom by 5 points, charisma by 10 points, speed by 15 points, magic power by 10 points, critical hit chance by 10%, and accuracy by 10%."
                                };AssetDatabase.CreateAsset(fairyDust, "Assets/_ScriptableObjects/StatEnhancerItems/fairyDust.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem fairyWand = new StatEnhancerItem
{
    itemName = "Fairy Wand",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 0,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 10,
    defensePowerBoost = 5,
    speedBoost = 0,
    magicPowerBoost = 15,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 10,
    accuracyBoost = 0,
    uniqueItemID = 45690,
    description = "A shimmering fairy wand, increasing the user's intelligence by 10 points, wisdom by 10 points, charisma by 10 points, defense power by 5 points, magic power by 15 points, and critical hit damage by 10%."
   };AssetDatabase.CreateAsset(fairyWand, "Assets/_ScriptableObjects/StatEnhancerItems/fairyWand.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem fairyWings = new StatEnhancerItem
{
    itemName = "Fairy Wings",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 5,
    dexterityBoost = 5,
    intelligenceBoost = 5,
    wisdomBoost = 5,
    charismaBoost = 10,
    defensePowerBoost = 10,
    speedBoost = 10,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 5,
    accuracyBoost = 5,
    uniqueItemID = 45691,
    description = "A pair of delicate fairy wings, increasing the user's health by 10 points, strength by 5 points, dexterity by 5 points, intelligence by 5 points, wisdom by 5 points, charisma by 10 points, defense power by 10 points, speed by 10 points, magic power by 10 points, critical hit chance by 5%, and critical hit damage by 5%."
   };AssetDatabase.CreateAsset(fairyWings, "Assets/_ScriptableObjects/StatEnhancerItems/fairyWings.asset");         AssetDatabase.SaveAssets();





StatEnhancerItem plasmaCannon = new StatEnhancerItem
{
    itemName = "Plasma Cannon",
    itemClass = StatEnhancerItem.ItemClass.Scifi,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 0,
    strengthBoost = 0,
    dexterityBoost = 15,
    intelligenceBoost = 15,
    wisdomBoost = 0,
    charismaBoost = 0,
    defensePowerBoost = 0,
    speedBoost = 10,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 10,
    accuracyBoost = 15,
    uniqueItemID = 83475,
    description = "A powerful plasma cannon, increasing the user's dexterity by 15 points, intelligence by 15 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 15 points."
   };AssetDatabase.CreateAsset(plasmaCannon, "Assets/_ScriptableObjects/StatEnhancerItems/plasmaCannon.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem powerArmor = new StatEnhancerItem
{
    itemName = "Power Armor",
    itemClass =StatEnhancerItem.ItemClass.Scifi,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 20,
    strengthBoost = 15,
    dexterityBoost = 10,
    intelligenceBoost = 5,
    wisdomBoost = 5,
    charismaBoost = 0,
    defensePowerBoost = 20,
    speedBoost = 5,
    magicPowerBoost = 0,
    criticalHitChanceBoost = 0,
    criticalHitDamageBoost = 0,
    accuracyBoost = 0,
    uniqueItemID = 56289,
    description = "A heavily fortified power armor, increasing the user's health by 20 points, strength by 15 points, dexterity by 10 points, defense power by 20 points, and speed by 5 points."
   };AssetDatabase.CreateAsset(powerArmor, "Assets/_ScriptableObjects/StatEnhancerItems/powerArmor.asset");         AssetDatabase.SaveAssets();



StatEnhancerItem laserGun = new StatEnhancerItem
                            {
                                itemName = "Laser Gun",
                                itemClass =StatEnhancerItem.ItemClass.Scifi,
                                itemType = "Stat Enhancer",
                                itemIcon = sprite,
                                healthBoost = 5,
                                strengthBoost = 10,
                                dexterityBoost = 10,
                                intelligenceBoost = 10,
                                wisdomBoost = 5,
                                charismaBoost = 5,
                                defensePowerBoost = 5,
                                speedBoost = 10,
                                magicPowerBoost = 5,
                                criticalHitChanceBoost = 10,
                                criticalHitDamageBoost = 10,
                                accuracyBoost = 10,
                                uniqueItemID = 12345,
                                description = "A futuristic laser gun, increasing the user's strength by 10 points, dexterity by 10 points, intelligence by 10 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 10 points."
                               };AssetDatabase.CreateAsset(laserGun, "Assets/_ScriptableObjects/StatEnhancerItems/laserGun.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem spaceSuit = new StatEnhancerItem
{
    itemName = "Space Suit",
    itemClass =StatEnhancerItem.ItemClass.Scifi,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 5,
    dexterityBoost = 5,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 10,
    speedBoost = 5,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 5,
    accuracyBoost = 5,
    uniqueItemID = 54321,
    description = "A high-tech space suit, increasing the user's health by 10 points, intelligence by 10 points, wisdom by 10 points, defense power by 10 points, magic power by 10 points, and critical hit chance by 5%."
   };AssetDatabase.CreateAsset(spaceSuit, "Assets/_ScriptableObjects/StatEnhancerItems/spaceSuit.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem cyberneticEnhancements = new StatEnhancerItem
{
    itemName = "Cybernetic Enhancements",
    itemClass =StatEnhancerItem.ItemClass.Scifi,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 10,
    dexterityBoost = 10,
    intelligenceBoost = 10,
    wisdomBoost = 10,
    charismaBoost = 5,
    defensePowerBoost = 5,
    speedBoost = 10,
    magicPowerBoost = 5,
    criticalHitChanceBoost = 10,
    criticalHitDamageBoost = 10,
    accuracyBoost = 10,
    uniqueItemID = 23456,
    description = "Advanced cybernetic enhancements, increasing the user's health by 10 points, strength by 10 points, dexterity by 10 points, intelligence by 10 points, wisdom by 10 points, speed by 10 points, critical hit chance by 10%, critical hit damage by 10%, and accuracy by 10 points."
   };AssetDatabase.CreateAsset(cyberneticEnhancements, "Assets/_ScriptableObjects/StatEnhancerItems/cyberneticEnhancements.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem holyWater = new StatEnhancerItem
{
    itemName = "Holy Water",
    itemClass = StatEnhancerItem.ItemClass.Priest,
    itemType = "Stat Enhancer",
    itemIcon = sprite,
    healthBoost = 10,
    strengthBoost = 5,
    dexterityBoost = 5,
    intelligenceBoost = 5,
    wisdomBoost = 10,
    charismaBoost = 10,
    defensePowerBoost = 10,
    speedBoost = 5,
    magicPowerBoost = 10,
    criticalHitChanceBoost = 5,
    criticalHitDamageBoost = 5,
    accuracyBoost = 5,
    uniqueItemID = 45692,
    description = "A vial of holy water, increasing the user's health by 10 points, strength by 5 points, dexterity by 5 points, intelligence by 5 points, wisdom by 10 points, charisma by 10 points, defense power by 10 points, speed by 5 points, magic power by 10 points, critical hit chance by 5%, and critical hit damage by 5%."
   };AssetDatabase.CreateAsset(holyWater, "Assets/_ScriptableObjects/StatEnhancerItems/holyWater.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem poisonDartStatEnhancerItem = new StatEnhancerItem
{
    itemName = "Poison Dart",
    itemClass = StatEnhancerItem.ItemClass.Thief,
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
   };AssetDatabase.CreateAsset(poisonDartStatEnhancerItem, "Assets/_ScriptableObjects/StatEnhancerItems/poisonDartStatEnhancerItem.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem laserGunStatEnhancerItem = new StatEnhancerItem
{
    itemName = "Laser Gun",
    itemClass =StatEnhancerItem.ItemClass.Scifi,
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
   };AssetDatabase.CreateAsset(laserGunStatEnhancerItem, "Assets/_ScriptableObjects/StatEnhancerItems/laserGunStatEnhancerItem.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem holyAura = new StatEnhancerItem
                            {
                                itemName = "Holy Aura",
                                itemClass = StatEnhancerItem.ItemClass.Paladin,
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
                               };AssetDatabase.CreateAsset(holyAura, "Assets/_ScriptableObjects/StatEnhancerItems/holyAura.asset");         AssetDatabase.SaveAssets();

        Consumable_Item divineSmite = new Consumable_Item
        {
            itemName = "Divine Smite",
            itemClass = "Paladin",
    itemType = "Destructive Consumable",
    itemIcon = sprite,
    damage = 100,
    areaOfEffectRadius = 0,
    uniqueItemID = 12346,
    description = "A mighty strike infused with holy magic, dealing 100 points of damage to a single enemy."
   };AssetDatabase.CreateAsset(divineSmite, "Assets/_ScriptableObjects/Consumable_Items/divineSmite.asset");         AssetDatabase.SaveAssets();

StatEnhancerItem holyShield = new StatEnhancerItem
{
    itemName = "Holy Shield",
    itemClass = StatEnhancerItem.ItemClass.Paladin,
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
   };AssetDatabase.CreateAsset(holyShield, "Assets/_ScriptableObjects/StatEnhancerItems/holyShield.asset");         AssetDatabase.SaveAssets();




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
        }; AssetDatabase.CreateAsset(holyGrenade, "Assets/_ScriptableObjects/Consumable_Items/holyGrenade.asset"); AssetDatabase.SaveAssets();



        Consumable_Item iceSpear = new Consumable_Item
        {
            itemName = "Ice Spear",
            itemClass = "Pyromancer",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            
            freezeDuration = 5,
            uniqueItemID = 12346,
            description = "A spear imbued with icy magic, dealing 40 points of damage and freezing enemies for 5 seconds."
        }; AssetDatabase.CreateAsset(iceSpear, "Assets/_ScriptableObjects/Consumable_Items/iceSpear.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(holyLight, "Assets/_ScriptableObjects/Consumable_Items/holyLight.asset"); AssetDatabase.SaveAssets();

        Consumable_Item shadowClone = new Consumable_Item
        {
            itemName = "Shadow Clone",
            itemClass = "Assassin",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            damage = 50,
            uniqueItemID = 12348,
            description = "A shadowy clone of the user, dealing 50 points of damage and lasting for 10 seconds."
        }; AssetDatabase.CreateAsset(shadowClone, "Assets/_ScriptableObjects/Consumable_Items/shadowClone.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(flameThrower, "Assets/_ScriptableObjects/Consumable_Items/flameThrower.asset"); AssetDatabase.SaveAssets();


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
        }; AssetDatabase.CreateAsset(iceBlast, "Assets/_ScriptableObjects/Consumable_Items/iceBlast.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(holyNova, "Assets/_ScriptableObjects/Consumable_Items/holyNova.asset"); AssetDatabase.SaveAssets();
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
        }; AssetDatabase.CreateAsset(acidSpray, "Assets/_ScriptableObjects/Consumable_Items/acidSpray.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(shadowBolt, "Assets/_ScriptableObjects/Consumable_Items/shadowBolt.asset"); AssetDatabase.SaveAssets();


        Consumable_Item holySmite = new Consumable_Item
        {
            itemName = "Holy Smite",
            itemClass = "Paladin",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            damage = 75,
            uniqueItemID = 12347,
            description = "A powerful blast of holy energy, dealing 75 points of damage to a single target and potentially stunning them for a short duration."
        }; AssetDatabase.CreateAsset(holySmite, "Assets/_ScriptableObjects/Consumable_Items/holySmite.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(divineIntervention, "Assets/_ScriptableObjects/Consumable_Items/divineIntervention.asset"); AssetDatabase.SaveAssets();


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
        }; AssetDatabase.CreateAsset(holySpear, "Assets/_ScriptableObjects/Consumable_Items/holySpear.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(lightningSpear, "Assets/_ScriptableObjects/Consumable_Items/lightningSpear.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(flamingSpear, "Assets/_ScriptableObjects/Consumable_Items/flamingSpear.asset"); AssetDatabase.SaveAssets();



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
        }; AssetDatabase.CreateAsset(explosiveBolts, "Assets/_ScriptableObjects/Consumable_Items/explosiveBolts.asset"); AssetDatabase.SaveAssets();

        Consumable_Item poisonBolts = new Consumable_Item
        {
            itemName = "Poison Bolts",
            itemClass = "Archer",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            damage = 20,
            uniqueItemID = 34567,
            description = "Bolts coated in a deadly poison, dealing 20 points of damage over a 10-second duration to enemies hit by them."
        }; AssetDatabase.CreateAsset(poisonBolts, "Assets/_ScriptableObjects/Consumable_Items/poisonBolts.asset"); AssetDatabase.SaveAssets();

        Consumable_Item flamingBolts = new Consumable_Item
        {
            itemName = "Flaming Bolts",
            itemClass = "Archer",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            damage = 25,
            uniqueItemID = 45678,
            description = "Bolts set ablaze with fire magic, dealing 25 points of damage over a 5-second duration to enemies hit by them."
        }; AssetDatabase.CreateAsset(flamingBolts, "Assets/_ScriptableObjects/Consumable_Items/flamingBolts.asset"); AssetDatabase.SaveAssets();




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
        }; AssetDatabase.CreateAsset(spicyStew, "Assets/_ScriptableObjects/Consumable_Items/spicyStew.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(poisonCake, "Assets/_ScriptableObjects/Consumable_Items/poisonCake.asset"); AssetDatabase.SaveAssets();

        Consumable_Item explosivePie = new Consumable_Item
        {
            itemName = "Explosive Pie",
            itemClass = "Chef",
            itemType = "Destructive Consumable",
            itemIcon = sprite,
            
            areaOfEffectRadius = 10,
            uniqueItemID = 23456,
            description = "A pie packed with explosive filling, capable of dealing 40 points of damage to enemies within a 10-unit radius."
        }; AssetDatabase.CreateAsset(explosivePie, "Assets/_ScriptableObjects/Consumable_Items/explosivePie.asset"); AssetDatabase.SaveAssets();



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
        }; AssetDatabase.CreateAsset(fireBomb, "Assets/_ScriptableObjects/Consumable_Items/fireBomb.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(iceShard, "Assets/_ScriptableObjects/Consumable_Items/iceShard.asset"); AssetDatabase.SaveAssets();

        Consumable_Item lightningBolt = new Consumable_Item
        {
            itemName = "Lightning Bolt",
            itemClass = "Aeromancer",
            itemType = "Consumable",
            itemIcon = sprite,
            
            stunDuration = 3,
            uniqueItemID = 84736,
            description = "A bolt of lightning summoned from the sky, dealing 40 points of damage to a single enemy and stunning them for 3 seconds."
        }; AssetDatabase.CreateAsset(lightningBolt, "Assets/_ScriptableObjects/Consumable_Items/lightningBolt.asset"); AssetDatabase.SaveAssets();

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
        }; AssetDatabase.CreateAsset(poisonDart, "Assets/_ScriptableObjects/Consumable_Items/poisonDart.asset"); AssetDatabase.SaveAssets();




    }
#endif 
    // Update is called once per frame
    void Update()
    {
        
    }
}
