using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    //[SerializeField] private World world;
    [SerializeField] private HeroesData heroesData;

    [SerializeField] private MainMenu_UI_Manager uiManager;

    private void Awake()
    {

        //string csv = "item_id,item_name,item_class,health_boost,strength_boost,defense_power_boost,speed_boost,stat_enhancement_description\n";
        //string csv1="";
        //int i1 = 0;
        //foreach (StatEnhancerItem item in heroesData.itemsData)
        //{
        //    if(i1<70)
        //    csv = csv+ item.uniqueItemID+","+item.itemName + "," +item.itemClass + "," +item.healthBoost + "," +item.strengthBoost + "," +item.defensePowerBoost + "," +item.speedBoost + "," +item.description + "\n";
        //    else
        //        csv1 = csv1 + item.uniqueItemID + "," + item.itemName + "," + item.itemClass + "," + item.healthBoost + "," + item.strengthBoost + "," + item.defensePowerBoost + "," + item.speedBoost + "," + item.description + "\n";

        //    i1++;
        //}
        //Debug.Log(csv);
        //Debug.Log(csv1);



        if (PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            var currentWorldIndex = PlayerPrefsConfiguration.GetCurrentWorldID()-1;
            World_Data curentWorld = null;

            var firstTimeGameLaunchCondition = currentWorldIndex <= 0;

            if (currentWorldIndex <= 0)
            {
                currentWorldIndex = 0;
                curentWorld = heroesData.data[currentWorldIndex].world;
                PlayerPrefsConfiguration.SetCurrentWorldID(1);
                PlayerPrefsConfiguration.SetCoins(PlayerPrefsConfiguration.currentPlayerId,300);
                PlayerPrefsConfiguration.SetGems(PlayerPrefsConfiguration.currentPlayerId,300);

                for (int i = 1; i <= heroesData.consumable_Items.Count; i++)
                {
                    //temporary change for testing

                    //if (i <= 3)
                    //{
                    PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, true);
                    PlayerPrefsConfiguration.SetConsumableItemAmount(i, 5);
                    //}
                    //else
                    //{
                    //    PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, false);
                    //}
                }
                for (int i = 1; i <= heroesData.itemsData.Count; i++)
                {
                    if (i <= 3)
                    {
                        PlayerPrefsConfiguration.SetStatItemAvailablity(i, true);
                        PlayerPrefsConfiguration.SetStatItemAmount(i, 1);
                    }
                    else
                    {
                        PlayerPrefsConfiguration.SetStatItemAvailablity(i, false);
                    }
                }

                //TEMPORARY UNLOCKING ALL HEROES
                foreach (var hero in heroesData.data)
                {
                    PlayerPrefsConfiguration.UnlockHero(hero.heroId);
                }
            }
            else
            {
                curentWorld = heroesData.data[currentWorldIndex].world;

                var unlockHeroID = heroesData.data[currentWorldIndex].heroId;
                PlayerPrefsConfiguration.UnlockHero(unlockHeroID);
            }

            //Reset Item Player Pref
            PlayerPrefsConfiguration.ResetWorldQuestItemPlayerPref();
            for (int i = 1; i <= curentWorld.Battles.Count + 1; i++)  /// reset quest item status NOTE : +1 for boss quest item count
            {
                PlayerPrefsConfiguration.SetCurrentWorldItemStatus(i, false);
            }

            PlayerPrefsConfiguration.SetCurrentActiveTeamBossID(curentWorld.bossID);

            for (int i = 0; i < heroesData.data.Count; i++) 
            {
                if (i < (currentWorldIndex))//Unlock
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(heroesData.data[i].heroId, true);
                }
                else
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(heroesData.data[i].heroId, false); 
                } 
            }

            PlayerPrefsConfiguration.SetWorldAccomplishStatus(heroesData.data[currentWorldIndex].heroId, false);


            PlayerPrefsConfiguration.SetFirstTimeOnNewMapStaus(true);

            if (!firstTimeGameLaunchCondition)
            {
                uiManager.ShowScreen(uiManager.UI_Fields.WorldSelectionPanel);
                uiManager.HideScreen(uiManager.UI_Fields.homeScreenPanel);
            }
        }
    }
}
