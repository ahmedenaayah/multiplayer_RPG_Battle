using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{
    public class ItemButton : Button
    {

        [SerializeField] private RawImage itemIconImage;
        [SerializeField] private Text nameLabel;
        [SerializeField] private Text description;
        [SerializeField] private Text amountText;
        public Button itemButton;


        public void SetLabels(StackedItem item)
        {
            if (item != null)
            {
                description.text = string.Format("{0}\n<size={1}>({2} {3})</size>", item.Item.Data.DisplayName, description.fontSize * .8f,
                    item.Item.RemainingUses, item.Item.RemainingUses > 1 ? "uses" : "use");

                amountText.text = item.GetFilteredAmount(Inventory.Filter.ExcludePending).ToString();
            }
            else
            {
                amountText.text = amountText.text = "";
            }
        }
    }
}
