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
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private Image itemImage;

        [Space]

        public ActorTypeMap.ActorType ItemClass;

        public Image ItemClaassImage;

        public Sprite ItemClassImageForHealer;
        public Sprite ItemClassImageForMage;
        public Sprite ItemClassImageForWarrior;


        public Image OuterFrameOutline;
        public Image OuterFrameOutlineOuterMost;
        public Image ActorImageOutline;
        public Image ActorImageOutline1;
        public Image ActorImageOutline2;
        public Image ItemClassOutline;
        public Image LevelOutline1;
        public Image BGImage;
        public Image BGImageBackground;


        [Space]

        [SerializeField] private TMP_Text itemDescription;
        [SerializeField] private TMP_Text availableCount;
        [SerializeField] public Button itemButton;

        [Space]

        public Color healerColorsForOuterOutlines1;
        public Color healerColorsForOuterOutlines2;
        public Color healerColorsForActorImageOutlines1;
        public Color healerColorsForActorImageOutlines2;
        public Color healerColorsForActorImageOutlines3;

        public Color mageColorsForOuterOutlines1;
        public Color mageColorsForOuterOutlines2;
        public Color mageColorsForActorImageOutlines1;
        public Color mageColorsForActorImageOutlines2;
        public Color mageColorsForActorImageOutlines3;

        public Color warriorColorsForOuterOutlines1;
        public Color warriorColorsForOuterOutlines2;
        public Color warriorColorsForActorImageOutlines1;
        public Color warriorColorsForActorImageOutlines2;
        public Color warriorColorsForActorImageOutlines3;
        Color colorsForOuterOutlines1;
        Color colorsForOuterOutlines2;
        Color colorsForActorImageOutlines1;
        Color colorsForActorImageOutlines2;
        Color colorsForActorImageOutlines3;

        public ConsumableItemEffectManager consumableItemEffectManager;

        public void SetItemButtonData(ItemData itemData, StackedItem item = null)
        {
            consumableItemEffectManager = GetComponent<ConsumableItemEffectManager>();

            itemData.consumableItemEffectManager = consumableItemEffectManager;
            itemData.OnItemActionStart = new UnityEvent();
            itemData.OnItemActionStart.AddListener(consumableItemEffectManager.ThrowAttackEffect);

            //UpdateOutlines(itemData.)

            if (itemData != null)
            {
                itemImage.sprite = itemData.itemIcon;
                itemName.text = itemData.DisplayName.ToUpper();

                itemDescription.text = itemData.Description;

                if (item != null)
                {
                    availableCount.text = "X" + item.GetFilteredAmount(Inventory.Filter.All).ToString();
                }
            }
            else
            {
                availableCount.text = availableCount.text = "X0";
            }

            //XpAmountText.gameObject.SetActive(false);
            //XpParent.SetActive(false);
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

        void UpdateOutlines()
        {
            // colorsForOuterOutlines1 = new Color(198E1C);  // Red



            if (ItemClass == ActorTypeMap.ActorType.Healer)
            {
                colorsForOuterOutlines1 = healerColorsForOuterOutlines1;
                colorsForOuterOutlines2 = healerColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = healerColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = healerColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = healerColorsForActorImageOutlines3;
                ItemClaassImage.sprite = ItemClassImageForHealer;

            }
            if (ItemClass == ActorTypeMap.ActorType.Mage)
            {
                colorsForOuterOutlines1 = mageColorsForOuterOutlines1;
                colorsForOuterOutlines2 = mageColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = mageColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = mageColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = mageColorsForActorImageOutlines3;
                ItemClaassImage.sprite = ItemClassImageForMage;
            }
            if (ItemClass == ActorTypeMap.ActorType.Warrior)
            {
                colorsForOuterOutlines1 = warriorColorsForOuterOutlines1;
                colorsForOuterOutlines2 = warriorColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = warriorColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = warriorColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = warriorColorsForActorImageOutlines3;
                ItemClaassImage.sprite = ItemClassImageForWarrior;
            }

            if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines1.ToHexString(), out colorsForOuterOutlines1))
            {
                Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }


            if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines2.ToHexString(), out colorsForOuterOutlines2))
            {
                Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }


            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines1.ToHexString(), out colorsForActorImageOutlines1))
            {
                Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }



            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines2.ToHexString(), out colorsForActorImageOutlines2))
            {
                Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }



            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines3.ToHexString(), out colorsForActorImageOutlines3))
            {
                Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }


            if (OuterFrameOutline != null)
            {
                OuterFrameOutline.color = colorsForOuterOutlines1;
                Debug.Log("OuterFrameOutline color set to " + colorsForOuterOutlines1);
            }
            else
            {
                Debug.Log("OuterFrameOutline is null");
            }

            if (OuterFrameOutlineOuterMost != null)
            {
                OuterFrameOutlineOuterMost.color = colorsForOuterOutlines2;
                Debug.Log("OuterFrameOutlineOuterMost color set to " + colorsForOuterOutlines2);
            }
            else
            {
                Debug.Log("OuterFrameOutlineOuterMost is null");
            }

            if (ActorImageOutline != null)
            {
                ActorImageOutline.color = colorsForActorImageOutlines1;
                Debug.Log("ActorImageOutline color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("ActorImageOutline is null");
            }

            if (ActorImageOutline1 != null)
            {
                ActorImageOutline1.color = colorsForActorImageOutlines2;
                Debug.Log("ActorImageOutline1 color set to " + colorsForActorImageOutlines2);
            }
            else
            {
                Debug.Log("ActorImageOutline1 is null");
            }

            if (ActorImageOutline2 != null)
            {
                ActorImageOutline2.color = colorsForActorImageOutlines3;
                Debug.Log("ActorImageOutline2 color set to " + colorsForActorImageOutlines3);
            }
            else
            {
                Debug.Log("ActorImageOutline2 is null");
            }

            if (ItemClassOutline != null)
            {
                ItemClassOutline.color = colorsForActorImageOutlines1;
                Debug.Log("ItemClassOutline color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("ItemClassOutline is null");
            }

            if (LevelOutline1 != null)
            {
                LevelOutline1.color = colorsForActorImageOutlines1;
                Debug.Log("LevelOutline1 color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("LevelOutline1 is null");
            }

            // Add other outlines as necessary
        }
    }
}
