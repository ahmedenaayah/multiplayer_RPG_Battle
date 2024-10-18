using UnityEngine;
using Ares.Examples;

/// <summary>Represents a collection of player preferences.</summary>
/// <remarks>
/// This class provides a way to store and retrieve player preferences in Unity.
/// </remarks>

public partial class PlayerPrefData : MonoBehaviour
{
    [SerializeField] private HeroData[] heroesData;
    [SerializeField] private VillainData[] villainsData;

    [System.Serializable]
    /// <summary>Represents data for a hero.</summary>
    private class HeroData
    {
        [SerializeField] public int ID;
        // [SerializeField] public int baseHP;
        [SerializeField] public int maxHP;
        // [SerializeField] public int baseIG;
        [SerializeField] public int maxIG;
        [SerializeField] public int XP;
        [SerializeField] public int baseAttackStrength;
        [SerializeField] public int baseDefendStrength;
        [SerializeField] public int speed;
        [SerializeField] public int heroLevel;
        [SerializeField] public int heroUpgradeLevel;
    }
    [System.Serializable]
    /// <summary>Represents data for a villain.</summary>
    private class VillainData
    {
        [SerializeField] public int ID;
        //  [SerializeField] public int baseHP;
        [SerializeField] public int maxHP;
        // [SerializeField] public int baseIG;
        [SerializeField] public int maxIG;
        //[SerializeField] public int XP;
        [SerializeField] public int baseAttackStrength;
        [SerializeField] public int baseDefendStrength;
        [SerializeField] public int speed;
        //  [SerializeField] public int heroLevel;
        //  [SerializeField] public int heroUpgradeLevel;
    }

    /// <summary>Copies villain encounter data from one index to another.</summary>
    /// <param name="source">The index of the source data.</param>
    /// <param name="destination">The index of the destination data.</param>
    /// <remarks>
    /// This method copies the villain encounter data from the source index to the destination index.
    /// It iterates through all the villains in the data and copies the encounter status of each villain from the source index to the destination index.
    /// It also copies the villain index count from the source index to the destination index.
    /// </remarks>
    public void CopyVillainEncounterData(int source, int destination)
    {
        for (var i = 0; i < villainsData.Length; i++)
        {
            var villain = villainsData[i];

            var status = PlayerPrefsConfiguration.hasVillainEncounteredInBattle(source, villain.ID);
            PlayerPrefsConfiguration.SetVillainEncounteredInBattle(destination, villain.ID, status);
        }
        var count = PlayerPrefsConfiguration.GetVillainIndexCount(source);
        PlayerPrefsConfiguration.SetVillainIndexCount(destination, count);
    }

    /// <summary>Sets the default player preferences.</summary>
    /// <remarks>
    /// This method deletes all existing player preferences and sets default values for each player.
    /// </remarks>
    public void SetDefaultPlayerPrefDatas()
    {
        PlayerPrefs.DeleteAll();

        PlayerPrefsConfiguration.currentPlayerId = 1;



        //        Debug.Log("Reset Player Pref & CSV New Data Fetched");
        for (int playerID = 1; playerID <= 3; playerID++)
        {
            for (int i = 1; i <= 7; i++)
            {
                PlayerPrefsConfiguration.SetTeamAcomplishment(playerID, i, false);
            }
            PlayerPrefsConfiguration.SetCurrentActiveTeam(playerID, TeamCompositionData.Team.None);

            PlayerPrefsConfiguration.DeletePlayerID(playerID);
            SetPlayerAndVillainDataReset(playerID);
            Timer.Instance.TimerReset(playerID);

            // PlayerPrefsConfiguration.SetTutorialBattleStatus(playerID, false);


            PlayerPrefsConfiguration.SetSelectedTutorialHero1(playerID, 6);
            PlayerPrefsConfiguration.SetSelectedTutorialHero2(playerID, 3);
            PlayerPrefsConfiguration.SetSelectedTutorialHero3(playerID, 1);

        }

        //  Debug.Log(".. Default PlayerPref Data Setted ");

        PlayerPrefs.SetInt("firstTimeLaunched", 1);
    }
    /// <summary>Resets the heroes' stats and equipment when the player is defeated.</summary>
    /// <remarks>
    /// This method sets the default heroes for the current player and restores their health to maximum.
    /// </remarks>
    //public void OnDefeatResetHeroes()
    //{
    //    var playerID = PlayerPrefsConfiguration.currentPlayerId;

