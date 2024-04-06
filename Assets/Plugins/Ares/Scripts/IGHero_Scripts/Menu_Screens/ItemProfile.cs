using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

namespace Ares.Examples
{

    /// <summary>Represents an item profile.</summary>
    /// <remarks>
    /// An item profile is a MonoBehaviour that contains information about an item in a game, such as its name, description, and icon.
    /// </remarks>

    public class ItemProfile : MonoBehaviour
    {
        [SerializeField] private GameObject consumableItemLock;
        [SerializeField] private Text XpAmountText;
        [SerializeField] private GameObject XpParent;
        [Space]
        [SerializeField] private Image itemIconImage;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private Text description;
        [SerializeField] private TextMeshProUGUI amountText;
        [SerializeField] public Button itemButton;
        [SerializeField] public GameObject noValidTarget;
        public ConsumableItemEffectManager consumableItemEffectManager;

        public void LockConsumableItem()
        {
            consumableItemLock.SetActive(true);
            itemButton.interactable = false;
        }
        public void UnLockConsumableItem()
        {
            consumableItemLock.SetActive(false);
            itemButton.interactable = true;
        }

        /// <summary>Sets the data of an item button.</summary>
        /// <param name="itemData">The data of the item to be displayed.</param>
        /// <param name="item">The stacked item to be displayed.</param>
        /// <remarks>If itemData is null, the item button will display as empty.</remarks>
        public void SetItemButtonData(ItemData itemData, StackedItem item = null)
        {
            consumableItemEffectManager = GetComponent<ConsumableItemEffectManager>();

            itemData.consumableItemEffectManager = consumableItemEffectManager;
            itemData.OnItemActionStart = new UnityEvent();
            itemData.OnItemActionStart.AddListener(consumableItemEffectManager.ThrowAttackEffect);

            if (itemData != null)
            {
                itemIconImage.sprite = itemData.itemIcon;
                nameLabel.text = itemData.DisplayName.ToUpper();

                description.text = itemData.Description;

                if (item != null)
                {
                    amountText.text = "x" + item.GetFilteredAmount(Inventory.Filter.All).ToString();
                }
            }
            else
            {
                amountText.text = amountText.text = "x0";
            }

            XpAmountText.gameObject.SetActive(false);
            XpParent.SetActive(false);
        }
        

        /// <summary>Sets the XP item in the UI.</summary>
        /// <remarks>Hides the amount text and item icon image, and shows the XP amount text and XP parent object.</remarks>
        public void SetXPItem()
        {
            amountText.gameObject.SetActive(false);
            itemIconImage.gameObject.SetActive(false);

            XpAmountText.gameObject.SetActive(true);
            XpAmountText.text = GameManager.Instance.xpToRewardAtTheEndOfBattle.ToString();
            XpParent.SetActive(true);

        }

        /// <summary>Sets the text of a UI element to display an amount.</summary>
        /// <param name="amount">The amount to display.</param>
        public void SetAmountText(int amount)
        {
            amountText.text = "X" + amount.ToString();
        }

        //Battle Item Popup>>>
        public void item_Button()
        {
            //battleManager2D = GameObject.FindGameObjectWithTag("Battle").GetComponent<BattleManager2D>();
            //battleManager2D.Item_Info();
            //battleManager2D.popUpDescription.text = description.text;
            //battleManager2D.popupImage.texture = itemIconImage.texture;
        }

        public void item_Popup_Hide()
        {
            //battleManager2D = GameObject.FindGameObjectWithTag("Battle").GetComponent<BattleManager2D>();
            //battleManager2D.item_Info_Hide();
        }
        //<<<
    }
}
