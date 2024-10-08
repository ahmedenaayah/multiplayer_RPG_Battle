using UnityEngine;
using System;
namespace Ares.Examples
{

    /// <summary>Represents a consumable item in the game.</summary>
    /// <remarks>
    /// This class inherits from MonoBehaviour, which means it can be attached to a GameObject in the Unity editor.
    /// </remarks>

    public class ConsumableItem : MonoBehaviour
    {
        public Sprite itemIcon;
        public ItemData itemAbility;

        [HideInInspector] public float duration;
        public int consumableItemId;
        public string consumableItemName;
        [HideInInspector] public ChainEvaluator.ActionType actionType;
        public string consumableItemDescription;
        [HideInInspector] public ActionChainValueEvaluator.PowerType powerType;
        [HideInInspector] public float power1, power2;
        [HideInInspector] public string powerFormula;
        [HideInInspector] public float hitChance;
        [HideInInspector] public AbilityAction.AbilityActionTargetType itemActionTargetType;
        [HideInInspector] public AfflictionData.AfflictionType afflictionType;

        public ItemType itemType;

        /// <summary>Represents the different types of items that can be used in the game.</summary>
        public enum ItemType
        {
            Potion, Infusion, Revive, SuperRevive, Confusion, Slowness, Tiredness
        }

        /// <summary>Sets the hit chance of an object.</summary>
        /// <param name="value">The hit chance value as a percentage.</param>
        /// <remarks>The hit chance value is divided by 100 to convert it to a decimal value.</remarks>
        public void SetHitChance(float value)
        {
            hitChance = (value / 100);
        }


        /// <summary>Sets the action type of an ability based on a given value.</summary>
        /// <param name="value">The value to set the action type to.</param>
        /// <remarks>
        ///     The action type determines the effect of the ability. The value can be one of the following:
        ///     "DAMAGE", "HEAL", "BUFF", "DEBUFF", "REMOVE_CONFUSION_STATUS_EFFECT", "REMOVE_SLOWNESS_STATUS_EFFECT",
        ///     "REMOVE_TIREDNESS_STATUS_EFFECT", "INCREASE_IG", "REVIVE", "HALF_REVIVE".
        /// </remarks>
        public void SetAbilityActionType(string value) // Get Ability Action  Type 
        {
            afflictionType = AfflictionData.AfflictionType.None;
            itemAbility.increaseIg = false;

            if (value == "DAMAGE")
            {
                actionType = ChainEvaluator.ActionType.Damage;
            }
            else if (value == "HEAL")
            {
                actionType = ChainEvaluator.ActionType.Heal;

                itemType = ItemType.Potion;
            }
            else if (value == "BUFF")
            {
                actionType = ChainEvaluator.ActionType.Buff;
            }
            else if (value == "DEBUFF")
            {
                actionType = ChainEvaluator.ActionType.Buff;
            }
            else if (value == "REMOVE_CONFUSION_STATUS_EFFECT")
            {
                actionType = ChainEvaluator.ActionType.Cure;
                itemAbility.removeStatusEffect = ItemData.RemoveStatusEffect.Confusion;
                itemType = ItemType.Confusion;
            }
            else if (value == "REMOVE_SLOWNESS_STATUS_EFFECT")
            {
                actionType = ChainEvaluator.ActionType.Cure;
                itemAbility.removeStatusEffect = ItemData.RemoveStatusEffect.Slowness;
                itemType = ItemType.Slowness;
            }
            else if (value == "REMOVE_TIREDNESS_STATUS_EFFECT")
            {
                actionType = ChainEvaluator.ActionType.Cure;
                itemAbility.removeStatusEffect = ItemData.RemoveStatusEffect.Tiredness;
                itemType = ItemType.Tiredness;
            }
            else if (value == "INCREASE_IG")
            {
                actionType = ChainEvaluator.ActionType.Heal;
                itemAbility.increaseIg = true;
                itemType = ItemType.Infusion;
            }
            else if (value == "REVIVE")
            {
                actionType = ChainEvaluator.ActionType.Heal;
                itemAbility.reviveHero = true;
                itemType = ItemType.SuperRevive;
            }
            else if (value == "HALF_REVIVE")
            {
                actionType = ChainEvaluator.ActionType.Heal;
                itemAbility.halfReviveHero = true;
                itemType = ItemType.Revive;
            }
        }



