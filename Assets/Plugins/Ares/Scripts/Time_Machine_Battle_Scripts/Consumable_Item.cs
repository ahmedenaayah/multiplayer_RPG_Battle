using UnityEngine;
using UnityEngine.UI;
using System;
using Ares.Examples;
using Ares;
using System.Collections.Generic;
//mespace Ares.Examples
//{

[CreateAssetMenu(fileName = "ConsumableItem", menuName = "TimeMachine/Consumable")]
public class Consumable_Item : ScriptableObject
{
    //[HideInInspector]public float duration;
    //[HideInInspector]public ChainEvaluator.ActionType actionType;
    //[HideInInspector]public string consumableItemDescription;
    //[HideInInspector]public ActionChainValueEvaluator.PowerType powerType;
    //[HideInInspector]public float power1, power2;
    //[HideInInspector]public string powerFormula;
    //[HideInInspector]public float hitChance;
    //[HideInInspector]public AbilityAction.AbilityActionTargetType itemActionTargetType;
    //[HideInInspector] public AfflictionData.AfflictionType afflictionType;

    [SerializeField]
    public string itemName;
    [SerializeField]
    public string itemNickName;
    [SerializeField]
    public int price;
    [SerializeField]
    public int available;
    [SerializeField]
    public Ares.ItemData itemData;
    [SerializeField]
    public string itemClass;
    public ActorTypeMap.ActorType[] itemClasses;
    [SerializeField]
    public string itemType;
    [SerializeField]
    public Sprite itemIcon;
    [SerializeField]
    public int healthBoost;
    [SerializeField]
    [HideInInspector] public int strengthBoost;
    [SerializeField]
    [HideInInspector] public int dexterityBoost;
    [SerializeField]
    [HideInInspector] public int intelligenceBoost;
    [SerializeField]
    [HideInInspector] public int wisdomBoost;
    [SerializeField]
    [HideInInspector] public int charismaBoost;
    [SerializeField]
    public int defensePowerBoost;
    [SerializeField]
    public int speedBoost;
    [SerializeField]
    [HideInInspector] public int magicPowerBoost;
    [SerializeField]
    [HideInInspector] public float criticalHitChanceBoost;
    [SerializeField]
    [HideInInspector] public float criticalHitDamageBoost;
    [SerializeField]
    [HideInInspector] public int accuracyBoost;
    [SerializeField]
    public int uniqueItemID;
    [TextArea]
    [SerializeField]
    public string description;

    [SerializeField]
    public string itemDescriptionForBattle;

    [SerializeField]
    [HideInInspector] public string specialPowers;

    [SerializeField]

    [HideInInspector] public int areaOfEffectRadius;
    [SerializeField]
    [HideInInspector] public int freezeDuration;
    [SerializeField]
    [HideInInspector] public int poisonDuration;
    [SerializeField]
    public int healingAmount;
    public int damage;
    [HideInInspector] public int areaOfEffect;
    [HideInInspector] public int stunDuration;

    [HideInInspector] public ChainEvaluator.ActionType actionType;
    public string consumableItemDescription;
    [HideInInspector] public ActionChainValueEvaluator.PowerType powerType;
    [HideInInspector] public float power1, power2;
    [HideInInspector] public string powerFormula;
    [HideInInspector] public float hitChance;
    [HideInInspector] public AbilityAction.AbilityActionTargetType itemActionTargetType;
    [HideInInspector] public AfflictionData.AfflictionType afflictionType;
    [HideInInspector] public float duration;
     public  Hero.HeroAbilityAction[] itemActions;

    public float AttackDuration = .5f;
    public GameObject itemEffectGameObject;

    public AfflictionData affliction;
    public HeroesData.SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary;


    public Consumable_Item(string name, Sprite icon, int healthBoost, int strengthBoost, int dexterityBoost, int intelligenceBoost, int wisdomBoost, int charismaBoost, int defensePowerBoost, int speedBoost, int magicPowerBoost, float criticalHitChanceBoost, float criticalHitDamageBoost, int accuracyBoost, int uniqueItemID, string description)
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

    public Consumable_Item()
    {
       
    }

    public ActorTypeMap.ActorType[] GetItemClasses(string value)
    {
        string[] itemClasses = value.Split("|");
        ActorTypeMap.ActorType[] itemClassArray = new ActorTypeMap.ActorType[itemClasses.Length];

        for (int i = 0; i < itemClasses.Length; i++)
        {
            switch (itemClasses[i])
            {
                case "Healer":
                    itemClassArray[i] = ActorTypeMap.ActorType.Healer;
                    break;
                case "Mage":
                    itemClassArray[i] = ActorTypeMap.ActorType.Mage;
                    break;
                default:
                    itemClassArray[i] = ActorTypeMap.ActorType.Warrior;
                    break;
            }
        }

        return itemClassArray;
    }

    ///// <summary>
    ///// set chance of hit chance of action 
    ///// </summary>
    ///// <param name="value"></param>
    public void SetHitChance(float value)
    {
        hitChance = (value / 100);
    }

