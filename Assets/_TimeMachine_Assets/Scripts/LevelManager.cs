using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int totalWorlds;
    [SerializeField] private HeroesData heroesData;
    [SerializeField] private Ares.Examples.LoadCsvData csvLoader;
    [SerializeField] private MainMenu_UI_Manager uiManager;

    public static bool isStoryPlayed;

    public static int TotalWorlds;

    private bool accomplish = false;
    public static int worldIdToPlay;
    public static bool showCurrentPlayerToPlay;
  
    private void Awake()
    {
        worldIdToPlay = 0;
        accomplish = false;
        string s="";
        TotalWorlds = totalWorlds;
        for (int i = 1; i <= csvLoader.VillainsData.Data.Count; i++)
        {
            s = s + "" + csvLoader.VillainsData.Data[i - 1].villainId + ","; 
        }

        if (CSV_DATA_LOADER.canAccomplishNumberOfWorlds)
        {
            CSV_DATA_LOADER.canAccomplishNumberOfWorlds = false;
            PlayerPrefsConfiguration.SetStoryPlayedFirstTime(true); 
          
            PlayerPrefsConfiguration.SetCurrentWorldID(CSV_DATA_LOADER.accomplishNumberOfWorlds+1);
            PlayerPrefsConfiguration.NewMapUnlockStatus(true);
        } 

        if (PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            var currentWorldIndex = PlayerPrefsConfiguration.GetCurrentWorldID() - 1;
            World_Data curentWorld = null;

            var firstTimeGameLaunchCondition = currentWorldIndex <= 0;

            if (currentWorldIndex <= 0)
            {

                PlayerPrefs.DeleteAll();
                csvLoader.ResetHeroesData();

                currentWorldIndex = 0;
                curentWorld = heroesData.data[currentWorldIndex].world;
                PlayerPrefsConfiguration.SetCurrentWorldID(1);
                PlayerPrefsConfiguration.SetCoins(PlayerPrefsConfiguration.currentPlayerId, 300);
                PlayerPrefsConfiguration.SetGems(PlayerPrefsConfiguration.currentPlayerId, 300);

                for (int i = 1; i <= heroesData.consumable_Items.Count; i++)
                {
                    PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, false); 
                }
                for (int i = 1; i <= heroesData.itemsData.Count; i++)
                {
                    PlayerPrefsConfiguration.SetStatItemAvailablity(i, false); 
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

            for (int i = 0; i < TotalWorlds; i++)
            {
                if (i < (currentWorldIndex))//Unlock
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(i, true);
                }
                else
                {
                    PlayerPrefsConfiguration.SetWorldAccomplishStatus(i, false);
                }
            }

            PlayerPrefsConfiguration.SetWorldAccomplishStatus(currentWorldIndex, false);


            PlayerPrefsConfiguration.SetFirstTimeOnNewMapStaus(true);

            if (!firstTimeGameLaunchCondition)
            {
                accomplish = true;
            }
        }

     
        if (CSV_DATA_LOADER.accomplishAllWorlds)
        {
            CSV_DATA_LOADER.accomplishAllWorlds = false;
            PlayerPrefsConfiguration.SetStoryPlayedFirstTime(true);
          
            for (int i = 0; i < heroesData.data.Count; i++)
            { 
                PlayerPrefsConfiguration.SetWorldAccomplishStatus(i, true); 
            }
        }
        if(CSV_DATA_LOADER.unlockAllItems)
        {
            CSV_DATA_LOADER.unlockAllItems = false;
            for (int i = 1; i <= heroesData.consumable_Items.Count; i++)
            {
                PlayerPrefsConfiguration.SetConsumableItemAvailablity(i, true);
                PlayerPrefsConfiguration.SetConsumableItemAmount(i, 5);

            }
            for (int i = 1; i <= heroesData.itemsData.Count; i++)
            {
                PlayerPrefsConfiguration.SetStatItemAvailablity(i, true);
                PlayerPrefsConfiguration.SetStatItemAmount(i, 1);

            }
        }
        if (CSV_DATA_LOADER.unlockAllHeroes)
        {
            CSV_DATA_LOADER.unlockAllHeroes = false;
            foreach (var hero in heroesData.data)
            {
                PlayerPrefsConfiguration.UnlockHero(hero.heroId);
            }
        }

        CheckForWolrdsAccomplised();
    }
    private void Start()
    {
        if(accomplish)
        {
            uiManager.AccomplishWorld();
        }
        else
        {
            AudioManager.Instance.PlayMainBgMusic();
        }

        if(showCurrentPlayerToPlay)
        {
            showCurrentPlayerToPlay = false;
            uiManager.ScrollAndOpenCurrentPlayer();
        }
    }

    private void CheckForWolrdsAccomplised()
    {
        if (PlayerPrefsConfiguration.HasAllHeroesUnlocked() == false)
        {
            var worldAccomplishedCount = 0;
            for (int i = 0; i < totalWorlds; i++)
            {
                if (PlayerPrefsConfiguration.HasWorldAccomplished(i))
                {
                    worldAccomplishedCount++;
                }
            }
            worldIdToPlay = worldAccomplishedCount;
            if (worldAccomplishedCount == TotalWorlds)
            {
              
                PlayerPrefsConfiguration.SetFirstAllHeroesUnlockedStaus(true);
            }
        }else
        {
            worldIdToPlay = totalWorlds;
        }
    } 
}
