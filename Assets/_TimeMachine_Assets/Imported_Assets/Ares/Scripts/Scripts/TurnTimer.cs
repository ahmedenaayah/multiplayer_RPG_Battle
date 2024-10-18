using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{
    public class TurnTimer : MonoBehaviour
    {
        [SerializeField] private RectTransform graphics;
        [SerializeField] private Image border;
        [SerializeField] private Image inner;
        [SerializeField] private Text label;
        [SerializeField] private Gradient colors1;
        [SerializeField] private Gradient colors2;

        private IEnumerator Start()
        {
            yield return null;

            if (Battle.LastActiveBattle.Rules.TurnTimeout > 0f)
            {
                Battle.LastActiveBattle.OnActorNeedsActionInput.AddListener((a, i) =>
                {
                    graphics.gameObject.SetActive(true);
                    SetAppearance(1f);
                });

                Battle.LastActiveBattle.OnActorHasGivenAllNeededInput.AddListener(a =>
                {
                    graphics.gameObject.SetActive(false);
                });
            }
        }

        private void Update()
        {
            if (Battle.LastActiveBattle != null && graphics.gameObject.activeSelf)
            {
                float t = Battle.LastActiveBattle.TurnTimeLeft / Battle.LastActiveBattle.Rules.TurnTimeout;

                label.text = Battle.LastActiveBattle.TurnTimeLeft.ToString(Battle.LastActiveBattle.TurnTimeLeft > 10f ? "##" : "f1");
                SetAppearance(t);
            }
        }

        private void SetAppearance(float t)
        {
            border.fillAmount = t;
            label.color = colors1.Evaluate(t);
            border.color = colors1.Evaluate(t);
            inner.color = colors2.Evaluate(t);
        }
    }
}
