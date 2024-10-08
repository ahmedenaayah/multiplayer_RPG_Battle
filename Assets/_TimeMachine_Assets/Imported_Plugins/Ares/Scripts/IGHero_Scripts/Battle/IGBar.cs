/* A simple HP Bar component that can be used with
 * Unity UI's "Filled" type Images.
 */

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace Ares.Examples
{


    [RequireComponent(typeof(Image))]
    /// <summary>Represents a bar that fills up over time and triggers a battle when full.</summary>
    /// <remarks>Inherits from BattleDelayElement, which represents an element that delays the start of a battle until a certain condition is met.</remarks>
    public class IGBar : BattleDelayElement
    {
        public enum TweenMode { Absolute, Relative }
        public bool isVillainIG;
        [SerializeField] private Actor actor;
        [SerializeField] private Gradient colors;
        [SerializeField] private TweenMode tweenMode;
        [SerializeField] private float tweenSpeed = 50f;

        private Image fill;

        private void Awake()
        {
            fill = GetComponent<Image>();
        }


        /// <summary>Starts the component.</summary>
        /// <remarks>
        /// This method overrides the base class's Start method and adds additional functionality to it.
        /// If the component belongs to a villain, it removes all listeners from the OnIGDeplete event and adds a new listener that starts a coroutine to tween the value of an image.
        /// </remarks>
        protected override void Start()
        {
            base.Start();
            if (isVillainIG)
            {
                actor.OnIGDeplete.RemoveAllListeners();

                actor.OnIGDeplete.AddListener(() => StartCoroutine(TweenValueImage(0, 1, Random.Range(112, 135))));
            }
        }

        /// <summary>Initializes the Interactive Graphics (IG) for an actor.</summary>
        /// <param name="actor">The actor for which to initialize the IG.</param>
        public void Init(Actor actor)
        {
            this.actor = actor;
            SetIGInitially();
        }


        /// <summary>Sets the initial value of the IG (Influence Gauge) of an actor.</summary>
        /// <remarks>
        /// If the fill image is not set, it will be retrieved from the component.
        /// If the actor is not a villain, the OnIGChange event will be updated with the UpdateValue method.
        /// The fill amount and color of the IG will be set based on the actor's current IG value and the colors evaluation.
        /// </remarks>
        private void SetIGInitially()
        {
            if (!fill)
            {
                fill = GetComponent<Image>();
            }

            if (!isVillainIG)
            {
                actor.OnIGChange.RemoveAllListeners();
                actor.OnIGChange.AddListener(UpdateValue);
            }
            var t = (float)actor.IG / actor.MaxIG;
            fill.fillAmount = t;
            //fill.color = colors.Evaluate(t);
        }


        /// <summary>Enables the component.</summary>
        /// <remarks>
        /// If the component is a villain, starts a coroutine to tween the value of an image from 0 to 1 over 2 seconds.
        /// </remarks>
        private void OnEnable()
        {
            if (isVillainIG)
            {
                StartCoroutine(TweenValueImage(0, 1, 2));
            }
        }


        /// <summary>Updates the value of a gauge and initiates a tween animation to reflect the change.</summary>
        /// <param name="newIG">The new value of the gauge.</param>
        /// <remarks>
        /// The tween animation is initiated only if the game object is active. The duration of the tween animation is determined by the tween mode and the tween speed.
        /// </remarks>
        public void UpdateValue(int newIG)
        {
            var t = (float)newIG / actor.MaxIG;

            var tweenTime = tweenMode == TweenMode.Absolute ?
                (float)Mathf.Abs(actor.IG - newIG) / tweenSpeed :
                ((float)Mathf.Abs(actor.IG - newIG) / actor.MaxIG) / tweenSpeed;
            if (!gameObject.activeSelf)
            {
                return;
            }

            StartCoroutine(TweenValueImage((float)actor.IG / actor.MaxIG, t, tweenTime));
            RequestBattleDelay(tweenTime, DelayRequestReason.UIEvent);
        }


        /// <summary>Tweens the value of an image's fill amount and color over a specified time.</summary>
        /// <param name="from">The starting value of the fill amount.</param>
        /// <param name="to">The ending value of the fill amount.</param>
        /// <param name="time">The duration of the tween.</param>
        /// <returns>An IEnumerator that can be used to animate the image's fill amount and color.</returns>
        private IEnumerator TweenValueImage(float from, float to, float time)
        {
            var startTime = Time.time;

            while (Time.time - startTime < time)
            {
                fill.fillAmount = from + (to - from) * (Time.time - startTime) / time;
               // fill.color = colors.Evaluate(fill.fillAmount);
                yield return null;
            }

            fill.fillAmount = to;
          //  fill.color = colors.Evaluate(to);

            if (isVillainIG)
            {
                actor.GainIG(actor.MaxIG);
            }
        }
    }
}
