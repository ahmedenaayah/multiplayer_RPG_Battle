using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Ares.Examples;

/// <summary>
/// 
/// </summary>
//namespace Ares.Examples
[CreateAssetMenu(fileName = "HeroesData", menuName = "TimeMachine/HeroData")]
public class HeroesData : ScriptableObject
{
    [SerializeField] private List<Character> characterData = new List<Character>();
    public List<Character> data => characterData;
    [SerializeField] public List<StatEnhancerItem> itemsData = new List<StatEnhancerItem>();

    [SerializeField] public List<Consumable_Item> consumable_Items = new List<Consumable_Item>();
}

[Serializable]
public class Character
{
    [SerializeField] private ActorTypeMap.ActorType actorType;
    public ActorTypeMap.ActorType actor_Type => actorType;
    [SerializeField]
    public int heroId;
    [SerializeField]
    public GameObject charaterPrefab;

    [SerializeField]
    public List<StatEnhancerItem> enchancerItems;

    public World_Data world;

    [SerializeField]
    public Sprite icon;
    public Sprite heroImageBackground;
    [TextArea]
    [SerializeField]
    public string characterName;
    public int heroLevel;
    public int heroXp;
    public int maxHP;

    public float age;
    [SerializeField]
    [TextArea]
    public string era;
    [SerializeField]
    public int cost;
    [SerializeField]   
    public CharacterClass characterClass;
    [TextArea]
    [SerializeField]
    public string symbol;
    [SerializeField]
    public float health;
    [SerializeField]
    public float strength;
    [SerializeField]
    public float dexterity;
    [SerializeField]
    public float intelligence;
    [SerializeField]
    public float wisdom;
    [SerializeField]
    public float charisma;
    [SerializeField]
    public float defensePower;
    [SerializeField]
    public float speed;
    [SerializeField]
    public float magicPower;
    [SerializeField]
    public float criticalHitChance;
    [SerializeField]
    public float criticalHitDamage;
    [SerializeField]
    public float accuracy;
    [TextArea]
    [SerializeField]
    public string appearance;
    [TextArea]
    [SerializeField]
    public string backstory;
    [TextArea]
    [SerializeField]
    public string personality;
    [TextArea]
    [SerializeField]
   public string hobbiesAndInterests;
    [TextArea]
    [SerializeField]
    public string moralAlignment;
    [TextArea]
    [SerializeField]
     public string flawsAndWeaknesses;
    [TextArea]
    [SerializeField]
    public string strengthsAndPositiveTraits;
    [TextArea]
    [SerializeField]
     public string personalGoals;
    [TextArea]
    [SerializeField]
   public string location;
    [TextArea]
    [SerializeField]
     public string introductoryDialogue;
    [TextArea]
    [SerializeField]
  public string attackLine;
    [TextArea]
    [SerializeField]
    [HideInInspector] public string equipment;
    [TextArea]
    [SerializeField]
     public string specialPowers;
    [TextArea]
    [SerializeField]
     public string requests;
    [TextArea]
    [SerializeField]
    public string favoriteEnemy;
    [TextArea]
    [SerializeField]
     public string enemyName;
    [TextArea]
    [SerializeField]
     public string enemyDescription;
    [TextArea]
    [SerializeField]
    public string killLine;

    public string worldTitle ;

      public string worldActualName ;

    public string worldStory;
   // public Ares.Examples.Hero.HeroAbilityAction[] heroAbilityAction_SpecialAttack;
   public Ares.Examples.Hero.HeroAbilityAction[] heroAbilityAction_RegularAttack;

    public AudioClip attackSound;
    public AudioClip specialAttackSound;
    public AudioClip takeDamageSound;
    public AudioClip healSound;
    public AudioClip exitSound;

    public Sprite specialAttackButton;


    public float AttackDuration = .5f;
    public GameObject attackThrowPrefab;
    [Space]
    public GameObject regularTargetHitEffectPrefab;
    public GameObject specialTargetHitEffectPrefab;

    public string equipmentName;
    public string specialPowerName;
    public string equipmentDescription;
    public string heroEquipped;

    public int IG;
    public string abilityIDs;
    public string characterNickName;
    public string abilitiesDescription;

    /// <summary>
    /// set type of hero
    /// </summary>
    /// <param name="value"></param>
    public void SetHeroType(string value)
    {
        if (value == "Healer")
        {
            actorType = ActorTypeMap.ActorType.Healer;
        }
        else if (value == "Mage")
        {
            actorType = ActorTypeMap.ActorType.Mage;
        }
        else if (value == "Warrior")
        {
            actorType = ActorTypeMap.ActorType.Warrior;
        }
    }
}
[Serializable] 
    public class Data
    {
        public int heroId;
        public string heroName;
        [SerializeField] public GameObject attackThrowPrefab;
        [Space]
        [SerializeField] public GameObject regularTargetHitEffectPrefab;
        [SerializeField] public GameObject specialTargetHitEffectPrefab;
        [Space]
        [SerializeField] public Sprite heroProfileIcon;
        [SerializeField] public Sprite specialAttackButton;

        [SerializeField] public RuntimeAnimatorController heroAnimator;

        [HideInInspector] public float AttackDuration;        
       // [HideInInspector] public HeroClass heroClass;
        //[HideInInspector] public HeroType heroType;
        //public int heroLevel;
        [HideInInspector] public string heroDescription;
        [HideInInspector] public string roleinImmuneSystem;
        [HideInInspector] public int baseHP;
        [HideInInspector] public int maxHP;
        [HideInInspector] public int baseIG;
        [HideInInspector] public int maxIG;
        public int heroXp;
        [HideInInspector] public int baseAttackStrength;
        [HideInInspector] public int baseDefendStrength;
        [HideInInspector] public int speed;
        [HideInInspector] public int heroUpgradeLevel;
        [HideInInspector] public string heroEquipped;
        [HideInInspector] public string equipmentName;
        [HideInInspector] public string specialPowerName;
        [HideInInspector] public string equipmentDescription;
     
    //  [HideInInspector] public Hero.HeroAbilityAction[] heroAbilityAction_SpecialAttack;
    //  [HideInInspector] public Hero.HeroAbilityAction[] heroAbilityAction_RegularAttack;


    [HideInInspector] public AudioClip attackSound;
        [HideInInspector] public AudioClip specialAttackSound;
        [HideInInspector] public AudioClip takeDamageSound;
        [HideInInspector] public AudioClip healSound;
        [HideInInspector] public AudioClip exitSound;

        /// <summary>
        /// sets the hero class
        /// </summary>
        /// <param name="value"></param>
        public void SetHeroClass(string value)
        {
       /* if (value == "DPS")
        {
            heroClass = HeroClass.DPS;
        }
        else if (value == "HEALER")
        {
            heroClass = HeroClass.Healer;
        }
        else if (value == "MAGE")
        {
            heroClass = HeroClass.Mage;
        }
        else if (value == "TANK")
        {
            heroClass = HeroClass.Tank;
        }*/
    }

       
    }
    public enum CharacterClass
    {
        Blacksmith,Tanner, Pyromancer, Druid,Berserker, Shooter,Scifi,Archer,Knight, Pirate,Paladin, Healer, Warrior, Wizard, Priest, Rogue, Thief ,Chef,Warlock,None,
    Guardian,
    Sheriff,
    Gunslinger,
    Investigator,
    Ranger,
    Craftswoman,
    Explorer,
    Envoy,
    Alchemist,
    WarriorMage,
    Scout,
    Technomancer,
    Corsair,
    Mage
}
    public enum CharacterType
    {
        Antibody, Toxin, Granule
    }


