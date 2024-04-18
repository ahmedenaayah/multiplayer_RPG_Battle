 using System.Collections.Generic;
using UnityEngine;
using System; 
using Ares.Examples;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UI;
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
    public int level;

    public string worldTitle;
    public SceneNames scene;
    public UseCount use;
    public Sprite worldBackgroundImage;

    [HideInInspector] public string worldActualName;
    [HideInInspector] public int WorldUse;

    [HideInInspector] public Sprite windowImage;
    [HideInInspector] public Sprite Background;

    [TextArea]
    public string worldStory;

    public List<Battle> Battles;
    //public Battle BossBattle;

    [HideInInspector] public GameObject HeroToUnlock;
    [HideInInspector] public string HeroName;

    [TextArea]
    [HideInInspector] public string worldDescription;

    public enum SceneNames
    {
        Adventure_1,
        Adventure_2,
        Adventure_3,
        BattleRoyale_1,
        BattleRoyale_2,
        BattleRoyale_3,
        City_1,
        City_2,
        City_3,
        Dungeon_1,
        Dungeon_2,
        Dungeon_3,
        Dungeon_4,
        Heist,
        Knights_1,
        Knights_2,
        Nature,
        Pirates_1,
        Pirates_2,
        Pirates_3,
        Pirates_4,
        Samurai_1,
        Samurai_2,
        Samurai_3,
        SciFiCity_1,
        SciFiCity_2,
        Vikings_1,
        Vikings_2,
        Western_1,
        Western_2,
    }

    public enum UseCount
    {
        _1, _2,
    }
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


