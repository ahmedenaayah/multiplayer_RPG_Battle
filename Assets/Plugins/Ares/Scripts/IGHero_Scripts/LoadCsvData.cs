using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEditor;

namespace Ares.Examples
{

    [CreateAssetMenu(fileName = "CSVData", menuName = "IGHero/CSVData")]
    /// <summary>A scriptable object for loading CSV data.</summary>
    public class LoadCsvData : ScriptableObject
    {
        [SerializeField] private StatEnhancerItem[] statEnhancerItems ;

        [SerializeField] private Consumable_Item[] items;
        [SerializeField] private HeroesData heroesData;
        [SerializeField] private VillainsData villainsData;

        /// <summary>Initializes the CSV data.</summary>
        /// <remarks>
        /// This method sets the hero abilities, villain abilities, consumable item data, other battle values, actor type combinations, and default player preference data.
        /// </remarks>
        public void InitCSVData()
        {         
            Debug.Log("InitCSVData" + Application.dataPath);
            if (Directory.Exists(Application.dataPath + "/CSVs"))
            {
                Debug.Log("InitCSVData1");
                SetConsumableItemAbilityActions();
                SetHeroAbilities();
                SetVillainAbilities();

                ResetHeroesData();
                //SetTeam();

                //   SetOtherBattleValues();
                //  SetActorTypeCombinations();
                //  playerPrefData.SetDefaultPlayerPrefDatas();

#if UNITY_EDITOR

                // EditorUtility.SetDirty(playerPrefData);
#endif

            }

        }

        private void SetConsumableItemAbilityActions()
        {
            var path = $"{Application.dataPath}/CSVs/Consumable_Item_Abililty_Actions.csv";
            if (!File.Exists(path))
            {
                return;
            }
            Debug.Log("In Consumable_Item_Abililty_Actions ...");

            var rows = File.ReadAllLines(path);
            var itemAbilityActions = new Hero.HeroAbilityAction[rows.Length - 1];

            for (var i = 0; i < rows.Length - 1; i++)
            {
                var column = rows[i + 1].Split(',');
                var currentColumn = 0;

                itemAbilityActions[i] = new Hero.HeroAbilityAction();
                itemAbilityActions[i].heroAbilityActionId = int.Parse(column[currentColumn++]);
                itemAbilityActions[i].heroAbilityActionName = column[currentColumn++];
                itemAbilityActions[i].SetAbilityActionType(column[currentColumn++]);
 
                itemAbilityActions[i].SetPowerValueType(column[currentColumn++], column[currentColumn++]);

                itemAbilityActions[i].SetHitChance(int.Parse(column[currentColumn++]));
                itemAbilityActions[i].SetTargetType(column[currentColumn]);
            }

            SetConsumableItemData(itemAbilityActions);
        }

        /// <summary>Sets the data for consumable items from a CSV file.</summary>
        /// <remarks>The CSV file should be located at Application.dataPath/CSVs/ConsumableItem.csv.</remarks>
        /// <remarks>If the file doesn't exist, this method does nothing.</remarks>
        private void SetConsumableItemData(Hero.HeroAbilityAction[] itemActions)
        {
            var path = $"{Application.dataPath}/CSVs/ConsumableItem.csv";

            if (!File.Exists(path))
            {
                return;
            }

            var rows = File.ReadAllLines(path);

            for (var i = 0; i < rows.Length - 1; i++)
            {
                var column = rows[i + 1].Split(',');
 
                var itemActionIdsString = column[2];
                var consumableItem = items[i];
                consumableItem.uniqueItemID = i + 1;

                if (itemActionIdsString.Length > 0)
                {
                    int[] abilityActionIds = Array.ConvertAll(itemActionIdsString.Split('|'), int.Parse);
                    consumableItem.itemActions = new Hero.HeroAbilityAction[abilityActionIds.Length];
                     
                    for (var action = 0; action < itemActions.Length; action++)
                    {
                        for (var j = 0; j < abilityActionIds.Length; j++)
                        {
                            if (abilityActionIds[j] == itemActions[action].heroAbilityActionId)
                            {
                                consumableItem.itemActions[j] = itemActions[action];
                            }
                        }
                    }
                }

                consumableItem.SetItemAbility(consumableItem.uniqueItemID);

#if UNITY_EDITOR
                EditorUtility.SetDirty(items[i]);

#endif
            }

        }

