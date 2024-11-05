using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using System;

namespace Ares.Examples
{

    /// <summary>Represents an item profile.</summary>
    /// <remarks>
    /// An item profile is a MonoBehaviour that contains information about an item in a game, such as its name, description, and icon.
    /// </remarks>

    public class ItemProfile : MonoBehaviour
    {
        [SerializeField] private GameObject itemOutOfStock;
        [SerializeField] public Button watchAd;

        [SerializeField] private TMP_Text itemName;
        [SerializeField] private Image itemImage;

        [Space]

        public ActorTypeMap.ActorType ItemClass;


        [Space]

        [SerializeField] private TMP_Text itemDescription;
        [SerializeField] private TMP_Text availableCount;
        [SerializeField] public Button itemButton;

        [Space]


        public ConsumableItemEffectManager consumableItemEffectManager;
        ItemData itemData;
        public void SetItemButtonData(ItemData itemData, StackedItem item = null)
        {
            this.itemData = itemData;
            consumableItemEffectManager = GetComponent<ConsumableItemEffectManager>();

            itemData.consumableItemEffectManager = consumableItemEffectManager;
            itemData.OnItemActionStart = new UnityEvent();
            itemData.OnItemActionStart.AddListener(consumableItemEffectManager.ThrowAttackEffect);

            //UpdateOutlines(itemData.)

            if (itemData != null)
            {                
                // itemImage.sprite = itemData.itemIcon;
                // itemName.text = itemData.DisplayName.ToUpper();

                this.gameObject.GetComponent<ItemCard>().itemNameString = itemData.DisplayName.ToUpper();
                this.gameObject.GetComponent<ItemCard>().itemImage.sprite = itemData.itemIcon;


                this.gameObject.GetComponent<ItemCard>().itemClass = ItemClass;
                //itemDescription.text = itemData.Description;
                this.gameObject.GetComponent<ItemCard>().itemDescriptionString = itemData.Description;
                if (item != null)
                {
                    //   availableCount.text = "X" + item.GetFilteredAmount(Inventory.Filter.All).ToString();
                    this.gameObject.GetComponent<ItemCard>().itemAvailabilityCountString = "X" + item.GetFilteredAmount(Inventory.Filter.All).ToString(); ;

                }

                else
                {
                    //   availableCount.text = "X0";
                    this.gameObject.GetComponent<ItemCard>().itemAvailabilityCountString = "X0";
                }

                var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount(itemData.item_Id);
                
                if (itemAmount>0)
                {
                    itemOutOfStock.SetActive(false);
                }
                else
                {
                    itemButton.interactable = false;
                    itemOutOfStock.SetActive(true);
                    watchAd.onClick.RemoveAllListeners();
                    watchAd.onClick.AddListener(()=>GoogleAdsManager.Instance.ShowGoogleAd( GoogleAdsManager.AdsType.Reward,UpdateItem));

                    iTween.ScaleTo(watchAd.gameObject, iTween.Hash(
      "scale", Vector3.one * 1.04f, // Slightly larger scale for highlight
      "time", 0.3f,
      "easeType", iTween.EaseType.easeInOutSine,
      "loopType", iTween.LoopType.pingPong
  ));
                }
            }
            
            //XpAmountText.gameObject.SetActive(false);
            //XpParent.SetActive(false);
        }

        private void UpdateItem()
        { 
            var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount(itemData.item_Id);
            itemAmount++;
            PlayerPrefsConfiguration.SetConsumableItemAmount(itemData.item_Id,itemAmount);
            SetAmountText(itemAmount);
            itemOutOfStock.SetActive(false);
            itemButton.interactable = true;

        }

        /// <summary>Sets the XP item in the UI.</summary>
        /// <remarks>Hides the amount text and item icon image, and shows the XP amount text and XP parent object.</remarks>
        public void SetXPItem()
        {
            //amountText.gameObject.SetActive(false);
            //itemIconImage.gameObject.SetActive(false);

            //XpAmountText.gameObject.SetActive(true);
            //XpAmountText.text = GameManager.Instance.xpToRewardAtTheEndOfBattle.ToString();
            //XpParent.SetActive(true);

        }

        /// <summary>Sets the text of a UI element to display an amount.</summary>
        /// <param name="amount">The amount to display.</param>
        public void SetAmountText(int amount)
        {
            availableCount.text = "X" + amount.ToString();
        }

       
    }
}
