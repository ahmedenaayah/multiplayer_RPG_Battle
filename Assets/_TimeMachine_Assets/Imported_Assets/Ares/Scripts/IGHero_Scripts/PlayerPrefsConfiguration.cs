using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using Ares.Examples;
//using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static TeamCompositionData;


/// <summary>Represents a configuration that is stored using Unity's PlayerPrefs system.</summary>
/// <remarks>
/// This class is used to store configuration data that needs to persist between game sessions.
/// The PlayerPrefs system is used to store the data, which is stored in the registry on Windows and in a plist file on macOS.
/// </remarks>

public class PlayerPrefsConfiguration : MonoBehaviour
{

    public static int currentPlayerId = 1;
    public static int currentMapId = 0;
    //private static string stage_level = "stage_level";
    /*
        PlayerDetails - Created for each user
    */
    private static string player_id = "player_id";
    private static string unique_user_name = "unique_user_name";
    private static string selected_avatar_character_id = "selected_avatar_character_id";

    /*
        Player Game Status
    */
    private static string current_selected_player_number = "current_selected_player_number";
    private static string current_game_id = "current_game_id";
    private static string current_level_id = "current_level_id";
    private static string selected_hero_1 = "selected_hero_1";
    private static string selected_hero_2 = "selected_hero_2";
    private static string selected_hero_3 = "selected_hero_3";


    private static string selected_tutorial_hero_1 = "selected_tutorial_hero_1";
    private static string selected_tutorial_hero_2 = "selected_tutorial_hero_2";
    private static string selected_tutorial_hero_3 = "selected_tutorial_hero_3";

    private static string is_game_accomplished = "is_game_accomplished";

    /*
        PlayerSettings - Table to stores the saves
    */
    //private static string game_save_type = "is_game_auto_save";
    //private static string tutorial_enabled = "is_tutorial_enabled";
    //private static string sound_enabled = "is_sound_enabled";
    //private static string music_enabled = "is_music_enabled";
    //private static string vibration_enabled = "is_vibration_enabled";

    /* 
        Player Stats
    */
    private static string level_time = "level_time";
    private static string enemies_defeated = "enemies_defeated";
    private static string items_acquired = "items_acquired";
    private static string hours_played = "hours_played";
    private static string times_played = "times_played";

    /*
        Hero Details - Created for each hero separate for each user
    */
    private static string selected_accessory_id = "selected_accessory_id";
    private static string selected_weapon_id = "selected_weapon_id";
    private static string selected_armour_id = "selected_armour_id";


    private static string consumable_item_id = "consumable_item_id";

    private static string hero_upgrade_level = "hero_upgrade_level";
    private static string hero_current_hp = "hero_current_hp";

    private static string hero_current_max_hp = "hero_current_max_hp";
    private static string hero_base_hp = "hero_base_hp";


    private static string hero_current_xp = "hero_current_xp";
    private static string hero_current_speed = "hero_current_speed";
    private static string hero_attack_strength = "hero_attack_strength";
    private static string hero_defence_strength = "hero_defence_strength";
    private static string hero_ig_power = "hero_ig_power";
    private static string hero_max_ig_power = "hero_max_ig_power";

    private static string number_enemies_killed_by_this_hero = "number_enemies_killed_by_this_hero";

    private static string use_battle_local_player_prefs = "local";
    /*
    Enemy Details - Created for each enemy
    */
    private static string enemy_upgrade_level = "enemy_upgrade_level";
    private static string enemy_current_hp = "enemy_current_hp";
    private static string enemy_current_max_hp = "enemy_current_max_hp";
    private static string enemy_current_xp = "enemy_current_xp";
    private static string enemy_current_speed = "enemy_current_speed";
    private static string enemy_attack_strength = "enemy_attack_strength";
    private static string enemy_defence_strength = "enemy_defence_strength";


    private static string hero_previous_XP_Threshold = "hero_previous_XP_Threshold";
    private static string enemy_previous_XP_Threshold = "enemy_previous_XP_Threshold";
    private static string hero_next_XP_Threshold = "hero_next_XP_Threshold";
    private static string enemy_next_XP_Threshold = "enemy_next_XP_Threshold";

    private static string is_tutorial_enabled= "is_tutorial_enabled";
    private static string is_sound_enabled;
    private static string is_music_enabled;
    private static int is_vibration_enabled;

    private static string is_boss_battle_enabled="boss_battle_enable";

    private static string DELETE_PROFILE_ID = "delete_profile_id";
    private static string SELECTED_PLAYER_PROFILE = "selected_profile";

    private static string[] stageLevels = { Strings.BUS_STOP_LEVEL, Strings.LUNCH_ROOM_LEVEL, Strings.PLAY_GROUND_LEVEL, Strings.WATER_PARK_LEVEL };

    private static string VILLAIN_INDEX_COUNT = "Enemy_index_count";

    private static string music_volume = "music_volume";
    private static string sfx_volume = "sfx_volume";
    private static string battle_speed_option = "battle_speed_option";
    private static string battle_pause_option = "battle_pause_option";

    private static string copyProfileId = "copyProfileId";
    private const string copyDestinationId = "copyDestinationId";

    private const string IsTeamAccomlishedName = "teamAccomplished";

    static string coins = "user_coins";
    static string gems = "user_gems";


    private static string GetCopySourceProfileName(int profileId)
    {
        return copyProfileId + profileId.ToString();
    }

    public static int GetCopyProfileSourceId(int profileId)
    {
        return PlayerPrefs.GetInt(GetCopySourceProfileName(profileId), -1);
    }

    public static void SetCopyProfileSourceId(int sourceId, int profileId)
    {
        PlayerPrefs.SetInt(GetCopySourceProfileName(profileId), sourceId);
    }

    public static void SetTeamAcomplish(int profileId, bool flag)
    {
        var hasAcomlished = flag == true ? 1 : -1;
        PlayerPrefs.SetInt(GetIsTeamAccomlishmentName(profileId), hasAcomlished);
    }

    public static bool IsTeamAccomlished(int profileId)
    {
        return PlayerPrefs.GetInt(GetIsTeamAccomlishmentName(profileId), -1) == 1 ? true : false;
    }

    private static string GetIsTeamAccomlishmentName(int profileId)
    {
        return IsTeamAccomlishedName + profileId.ToString();
    }

