using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

public class StatEnhancersItemsManager : MonoBehaviour
{
    public HeroesData heroesData;
    public static UnityEvent<StatEnhancerItem> onStatUpdates;
    public static StatEnhancersItemsManager Instance { get; private set; }  // Property for singleton instance
    public static bool heroesStatUpdated;

    private void Awake()
    {
        // Implement Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // Return immediately if instance already exists
        }

        onStatUpdates = new UnityEvent<StatEnhancerItem>();
        onStatUpdates.AddListener(UpdateStatsOfHereos);
    }

   
    private void UpdateStatsOfHereos(StatEnhancerItem item)
    {
         for(int i=0;i<heroesData.data.Count;i++)
        {
            for (int j = 0; j < heroesData.data[i].enchancerItems.Count; j++)
            {
                if (heroesData.data[i].enchancerItems[j].uniqueItemID == item.uniqueItemID)
                {
                    heroesStatUpdated = true;
                    var hero = heroesData.data[i];
                    var pId = PlayerPrefsConfiguration.currentPlayerId;
                    var heroId = hero.heroId;
                   // print(hero.characterName+"  " + heroId + " stats Updating with - " + item.itemName);
                    if (item.healthBoost!=0)
                    {
                        var current = PlayerPrefsConfiguration.GetCurrentHpOfHero(pId,heroId);
                        var updatedStat = UpdateStat(current, item.healthBoost);
                        PlayerPrefsConfiguration.SetCurrentHpOfHero(pId, heroId , updatedStat);

                       // print(current + "  Health Updated BY-  "  +updatedStat); 
                    }
                    if (item.strengthBoost != 0)
                    {
                        var current = PlayerPrefsConfiguration.GetAttackStrengthOfHero(pId, heroId);
                        var updatedStat = UpdateStat(current, item.strengthBoost);
                        PlayerPrefsConfiguration.SetAttackStrengthOfHero(pId, heroId, updatedStat);

                       // print(current + "  AttackPower Updated BY-  " + updatedStat);
                    }
                    if (item.defensePowerBoost != 0)
                    {
                        var current = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(pId, heroId);
                        var updatedStat = UpdateStat(current, item.defensePowerBoost);
                        PlayerPrefsConfiguration.SetDefenceStrengthOfHero(pId, heroId, updatedStat);

                     //   print(current + "  Defence Updated BY-  " + updatedStat);
                    }
                    if (item.speedBoost != 0)
                    {
                        var current = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(pId, heroId);
                        var updatedStat = UpdateStat(current, item.speedBoost);
                        PlayerPrefsConfiguration.SetCurrentSpeedOfHero(pId, heroId, updatedStat);

                       // print(current + "  Speed Updated BY-  " + updatedStat);
                    }

                }
            }
        }

        
    }

    private int UpdateStat(int currentValue, float increasePercentage)
    {
        // Calculate the increase based on the percentage
        int increaseAmount = (int)(currentValue * (increasePercentage / 100));

        // Add the increase to the current value
        int newValue = currentValue + increaseAmount;

        return newValue;
    }

}
