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
                PlayerPrefsConfiguration.SetUserCoins(300);
                PlayerPrefsConfiguration.SetUserGems(300);

                for (int i = 1; i <= 27; i++)
                {
                    if (i <= 3)
                    {
                        PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, true);
                        PlayerPrefsConfiguration.SetConsumableItemAmount(i, 1);
                    }
                    else
                    {
                        PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, false);
                    }
                }
                for (int i = 1; i <= 148; i++)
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
            }
            else
            {
                curentWorld = heroesData.data[currentWorldIndex].world;

                var unlockHeroID = curentWorld.HeroToUnlock.GetComponent<Ares.Examples.ThrowAttack>().actorID;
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
