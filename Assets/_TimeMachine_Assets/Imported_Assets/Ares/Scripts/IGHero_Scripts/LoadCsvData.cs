using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEditor;
using static Ares.Examples.Villain;
using System.Linq;

namespace Ares.Examples
{
    class CSV_column_ids_for_Hero
    {
        public const int HeroID = 0; // Hero ID
        public const int Nickname = 1; // Nickname
        public const int HeroClass = 2; // Hero Class
        public const int HeroName = 3; // Hero Name
        public const int AbilityDescription = 4; // Ability Description
        public const int AbilityActionsID = 5; // Ability Actions ID
        public const int StatEnhancerItems = 6; // Stat Enhancer Items
        public const int HP = 7; // HP
        public const int Strength = 8; // Strength
        public const int DefendStrength = 9; // Defend Strength
        public const int Speed = 10; // Speed
        public const int GemReward = 11; // Gem Reward
        public const int CoinReward = 12; // Coin Reward
    }
    class CSV_column_ids_for_VillainAbility
    {
        public const int VillainAbilityActionID = 0; // Villain Ability Action ID
        public const int VillainAbilityActionName = 1; // Villain Ability Action Name
        public const int VillainAbilityActionType = 2; // Villain Ability Action Type
        public const int VillainAbilityValueType = 3; // Villain Ability Value Type
        public const int VillainAbilityValue = 4; // Villain Ability Value
        public const int InflictionChancesPercentage = 5; // Infliction Chances Percentage
        public const int TargetType = 6; // Target Type
        public const int VillainAbilityDescription = 7; // Villain Ability Description
    }
    class CSV_column_ids_for_Villain
    {
        public const int VillainID = 0; // Villain ID
        public const int VillainName = 1; // Villain Name
        public const int VillainType = 2; // Villain Type
        public const int HP = 4; // HP
        public const int AttackStrength = 5; // Attack Strength
        public const int DefendStrength = 6; // Defend Strength
        public const int Speed = 7; // Speed
        public const int RegularVillainAbilityActionIDs = 8; // Regular Villain Ability Action IDs
        public const int AbilityDescription = 9; // Ability Description
        public const int VillainNickname = 10; // Villain Nickname
        public const int RewardXP = 11; // Reward XP
    }
    public class CSV_column_ids_for_StatEnhancerItem
    {
        public const int ItemID = 0; // Item ID
        public const int ItemName = 1; // Item Name
        public const int ItemClass = 2; // Item Class
        public const int HealthBoost = 3; // Health Boost
        public const int StrengthBoost = 4; // Strength Boost
        public const int DefensePowerBoost = 5; // Defense Power Boost
        public const int SpeedBoost = 6; // Speed Boost
        public const int StatEnhancementDescription = 7; // Stat Enhancement Description
        public const int itemPrice = 8;

    }
    public class CSV_column_ids_for_HeroAbilityAction
    {
        public const int HeroAbilityActionID = 0; // Hero Ability Action ID
        public const int HeroAbilityActionName = 1; // Hero Ability Action Name
        public const int HeroAbilityActionType = 2; // Hero Ability Action Type
        public const int HeroAbilityDescription = 3; // Hero Ability Description
        public const int HeroAbilityValueType = 4; // Hero Ability Value Type
        public const int HeroAbilityValue = 5; // Hero Ability Value
        public const int InflictionChancesPercentage = 6; // Infliction Chances Percentage
        public const int TargetType = 7; // Target Type
    }
    public class CSV_column_ids_for_ConsumableItems_Abiities
    {
        public const int ConsumableItemActionID = 0; // Consumable Item Action ID
        public const int ConsumableItemActionName = 1; // Consumable Item Action Name
        public const int ConsumableItemActionType = 2; // Consumable Item Action Type
        public const int ConsumableItemValueType = 3; // Consumable Item Value Type
        public const int ConsumableItemValue = 4; // Consumable Item Value
        public const int InflictionChancesPercentage = 5; // Infliction Chances Percentage
        public const int TargetType = 6; // Target Type
        public const int ShortDescription = 7; // Short Description
    }
    public class CSV_column_ids_for_Consumable_Items
    {
        public const int ItemID = 0; // Item ID
        public const int ItemName = 1; // Item Name
        public const int ConsumableItemActionsIDs = 2; // Consumable Item Actions ID
        public const int ConsumableItemDescription = 3; // Consumable Item Description
        public const int ConsumableItemClasses = 4; // Consumable Item Classes
        public const int ConsumableItemNickName = 5; //nick_name
        public const int itemPrice = 6;

    }

