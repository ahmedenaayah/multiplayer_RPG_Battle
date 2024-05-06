using UnityEngine;
using System;

namespace Ares.Examples
{
    public partial class Hero
    {
        [Serializable]
        /// <summary>Represents an action that a hero can perform.</summary>
        public class HeroAbilityAction
        {
            public int heroAbilityActionId;
            public string heroAbilityActionName;
            public string heroAbilitydescription;
            [Space]
            public float hitChance;
            public ChainEvaluator.ActionType actionType;
            public ActionChainValueEvaluator.PowerType powerType;

            public float power1, power2;
            public string powerFormula;
            public AfflictionData affliction;
            public HeroesData.SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary;

            public AbilityAction.AbilityActionTargetType heroAbilityActionTargetType;
            public AfflictionData.AfflictionType afflictionType;

            /// <summary>Sets the hit chance of an object.</summary>
            /// <param name="value">The hit chance value as a percentage.</param>
            /// <remarks>The hit chance value is divided by 100 to convert it to a decimal value.</remarks>
            public void SetHitChance(float value)
            {
                hitChance = (value / 100);
            }


            /// <summary>Sets the action type based on the given value.</summary>
            /// <param name="value">The value to set the action type to.</param>
            /// <remarks>
            /// The action type is set to one of the following:
            /// - Damage
            /// - Heal
            /// - Buff
            /// - Debuff
            /// - Affliction (with a specific affliction type)
            /// </remarks>
            public void SetAbilityActionType(string value, HeroesData.SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary) // Get Ability Action  Type 
            {
                afflictionType = AfflictionData.AfflictionType.None;
                this.afflictionsDictionary = afflictionsDictionary;
                if (value == "DAMAGE")
                {
                    actionType = ChainEvaluator.ActionType.Damage;
                }
                else if (value == "HEAL")
                {
                    actionType = ChainEvaluator.ActionType.Heal;
                }
                else if (value == "BUFF")
                {
                    actionType = ChainEvaluator.ActionType.Buff;
                }
                else if (value == "DEBUFF")
                {
                    actionType = ChainEvaluator.ActionType.Buff;
                }
                else if (value == "TIREDNESS_STATUS_EFFECT")
                {
                    afflictionType = AfflictionData.AfflictionType.Tiredness;
                    actionType = ChainEvaluator.ActionType.Afflict;
                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Tiredness, out affliction))
                    {
                        Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "CONFUSION_STATUS_EFFECT")
                {
                    afflictionType = AfflictionData.AfflictionType.Confusion;
                    actionType = ChainEvaluator.ActionType.Afflict;

                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Confusion, out affliction))
                    {
                        Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "SLOWNESS_STATUS_EFFECT")
                {
                    afflictionType = AfflictionData.AfflictionType.Slowness;
                    actionType = ChainEvaluator.ActionType.Afflict;
                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Slowness, out affliction))
                    {
                        Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "RANDOM_STATUS_EFFECT")
                {
                    afflictionType = AfflictionData.AfflictionType.Random;
                    actionType = ChainEvaluator.ActionType.Afflict;

                }
                else if (value == "REMOVE_CONFUSION_STATUS_EFFECT")
                {
                    actionType = ChainEvaluator.ActionType.Cure;
//itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Confusion;


                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Cure_Confusion, out affliction))
                    {
                        Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
                    }

                }
                else if (value == "REMOVE_SLOWNESS_STATUS_EFFECT")
                {
                    actionType = ChainEvaluator.ActionType.Cure;
                //    itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Slowness;

                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Cure_Slowness, out affliction))
                    {
                        Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "REMOVE_TIREDNESS_STATUS_EFFECT")
                {
                    actionType = ChainEvaluator.ActionType.Cure;
                 //   itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Tiredness;

                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Cure_Tiredness, out affliction))
                    {
                        Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "REMOVE_ALL_STATUS_EFFECT")
                {
                    actionType = ChainEvaluator.ActionType.Cure;
                    //   itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Tiredness;

                    if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Cure_All, out affliction))
                    {
                        Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
                    }
                }
                else if (value == "INCREASE_IG")
                {
                    actionType = ChainEvaluator.ActionType.Heal;
                //    itemData.increaseIg = true;
                }
                else if (value == "REVIVE")
                {
                    actionType = ChainEvaluator.ActionType.Heal;
               //     itemData.reviveHero = true;

                }
                else if (value == "HALF_REVIVE")
                {
                    actionType = ChainEvaluator.ActionType.Heal;
               //     itemData.halfReviveHero = true;
                }
                else if (value == "INVISIBLE")
                {
                    actionType = ChainEvaluator.ActionType.Invisible;
                //    itemData.Invisible = true;
                    Debug.Log("Invisible Work");
                }

            }


            /// <summary>Sets the power value type based on the given value and power value.</summary>
            /// <param name="value">The type of power value.</param>
            /// <param name="poweValue">The value of the power.</param>
            /// <exception cref="FormatException">Thrown when the power value is not a valid integer.</exception>
            public void SetPowerValueType(string value, string poweValue)
            {
                if (value == "Formula")
                {
                    powerType = ActionChainValueEvaluator.PowerType.Formula;
                    powerFormula = poweValue;
                }
                else if (value == "Constant")
                {
                    powerType = ActionChainValueEvaluator.PowerType.Constant;
                    power1 = int.Parse(poweValue);
                }
                else if (value == "Random")
                {
                    powerType = ActionChainValueEvaluator.PowerType.Random;

                    var randomValueString = poweValue;
                    if (randomValueString.Length > 0)
                    {
                        var randomValues = Array.ConvertAll(randomValueString.Split('|'), int.Parse);

                        power1 = randomValues[0];
                        power2 = randomValues[1];
                    }
                }
            }


            /// <summary>Sets the target type of a hero's ability action.</summary>
            /// <param name="value">The target type as a string.</param>
            /// <remarks>The target type can be one of the following: SELF, RANDOM_ENEMY, RANDOM_ALLY, SELECTED_HERO, SELECTED_VILLAIN, RANDOM_ACTOR, ALL_HEROES_IN_BATTLE, ALL_VILLAINS_IN_BATTLE.</remarks>
            public void SetTargetType(string value)
            {
                if (value == "SELF")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.Self;
                }
                else if (value == "RANDOM_ENEMY")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.RandomEnemy;
                }
                else if (value == "RANDOM_ALLY")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.RandomAlly;
                }
                else if (value == "SELECTED_HERO")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.SelectedHero;
                }
                else if (value == "SELECTED_VILLAIN")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.SelectedVillain;
                }
                else if (value == "RANDOM_ACTOR")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.RandomActor;
                }
                else if (value == "ALL_HEROES_IN_BATTLE")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.AllHeroes;
                }
                else if (value == "ALL_VILLAINS_IN_BATTLE")
                {
                    heroAbilityActionTargetType = AbilityAction.AbilityActionTargetType.AllVillains;
                }
            }

            internal void SetAbilityAfflictionData(HeroesData.SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary)
            {
               
            }
        }
    }
}
