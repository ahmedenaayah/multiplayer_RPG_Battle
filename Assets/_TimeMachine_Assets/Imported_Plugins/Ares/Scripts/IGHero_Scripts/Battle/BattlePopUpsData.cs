using System.Collections;
using System.Collections.Generic;
using Ares;
using UnityEngine;

[CreateAssetMenu(fileName = "BattlePopUpsData", menuName = "IGHero/BattlePopUpsData")]
/// <summary>A container for data related to battle pop-up messages.</summary>
/// <remarks>
/// This class is derived from Unity's ScriptableObject class, which allows it to be used as an asset in the Unity Editor.
/// It is intended to be used to store data related to battle pop-up messages, such as the text to display and the duration of the message.
/// </remarks>
public class BattlePopUpsData : ScriptableObject
{
    [SerializeField] private int maxPopUpsPerBattle;
    public int MaxPopUpsPerBattle => maxPopUpsPerBattle;

    [Header("value should be less than max PopUps In Battle ")]
    [SerializeField] private int maxPopUpsPerRound = 1;
    public int MaxPopUpsPerRound => maxPopUpsPerRound;

    [Space]
    [SerializeField] private float popUpTypeSpeed = 0.07f;
    [SerializeField] private float popUpStayDelay = 1.2f;

    public float PopUpTypeSpeed => popUpTypeSpeed;
    public float PopUpStayDelay => popUpStayDelay;

    [Space]
    [SerializeField] private VillainTypeVsAnyHero[] villainTypeVsAnyHeroData;
    public VillainTypeVsAnyHero[] VillainTypeVsAnyHeroData => villainTypeVsAnyHeroData;

    [SerializeField] private IndividualHeroVsAnyVillain[] individualHeroVsAnyVillainsData;
    public IndividualHeroVsAnyVillain[] IndividualHeroVsAnyVillainsData => individualHeroVsAnyVillainsData;

    [SerializeField] private IndividualVillainVsAnyHero[] individualVillainVsAnyHeroesData;
    public IndividualVillainVsAnyHero[] IndividualVillainVsAnyHeroesData => individualVillainVsAnyHeroesData;


    //#if UNITY_EDITOR
    //    private void OnValidate()
    //    {
    //        if (maxPopUpsPerRound > 6)
    //        {
    //            maxPopUpsPerRound = 6;
    //        }
    //        if (maxPopUpsPerBattle < maxPopUpsPerRound)
    //        {
    //            maxPopUpsPerBattle = maxPopUpsPerRound;
    //        }

    //    }

    //    private void Reset()
    //    {
    //        maxPopUpsPerRound = 1;
    //        maxPopUpsPerBattle = 4;

    //        popUpTypeSpeed = 0.07f;
    //        popUpStayDelay = 1.2f;
    //    }
    //#endif

    /// <summary>Enumeration of the different types of pop-ups that can be displayed in the game.</summary>
    public enum PopUpType
    {
        HeroTypeVsVillainType,
        VillainTypeVsAnyHero,

        IndividualHeroVsVillainType,
        IndividualHeroVsAnyVillain,

        HeroRunOutOfIg,

        IndividualVillainVsAnyHero,

        BattleFirstRound,
        None,
    }
    /// <summary>Represents the names of the heroes in the game.</summary>

    public enum HeroNames
    {
        Plasma, Memoria, Toxy, Collie, Orca, Tackle, Mastix, Bastet, Eos, Dender, Phage,
    }
    /// <summary>Enumeration of common villain names for medical scenarios.</summary>
    public enum VillainNames
    {
        StaphREUS, SuperBugMersa, StrepNoomo, StrepPyoGene, Enterio, CDiff, ActinUp, Neisseria, Eecoli, Klebzilla,
        SuedoMona, HemoPhyllis, SalmonFella, NTerrosaurus, PieLaurie, Campy, Lyme, PerTussis, Shig, Flu, RSVirus, Megalo,
        Mobi, Rubella, Gasp, Corona, Chickenpox, Addino, Gill, Thrusher, NoomoFungo, Histoplatimus, Blastem, Crypto, Gigi,
        ToxicPlasma, TrickyNellie, AnnieNematode, MegaWorm, TapeWorm,
    }