    public static void ResetPlayerPrefs()
    {
        PlayerPrefs.SetInt("firstTimeLaunched", 1);
        for (int i = 1; i <= 3; i++)
        {
            PlayerPrefsConfiguration.currentPlayerId = i;

            PlayerPrefsConfiguration.SetSelectedHero1(i, 1);
            PlayerPrefsConfiguration.SetSelectedHero2(i, 2);
            PlayerPrefsConfiguration.SetSelectedHero3(i, 3);

            PlayerPrefsConfiguration.SetCurrentStageLevelId(i, 1);

            PlayerPrefsConfiguration.DeletePlayerID(i);
        }

        PlayerPrefsConfiguration.SetUniqueUserName(1, "John");
        PlayerPrefsConfiguration.SetUniqueUserName(2, "Tomy");
        PlayerPrefsConfiguration.SetUniqueUserName(3, "Kadio");

        PlayerPrefsConfiguration.SetTimesPlayed(1, 12);
        PlayerPrefsConfiguration.SetTimesPlayed(2, 32);
        PlayerPrefsConfiguration.SetTimesPlayed(3, 56);

        // PlayerPrefsConfiguration.SetEnemyIndexCount(-1);

        Debug.Log("Reset Player Pref & CSV New Data Fetched");
    }


    /*
    Player Details
    */



    /*
    Setter and Getter for Player ID
    */

    public static void SetplayerID(int playerNumber, int id)
    {
        PlayerPrefs.SetInt(PlayerPrefsConfiguration.player_id + playerNumber, id);
    }
    public static int GetplayerID(int playerNumber)
    {
        return PlayerPrefs.GetInt(PlayerPrefsConfiguration.player_id + playerNumber);
    }

    /*
      Setter and Getter for Unique User Name
      */


    public static void SetUniqueUserName(int playerID, string uniqueUserName)
    {
        PlayerPrefs.SetString(playerID.ToString() + PlayerPrefsConfiguration.unique_user_name, uniqueUserName);
    }
    public static string GetUniqueUserName(int playerID)
    {
        return PlayerPrefs.GetString(playerID.ToString() + PlayerPrefsConfiguration.unique_user_name);
    }


    /*
      Setter and Getter for Avatar ID
      Takes two parameters playerID
      */

