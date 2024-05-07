using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Ares;
/// <summary>
/// 
/// </summary>
//namespace Ares.Examples
[CreateAssetMenu(fileName = "VillainData", menuName = "TimeMachine/VillainData")]
public class VillainsData : ScriptableObject
{
    [SerializeField] private List<VillainCharacter> characterData = new List<VillainCharacter>();
    public List<VillainCharacter> Data => characterData;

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
            AfflictionData defaultAfflictionData1 = ScriptableObject.CreateInstance<AfflictionData>(); // Correct instantiation
            afflictionsDictionary.dictionary[AfflictionData.AfflictionType.None] = defaultAfflictionData;

            AfflictionData defaultAfflictionData2 = ScriptableObject.CreateInstance<AfflictionData>(); // Correct instantiation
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
public class VillainCharacter
{
    public int villainId;
    [SerializeField] private ActorTypeMap.ActorType actorType;
    public ActorTypeMap.ActorType actor_Type => actorType;


    [SerializeField]
    public GameObject characterPrefab;
    [SerializeField]
    public Sprite icon;
    [TextArea]
    [SerializeField]
    public string villainName;
    [SerializeField]
    public string villainNickName;

    public bool isBoss;

    public Ares.Examples.Villain.VillainAbilityAction[] regularVillainAbilityActions;
   // public Ares.Examples.Villain.VillainAbilityAction[] specialVillainAbilityActions;
  
    public int itemDropId;
    public float itemDropChance;
    public int randomItemDropIds;

    public int reward_XP;


    public int XP;
    public int lvl;

    public float AttackDuration = .5f;
    public GameObject attackThrowPrefab;
    [Space]
    public GameObject regularTargetHitEffectPrefab;
    public GameObject specialTargetHitEffectPrefab;

    public int age;
    [SerializeField]
    [TextArea]
    public string era;
    [SerializeField]
    public int cost;
    [TextArea]
    [SerializeField]
    public string villainClass;
    public int maxHP;
    public int mp;
    [TextArea]
    [SerializeField]
    [HideInInspector]
    public string symbol;
    [SerializeField]
    public int health;
    [SerializeField]
    public int strength;
    [SerializeField]
    public float dexterity;
    [SerializeField]
    public float intelligence;
    [SerializeField]
    public float wisdom;
    [SerializeField]
    public float charisma;
    [SerializeField]
    public int defensePower;
    [SerializeField]
    public int speed;
    [SerializeField]
    public float magicPower;
    [SerializeField]
    public float criticalHitChance;
    [SerializeField]
    public float criticalHitDamage;
    [SerializeField]
    public float accuracy;
    public int reugular_ability_id;
    public float special_Ability_id;

    [TextArea]
    [SerializeField]
    public string abilityDescription;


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
  public string equipment;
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

    public AudioClip attackSound;
    public AudioClip specialAttackSound;
    public AudioClip takeDamageSound;
    public AudioClip healSound;
    public AudioClip exitSound;


    public void SetVillainType(string value)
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