    ///// <summary>
    /////  sets item ability action type 
    ///// </summary>
    ///// <param name="value"></param>
    public void SetAbilityActionType(string value, HeroesData.SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary) // Get Ability Action  Type 
    {
        afflictionType = AfflictionData.AfflictionType.None;
        itemData.increaseIg = false;
        itemData.Invisible = false;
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
        else if (value == "REMOVE_CONFUSION_STATUS_EFFECT")
        {
            actionType = ChainEvaluator.ActionType.Cure;
            itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Confusion;


            if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Confusion, out affliction))
            {
                Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
            }

        }
        else if (value == "REMOVE_SLOWNESS_STATUS_EFFECT")
        {
            actionType = ChainEvaluator.ActionType.Cure;
            itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Slowness;

            if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Slowness, out affliction))
            {
                Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
            }
        }
        else if (value == "REMOVE_TIREDNESS_STATUS_EFFECT")
        {
            actionType = ChainEvaluator.ActionType.Cure;
            itemData.removeStatusEffect = ItemData.RemoveStatusEffect.Tiredness;

            if (!afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Tiredness, out affliction))
            {
                Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
            }
        }
        else if (value == "INCREASE_IG")
        {
            actionType = ChainEvaluator.ActionType.Heal;
            itemData.increaseIg = true;
        }
        else if (value == "REVIVE")
        {
            actionType = ChainEvaluator.ActionType.Heal;
            itemData.reviveHero = true;

        }
        else if (value == "HALF_REVIVE")
        {
            actionType = ChainEvaluator.ActionType.Heal;
            itemData.halfReviveHero = true;
        }
        else if (value == "INVISIBLE")
        {
            actionType = ChainEvaluator.ActionType.Invisible;
            itemData.Invisible = true;
            Debug.Log("Invisible Work");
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

    }

    /// <summary>
    /// set action power type 
    /// </summary>
    /// <param name="value"></param>
    /// <param name="poweValue"></param>
    public void SetPowerValueType(string value, string poweValue)                // Get Value Type  
    {
        //Debug.Log(value);
        if (value == "FORMULA")
        {
            powerType = ActionChainValueEvaluator.PowerType.Formula;
            powerFormula = poweValue;
        }
        else if (value == "CONSTANT")
        {
            powerType = ActionChainValueEvaluator.PowerType.Constant;
            //power1 = float.Parse(poweValue);
            var powers = power1.ToString();
            powers = poweValue;

            if (itemData.removeStatusEffect != ItemData.RemoveStatusEffect.None)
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

    /// <summary>
    /// set target type of aciton
    /// </summary>
    /// <param name="value"></param>
    public void SetTargetType(string value)                // Get Target Type    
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

    public void SetItemAbility(int itemID)
    {
        Debug.Log(itemID);
        itemData.itemIcon = itemIcon;
        itemData.LaunchEffect = itemEffectGameObject;
        itemData.item_Id = itemID;
        
        for (var k = itemData.Actions.Count - 1; k >= 0; k--)
        {
            itemData.Actions.RemoveAt(k);
        }
        itemData.Actions.Clear();

        itemData.DisplayName = itemName;
        itemData.Description = itemDescriptionForBattle; 
       
         for (var j = 0; j < itemActions.Length; j++)
        {
            var abilityAction = new ItemAction();
            Debug.Log(itemName+"  ..  "+abilityAction+" ////  "+ itemActions[j]);
            abilityAction.HitChance = itemActions[j].hitChance;
            abilityAction.Action = itemActions[j].actionType;
            abilityAction.PowerMode = itemActions[j].powerType;
            abilityAction.power1 = itemActions[j].power1;
            abilityAction.power2 = itemActions[j].power2;
            abilityAction.powerFormula = itemActions[j].powerFormula;
            abilityAction.Affliction = itemActions[j].affliction;
            abilityAction.abilityActionTargetType = itemActions[j].heroAbilityActionTargetType;


           itemData.Actions.Add(abilityAction);
           itemData.Actions[j].Duration = (AttackDuration) / 2; 

            SetUpActions(itemActions[j], j,itemData, itemData.Actions[j]);
 
          }

#if UNITY_EDITOR
         UnityEditor.EditorUtility.SetDirty(itemData);

#endif

    }

    private void SetUpActions(Hero.HeroAbilityAction heroAbilityAction, int j, ItemData heroAbilities, AbilityAction abilityAction)
    {
        if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.Self)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Self;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.Self;
            abilityAction.useDefaultActionDelay = true;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomEnemy)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;// manage separaratyly

                abilityAction.useDefaultActionDelay = false;
            }
            else
            {
                if (heroAbilities.Actions[j].hasDifferentTargets)
                {
                    heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomEnemy;
                }

                abilityAction.useDefaultActionDelay = true;
            }
            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            heroAbilities.hasRandomTarget = true;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomAlly)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Allies; // manage separaratyly

                abilityAction.useDefaultActionDelay = true;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomAlly;
            heroAbilities.hasRandomTarget = true;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomHero)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf; // manage separaratyly

                abilityAction.useDefaultActionDelay = true;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomAlly;
            heroAbilities.hasRandomTarget = true;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.SelectedVillain)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                abilityAction.useDefaultActionDelay = false;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.SelectedHero)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf;

                abilityAction.useDefaultActionDelay = true;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomActor)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.All;

                //abilityAction.useDefaultActionDelay = true;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;
            }

            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;

            heroAbilities.hasRandomTarget = true;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllHeroes)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Allies;

                abilityAction.useDefaultActionDelay = true;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;

                heroAbilities.Actions[j].hasDifferentTargets = true;
                heroAbilities.Actions[j].specialHealTargets = AbilityAction.SpecialHealTargets.Allies;
                heroAbilities.Actions[j].Duration = heroAbilities.Actions[j].Duration * 1.5f;
            }
            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
        }
        else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllVillains)
        {
            if (j == 0)
            {
                heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                abilityAction.useDefaultActionDelay = false;
            }
            else
            {
                abilityAction.useDefaultActionDelay = true;

                heroAbilities.Actions[j].hasDifferentTargets = true;

                heroAbilities.Actions[j].specialHealTargets = AbilityAction.SpecialHealTargets.Villains;
                heroAbilities.Actions[j].Duration = heroAbilities.Actions[j].Duration * 1.5f;
            }
            heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
        }
    }
}



