using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
/// <summary>
/// 
/// </summary>
//namespace Ares.Examples
[CreateAssetMenu(fileName = "VillainData", menuName = "TimeMachine/VillainData")]
public class VillainsData : ScriptableObject
{
    [SerializeField] private List<VillainCharacter> characterData = new List<VillainCharacter>();
    public List<VillainCharacter> data => characterData;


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