    [CreateAssetMenu(fileName = "CSVData", menuName = "IGHero/CSVData")]
    /// <summary>A scriptable object for loading CSV data.</summary>
    public class LoadCsvData : ScriptableObject
    {
      //  [SerializeField] private StatEnhancerItem[] statEnhancerItems ;

       // [SerializeField] private Consumable_Item[] items;
        [SerializeField] private HeroesData heroesData;
        [SerializeField] private VillainsData villainsData;

        public HeroesData HeroesData { get => heroesData; set => heroesData = value; }
        public VillainsData VillainsData { get => villainsData; set => villainsData = value; }

        private TMPro.TextMeshProUGUI debugText;
        /// <summary>Initializes the CSV data.</summary>
        /// <remarks>
        /// This method sets the hero abilities, villain abilities, consumable item data, other battle values, actor type combinations, and default player preference data.
        /// </remarks>
        public void InitCSVData(TMPro.TextMeshProUGUI text)
        {
            debugText = text;
            Debug.Log("InitCSVData");
            debugText.text = "InitCSVData";
            if (Directory.Exists(Application.dataPath + "/_TimeMachine_Assets/CSVs"))
            {
                Debug.Log("Path Found");
                debugText.text = "Path Found";

#if UNITY_EDITOR
                SetStatEnhancerItems();
                SetConsumableItemAbilityActions();
                SetHeroAbilities();
                SetVillainAbilities();

                ResetHeroesData();
              


#endif

            }

        }

        private void SetConsumableItemAbilityActions()
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/Consumable_Item_Abililty_Actions.csv";
            if (!File.Exists(path))
            {
                return;
            }
            Debug.Log("In Consumable_Item_Abililty_Actions ...");
             /* 
             * consumable_item_action_id,
             * consumable_item_action_name,
             * consumable_item_action_type,
             * consumable_item_value_type,
             * consumable_item_value,
             * infliction_chances_percentage,
             * target_type,
             * short_description,
           
            */

            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }

            Hero.HeroAbilityAction[] allAbilitiesInConsumableItems = new Hero.HeroAbilityAction[parsedRows.Count-1];

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {
                List<string> row = parsedRows[i + 1];
                
            //    heroesData.consumable_Items[i].uniqueItemID = int.Parse(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionID]);
            //    heroesData.consumable_Items[i].itemName = row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionName];
            ////    heroesData.consumable_Items[i].description = row[CSV_column_ids_for_ConsumableItems_Abiities.ShortDescription];

            //    heroesData.consumable_Items[i].SetAbilityActionType(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionType],heroesData.afflictionsDictionary);

            //    heroesData.consumable_Items[i].SetPowerValueType(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemValueType], row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemValue]);

            //    heroesData.consumable_Items[i].SetHitChance(int.Parse(row[CSV_column_ids_for_ConsumableItems_Abiities.InflictionChancesPercentage]));
            //    heroesData.consumable_Items[i].SetTargetType(row[CSV_column_ids_for_ConsumableItems_Abiities.TargetType]);



                allAbilitiesInConsumableItems[i] = new Hero.HeroAbilityAction();
                allAbilitiesInConsumableItems[i].heroAbilityActionId = int.Parse(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionID]);
                allAbilitiesInConsumableItems[i].heroAbilityActionName = row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionName];
                allAbilitiesInConsumableItems[i].SetAbilityActionType(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemActionType], HeroesData.afflictionsDictionary);
                allAbilitiesInConsumableItems[i].heroAbilitydescription = row[CSV_column_ids_for_ConsumableItems_Abiities.ShortDescription];
                allAbilitiesInConsumableItems[i].SetPowerValueType(row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemValueType], row[CSV_column_ids_for_ConsumableItems_Abiities.ConsumableItemValue]);
                allAbilitiesInConsumableItems[i].SetHitChance(float.Parse(row[CSV_column_ids_for_ConsumableItems_Abiities.InflictionChancesPercentage]));
                allAbilitiesInConsumableItems[i].SetTargetType(row[CSV_column_ids_for_ConsumableItems_Abiities.TargetType]);

            }

            SetConsumableItemData(HeroesData.consumable_Items, allAbilitiesInConsumableItems);
        }


        /// <summary>Sets the data for consumable items from a CSV file.</summary>
        /// <remarks>The CSV file should be located at Application.dataPath/CSVs/ConsumableItem.csv.</remarks>
        /// <remarks>If the file doesn't exist, this method does nothing.</remarks>
        private void SetConsumableItemData(List<Consumable_Item> consumable_Items, Hero.HeroAbilityAction[] allAbilitiesInConsumableItems)
        {

            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/ConsumableItem.csv";

            if (!File.Exists(path))
            {
                return;
            }

            /*
               * item_id,
               * item_name,
               * consumable_item_actions_ids, 
               * consumable_item_description, 
               * consumable_item_classes
                *nick_name
             */
            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }
            for (var i = 0; i < parsedRows.Count - 1; i++)
            {
                List<string> row = parsedRows[i + 1];
                var itemActionIdsString = row[CSV_column_ids_for_Consumable_Items.ConsumableItemActionsIDs];
                HeroesData.consumable_Items[i].uniqueItemID = int.Parse(row[CSV_column_ids_for_Consumable_Items.ItemID]);
                HeroesData.consumable_Items[i].itemName = row[CSV_column_ids_for_Consumable_Items.ItemName];
                HeroesData.consumable_Items[i].itemClasses = HeroesData.consumable_Items[i].GetItemClasses(row[CSV_column_ids_for_Consumable_Items.ConsumableItemClasses]);

                HeroesData.consumable_Items[i].description = row[CSV_column_ids_for_Consumable_Items.ConsumableItemDescription];
                HeroesData.consumable_Items[i].itemNickName = row[CSV_column_ids_for_Consumable_Items.ConsumableItemNickName];

                HeroesData.consumable_Items[i].price = int.Parse(row[CSV_column_ids_for_Consumable_Items.itemPrice]);

                if (itemActionIdsString.Length > 0)
                {
                    int[] abilityActionIds = Array.ConvertAll(itemActionIdsString.Split('|'), int.Parse);
                    HeroesData.consumable_Items[i].itemActions = new Hero.HeroAbilityAction[abilityActionIds.Length];
                    Debug.Log("heroAbilityActions.Length" + allAbilitiesInConsumableItems.Length);
                    HeroesData.consumable_Items[i].itemDescriptionForBattle = "";
                    for (var action = 0; action < allAbilitiesInConsumableItems.Length; action++)
                    {
                        for (var j = 0; j < abilityActionIds.Length; j++)
                        {

                            if (abilityActionIds[j] == allAbilitiesInConsumableItems[action].heroAbilityActionId)
                            {

                                HeroesData.consumable_Items[i].itemDescriptionForBattle = HeroesData.consumable_Items[i].itemDescriptionForBattle + allAbilitiesInConsumableItems[action].heroAbilitydescription + "\n";
                                HeroesData.consumable_Items[i].itemActions[j] = allAbilitiesInConsumableItems[action];
                            }


                        }

                    }
                 //   Debug.Log("ConsumableItem Name:" + HeroesData.consumable_Items[i].itemNickName + "    itemDescriptionForBattle" + HeroesData.consumable_Items[i].itemDescriptionForBattle);

                }

                if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "REMOVE_CONFUSION_STATUS_EFFECT")
                {
                    HeroesData.consumable_Items[i].itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Confusion;



                }
                else if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "REMOVE_SLOWNESS_STATUS_EFFECT")
                {
                    HeroesData.consumable_Items[i].itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Slowness;


                }
                else if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "REMOVE_TIREDNESS_STATUS_EFFECT")
                {
                    HeroesData.consumable_Items[i].itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Tiredness;

                }
                else if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "REVIVE")
                {
                    HeroesData.consumable_Items[i].itemData.reviveHero = true;

                }
                else if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "HALF_REVIVE")
                {
                    HeroesData.consumable_Items[i].itemData.halfReviveHero = true;
                }
                else if (row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType] == "INVISIBLE")
                {

                    HeroesData.consumable_Items[i].itemData.Invisible = true;
                    Debug.Log("Invisible Work");
                }

                HeroesData.consumable_Items[i].SetItemAbility(HeroesData.consumable_Items[i].uniqueItemID);

#if UNITY_EDITOR
                EditorUtility.SetDirty(HeroesData.consumable_Items[i]);

#endif
            }
#if UNITY_EDITOR
            EditorUtility.SetDirty(HeroesData);

