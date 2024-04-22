using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Ares.Examples;
using Ares;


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
    [SerializeField]
    public SerializableDictionary<AfflictionData.AfflictionType, AfflictionData> afflictionsDictionary;


    void OnEnable()
    {
        if (afflictionsDictionary == null)
            afflictionsDictionary = new SerializableDictionary<AfflictionData.AfflictionType, AfflictionData>();
        if (afflictionsDictionary.dictionary == null || afflictionsDictionary.dictionary.Count == 0)
            InitializeAfflictions();  // Initialize here only if necessary
    }
    private void InitializeAfflictions()
    {
        // Your existing initialization logic
        if (afflictionsDictionary.dictionary.Count == 0) // Check if already initialized
        {
            AfflictionData defaultAfflictionData = ScriptableObject.CreateInstance<AfflictionData>(); // Correct instantiation
            afflictionsDictionary.dictionary[AfflictionData.AfflictionType.None] = defaultAfflictionData;
            // Initialize other types as needed
        }
    }

    [Serializable]
    public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver where TValue : UnityEngine.Object
    {
        [SerializeField] public List<TKey> keys = new List<TKey>();
        [SerializeField] public List<TValue> values = new List<TValue>();

        public Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();
            foreach (var pair in dictionary)
            {
                keys.Add(pair.Key);
                values.Add(pair.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            dictionary.Clear();
            for (int i = 0; i < Math.Min(keys.Count, values.Count); i++)
            {
                dictionary[keys[i]] = values[i];
            }
        }
    }

    public class SerializableDictionary<T1, T2, T3>
    {
    }
}



    [Serializable]
    public class Character
    {
        public string characterName;

        public int heroId;
        public GameObject charaterPrefab;

        [SerializeField] private ActorTypeMap.ActorType actorType;
        public ActorTypeMap.ActorType actor_Type => actorType;

        public Sprite icon;

        public List<StatEnhancerItem> enchancerItems;

        //public Sprite heroImageBackground;

        [HideInInspector] public int heroLevel;
        [HideInInspector] public int heroXp;
        [HideInInspector] public int maxHP;

        [HideInInspector] public float age;
        [HideInInspector] public string era;
        [HideInInspector] public int cost;
        [HideInInspector] public CharacterClass characterClass;
        [HideInInspector] public string symbol;

        public float health;
        public float strength;
        public float defensePower;
        public float speed;

        [HideInInspector] public float dexterity;
        [HideInInspector] public float intelligence;
        [HideInInspector] public float wisdom;
        [HideInInspector] public float charisma;
        [HideInInspector] public float magicPower;
        [HideInInspector] public float criticalHitChance;
        [HideInInspector] public float criticalHitDamage;
        [HideInInspector] public float accuracy;
        [TextArea]

        public string appearance;
        [TextArea]
        [HideInInspector] public string backstory;
        [TextArea]
        [HideInInspector] public string personality;
        [TextArea]
        [HideInInspector] public string hobbiesAndInterests;
        [TextArea]
        [HideInInspector] public string moralAlignment;
        [TextArea]
        [HideInInspector] public string flawsAndWeaknesses;
        [TextArea]
        [HideInInspector] public string strengthsAndPositiveTraits;
        [TextArea]
        [HideInInspector] public string personalGoals;
        [TextArea]
        [HideInInspector] public string location;
        [TextArea]
        [HideInInspector] public string introductoryDialogue;
        [TextArea]
        [HideInInspector] public string attackLine;
        [TextArea]
        [HideInInspector] public string equipment;
        [TextArea]
        [HideInInspector] public string specialPowers;
        [TextArea]
        [HideInInspector] public string requests;
        [TextArea]
        [HideInInspector] public string favoriteEnemy;
        [TextArea]
        [HideInInspector] public string enemyName;
        [TextArea]
        [HideInInspector] public string enemyDescription;
        [TextArea]
        [HideInInspector] public string killLine;

        public World_Data world;

        // public Ares.Examples.Hero.HeroAbilityAction[] heroAbilityAction_SpecialAttack;
        public Ares.Examples.Hero.HeroAbilityAction[] heroAbilityAction_RegularAttack;

        [HideInInspector] public AudioClip attackSound;
        [HideInInspector] public AudioClip specialAttackSound;
        [HideInInspector] public AudioClip takeDamageSound;
        [HideInInspector] public AudioClip healSound;
        [HideInInspector] public AudioClip exitSound;

        [HideInInspector] public Sprite specialAttackButton;


        [HideInInspector] public float AttackDuration = .5f;
        [HideInInspector] public GameObject attackThrowPrefab;
        [Space]
        public GameObject regularTargetHitEffectPrefab;
        public GameObject specialTargetHitEffectPrefab;

        [HideInInspector] public string equipmentName;
        [HideInInspector] public string specialPowerName;
        [HideInInspector] public string equipmentDescription;
        [HideInInspector] public string heroEquipped;

        public int IG;
        public string abilityIDs;
        public string characterNickName;
        public string abilitiesDescription;

        public int gemReward;
        public int coinReward;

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
        Blacksmith, Tanner, Pyromancer, Druid, Berserker, Shooter, Scifi, Archer, Knight, Pirate, Paladin, Healer, Warrior, Wizard, Priest, Rogue, Thief, Chef, Warlock, None,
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
