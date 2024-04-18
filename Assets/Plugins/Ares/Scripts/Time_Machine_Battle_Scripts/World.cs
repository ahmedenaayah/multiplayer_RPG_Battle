 using System.Collections.Generic;
using UnityEngine;
using System; 
using Ares.Examples;
using UnityEditor;
/// <summary>
/// 
/// </summary>
//namespace Ares.Examples
[CreateAssetMenu(fileName = "WorldData", menuName = "TimeMachine/WorldData")]
public class World : ScriptableObject
{
    [SerializeField] public List<World_Data> worlds = new List<World_Data>();

    [SerializeField] public List<ScriptableObject> AllItems = new List<ScriptableObject>();
}

[Serializable]
public class World_Data
{
    [HideInInspector] public int bossID;
    [HideInInspector] public int level;

    public string worldTitle;
    public string worldActualName;
    public int WorldUse;

    [HideInInspector] public Sprite windowImage;
    [HideInInspector] public Sprite Background;
   
    [TextArea]
    public string worldStory;

    public List<Battle> Battles;
    public Battle BossBattle;

    //public Transform PlayerTransform;
    //public Transform CameraTransform;
    [HideInInspector] public GameObject HeroToUnlock;
    [HideInInspector] public string HeroName;

    [TextArea]
    [HideInInspector] public string worldDescription;

}

[System.Serializable]
public class Battle
{
    public RewardItem rewardItem;
    public bool isBattleCompleted;
    //public object item;

    //Test
    [HideInInspector] public StatEnhancerItem statEnhancerItem;
    [HideInInspector] public Consumable_Item consumable_Item;
    [HideInInspector] public int coins;
    [HideInInspector] public int gems;
    [HideInInspector] public GameObject worldHero;

    public enum RewardItem
    {
        Coins, Gems, StatEnhancer, consumable, Hero,
    }
}