#endif

           
        }

        /// <summary>Sets the abilities of the hero based on the data in a CSV file.</summary>
        /// <remarks>The CSV file should be located in the application's data path under the folder CSVs and named HeroAbilityAction.csv.</remarks>
        /// <remarks>The CSV file should have the following columns: heroAbilityActionId, heroAbilityActionName, abilityActionType, heroAbilitydescription, powerValueType, powerValue, hitChance, targetType.</remarks>
        private void SetHeroAbilities()
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/HeroAbilityAction.csv";
            if (!File.Exists(path))
            {
                return;
            }
            /*
             * hero_ability_action_id,
             * hero_ability_action_name,
             * hero_ability_action_type,
             * hero_ability_description,
             * hero_ability_value_type,
             * hero_ability_value,
             * infliction_chances_percentage,
             * target_type
            */
            Debug.Log(" In setting Heroes Data ");
            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }
            var heroAbilityActions = new Hero.HeroAbilityAction[rows.Length - 1];

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {
                List<string> row = parsedRows[i + 1];


                heroAbilityActions[i] = new Hero.HeroAbilityAction();
                heroAbilityActions[i].heroAbilityActionId = int.Parse(row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionID]);
                heroAbilityActions[i].heroAbilityActionName = row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionName];
                heroAbilityActions[i].SetAbilityActionType(row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityActionType],HeroesData.afflictionsDictionary);
                heroAbilityActions[i].heroAbilitydescription = row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityDescription];
                heroAbilityActions[i].SetPowerValueType(row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityValueType], row[CSV_column_ids_for_HeroAbilityAction.HeroAbilityValue]);
                heroAbilityActions[i].SetHitChance(int.Parse(row[CSV_column_ids_for_HeroAbilityAction.InflictionChancesPercentage]));
                heroAbilityActions[i].SetTargetType(row[CSV_column_ids_for_HeroAbilityAction.TargetType]);
                //heroAbilityActions[i].SetAbilityAfflictionData(heroesData.afflictionsDictionary);

                //     heroAbilityActions[i].afflictionType = AfflictionData.AfflictionType.None;
            }

            SetHeroes(heroAbilityActions);
        }

        /// <summary>Sets the heroes' attributes based on the data in the Hero.csv file.</summary>
        /// <remarks>
        /// The method reads the data from the Hero.csv file and sets the attributes of each hero accordingly.
        /// If the file doesn't exist, the method returns without doing anything.
        /// </remarks>
        private void SetHeroes(Hero.HeroAbilityAction[] heroAbilityActions)
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/Hero.csv";

            if (!File.Exists(path))
            {
                return;
            }
            Debug.Log(" In setting Heroes Data ");
            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {

                //  var column = rows[i + 1].Split(',');
                //     var currentColumn = 6;
                List<string> row = parsedRows[i + 1];
                /* hero_id,-------------0
                 * hero_name, -------------1
                 * hero_level,-------------2
                 * xp,  --------------------3
                 * hp,----------------------4
                 * strength,----------------5
                 * defend_strength,---------6
                 * speed,-------------------7
                 * ability_actions_id,-------------8
                 * ability_description,-------------9
                 * hero_class,-------------10
                 * nickname,-------------11
                 * gem_reward,-------------12
                 * coin_reward,-------------13
                 * stat_enhancer_items-------------14
                */

                HeroesData.data[i].heroId = int.Parse( row[CSV_column_ids_for_Hero.HeroID]);  
                HeroesData.data[i].characterName = row[CSV_column_ids_for_Hero.HeroName];
                HeroesData.data[i].heroLevel = 1;
                HeroesData.data[i].heroXp = 1;
                HeroesData.data[i].maxHP = int.Parse(row[CSV_column_ids_for_Hero.HP]);
                HeroesData.data[i].strength = int.Parse(row[CSV_column_ids_for_Hero.Strength]);
                HeroesData.data[i].defensePower = int.Parse(row[CSV_column_ids_for_Hero.DefendStrength]);
                HeroesData.data[i].speed = int.Parse(row[CSV_column_ids_for_Hero.Speed]);
                var regularAbilityActionIdString = row[CSV_column_ids_for_Hero.AbilityActionsID];
                HeroesData.data[i].abilitiesDescription = row[CSV_column_ids_for_Hero.AbilityDescription];
                HeroesData.data[i].characterClass = (CharacterClass)Enum.Parse(typeof(CharacterClass), row[CSV_column_ids_for_Hero.HeroClass].Replace("\"", ""));
                HeroesData.data[i].SetHeroType(row[CSV_column_ids_for_Hero.HeroClass]);
                HeroesData.data[i].characterNickName = row[CSV_column_ids_for_Hero.Nickname];
                HeroesData.data[i].gemReward = int.Parse(row[CSV_column_ids_for_Hero.GemReward]);
                HeroesData.data[i].coinReward = int.Parse(row[CSV_column_ids_for_Hero.CoinReward]);
                Array statEnhancerItemsArray = Array.ConvertAll(row[CSV_column_ids_for_Hero.StatEnhancerItems].Replace("\"", "").Split('|'), int.Parse);

 
                if (regularAbilityActionIdString.Length > 0)
                {
                    int[] regularAttackIds = Array.ConvertAll(regularAbilityActionIdString.Split('|'), int.Parse);
                    HeroesData.data[i].heroAbilityAction_RegularAttack = new Hero.HeroAbilityAction[regularAttackIds.Length];

                    for (var action = 0; action < heroAbilityActions.Length; action++)
                    {
                        for (var j = 0; j < regularAttackIds.Length; j++)
                        {
                            if (regularAttackIds[j] == heroAbilityActions[action].heroAbilityActionId)
                            {
                                HeroesData.data[i].heroAbilityAction_RegularAttack[j] = heroAbilityActions[action];
                            }
                        }
                    }
                }

                heroesData.data[i].enchancerItems = new List<StatEnhancerItem>();
                foreach (int i2 in statEnhancerItemsArray)
                {
                    heroesData.data[i].enchancerItems.Add(HeroesData.itemsData[i2-1]);
                }


            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(HeroesData);
#endif
            //playerPrefData.SetHeroesData(heroes);
        }

        /// <summary>Sets the abilities of the villain.</summary>
        /// <remarks>
        /// This method reads a CSV file containing the villain's ability actions and sets them accordingly.
        /// </remarks>
        private void SetVillainAbilities()
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/VillainAbilityAction.csv";

            if (!File.Exists(path))
            {
                return;
            }

            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }

            var villainAbilityActions = new Villain.VillainAbilityAction[rows.Length - 1];

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {

                //  var column = rows[i + 1].Split(',');
                //     var currentColumn = 6;
                
                List<string> row = parsedRows[i+1];

                villainAbilityActions[i] = new Villain.VillainAbilityAction();
                villainAbilityActions[i].villainAbilityActionId = int.Parse(row[CSV_column_ids_for_VillainAbility.VillainAbilityActionID]);
                villainAbilityActions[i].villainAbilityActionName = row[CSV_column_ids_for_VillainAbility.VillainAbilityActionName];
                villainAbilityActions[i].SetAbilityActionType(row[CSV_column_ids_for_VillainAbility.VillainAbilityActionType], VillainsData.afflictionsDictionary);
                villainAbilityActions[i].SetPowerValueType(row[CSV_column_ids_for_VillainAbility.VillainAbilityValueType], row[CSV_column_ids_for_VillainAbility.VillainAbilityValue]);
                villainAbilityActions[i].SetHitChance(int.Parse(row[CSV_column_ids_for_VillainAbility.InflictionChancesPercentage]));
                villainAbilityActions[i].SetTargetType(row[CSV_column_ids_for_VillainAbility.TargetType]);
                villainAbilityActions[i].villainAbilitydescription = row[CSV_column_ids_for_VillainAbility.VillainAbilityDescription];

            }

            SetVillains(villainAbilityActions);
        }


        private void SetStatEnhancerItems()
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/StatEnhancerItems.csv";

            if (!File.Exists(path))
            {
                return;
            }
            Debug.Log(" In setting Heroes Data ");

            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>();

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {

                List<string> row = parsedRows[i+1];

                /*
                 * 
                 * item_id,------------------------0
                 * item_name,------------------------1
                 * item_class,------------------------2
                 * health_boost,------------------------3
                 * strength_boost,------------------------4
                 * defense_power_boost,-------------------5
                 * speed_boost,---------------------------6
                 * stat_enhancement_description-----------7
                */
                HeroesData.itemsData[i].uniqueItemID = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.ItemID]);
                HeroesData.itemsData[i].itemName = row[CSV_column_ids_for_StatEnhancerItem.ItemName];
                HeroesData.itemsData[i].itemClass = (StatEnhancerItem.ItemClass)Enum.Parse(typeof(StatEnhancerItem.ItemClass), row[CSV_column_ids_for_StatEnhancerItem.ItemClass].Replace("\"", ""));
                HeroesData.itemsData[i].healthBoost = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.HealthBoost]);
                HeroesData.itemsData[i].strengthBoost = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.StrengthBoost]);
                HeroesData.itemsData[i].defensePowerBoost = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.DefensePowerBoost]);
                HeroesData.itemsData[i].speedBoost = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.SpeedBoost]);
                HeroesData.itemsData[i].description = row[CSV_column_ids_for_StatEnhancerItem.StatEnhancementDescription];
                HeroesData.itemsData[i].price = int.Parse(row[CSV_column_ids_for_StatEnhancerItem.itemPrice]);