        /// <summary>Sets the abilities of the hero based on the data in a CSV file.</summary>
        /// <remarks>The CSV file should be located in the application's data path under the folder CSVs and named HeroAbilityAction.csv.</remarks>
        /// <remarks>The CSV file should have the following columns: heroAbilityActionId, heroAbilityActionName, abilityActionType, heroAbilitydescription, powerValueType, powerValue, hitChance, targetType.</remarks>
        private void SetHeroAbilities()
        {
            var path = $"{Application.dataPath}/CSVs/HeroAbilityAction.csv";
            if (!File.Exists(path))
            {
                return;
            }

            var rows = File.ReadAllLines(path);
            var heroAbilityActions = new Hero.HeroAbilityAction[rows.Length - 1];

            for (var i = 0; i < rows.Length - 1; i++)
            {
                var column = rows[i + 1].Split(',');
                var currentColumn = 0;

                heroAbilityActions[i] = new Hero.HeroAbilityAction();
                heroAbilityActions[i].heroAbilityActionId = int.Parse(column[currentColumn++]);
                heroAbilityActions[i].heroAbilityActionName = column[currentColumn++];
                heroAbilityActions[i].SetAbilityActionType(column[currentColumn++]);
                heroAbilityActions[i].heroAbilitydescription = column[currentColumn++];
                heroAbilityActions[i].SetPowerValueType(column[currentColumn++], column[currentColumn++]);
                heroAbilityActions[i].SetHitChance(int.Parse(column[currentColumn++]));
                heroAbilityActions[i].SetTargetType(column[currentColumn]);

                heroAbilityActions[i].afflictionType = AfflictionData.AfflictionType.None;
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
            var path = $"{Application.dataPath}/CSVs/Hero.csv";

            if (!File.Exists(path))
            {
                return;
            }
            Debug.Log(" In setting Heroes Data ");

            var rows = File.ReadAllLines(path);

            for (var i = 0; i < rows.Length - 1; i++)
            {

                var column = rows[i + 1].Split(',');
                var currentColumn = 2;

                // hero.heroId = int.Parse(column[currentColumn++]);                 
                heroesData.data[i].heroLevel = int.Parse(column[currentColumn++]);
                heroesData.data[i].heroXp = int.Parse(column[currentColumn++]);
                heroesData.data[i].maxHP = int.Parse(column[currentColumn++]);
               // heroesData.data[i].magicPower = int.Parse(column[currentColumn++]);
                heroesData.data[i].strength = int.Parse(column[currentColumn++]);
                heroesData.data[i].defensePower = int.Parse(column[currentColumn++]);
                heroesData.data[i].speed = int.Parse(column[currentColumn++]);

                var regularAbilityActionIdString = column[currentColumn];
//                regularAbilityActionIdString = regularAbilityActionIdString.Replace('"', string.Empty[0]);
                if (regularAbilityActionIdString.Length > 0)
                { 
                    int[] regularAttackIds = Array.ConvertAll(regularAbilityActionIdString.Split('|'), int.Parse);
                    heroesData.data[i].heroAbilityAction_RegularAttack = new Hero.HeroAbilityAction[regularAttackIds.Length];

                    for (var action = 0; action < heroAbilityActions.Length; action++)
                    {
                        for (var j = 0; j < regularAttackIds.Length; j++)
                        {
                            if (regularAttackIds[j] == heroAbilityActions[action].heroAbilityActionId)
                            {
                                 heroesData.data[i].heroAbilityAction_RegularAttack[j] = heroAbilityActions[action];
                            }
                        }
                    }
                }

                heroesData.data[i].SetHeroType(column[10]);
 
            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(heroesData);
#endif
            //playerPrefData.SetHeroesData(heroes);
        }

        /// <summary>Sets the abilities of the villain.</summary>
        /// <remarks>
        /// This method reads a CSV file containing the villain's ability actions and sets them accordingly.
        /// </remarks>
        private void SetVillainAbilities()
        {
            var path = $"{Application.dataPath}/CSVs/VillainAbilityAction.csv";

            if (!File.Exists(path))
            {
                return;
            }

            var rows = File.ReadAllLines(path);
            var villainAbilityActions = new Villain.VillainAbilityAction[rows.Length - 1];

            for (var i = 0; i < rows.Length - 1; i++)
            {
                string[] column = rows[i + 1].Split(',');
                var currentColumn = 0;

                villainAbilityActions[i] = new Villain.VillainAbilityAction();
                villainAbilityActions[i].villainAbilityActionId = int.Parse(column[currentColumn++]);
                villainAbilityActions[i].villainAbilityActionName = column[currentColumn++];
                villainAbilityActions[i].SetAbilityActionType(column[currentColumn++]);
                villainAbilityActions[i].SetPowerValueType(column[currentColumn++], column[currentColumn++]);
                villainAbilityActions[i].SetHitChance(int.Parse(column[currentColumn++]));
                villainAbilityActions[i].SetTargetType(column[currentColumn]);

            }

            SetVillains(villainAbilityActions);
        }

        /// <summary>Sets the properties of the villains from a CSV file.</summary>
        /// <param name="villainAbilityActions">An array of villain ability actions.</param>
        /// <remarks>The CSV file should be located at Application.dataPath/CSVs/Villain.csv. The method reads the file and sets the properties of the villains accordingly. If the file doesn't exist, the method returns without doing anything. The method also sets the data in the player preferences.</remarks>
        private void SetVillains(Villain.VillainAbilityAction[] villainAbilityActions)
        {
            var path = $"{Application.dataPath}/CSVs/Villain.csv";

            if (!File.Exists(path))
            {
                return;
            }

            Debug.Log(" In setting Villains Data ");

            var rows = File.ReadAllLines(path);

            for (var i = 0; i < rows.Length - 1; i++)
            {
                var column = rows[i + 1].Split(',');
                var currentColumn = 6;
                var villain = villainsData.data[i];

              //  villain.level = column[currentColumn++];
               // villain.villainXp = column[currentColumn++];
                villain.maxHP = int.Parse(column[currentColumn++]);
                villain.magicPower = int.Parse(column[currentColumn++]);
                villain.strength = int.Parse(column[currentColumn++]);
                villain.defensePower = int.Parse(column[currentColumn++]);
                villain.speed = int.Parse(column[currentColumn++]);
                  
                var regularAbilityActionIdString = column[currentColumn++];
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

                villain.SetVillainType(column[2]);

            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(villainsData);
#endif
        }

        private void ResetHeroesData()
        {
            for(int i =0;i<heroesData.data.Count;i++)
            {
                var heroID = heroesData.data[i].heroId;
                var playerID = PlayerPrefsConfiguration.currentPlayerId;

                PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID,heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, heroID, (int)heroesData.data[i].strength);
                PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, heroID,(int)heroesData.data[i].speed);
            }
        }
    }


   
}
