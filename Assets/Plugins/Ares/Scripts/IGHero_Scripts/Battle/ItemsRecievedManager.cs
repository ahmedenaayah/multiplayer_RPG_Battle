using System.Collections.Generic;
using UnityEngine;

namespace Ares.Examples
{

    /// <summary>Manages the items received by the player.</summary>
    public class ItemsRecievedManager : MonoBehaviour
    {
        [SerializeField] private RewardProfile[] rewardProfiles;
        [SerializeField] private ItemProfile[] itemsRecievedPosition;
        [SerializeField] private BattleManager2D battleManager2D;

        private int itemCount = 0;
        private List<RecievedItem> itemsRecieved = new List<RecievedItem>();
        public static ItemsRecievedManager Instance;


        private void Awake()
        {
            Instance = this;

        }


        /// <summary>Enables the script and performs necessary actions.</summary>
        /// <remarks>
        /// This method retrieves received items and sets hero rewards if the tutorial is not enabled.
        /// </remarks>
        private void OnEnable()
        {
            GetRecievedItems();

            if (PlayerPrefsConfiguration.isTutorialEnabled() == false)
            {
                SetHeroRewards();
            }

        }



        /// <summary>Sets the rewards for the hero.</summary>
        /// <remarks>This method sets the rewards for the hero by activating the game object for the item received position and setting the XP item.</remarks>
        private void SetHeroRewards()
        {
            //for(var i = 0; i< GameManager.Instance.HeroParticipatedIds.Count;i++)
            //{
            //    rewardProfiles[i].gameObject.SetActive(true);   


            //    rewardProfiles[i].xpText.text ="XP - "+ PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, GameManager.Instance.HeroParticipatedIds[i]).ToString();
            //    rewardProfiles[i].levelText.text = "Level - " + PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, GameManager.Instance.HeroParticipatedIds[i]).ToString();

            //    for (var j = 0; j < GameInfo.Instance.gameTeam.heroes.Length; j++)
            //    { 
            //        if (GameInfo.Instance.gameTeam.heroes[j].heroId == GameManager.Instance.HeroParticipatedIds[i])
            //        {
            //            rewardProfiles[i].nameText.text = GameInfo.Instance.gameTeam.heroes[j].heroName;
            //            rewardProfiles[i].image.texture = GameInfo.Instance.gameTeam.heroes[j].heroProfileIcon.texture;
            //            break;
            //        }

            //    }
            //}
            //for (var i = GameManager.Instance.HeroParticipatedIds.Count; i < rewardProfiles.Length; i++)
            //{
            //    rewardProfiles[i].gameObject.SetActive(false);
            //}

            //            Debug.LogError("ITem count " + itemCount);
            itemsRecievedPosition[itemCount].gameObject.SetActive(true);
            itemsRecievedPosition[itemCount].SetXPItem();


        }

        [System.Serializable]
        /// <summary>Represents an item that has been received.</summary>
        public class RecievedItem
        {
            public int itemIndex;
            public int amount;
            public RecievedItem(int index, int occournce)
            {
                itemIndex = index;
                amount = occournce;
            }
        }


        /// <summary>Updates the UI to display the items that have been received by the player.</summary>
        /// <remarks>This method retrieves the items that have been received by the player, updates the UI to display them, and updates the player's inventory accordingly.</remarks>
        public void GetRecievedItems()
        {
            var currentItems = GameManager.Instance.items;

            var ids = GameManager.Instance.recievedItemsIds;
            var removeItems = new List<ConsumableItem>();

            countFreq(ids, ids.Count);

            for (var i = 0; i < itemsRecieved.Count; i++)
            {
                for (var j = 0; j < currentItems.Length; j++)
                {
                    if (currentItems[j].consumableItemId == itemsRecieved[i].itemIndex)
                    {
                        itemsRecievedPosition[itemCount].gameObject.SetActive(true);

                        var itemProfile = itemsRecievedPosition[itemCount];
                        itemProfile.itemButton.enabled = false;
                        itemProfile.SetItemButtonData(currentItems[j].itemAbility);
                        itemProfile.SetAmountText(itemsRecieved[i].amount);
                        var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount( currentItems[j].itemAbility.item_Id);

                        itemAmount += itemsRecieved[i].amount;

                        //                        Debug.LogError(currentItems[j].consumableItemId+ "     .. " +itemAmount);

                        PlayerPrefsConfiguration.SetConsumableItemAmount( currentItems[j].itemAbility.item_Id, itemAmount);

                        itemCount++;
                        break;
                    }
                }
            }
            for (var j = itemCount; j < itemsRecievedPosition.Length; j++)
            {
                itemsRecievedPosition[j].gameObject.SetActive(false);
            }
            //            Debug.LogError("ITem count " + itemCount);
            // todo  itemCount = 0;
        }


        /// <summary>Counts the frequency of each element in a list of integers.</summary>
        /// <param name="arr">The list of integers to count the frequency of each element.</param>
        /// <param name="n">The number of elements in the list.</param>
        /// <remarks>The method populates the itemsRecieved list with RecievedItem objects, each containing an integer and its frequency.</remarks>
        private void countFreq(List<int> arr, int n)
        {
            var visited = new bool[n];
            itemsRecieved = new List<RecievedItem>();
            // Traverse through array elements and
            // count frequencies
            for (var i = 0; i < n; i++)
            {

                // Skip this element if already processed
                if (visited[i] == true)
                {
                    continue;
                }

                // Count frequency
                var count = 1;
                for (var j = i + 1; j < n; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        visited[j] = true;
                        count++;
                    }
                }
                var recievedIteml = new RecievedItem(arr[i], count);

                itemsRecieved.Add(recievedIteml);
            }
        }
    }
}
/*  private void SetHeroRewards()
        {
            for(var i = 0; i< GameManager.Instance.HeroParticipatedIds.Count;i++)
            {
                rewardProfiles[i].gameObject.SetActive(true);
              

                rewardProfiles[i].xpText.text ="XP - "+ PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, GameManager.Instance.HeroParticipatedIds[i]).ToString();
                rewardProfiles[i].levelText.text = "Level - " + PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, GameManager.Instance.HeroParticipatedIds[i]).ToString();

                for (var j = 0; j < GameInfo.Instance.gameTeam.heroes.Length; j++)
                { 
                    if (GameInfo.Instance.gameTeam.heroes[j].heroId == GameManager.Instance.HeroParticipatedIds[i])
                    {
                        rewardProfiles[i].nameText.text = GameInfo.Instance.gameTeam.heroes[j].heroName;
                        rewardProfiles[i].image.texture = GameInfo.Instance.gameTeam.heroes[j].heroProfileIcon.texture;
                        break;
                    }

                }
            }
            for (var i = GameManager.Instance.HeroParticipatedIds.Count; i < rewardProfiles.Length; i++)
            {
                rewardProfiles[i].gameObject.SetActive(false);
            }
           
             

        }*/