#if UNITY_EDITOR

                EditorUtility.SetDirty(HeroesData.itemsData[i]);
#endif
            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(HeroesData);
#endif
            //playerPrefData.SetHeroesData(heroes);
        }


        /// <summary>Sets the properties of the villains from a CSV file.</summary>
        /// <param name="villainAbilityActions">An array of villain ability actions.</param>
        /// <remarks>The CSV file should be located at Application.dataPath/CSVs/Villain.csv. The method reads the file and sets the properties of the villains accordingly. If the file doesn't exist, the method returns without doing anything. The method also sets the data in the player preferences.</remarks>
        private void SetVillains(Villain.VillainAbilityAction[] villainAbilityActions)
        {
            var path = $"{Application.dataPath}/_TimeMachine_Assets/CSVs/Villain.csv";

            if (!File.Exists(path))
            {
                return;
            }

            Debug.Log(" In setting Villains Data ");

          
            var rows = File.ReadAllLines(path);
            List<List<string>> parsedRows = new List<List<string>>(); 

            for (int i = 0; i < rows.Length; i++)
            {
                parsedRows.Add(ParseCSVRow(rows[i]));
            }
            ChangeVillainsOrder(parsedRows);

            for (var i = 0; i < parsedRows.Count - 1; i++)
            {
                
              //  var column = rows[i + 1].Split(',');
           //     var currentColumn = 6;
                var villain = VillainsData.Data[i];
                List<string> row = parsedRows[i+1];
                /*
           * villain_id,------------------------0
           * villain_name,------------------------1
           * villain_type,------------------------2
           * boss_spawn_minion_percent,------------------------3
           * villain_level,------------------------4
           * xp,------------------------------------------------5
           * hp,------------------------------------------------6
           * mp,------------------------------------------------7
           * attack_strength,------------------------8
           * defend_strength,------------------------9
           * speed,------------------------10
           * regular_villain_ability_action_ids,------------------------11
           * abilityDescription,------------------------12
           * villain_nickname,------------------------13
           * reward_xp------------------------14
          */
           

                villain.villainId = int.Parse(row[CSV_column_ids_for_Villain.VillainID]);
                villain.villainName = row[CSV_column_ids_for_Villain.VillainName];
                villain.villainClass = row[CSV_column_ids_for_Villain.VillainType].Replace("\"", "");
                villain.SetVillainType(villain.villainClass);
                villain.maxHP = int.Parse(row[CSV_column_ids_for_Villain.HP]);
                villain.strength = int.Parse(row[CSV_column_ids_for_Villain.AttackStrength]);
                villain.defensePower = int.Parse(row[CSV_column_ids_for_Villain.DefendStrength]);
                villain.speed = int.Parse(row[CSV_column_ids_for_Villain.Speed]);
                var regularAbilityActionIdString = row[CSV_column_ids_for_Villain.RegularVillainAbilityActionIDs];
                villain.abilityDescription = row[CSV_column_ids_for_Villain.AbilityDescription];
                villain.villainNickName = row[CSV_column_ids_for_Villain.VillainNickname];
                villain.reward_XP = int.Parse(row[CSV_column_ids_for_Villain.RewardXP]);


                if (regularAbilityActionIdString.Length > 0)
                {
                    int[] abilityActionIds = Array.ConvertAll(regularAbilityActionIdString.Split('|'), int.Parse);
                    villain.regularVillainAbilityActions = new Villain.VillainAbilityAction[abilityActionIds.Length];

                    for (var action = 0; action < villainAbilityActions.Length; action++)
                    {
                        for (var j = 0; j < abilityActionIds.Length; j++)
                        {
                            if (abilityActionIds[j] == villainAbilityActions[action].villainAbilityActionId)
                            {
                                villain.regularVillainAbilityActions[j] = villainAbilityActions[action];
                            }
                        }
                    }
                }

                VillainsData.Data[i]=villain ;

            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(VillainsData);
#endif
        }

        private void ChangeVillainsOrder(List<List<string>> parsedRows)
        {
            //Debug.Log("Starting ChangeVillainsOrder...");

            // Loop through the CSV rows to set the desired order in VillainsData.Data
            for (int csvIndex = 1; csvIndex < parsedRows.Count; csvIndex++) // Skip header row
            {
                List<string> row = parsedRows[csvIndex];
                int CSV_VillainID = int.Parse(row[CSV_column_ids_for_Villain.VillainID]);

                // Find the index of the villain with matching ID in VillainsData.Data
                int currentIndex = VillainsData.Data.FindIndex(v => v.villainId == CSV_VillainID);

               // Debug.Log($"CSV Index: {csvIndex - 1}, CSV Villain ID: {CSV_VillainID}, Current Index in Data: {currentIndex}");

                if (currentIndex != -1 && currentIndex != csvIndex - 1) // Ensure the villain exists and is out of place
                {
                    // Swap the villain to its new position
                   // Debug.Log($"Swapping villain at index {currentIndex} with index {csvIndex - 1}");
                    var temp = VillainsData.Data[csvIndex - 1];
                    VillainsData.Data[csvIndex - 1] = VillainsData.Data[currentIndex];
                    VillainsData.Data[currentIndex] = temp;

                   // Debug.Log($"VillainsData.Data[{csvIndex - 1}]: {VillainsData.Data[csvIndex - 1].villainId}");
                  //  Debug.Log($"VillainsData.Data[{currentIndex}]: {VillainsData.Data[currentIndex].villainId}");
                }
                else if (currentIndex == -1)
                {
                  //  Debug.LogWarning($"Villain with ID {CSV_VillainID} not found in VillainsData.");
                }
                else
                {
                    //Debug.Log($"Villain with ID {CSV_VillainID} is already in the correct position.");
                }
            }

#if UNITY_EDITOR
            EditorUtility.SetDirty(VillainsData); // Mark VillainsData as dirty to track changes in the editor
#endif

            Debug.Log("ChangeVillainsOrder completed.");
        }

        public void ResetHeroesData()
        {
            var playerID = PlayerPrefsConfiguration.currentPlayerId;

            for (int i =0;i<HeroesData.data.Count;i++)
            {
                var heroID = HeroesData.data[i].heroId;
                PlayerPrefsConfiguration.SetBaseHpOfHero(playerID, heroID, HeroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID,heroID, HeroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, heroID, HeroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, heroID, (int)HeroesData.data[i].strength);
                PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, heroID,(int) HeroesData.data[i].defensePower);
                PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, heroID,(int)HeroesData.data[i].speed);
                PlayerPrefsConfiguration.SetCurrentXpOfHero(playerID, heroID, 1);
                PlayerPrefsConfiguration.SetPreviousXpThresholdOfHero(playerID, heroID, 1);
                PlayerPrefsConfiguration.SetNextXpThresholdOfHero(playerID, heroID, 2);
                PlayerPrefsConfiguration.SetHeroUpgradeLevel(playerID, heroID, 1);


            }
            PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, HeroesData.data[0].heroId);
            PlayerPrefsConfiguration.SetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, HeroesData.data[1].heroId);
            PlayerPrefsConfiguration.SetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, HeroesData.data[2].heroId);
        }
        private List<string> ParseCSVRow(string r)
        {
            List<string> result = new List<string>();
            bool insideQuote = false;
            string buffer = "";

            for (int i = 0; i < r.Length; i++)
            {
                char c = r[i];
                if (c == '\"')
                {
                    insideQuote = !insideQuote; // Toggle state
                }
                else if (c == ',' && !insideQuote)
                {
                    result.Add(buffer.Trim());
                    buffer = ""; // Reset buffer after adding to result
                }
                else
                {
                    buffer += c; // Add character to buffer
                }
            }

            if (!string.IsNullOrEmpty(buffer))
            {
                result.Add(buffer.Trim()); // Add last field
            }

            return result;
        }
    }


   
}