    public static void SetAvatarId(int playerID, int avatarId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_avatar_character_id, avatarId);
    }
    public static int GetAvatarId(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_avatar_character_id);
    }
    //End

    /*
   Player Game Status Details Set And Get    
   */

    /*

      */
    public static void SetCurrentPlayerNumber(int playerNumber)
    {
        PlayerPrefs.SetInt(PlayerPrefsConfiguration.current_selected_player_number, playerNumber);
    }
    public static int GetCurrentPlayerNumber()
    {
        return PlayerPrefs.GetInt(PlayerPrefsConfiguration.current_selected_player_number, 1);
    }


    /*
          Setter and Getter for

      */
    public static void SetCurrentGameId(int playerID, int currentGameId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.current_game_id, currentGameId);
    }
    public static int GetCurrentGameId(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.current_game_id);
    }


    public static void DeletePlayerID(int playerID)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.DELETE_PROFILE_ID, 0);
    }
    public static void ActivePlayerID(int playerID)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.DELETE_PROFILE_ID, 1);
    }
    public static bool IsPlayerActive(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.DELETE_PROFILE_ID, 0) == 1 ? true : false;
    }


    public static void SetSelectPlayerProfile(int playerID, int profile)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.SELECTED_PLAYER_PROFILE, profile);
    }
    public static int GetSelectedPlayerProfile(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.SELECTED_PLAYER_PROFILE, 5);
    }


    /*
          Setter and Getter for

      */
    public static void SetCurrentStageLevelId(int playerID, int currentLevelId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + GetCurrentGameId(playerID).ToString() + PlayerPrefsConfiguration.current_level_id, currentLevelId);
    }
    public static int GetCurrentStageLevelId(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + GetCurrentGameId(playerID).ToString() + PlayerPrefsConfiguration.current_level_id, 1);
    }
    public static string GetCurrentStageLevelName(int playerID)
    {
        var currentStageLevel = PlayerPrefs.GetInt(playerID.ToString() + GetCurrentGameId(playerID).ToString() + PlayerPrefsConfiguration.current_level_id, 1);
        if (currentStageLevel > stageLevels.Length)
        {
            PlayerPrefsConfiguration.SetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId, 1);
            currentStageLevel = 1;
        }
        //        Debug.LogError(currentStageLevel+"..");
        return stageLevels[currentStageLevel - 1];
    }

    /*

      */
    public static void SetSelectedHero1(int playerID, int heroId)
    {
        //if (useBattleLocalPlayerPref)
        //{
            PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_1, heroId);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_1 + PlayerPrefsConfiguration.use_battle_local_player_prefs, heroId);

        //    }
        //    PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_1, heroId);

        //}
    }
    public static int GetSelectedHero1(int playerID)
    {
        //if (useBattleLocalPlayerPref)
        //{
            return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_1);

        //}
        //else
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_1);

        //}
    }


    /*
          Setter and Getter for

      */
    public static void SetSelectedHero2(int playerID, int heroId)
    {
        //if (useBattleLocalPlayerPref)
        //{
            PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_2, heroId);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_2 + PlayerPrefsConfiguration.use_battle_local_player_prefs, heroId);

        //    }
        //    PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_2, heroId);

        //}
    }
    public static int GetSelectedHero2(int playerID)
    {
        //if (useBattleLocalPlayerPref)
        //{
            return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_2);

        //}
        //else
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_2);


        //}
    }


    /*
          Setter and Getter for

      */

    public static void SetSelectedHero3(int playerID, int heroId)
    {
       
            PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_3, heroId);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_3 + PlayerPrefsConfiguration.use_battle_local_player_prefs, heroId);

        //    }
        //    PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_3, heroId);

        //}
    }
    public static int GetSelectedHero3(int playerID)
    {
        //if (useBattleLocalPlayerPref)
        //{
            return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_3);

        //}
        //else
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_hero_3);

        //}
    }



    /*

    */
    public static void SetSelectedTutorialHero1(int playerID, int heroId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_1, heroId);
    }
    public static int GetSelectedTutorialHero1(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_1);
    }


    /*
          Setter and Getter for

      */
    public static void SetSelectedTutorialHero2(int playerID, int heroId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_2, heroId);
    }
    public static int GetSelectedTutorialHero2(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_2);
    }


    /*
          Setter and Getter for

      */

    public static void SetSelectedTutorialHero3(int playerID, int heroId)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_3, heroId);
    }
    public static int GetSelectedTutorialHero3(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.selected_tutorial_hero_3);
    }

    /*
          Setter and Getter for

      */
    public static void SetGameAccomplished(int playerID, int gameNumber, bool isAccomplished)
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.is_game_accomplished + gameNumber, isAccomplished ? 1 : 0);
    }
    public static bool isGameAccomplished(int playerID, int gameNumber)
    {
        // 1 :accomplished 
        // 0 :not accomplished
        return (PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.is_game_accomplished + gameNumber) == 1) ? true : false;
    }
    //....End


    /*
    Hero Details - Get And Set    
    */


    /*

      */
    public static void SetSelectedAccessoryId(int playerID, int heroId, int accessoryId)                       // Hero Acccessory 
    {
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_accessory_id, accessoryId);
    }
    public static int GetSelectedAccessoryId(int playerID, int heroId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_accessory_id);
    }


    /*
          Setter and Getter for

      */
    public static void SetSelectedWeaponId(int playerID, int heroId, int weaponId)                             // Hero Weapon
    {
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_weapon_id, weaponId);
    }
    public static int GetSelectedWeaponId(int playerID, int heroId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_weapon_id);
    }


    /*
          Setter and Getter for

      */
    public static void SetSelectedArmourId(int playerID, int heroId, int armourId)                             //Hero Armour
    {
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_armour_id, armourId);
    }
    public static int GetSelectedArmourId(int playerID, int heroId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.selected_armour_id);
    }

    /*
       Setter and Getter for

   */
    public static void SetConsumableItemAmount( int consumableItemID, int consumableItemAmount)                             //Hero Armour
    {
        if (isTutorialEnabled())
        {
            return;
        }
        PlayerPrefs.SetInt( consumableItemID + PlayerPrefsConfiguration.consumable_item_id, consumableItemAmount);
    }
    public static int GetConsumableItemAmount( int consumableItemID)
    {
        if (isTutorialEnabled())
        {
            return 3;
        }
        return PlayerPrefs.GetInt( consumableItemID + PlayerPrefsConfiguration.consumable_item_id);
    }
   

    public static void SetConsumableItemAvailablity(int consumableItemID, bool unlock)                             //Hero Armour
    {         
        PlayerPrefs.SetInt("availabity" + consumableItemID + PlayerPrefsConfiguration.consumable_item_id, unlock?1:0 );
    }

    public static bool HasConsumableItemUnlocked(int consumableItemID)                             //Hero Armour
    {
        var status =  PlayerPrefs.GetInt("availabity" + consumableItemID + PlayerPrefsConfiguration.consumable_item_id,0);

        return status == 1 ? true : false;
    }


    public static void SetStatItemAmount(int statItemID, int statItemAmount)                             //Hero Armour
    {
        PlayerPrefs.SetInt("stat_amount" + statItemID, statItemAmount);
    }
    public static int GetStatItemAmount(int statItemID)
    {
        
        return PlayerPrefs.GetInt("stat_amount"+ statItemID);
    }

    public static void SetStatItemPurchaseCount(int statItemID, int statItemAmount)                             //Hero Armour
    {
        PlayerPrefs.SetInt("stat_purchase_count" + statItemID, statItemAmount);
    }
    public static int GetStatItemPurchaseCount(int statItemID)
    { 
        return PlayerPrefs.GetInt("stat_purchase_count" + statItemID,0);
    }

    public static void SetStatItemAvailablity(int statItemID, bool unlock)                             //Hero Armour
    {
        PlayerPrefs.SetInt("availabity_stat" + statItemID , unlock ? 1 : 0);
    }

    public static bool HasStatItemUnlocked(int statItemID)                             //Hero Armour
    {
        var status = PlayerPrefs.GetInt("availabity_stat" + statItemID, 0);

        return status == 1 ? true : false;
    }
    /*
          Setter and Getter for

      */
    public static void SetHeroUpgradeLevel(int playerID, int heroId, int upgradeLevel)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Upgrade Level
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_upgrade_level + PlayerPrefsConfiguration.use_battle_local_player_prefs, upgradeLevel);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_upgrade_level + PlayerPrefsConfiguration.use_battle_local_player_prefs, upgradeLevel);

        //    }
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_upgrade_level, upgradeLevel);

        //}
    }
    public static int GetHeroUpgradeLevel(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_upgrade_level + PlayerPrefsConfiguration.use_battle_local_player_prefs, 1);

        //}
        //else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_upgrade_level, 1);

        }
    }

    public static void SetHeroStatsUpdateStatus(int heroID, bool status)
    {
        PlayerPrefs.SetInt("stats_status" + heroID, status ? 0 : 1);
    }
    public static bool GetHeroStatsUpdateStatus(int heroID)
    {
        //print(PlayerPrefs.GetInt("stats_status" + heroID)+" valee" );
        return (PlayerPrefs.GetInt("stats_status" + heroID, 1)) == 0 ? true : false;
    }


    public static int GetCurrentStageAverageHeroCharacterLevel(int playerID)//, bool useBattleLocalPlayerPref = false)
    {
        return PlayerPrefs.GetInt("AverageHeroCharacterLevel" + playerID, 1);
    }

    public static void SetCurrentStageAverageHeroCharacterLevel(int playerID, int value)
    {
        PlayerPrefs.SetInt("AverageHeroCharacterLevel" + playerID, value);
    }

    public static int GetAverageOfAllHeroesCharacterLevel(int playerId)
    {
        float sum = 0;

        for (var i = 1; i <= 11; i++)
        {
            var heroCharacterLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(playerId, i);
            sum += heroCharacterLevel;
        }
        var average = (int)(sum / 11);
        //            Debug.Log("Average - " + average);

        return average;

    }
    /*
      Setter and Getter for
      */
    //Hero Current Max Hp 
    public static void SetCurrentMaxHpOfHero(int playerID, int heroId, int currentMaxHp)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentMaxHp);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentMaxHp);

        //    }
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp, currentMaxHp);

        //  }
    }

    public static int GetBaseHpOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)
    {
    
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_base_hp);

    }
    public static void SetBaseHpOfHero(int playerID, int heroId, int baseHp)
    {

        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_base_hp, baseHp);

    }


    public static int GetCurrentMaxHpOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)
    {
    
        //if (PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp) < PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_base_hp))
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp);
        //}
        //else
        //{
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp);
  //      }
    }

    public static void SetCurrentHpOfHero(int playerID, int heroId, int currentHp)
    {
     
            PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_hp , currentHp);

    }


    public static int GetCurrentHpOfHero(int playerID, int heroId)
    {
     
        //if (PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp) < PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_base_hp))
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp);
        //}
        //else
        //{
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_hp);
   //     }
    }


    /*
      Setter and Getter for
      */
    public static void SetCurrentXpOfHero(int playerID, int heroId, int currentXp)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Current Xp
    {
  
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_xp, currentXp);

    }
    public static int GetCurrentXpOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false)
    {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_xp);

    }



    public static void SetPreviousXpThresholdOfHero(int playerID, int heroID, int previousXPThreshold)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Current Xp
    {

        PlayerPrefs.SetInt(playerID.ToString() + heroID + PlayerPrefsConfiguration.hero_previous_XP_Threshold, previousXPThreshold);

    }
    public static int GetPreviousXpThresholdOfHero(int playerID, int heroID)//, bool useBattleLocalPlayerPref = false)
    {
      
            return PlayerPrefs.GetInt(playerID.ToString() + heroID + PlayerPrefsConfiguration.hero_previous_XP_Threshold);

    }



    public static void SetPreviousXpThresholdOfEnemy(int playerID, int EnemyId, int previousXPThreshold)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Current Xp
    {

        PlayerPrefs.SetInt(playerID.ToString() + EnemyId + PlayerPrefsConfiguration.enemy_previous_XP_Threshold, previousXPThreshold);

    }
    public static int GetPreviousXpThresholdOfEnemy(int playerID, int EnemyId)//, bool useBattleLocalPlayerPref = false)
    {
            return PlayerPrefs.GetInt(playerID.ToString() + EnemyId + PlayerPrefsConfiguration.enemy_previous_XP_Threshold);
    }






    public static void SetNextXpThresholdOfHero(int playerID, int heroID, int nextXPThreshold)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Current Xp
    {

        PlayerPrefs.SetInt(playerID.ToString() + heroID + PlayerPrefsConfiguration.hero_next_XP_Threshold, nextXPThreshold);

    }
    public static int GetNextXpThresholdOfHero(int playerID, int heroID)//, bool useBattleLocalPlayerPref = false)
    {

        return PlayerPrefs.GetInt(playerID.ToString() + heroID + PlayerPrefsConfiguration.hero_next_XP_Threshold);

    }



    public static void SetNextXpThresholdOfEnemy(int playerID, int EnemyId, int nextXPThreshold)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                         //Hero Current Xp
    {

        PlayerPrefs.SetInt(playerID.ToString() + EnemyId + PlayerPrefsConfiguration.enemy_next_XP_Threshold, nextXPThreshold);

    }
    public static int GetNextXpThresholdOfEnemy(int playerID, int EnemyId)//, bool useBattleLocalPlayerPref = false)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + EnemyId + PlayerPrefsConfiguration.enemy_next_XP_Threshold);
    }





    public static void SetCurrentSpeedOfHero(int playerID, int heroId, int currentSpeed, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                      // Hero Current Speed
    {
        if (useBattleLocalPlayerPref)
        {
            PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_speed + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentSpeed);

        }
        else
        {
            if (updateBothValues)
            {
                PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_speed + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentSpeed);

            }
            PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_speed, currentSpeed);

        }
    }
    public static int GetCurrentSpeedOfHero(int playerID, int heroId, bool useBattleLocalPlayerPref = false)
    {
        if (useBattleLocalPlayerPref)
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_speed + PlayerPrefsConfiguration.use_battle_local_player_prefs);

        }
        else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_speed);

        }
    }


    /*
      Setter and Getter for
      */
    public static void SetAttackStrengthOfHero(int playerID, int heroId, int attackStrength)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                  //Hero Attack Strength
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_attack_strength + PlayerPrefsConfiguration.use_battle_local_player_prefs, attackStrength);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_attack_strength + PlayerPrefsConfiguration.use_battle_local_player_prefs, attackStrength);

        //    }
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_attack_strength, attackStrength);

        // }
    }
    public static int GetAttackStrengthOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_attack_strength + PlayerPrefsConfiguration.use_battle_local_player_prefs);

        //}
        //else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_attack_strength);


        }
    }


    /*
      Setter and Getter for
      */
    public static void SetDefenceStrengthOfHero(int playerID, int heroId, int defenceStrength)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                 // Hero Defence
    {
        //if(useBattleLocalPlayerPref)
        //{
        //    PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_defence_strength + PlayerPrefsConfiguration.use_battle_local_player_prefs, defenceStrength);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_defence_strength + PlayerPrefsConfiguration.use_battle_local_player_prefs, defenceStrength);

        //    }
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_defence_strength, defenceStrength);

        // }
    }
    public static int GetDefenceStrengthOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_defence_strength+PlayerPrefsConfiguration.use_battle_local_player_prefs);
        //}
        //else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_defence_strength);

        }
    }


    /*
      Setter and Getter for
      */
    public static void SetIgPowerOfHero(int playerID, int heroId, int heroIgPower, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)                             // Hero Ig Power
    {
        if (useBattleLocalPlayerPref)
        {
            PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_ig_power + PlayerPrefsConfiguration.use_battle_local_player_prefs, heroIgPower);
        }
        else
        {
            if (updateBothValues)
            {
                PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_ig_power + PlayerPrefsConfiguration.use_battle_local_player_prefs, heroIgPower);

            }

            PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_ig_power, heroIgPower);
        }

    }
    public static int GetIgPowerOfHero(int playerID, int heroId, bool useBattleLocalPlayerPref = false)
    {
        if (useBattleLocalPlayerPref)
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_ig_power + PlayerPrefsConfiguration.use_battle_local_player_prefs);

        }
        else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_ig_power);
        }
    }
    public static void SetMaxIgOfHero(int playerID, int heroId, int maxIg)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentMaxHp);

        //}
        //else
        //{
        //    if (updateBothValues)
        //    {
        //        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp + PlayerPrefsConfiguration.use_battle_local_player_prefs, currentMaxHp);

        //    }
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_max_ig_power, maxIg);

        //  }
    }

    public static int GetMaxIgOfHero(int playerID, int heroId)//, bool useBattleLocalPlayerPref = false, bool updateBothValues = false)
    {
        //if (useBattleLocalPlayerPref)
        //{
        //    return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_current_max_hp + PlayerPrefsConfiguration.use_battle_local_player_prefs);

        //}
        //else
        {
            return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.hero_max_ig_power, 100);

        }
    }
    /*
      Setter and Getter for
      */
    public static void SetNumberOfEnemiesKilledByTheHero(int playerID, int heroId, int enemiesKilledCount)      // Hero Enemies Killed Count
    {
        PlayerPrefs.SetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.number_enemies_killed_by_this_hero, enemiesKilledCount);
    }
    public static int GetNumberOfEnemiesKilledByTheHero(int playerID, int heroId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + heroId + PlayerPrefsConfiguration.number_enemies_killed_by_this_hero);
    }
    //End Hero Details


    /*
    Enemies Details Get And Set
    */


    /*
      Setter and Getter for
      */
    public static void SetEnemyUpgradeLevel(int playerID, int enemyId, int upgradeLevel)                         //Enemy Upgrade Level
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_upgrade_level, upgradeLevel);
    }
    public static int GetEnemyUpgradeLevel(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_upgrade_level);
    }


    /*
      Setter and Getter for
      */
    public static void SetCurrentHpOfEnemy(int playerID, int enemyId, int currentHp)                         //Enemy Current Hp
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_hp, currentHp);
    }
    public static int GetCurrentHpOfEnemy(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_hp);
    }


    //Hero Current Max Hp SetCurrentMaxHpOfEnemy
    public static void SetCurrentMaxHpOfEnemy(int playerID, int enemyID, int currentMaxHp)
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyID + PlayerPrefsConfiguration.enemy_current_max_hp, currentMaxHp);
    }


    public static int GetCurrentMaxHpOfEnemy(int playerID, int enemyID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyID + PlayerPrefsConfiguration.enemy_current_max_hp);
    }


    /*
      Setter and Getter for
      */
    public static void SetCurrentXpOfEnemy(int playerID, int enemyId, int currentXp)                         //Enemy Current Xp
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_xp, currentXp);
    }
    public static int GetCurrentXpOfEnemy(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_xp);
    }


    /*
      Setter and Getter for
      */
    public static void SetCurrentSpeedOfEnemy(int playerID, int enemyId, int currentSpeed)                      // Enemy Current Speed
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_speed, currentSpeed);
    }
    public static int GetCurrentSpeedOfEnemy(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_current_speed);
    }



    /*
      Setter and Getter to increase strength of enemy
      */

    public static void SetAttackStrengthOfEnemy(int playerID, int enemyId, int attackStrength)                  //Enemy Attack Strength
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_attack_strength, attackStrength);
    }
    public static int GetAttackStrengthOfEnemy(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_attack_strength);
    }


    /*
      Setter and Getter to increase defence of enemy 
      */

    public static void SetDefenceStrengthOfEnemy(int playerID, int enemyId, int defenceStrength)                 // Enemy Defence
    {
        PlayerPrefs.SetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_defence_strength, defenceStrength);
    }
    public static int GetDefenceStrengthOfEnemy(int playerID, int enemyId)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + enemyId + PlayerPrefsConfiguration.enemy_defence_strength);
    }//End Enemies Details

    /*
    Player Settings Detail Set And Get
    */


    /*
      Setter and Getter for
      */


    // TO EDIT LATER 
    /* public static void SetGameSaveType(int playerID, string type)                 // Setting Save Type
     {
         PlayerPrefs.SetString(playerID.ToString()+PlayerPrefsConfiguration.game_save_type,type);
     }
     public static PlayerPrefsConfiguration.GameSaveType GetGameSaveType(int playerID)
     {  
        return  GameSaveType(PlayerPrefs.GetString(playerID.ToString()+PlayerPrefsConfiguration.game_save_type));
     }
 */




    /*
      Setter and Getter for
      */

    public static void SetTutorialStatus(bool tutorialStatus)                 // Setting Tutorial Status
    {
        PlayerPrefs.SetInt(PlayerPrefsConfiguration.is_tutorial_enabled, tutorialStatus ? 1 : 0);
    }
    public static bool isTutorialEnabled()
    {
        return (PlayerPrefs.GetInt(PlayerPrefsConfiguration.is_tutorial_enabled) == 1 ? true : false);
    }

    /*
     Setter and Getter for
     */

    public static void SetBossBattleEnabled( bool status)                 // Setting Tutorial Status
    {
        PlayerPrefs.SetInt( PlayerPrefsConfiguration.is_boss_battle_enabled, status ? 1 : 0);
    }
    public static bool isBossBattleEnabled()
    {
        return (PlayerPrefs.GetInt(PlayerPrefsConfiguration.is_boss_battle_enabled, 0) == 1 ? true : false);
    }

    /* public static void SetTutorialStatus(int playerID, bool tutorialStatus)                 // Setting Tutorial Status
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.is_tutorial_enabled, tutorialStatus ? 1 : 0);
    }
    public static bool isTutorialEnabled(int playerID)
    {
        return (PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.is_tutorial_enabled) == 1 ? true : false);
    }*/


    /*
      Setter and Getter for
      */

    public static void SetSoundEnabled(int playerID, bool isSoundEnabled)                 // Setting Sound Status
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.is_sound_enabled, isSoundEnabled ? 1 : 0);
    }
    public static bool isSoundEnabled(int playerID)
    {
        return (PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.is_sound_enabled) == 1) ? true : false;
    }



    /*
      Setter and Getter for
      */

    public static void SetMusicEnabled(int playerID, int isMusicEnabled)                 // Setting Music Status
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.is_music_enabled, isMusicEnabled);
    }
    public static bool isMusicEnabled(int playerID)
    {
        return (PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.is_music_enabled) == 1) ? true : false;
    }


    /*
      Setter and Getter for
      */

    public static void SetVibrationEnabled(int playerID, int isVibrationEnabled)                 // Setting Vibration Status
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.is_vibration_enabled, isVibrationEnabled);
    }
    public static bool isVibrationEnabled(int playerID)
    {
        return (PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.is_vibration_enabled) == 1) ? true : false;
    } //End

    /*
    Player Stats Details Get And Set
    */


    /*
      Setter and Getter for
      */

    public static void SetLevelTime(int playerID, int level, int time)                 // Stats Level 1 Best Time
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.level_time + level, time);
    }
    public static int GetLevelTime(int playerID, int level)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.level_time + level);
    }


    /*
      Setter and Getter for
      */

    public static void SetNumberOfEnemiesDefeated(int playerID, int enemiesKilledCount)      // Stats Enemies Defeated Count
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.enemies_defeated, enemiesKilledCount);
    }
    public static int GetNumberOfEnemiesDefeated(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.enemies_defeated);
    }


    /*
      Setter and Getter for
      */
    public static void SetNumberOfItemsAcquired(int playerID, int count)      // Stats Items Acquired
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.items_acquired, count);
    }
    public static int GetNumberOfItemsAcquired(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.items_acquired);
    }

    /*
      Setter and Getter for
      */
    public static void SetHoursPlayed(int playerID, int hours)      // Stats Hours played
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.hours_played, hours);
    }
    public static int GetHoursPlayed(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.hours_played);
    }

    /*
      Setter and Getter for
      */
    public static void SetTimesPlayed(int playerID, int times)      // Stats Times Played
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.times_played, times);
    }
    public static int GetTimesPlayed(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.times_played);
    } //End





    /*
     Setter and Getter for
     */
    public static void SetMusicVolume(int playerID, float volume)      // Stats Times Played
    {
        PlayerPrefs.SetFloat(playerID.ToString() + PlayerPrefsConfiguration.music_volume, volume);
    }
    public static float GetMusicVolume(int playerID)
    {
        return PlayerPrefs.GetFloat(playerID.ToString() + PlayerPrefsConfiguration.music_volume, 1);
    } //End

    /*
     Setter and Getter for
     */
    public static void SetSfxVolume(int playerID, float volume)      // Stats Times Played
    {
        PlayerPrefs.SetFloat(playerID.ToString() + PlayerPrefsConfiguration.sfx_volume, volume);
    }
    public static float GetSfxVolume(int playerID)
    {
        return PlayerPrefs.GetFloat(playerID.ToString() + PlayerPrefsConfiguration.sfx_volume, 1);
    } //End

    /*
     Setter and Getter for
     */
    public static void SetBattleSpeedOption(int playerID, int option)      // Stats Times Played
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.battle_speed_option, option);
    }
    public static int GetBattleSpeedOption(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.battle_speed_option, 0);
    } //End

    /*
     Setter and Getter for
     */
    public static void SetBattlePauseOption(int playerID, int option)      // Stats Times Played
    {
        PlayerPrefs.SetInt(playerID.ToString() + PlayerPrefsConfiguration.battle_pause_option, option);
    }
    public static int GetBattlePauseOption(int playerID)
    {
        return PlayerPrefs.GetInt(playerID.ToString() + PlayerPrefsConfiguration.battle_pause_option, 0);
    } //End

    public static void SetPlayerInCodexScene(bool inCodexScene)
    {
        PlayerPrefs.SetInt("PlayerInCodexScene", inCodexScene ? 0 : 1);
    }

    public static bool IsBackFromCodexScene()
    {
        var value = PlayerPrefs.GetInt("PlayerInCodexScene", 1);
        if (value == 0)
        {
            return true;
        }
        return false;
    }

    public static void SetFirstTimeNaniNovelLaunchStatus(int playerID, bool loaded)
    {
        PlayerPrefs.SetInt("NaniNovelLoadStatus" + playerID, loaded ? 1 : 0);
    }

    public static bool IsNaniNovelLoadedFirstTime(int playerID)
    {
        var value = PlayerPrefs.GetInt("NaniNovelLoadStatus" + playerID, 0);
        if (value == 0)
        {
            return false;
        }
        return true;
    }

    public static void SetVillainEncounteredInBattle(int playerID, int villainIndex, bool enabled)                 // Setting Tutorial Status
    {
        PlayerPrefs.SetInt(playerID.ToString() + "VillainEncountered" + villainIndex, enabled ? 1 : 0);
    }
    public static bool hasVillainEncounteredInBattle(int playerID, int villainIndex)
    {
        return (PlayerPrefs.GetInt(playerID.ToString() + "VillainEncountered" + villainIndex, 0) == 1 ? true : false);
    }
    public static void SetVillainIndexCount(int playerID, int count)
    {
        PlayerPrefs.SetInt(playerID + VILLAIN_INDEX_COUNT, count);
    }
    public static int GetVillainIndexCount(int playerID)
    {
        return PlayerPrefs.GetInt(playerID + VILLAIN_INDEX_COUNT, -1);
    }

    public static void SetUserPrivacyPolicyAgreement(int count)
    {
        PlayerPrefs.SetInt("privacyPolicy", count);
    }
    public static int GetUserAcceptedPrivacyPolicyAgreementCount()
    {
        var value = PlayerPrefs.GetInt("privacyPolicy", 0);

        return value;
    }
    public static bool HasUserAcceptedPrivacyPolicyAgreement()
    {
        var value = PlayerPrefs.GetInt("privacyPolicy", 0);
        if (value == 3)
        {
            return true;
        }
        return false;
    }
    public static void SetUserEULAAgreement(int count)
    {
        PlayerPrefs.SetInt("eula", count);
    }
    public static int GetUserEULAAgreementCount()
    {
        var value = PlayerPrefs.GetInt("eula", 0);

        return value;
    }
    public static bool HasUserEULAAgreement()
    {
        var value = PlayerPrefs.GetInt("eula", 0);
        if (value == 2)
        {
            return true;
        }
        return false;
    }

    private const string specialIgRewardName = "specialIgRewardName";

    public static bool IsSpecialIgRewardAvailable()
    {
        return PlayerPrefs.GetInt(specialIgRewardName, 0) <= 0 ? false : true;
    }

    public static void SetSpecialIgRewardAvailability(bool flag)
    {
        var score = flag == true ? 5 : 0;
        PlayerPrefs.SetInt(specialIgRewardName, score);
    }

    public static bool IsSpecialIgRewardCollected(int playerProfileId, int mapId)
    {
        return PlayerPrefs.GetInt(GetSpecialIgRewardName(playerProfileId, mapId), 0) == 0 ? false : true;
    }

    public static void SetSpecialIgReward(int playerProfileId, int mapId, bool isCollected)
    {
        var score = isCollected == true ? 5 : 0;
        PlayerPrefs.SetInt(GetSpecialIgRewardName(playerProfileId, mapId), score);
    }


    private static string GetSpecialIgRewardName(int playerProfileId, int mapId)
    {
        return specialIgRewardName + playerProfileId.ToString() + mapId.ToString();
    }

    // IG Reward Item Count
    public static void SetSpecialIgRewardCount(int playerProfileId, int count)
    {
        PlayerPrefs.SetInt(playerProfileId + "IgCount", count);
    }

    public static int GetSpecialIgRewardCount(int playerProfileId)
    {
        return PlayerPrefs.GetInt(playerProfileId + "IgCount", 5);
    }
    // END


    public static void SetGameTestingStatus(bool status)
    {
        var score = status == true ? 1 : 0;
        PlayerPrefs.SetInt("TestingSts", score);
    }
    public static bool IsGameTesting()
    {
        var status = PlayerPrefs.GetInt("TestingSts", 0);
        return status == 1 ? true : false;

    }

    private static string teamComposition = "team";

    public static void SetHeroAvailability(int heroId, bool available)
    {
        PlayerPrefs.SetInt(teamComposition + "hero" + heroId, available ? 1 : 0);
    }
    public static bool IsHeroAvailable(int heroId)
    {
        return PlayerPrefs.GetInt(teamComposition + "hero" + heroId, 1) == 1 ? true : false;
    }
    public static void SelectDefaultHeroes(int playerId, bool select)
    {
        PlayerPrefs.SetInt("SelectDefault" + playerId, select ? 1 : 0);
    }
    public static bool IsDefaultHeroesSelected(int playerId)
    {
        return PlayerPrefs.GetInt("SelectDefault" + playerId, 1) == 0 ? true : false;
    }

    public static void SetTeamAcomplishment(int playerID, int teamID, bool status)
    {
        var pref = teamComposition + "acm" + playerID + teamID;

        //      //  Debug.Log(pref + "  Pref  SET teamID   " + teamID);

        PlayerPrefs.SetInt(pref, (status ? 1 : 0));
    }
    public static bool IsTeamAcomplished(int playerID, int teamID)
    {
        var pref = teamComposition + "acm" + playerID + teamID;
        var prefValue = PlayerPrefs.GetInt(pref, 0);

        //        Debug.Log(pref + "  Pref  teamID   " + teamID + "  value " + prefValue);

        return prefValue == 1 ? true : false;
    }

    public static void SetCurrentActiveTeamID(int playerID, int teamID)
    {
        PlayerPrefs.SetInt(teamComposition + "id_active" + playerID, teamID);
    }
    public static int GetCurrentActiveTeamID(int playerID)
    {
        return PlayerPrefs.GetInt(teamComposition + "id_active" + playerID, -1);
    }
    public static void SetCurrentActiveTeam(int playerID, TeamCompositionData.Team team)
    {
        PlayerPrefs.SetString(teamComposition + "active" + playerID, team.ToString());
    }
    public static TeamCompositionData.Team GetCurrentActiveTeam(int playerID)
    {
        var value = PlayerPrefs.GetString(teamComposition + "active" + playerID);

        switch (value)
        {
            case "FullIgHeroTeam":
                return TeamCompositionData.Team.FullIgHeroTeam;

            case "AmnesiaAgents":
                return TeamCompositionData.Team.AmnesiaAgents;

            case "TigerTeam":
                return TeamCompositionData.Team.TigerTeam;

            case "ComBaTTeam":
                return TeamCompositionData.Team.ComBaTTeam;

            case "MissingMacro":
                return TeamCompositionData.Team.MissingMacro;

            case "DendroDisappeared":
                return TeamCompositionData.Team.DendroDisappeared;

            case "NeutroNowhere":
                return TeamCompositionData.Team.NeutroNowhere;

            default:
                return TeamCompositionData.Team.None;

        }

    }

    public static void SetCurrentActiveTeamBossID( int bossID)
    {
        PlayerPrefs.SetInt(teamComposition + "boss" , bossID);
    }
    public static int GetCurrentActiveTeamBossID()
    {
        return PlayerPrefs.GetInt(teamComposition + "boss" , 2);
    }


    public static void SetCurrentMapID(int playerID, int MapID, string from)
    {
        // Debug.LogError(from+" SET  Curret map id setting fir .... " +MapID);
        PlayerPrefs.SetInt("current_map_id" + playerID, MapID);
    }
    public static void CopyPasteCurrentMapId(int sourcePlayerID, int DestinationPlayerID)
    {
        var sourceCurrentMapID = PlayerPrefs.GetInt("current_map_id" + sourcePlayerID, 0);
        PlayerPrefs.SetInt("current_map_id" + DestinationPlayerID, sourceCurrentMapID);
    }
    

    public static bool IsAllMapsAcomplished(int playerID)
    {
        var currentMapID = PlayerPrefs.GetInt("current_map_id" + playerID, 0);

        Debug.Log(currentMapID + "  current map id ");
        if (currentMapID == 1)
        {
            return true;
        }
        return false;
    }

    public static void SetTutorialBattleStatus(int playerID, bool status)
    {
        var score = status == true ? 1 : 0;
        PlayerPrefs.SetInt(playerID + "ProfileTutorialBattle", score);
    }
    public static bool IsFirstTimeTutorialBattleTriggered(int playerID)
    {
        var status = PlayerPrefs.GetInt(playerID + "ProfileTutorialBattle", 0);
        return status == 1 ? true : false;

    }

    public static void SetTeamScrollView(int playerID, float value)
    {
        PlayerPrefs.SetFloat("scroll_value" + playerID, value);

    }
    public static float GetTeamScrollView(int playerID)
    {
        return PlayerPrefs.GetFloat("scroll_value" + playerID, 0);

    }

    public static void SetBattleWonStatus(bool status)
    {
        PlayerPrefs.SetInt("IsLastBattleWon", status ?1: 0);
    }
    public static bool GetBattleWonStatus()
    {
       return PlayerPrefs.GetInt("IsLastBattleWon",  0) == 1 ? true : false; 
    }

    /////////////////////// ADDED BY IBRM ///////////////////////////

    public static void SetCurrentWorldName(string worldName)
    {
        PlayerPrefs.SetString("CurrentWorldName", worldName);
    }
    public static string GetCurrentWorldName()
    {
        return PlayerPrefs.GetString("CurrentWorldName");
    }

    public static void SetCurrentBattleIndex(int BattleIndex)
    {
        PlayerPrefs.SetInt("CurrentBattleIndex", BattleIndex);
    }
    public static int GetCurrentBattleIndex()
    {
        return PlayerPrefs.GetInt("CurrentBattleIndex");
    }

    public static void Set_IsBossBattle(bool isBossBattle)
    {
        var value = isBossBattle == false ? 0 : 1;
        PlayerPrefs.SetInt("isBossBattle", value);
    }

    public static bool Get_IsBossBattle()
    {
        var value = PlayerPrefs.GetInt("isBossBattle") == 0 ? false : true;
        return value;
    }


    public static void SetCoins(int playerID, int coins)
    {
        PlayerPrefs.SetInt(PlayerPrefsConfiguration.coins, coins);
    }
    public static int GetCoins(int playerID )
    {
        return PlayerPrefs.GetInt(coins);
    }


    public static void SetGems(int playerID, int gems)
    {
        PlayerPrefs.SetInt(PlayerPrefsConfiguration.gems, gems);
    }
    public static int GetGems(int playerID)
    {
        return PlayerPrefs.GetInt(gems);
    }

    public static void Set_IsBattleToMap(bool transition)
    {
        var value = transition == false ? 0 : 1;
        PlayerPrefs.SetInt("isBattleToMap", value);
    }

    public static bool Get_IsBattleToMap()
    {
        var value = PlayerPrefs.GetInt("isBattleToMap") == 0 ? false : true;
        return value;
    }

    public static void Set_RespawningTransformIndex(int Index)
    {
        PlayerPrefs.SetInt("RespawningTransformIndex", Index);
    }

    public static int Get_RespawningTransformIndex()
    {
        return PlayerPrefs.GetInt("RespawningTransformIndex");
    }

    public static void Set_IsMapToBattle(bool transition)
    {
        var value = transition == false ? 0 : 1;
        PlayerPrefs.SetInt("isMapToBattle", value);
    }

    public static bool Get_IsMapToBattle()
    {
        var value = PlayerPrefs.GetInt("isMapToBattle") == 0 ? false : true;
        return value;
    }
    public static void ResetWorldQuestItemPlayerPref()
    {
        for (int i = 1;i<10;i++)
        {
            string itemKey = "item_status" + i;
            if(PlayerPrefs.HasKey(itemKey))
            {
                PlayerPrefs.DeleteKey(itemKey);
            }
        }

        SetCurrentBattleQuestItemID(0);
    }
    public static void SetCurrentWorldItemStatus(int questItemId,bool accomplished)
    {
        PlayerPrefs.SetInt("item_status"+ questItemId, accomplished ? 1 :0);
    }
    public static bool HasCurrentWorldQuestItemAccomplished(int questItemId)
    {
        return PlayerPrefs.GetInt("item_status"+ questItemId, 0) == 1 ? true : false;            
    }

    public static void SetCurrentBattleQuestItemID(int questItemId)
    {
        PlayerPrefs.SetInt("battle_quest_id" ,  questItemId);
    }
    public static int GetCurrentBattleQuestItemID()
    {
        return PlayerPrefs.GetInt("battle_quest_id" , 1);
    }
    public static void SetWorldAccomplishStatus(int worldId, bool accomplished)
    {
        PlayerPrefs.SetInt("world_status" + worldId, accomplished ? 1 : 0);
      //  print(worldId + "  ffffffffffffff  " + accomplished);
    }
    public static bool HasWorldAccomplished(int worldId)
    {
        return PlayerPrefs.GetInt("world_status" + worldId, 0) == 1 ? true : false;
    }
    public static void SetStoryPlayedFirstTime(bool isStoryPlayed)
    {
        PlayerPrefs.SetInt("story_status" , isStoryPlayed ? 1 : 0);
    }
    public static bool IsStoryPlayedFirstTime()
    {
        return PlayerPrefs.GetInt("story_status" , 0) == 1 ? true : false;
    }


    public static void NewMapUnlockStatus(bool status)
    {
        PlayerPrefs.SetInt("new_level_unlock" , status ? 1 : 0);

        if (status == true) // Boss defeated
        {
            //NextWorldIncrement();
        }
    }

    public static void NextWorldIncrement()
    {
        var currentWorldIndex = PlayerPrefs.GetInt("current_world", 0);
        currentWorldIndex++;
        PlayerPrefs.SetInt("current_world", currentWorldIndex);
    }

    public static bool HasNewMapUnlocked()
    {
        return  PlayerPrefs.GetInt("new_level_unlock", 1) == 1?true:false;
    }

    public static void SetCurrentWorldID(int id)
    {
        PlayerPrefs.SetInt("current_world", id);
    }
    public static int GetCurrentWorldID()
    {
        return PlayerPrefs.GetInt("current_world", 0);
    }

    public static void SetFirstTimeOnNewMapStaus(bool status)
    {
        PlayerPrefs.SetInt("is_firstTime", status ? 1 : 0);
    }

    public static bool IsFirstTimeOnNewMap()
    {
        return PlayerPrefs.GetInt("is_firstTime", 1) == 1 ? true : false;
    }

    public static void SetFirstAllHeroesUnlockedStaus(bool status)
    {
        PlayerPrefs.SetInt("all_heroes_unlocked", status ? 1 : 0);
    }

    public static bool HasAllHeroesUnlocked()
    {
        return PlayerPrefs.GetInt("all_heroes_unlocked", 0) == 0 ? false : true;
    }
    public static void SetFinalBossDefeatStatus(bool status)
    {
        PlayerPrefs.SetInt("final_boss_status", status ? 1 : 0);
    }

    public static bool HasFinalBossDefeated()
    {
        return PlayerPrefs.GetInt("final_boss_status", 0) == 0 ? false : true;
    }
    // Player Location

    public static void SetPlayerPosition(UnityEngine.Vector3 position)
    {
        PlayerPrefs.SetFloat("PlayerPos_X", position.x);
        PlayerPrefs.SetFloat("PlayerPos_Y", position.y);
        PlayerPrefs.SetFloat("PlayerPos_Z", position.z);
    }
    public static UnityEngine.Vector3 GetPlayerPosition()
    {
        var position = new UnityEngine.Vector3(PlayerPrefs.GetFloat("PlayerPos_X"), PlayerPrefs.GetFloat("PlayerPos_Y"), PlayerPrefs.GetFloat("PlayerPos_Z"));
        return position;
    }

    //Camera Positions

    public static void SetCameraPosition(UnityEngine.Vector3 position)
    {
        PlayerPrefs.SetFloat("CameraPos_X", position.x);
        PlayerPrefs.SetFloat("CameraPos_Y", position.y);
        PlayerPrefs.SetFloat("CameraPos_Z", position.z);
    }

    public static UnityEngine.Vector3 GetCameraPosition()
    {
        var position = new UnityEngine.Vector3(PlayerPrefs.GetFloat("CameraPos_X"), PlayerPrefs.GetFloat("CameraPos_Y"), PlayerPrefs.GetFloat("CameraPos_Z"));
        return position;
    }


    public static void SetIsTransitionFromMap(bool transition)
    {
        PlayerPrefs.SetInt("transition", transition ? 1 : 0);
    }

    public static bool IsTransitionfromMap()
    {
        return PlayerPrefs.GetInt("transition", 0) == 1 ? true : false;
    }

    static string heroesArray = "heroes_unlocked";

    public static void UnlockHero(int heroID)
    {
       // print("unlocked hero "+heroID);
        var heroesArr = PlayerPrefs.GetString(heroesArray,"1");
        heroesArr += "," + heroID.ToString();
        PlayerPrefs.SetString(heroesArray, heroesArr);
    }
    public static int[] GetUnlockedHeroes()
    {
        var heroesArr = PlayerPrefs.GetString(heroesArray, "1,2,3,4");
     //   heroesArr = "1,2,3,4";
        var heroesIDs = Array.ConvertAll(heroesArr.Split(','), int.Parse);
              
        return heroesIDs.Distinct().ToArray();
    }

  
}