        /// <summary>Sets the power value type based on the given value and power value.</summary>
        /// <param name="value">The value that determines the power type.</param>
        /// <param name="poweValue">The power value.</param>
        /// <exception cref="FormatException">Thrown when the power value is not a valid integer.</exception>
        public void SetPowerValueType(string value, string poweValue)                // Get Value Type  
        {
            if (value == "FORMULA")
            {
                powerType = ActionChainValueEvaluator.PowerType.Formula;
                powerFormula = poweValue;
            }
            else if (value == "CONSTANT")
            {
                powerType = ActionChainValueEvaluator.PowerType.Constant;
                power1 = int.Parse(poweValue);
                if (itemAbility.removeStatusEffect != ItemData.RemoveStatusEffect.None)
                {
                    power1 = -1;
                }
            }
            else if (value == "RANDOM")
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


        /// <summary>Sets the target type of an ability action based on a string value.</summary>
        /// <param name="value">The string value representing the target type.</param>
        /// <remarks>The target type can be one of the following: SELF, RANDOM_ENEMY, RANDOM_ALLY, SELECTED_HERO, SELECTED_VILLAIN, RANDOM_ACTOR, ALL_HEROES_IN_BATTLE, ALL_VILLAINS_IN_BATTLE.</remarks>
        public void SetTargetType(string value)
        {
            if (value == "SELF")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.Self;
            }
            else if (value == "RANDOM_ENEMY")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.RandomEnemy;
            }
            else if (value == "RANDOM_ALLY")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.RandomAlly;
            }
            else if (value == "SELECTED_HERO")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.SelectedHero;
            }
            else if (value == "SELECTED_VILLAIN")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.SelectedVillain;
            }
            else if (value == "RANDOM_ACTOR")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.RandomActor;
            }
            else if (value == "ALL_HEROES_IN_BATTLE")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.AllHeroes;
            }
            else if (value == "ALL_VILLAINS_IN_BATTLE")
            {
                itemActionTargetType = AbilityAction.AbilityActionTargetType.AllVillains;
            }
        }


        /// <summary>Sets the ability of an item.</summary>
        /// <remarks>
        /// This method sets the ability of an item by updating its properties with the values of the corresponding fields.
        /// </remarks>
        public void SetItemAbility()
        {
            itemAbility.itemIcon = itemIcon;
            itemAbility.item_Id = consumableItemId;
            // Ability Data Clearing of regular & special 
            for (var k = itemAbility.Actions.Count - 1; k >= 0; k--)
            {
                itemAbility.Actions.RemoveAt(k);
            }
            itemAbility.Actions.Clear();

            //Other Components duration set up
            itemAbility.hasRandomTarget = false;
            itemAbility.Instantiation.Delay = duration;
            itemAbility.DisplayName = consumableItemName;
            itemAbility.Description = consumableItemDescription;

            var abilityAction = new ItemAction();
            abilityAction.HitChance = hitChance;
            abilityAction.Action = actionType;
            abilityAction.PowerMode = powerType;
            abilityAction.power1 = power1;
            abilityAction.power2 = power2;
            abilityAction.powerFormula = powerFormula;

            itemAbility.Actions.Add(abilityAction);
            itemAbility.Actions[0].Duration = duration;


            //if (itemAbility.increaseIg)
            //{
            //    itemAbility.Actions[0].Duration = .4f;
            //    itemAbility.Actions[0].power1 = 0;
            //}

            SetUpActions();
        }


        /// <summary>Set up the actions for an item ability based on its target type.</summary>
        /// <remarks>
        /// This method sets the target type and valid targets for the item ability, as well as the target mode and whether or not the ability has a random target.
        /// </remarks>
        private void SetUpActions()
        {
            if (itemActionTargetType == ItemAction.AbilityActionTargetType.Self)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Self;

                itemAbility.Actions[0].TargetMode = AbilityAction.TargetType.Self;
                itemAbility.Actions[0].useDefaultActionDelay = true;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.RandomEnemy)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;// manage separaratyly

                itemAbility.Actions[0].useDefaultActionDelay = false;

                itemAbility.Actions[0].TargetMode = AbilityAction.TargetType.ChosenTarget;
                itemAbility.hasRandomTarget = true;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.RandomAlly)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Allies; // manage separaratyly

                itemAbility.Actions[0].useDefaultActionDelay = true;

                itemAbility.Actions[0].TargetMode = AbilityAction.TargetType.RandomAlly;
                itemAbility.hasRandomTarget = true;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.RandomHero)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf; // manage separaratyly

                itemAbility.Actions[0].useDefaultActionDelay = true;

                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.RandomAlly;
                itemAbility.hasRandomTarget = true;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.SelectedVillain)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                itemAbility.Actions[0].useDefaultActionDelay = false;

                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.ChosenTarget;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.SelectedHero)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf;

                itemAbility.Actions[0].useDefaultActionDelay = true;

                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.ChosenTarget;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.RandomActor)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.All;

                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.ChosenTarget;
                itemAbility.hasRandomTarget = true;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.AllHeroes)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.AllActors;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Allies;

                itemAbility.Actions[0].useDefaultActionDelay = true;
                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.ChosenTarget;
            }
            else if (itemActionTargetType == ItemAction.AbilityActionTargetType.AllVillains)
            {
                itemAbility.TargetType = BattleInteractorData.TargetType.AllActors;
                itemAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                itemAbility.Actions[0].useDefaultActionDelay = false;
                itemAbility.Actions[0].TargetMode = ItemAction.TargetType.ChosenTarget;
            }
        }
    }
}