    //    PlayerPrefsConfiguration.SelectDefaultHeroes(playerID, true);
    //    for (var i = 0; i < heroesData.Length; i++)
    //    {
    //        var hero = heroesData[i];
    //        PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, hero.ID, hero.maxHP);
    //        PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID, hero.ID, hero.maxHP);
    //    }
    //}
    /// <summary>Resets the player and villain data for a given player ID.</summary>
    /// <param name="playerID">The ID of the player whose data is being reset.</param>
    /// <remarks>
    /// This method resets various player and villain data for a given player ID, including team accomplishments, active team, 
    /// first time Nani novel launch status, villain index count, hero upgrade levels, current XP, current and max HP, 
    /// current and max IG, attack and defense strengths, current speed, and more.
    /// </remarks>
    public void SetPlayerAndVillainDataReset(int playerID)
    {
        for (int i = 1; i <= 7; i++)
        {
            PlayerPrefsConfiguration.SetTeamAcomplishment(playerID, i, false);
        }
        PlayerPrefsConfiguration.SetCurrentActiveTeam(playerID, TeamCompositionData.Team.None);
        // new
        PlayerPrefsConfiguration.SetFirstTimeNaniNovelLaunchStatus(playerID, false);


        PlayerPrefsConfiguration.SetVillainIndexCount(playerID, -1);
        // end
        PlayerPrefsConfiguration.SelectDefaultHeroes(playerID, true);

        PlayerPrefsConfiguration.SetCurrentStageLevelId(playerID, 1);

        PlayerPrefsConfiguration.SetTimesPlayed(playerID, 0);

        PlayerPrefsConfiguration.SetSelectPlayerProfile(playerID, 5);


         PlayerPrefsConfiguration.SetTutorialBattleStatus(playerID, false);

        for (var i = 0; i < heroesData.Length; i++)
        {
            var hero = heroesData[i];

            PlayerPrefsConfiguration.SetHeroUpgradeLevel(playerID, hero.ID, hero.heroUpgradeLevel);


            PlayerPrefsConfiguration.SetCurrentXpOfHero(playerID, hero.ID, hero.XP);


            PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, hero.ID, hero.maxHP);
            PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID, hero.ID, hero.maxHP);


            PlayerPrefsConfiguration.SetIgPowerOfHero(playerID, hero.ID, hero.maxIG, false, true);
            PlayerPrefsConfiguration.SetMaxIgOfHero(playerID, hero.ID, hero.maxIG);


            PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, hero.ID, hero.baseAttackStrength);


            PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, hero.ID, hero.baseDefendStrength);


            PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, hero.ID, hero.speed, false, true);
        }

        for (var i = 0; i < villainsData.Length; i++)
        {
            var villain = villainsData[i];

            //  PlayerPrefsConfiguration.SetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, villain.villainId, villain.heroLevel);


            //  PlayerPrefsConfiguration.SetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, villain.villainId, villain.heroXp);

            PlayerPrefsConfiguration.SetVillainEncounteredInBattle(playerID, villain.ID, false);

            PlayerPrefsConfiguration.SetCurrentHpOfEnemy(playerID, villain.ID, villain.maxHP);
            PlayerPrefsConfiguration.SetCurrentMaxHpOfEnemy(playerID, villain.ID, villain.maxHP);


            // PlayerPrefsConfiguration.SetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, villain.villainId, villain.maxMP);


            PlayerPrefsConfiguration.SetAttackStrengthOfEnemy(playerID, villain.ID, villain.baseAttackStrength);


            PlayerPrefsConfiguration.SetDefenceStrengthOfEnemy(playerID, villain.ID, villain.baseDefendStrength);


            PlayerPrefsConfiguration.SetCurrentSpeedOfEnemy(playerID, villain.ID, villain.speed);
        }
    }
    /// <summary>Sets the data for an array of heroes.</summary>
    /// <param name="heroes">The array of heroes to set data for.</param>
    /// <remarks>The method creates a new array of HeroData objects with the same length as the input array. It then iterates through the input array and sets the properties of each HeroData object based on the corresponding Hero object in the input array.</remarks>
    public void SetHeroesData(Hero[] heroes)
    {
        heroesData = new HeroData[heroes.Length];

        for (int i = 0; i < heroesData.Length; i++)
        {
            Hero hero = heroes[i];

            heroesData[i] = new HeroData();

            heroesData[i].ID = hero.heroId;

            // heroesData[i].baseHP = hero.baseHP;
            heroesData[i].maxHP = hero.maxHP;

            // heroesData[i].baseIG = hero.baseIG;
            heroesData[i].maxIG = hero.maxIG;

            heroesData[i].XP = hero.heroXp;
            heroesData[i].baseAttackStrength = hero.baseAttackStrength;
            heroesData[i].baseDefendStrength = hero.baseDefendStrength;

            heroesData[i].speed = hero.speed;

            heroesData[i].heroLevel = hero.heroLevel;
            heroesData[i].heroUpgradeLevel = hero.heroUpgradeLevel;
        }
    }

    /// <summary>Sets the data for an array of villains.</summary>
    /// <param name="villains">An array of villains.</param>
    /// <remarks>The method creates a new array of VillainData objects with the same length as the input array. It then iterates through the input array and sets the properties of each VillainData object based on the corresponding Villain object.</remarks>
    public void SetVillainsData(Villain[] villains)
    {
        villainsData = new VillainData[villains.Length];

        for (int i = 0; i < villains.Length; i++)
        {
            Villain villain = villains[i];

            villainsData[i] = new VillainData();
            villainsData[i].ID = villain.villainId;

            // villainsData[i].baseHP = villain.baseHP;
            villainsData[i].maxHP = villain.maxHP;

            // villainsData[i].baseIG = villain.baseMP;
            villainsData[i].maxIG = villain.maxMP;

            // villainData.XP = villain.villainXp;
            villainsData[i].baseAttackStrength = villain.baseAttackStrength;
            villainsData[i].baseDefendStrength = villain.baseDefendStrength;

            villainsData[i].speed = villain.speed;

            //villainData.heroUpgradeLevel = villain.u;


        }
    }
}