    /// <summary>Sets the maximum number of pop-ups that can appear in a single round.</summary>
    /// <param name="value">The maximum number of pop-ups allowed per round.</param>
    public void SetMaxPopPerRound(int value)
    {
        maxPopUpsPerRound = value;
    }
    /// <summary>Sets the maximum number of pop-ups allowed per battle.</summary>
    /// <param name="value">The maximum number of pop-ups allowed per battle.</param>
    public void SetMaxPopUpPerBattle(int value)
    {
        maxPopUpsPerBattle = value;
    }

    [System.Serializable]
    public class HeroTypeVsVillainType
    {

    }

    [System.Serializable]
    /// <summary>Represents a comparison between a villain type and any hero.</summary>
    /// <remarks>This class is used to determine the effectiveness of a villain type against any hero.</remarks>
    public class VillainTypeVsAnyHero
    {
        [SerializeField] private ActorTypeMap.ActorType actorType;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorTypePopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorTypeSpecificPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorTypeInformationPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] gameplayInformationPopUps;

        public ActorTypeMap.ActorType ActorType => actorType;

        [HideInInspector][TextArea(2, 10)] public string[] ActorTypePopUps;
        [HideInInspector][TextArea(2, 10)] public string[] ActorTypeSpecificPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] ActorTypeInformationPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] GameplayInformationPopUps;

        public void SetReferences()
        {
            ActorTypePopUps = (string[])actorTypePopUps.Clone();
            ActorTypeSpecificPopUps = (string[])actorTypeSpecificPopUps.Clone();
            ActorTypeInformationPopUps = (string[])actorTypeInformationPopUps.Clone();
            GameplayInformationPopUps = (string[])gameplayInformationPopUps.Clone();


        }
    }

    [System.Serializable]
    public class IndividualHeroVsVillainType
    {
    }

    [System.Serializable]
    /// <summary>Represents a battle between an individual hero and any villain.</summary>
    /// <remarks>The hero fights against any villain that is passed in.</remarks>
    public class IndividualHeroVsAnyVillain
    {
        [SerializeField] private HeroNames actorName;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorCellSpecificPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorSpecificPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorTypeInformationPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorTypeSpecificInformationPopUps;

        [TextArea(2, 10)]
        [SerializeField] private string[] gameplayInformationPopUps;


        public HeroNames ActorName => actorName;

        [HideInInspector][TextArea(2, 10)] public string[] ActorCellSpecificPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] ActorSpecificPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] ActorTypeInformationPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] ActorTypeSpecificInformationPopUps;
        [HideInInspector][TextArea(2, 10)] public string[] GameplayInformationPopUps;

        public void SetReferences()
        {

            ActorCellSpecificPopUps = (string[])actorCellSpecificPopUps.Clone();
            ActorSpecificPopUps = (string[])actorSpecificPopUps.Clone();
            ActorTypeInformationPopUps = (string[])actorTypeInformationPopUps.Clone();
            ActorTypeSpecificInformationPopUps = (string[])actorTypeSpecificInformationPopUps.Clone();
            GameplayInformationPopUps = (string[])gameplayInformationPopUps.Clone();
            ;
        }
    }

    [System.Serializable]
    public class HeroRunOutOfIg
    {
    }

    [System.Serializable]
    /// <summary>Represents a battle between an individual villain and any hero.</summary>
    /// <remarks>The villain fights against any hero that is available.</remarks>
    public class IndividualVillainVsAnyHero
    {
        [SerializeField] private VillainNames actorName;

        [TextArea(2, 10)]
        [SerializeField] private string[] actorPopUps;

        public VillainNames ActorName => actorName;

        [HideInInspector][TextArea(2, 10)] public string[] ActorPopUps;

        public void SetReferences()
        {
            ActorPopUps = (string[])actorPopUps.Clone();
        }

    }

    [System.Serializable]
    public class BattleFirstRound
    {
    }
}
