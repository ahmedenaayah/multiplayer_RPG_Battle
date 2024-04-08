using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private World world;
    [SerializeField] private MainMenu_UI_Manager uiManager;

    private void Awake()
    {
        if (PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            Debug.Log("********* New Level is unlocked ***********");

            var currentWorldIndex = PlayerPrefsConfiguration.GetCurrentWorldID()-1;
            World_Data curentWorld = null;

            if (currentWorldIndex <= 0)
            {
                currentWorldIndex = 0;
                curentWorld = world.worlds[currentWorldIndex];
                PlayerPrefsConfiguration.SetCurrentWorldID(1);
                PlayerPrefsConfiguration.SetUserCoins(300);
                PlayerPrefsConfiguration.SetUserGems(300);

                for (int i = 1; i <= 27; i++)
                {
                    //PlayerPrefsConfiguration.SetConsumableItemAmount(i, 3);

                    if (i <= 3)
                    {
                        PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, true);
                    }
                    else
                    {
                        PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, false);
                    }
                }
                for (int i = 1; i <= 148; i++)
                {
                    //PlayerPrefsConfiguration.SetStatItemAmount(i, 3);

                    if (i <= 3)
                    {
                        PlayerPrefsConfiguration.SetStatItemAvailablity(i, true);
                    }
                    else
                    {
                        PlayerPrefsConfiguration.SetStatItemAvailablity(i, false);
                    }
                }
            }
            else
            {
                curentWorld = world.worlds[currentWorldIndex];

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

            for (int i = 0; i < world.worlds.Count; i++)
            {
                if (i < (currentWorldIndex))//Unlock
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(world.worlds[i].level, true);
                }
                else
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(world.worlds[i].level, false); 
                } 
            }

            PlayerPrefsConfiguration.SetWorldAccomplishStatus(world.worlds[currentWorldIndex].level, false);


            PlayerPrefsConfiguration.SetFirstTimeOnNewMapStaus(true);
            uiManager.ShowScreen(uiManager.UI_Fields.WorldSelectionPanel);
            uiManager.HideScreen(uiManager.UI_Fields.homeScreenPanel);
        }
    }

}
