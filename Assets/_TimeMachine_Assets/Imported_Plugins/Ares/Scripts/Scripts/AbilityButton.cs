using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{
    public class AbilityButton : Button
    {
        private Image background;
        private Image icon;
        private Text label;

        protected override void Awake()
        {
            base.Awake();
            //background = GetComponent<Image>();
            icon = GetComponent<Image>();
            //label = transform.GetChild(2).GetComponent<Text>();
        }

        public void SetAppearance(Color color, Sprite icon, string text)
        {
            background.color = color;
            this.icon.sprite = icon;
            this.icon.enabled = icon != null;
            label.text = text;
        }
        public void SetAppearance(Sprite icon)
        {
            if (icon)
            {
                this.icon.sprite = icon;
            }
        }
    }
}
