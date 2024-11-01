using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int totalWorlds;
    [SerializeField] private HeroesData heroesData;
    [SerializeField] private Ares.Examples.LoadCsvData csvLoader;
    [SerializeField] private MainMenu_UI_Manager uiManager;

    public static bool isFirstHeroUnlocked;
    public static World_Data firstWorldData;

    public static int TotalWorlds;

    private bool accomplish = false;
    public static bool isStoryPlayed;
    public static int worldIdToPlay;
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


        isFirstHeroUnlocked = PlayerPrefsConfiguration.IsStoryPlayedFirstTime();
        if (!isFirstHeroUnlocked)
        {
            firstWorldData = heroesData.data[0].world;
        }
         
        if(CSV_DATA_LOADER.unlockAll)
        {
            CSV_DATA_LOADER.unlockAll = false;
            isFirstHeroUnlocked = true;
            foreach (var hero in heroesData.data)
            {
                PlayerPrefsConfiguration.UnlockHero(hero.heroId);
            }
            for (int i = 0; i < heroesData.data.Count; i++)
            { 
                PlayerPrefsConfiguration.SetWorldAccomplishStatus(i, true); 
            }

            uiManager.finalBossBattleButton.SetActive(true);

            PlayerPrefsConfiguration.SetFinalBossDefeatStatus(true);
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
    }

    private void CheckForWolrdsAccomplised()
    {
        if (PlayerPrefsConfiguration.HasAllHeroesUnlocked() == false)
        {
            var worldAccomplishedCount = 0;
            for (int i = 0; i < heroesData.data.Count; i++)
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
            worldIdToPlay = -1;
        }
    } 
}
