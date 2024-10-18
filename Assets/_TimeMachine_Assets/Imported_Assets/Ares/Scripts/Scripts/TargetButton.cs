using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{
    public class TargetButton : Button
    {
        private Image background;
        private Text label;
        public Actor targetActor;
        protected override void Awake()
        {
            base.Awake();
            //	background = GetComponent<Image>();
            //label = transform.GetChild(1).GetComponent<Text>();
        }

        public void SetAppearance(Color color, string text)
        {
            //background.color = color;
            //label.text = text;
        }
    }
}
