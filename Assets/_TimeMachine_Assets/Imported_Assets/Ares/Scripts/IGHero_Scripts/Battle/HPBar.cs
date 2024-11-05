/* A simple HP Bar component that can be used with
 * Unity UI's "Filled" type Images.
 */

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System.Net.NetworkInformation;

namespace Ares.Examples
{
    /// <summary>Represents a health point bar in a battle.</summary>
    /// <remarks>Inherits from the BattleDelayElement class.</remarks>
    public class HPBar : BattleDelayElement
    {
        [SerializeField] public Button buttonCharacterInfo;

        public enum TweenMode { Absolute, Relative }

        [SerializeField] private Actor actor;
        [SerializeField] public Image actorImage;

        [SerializeField] private Gradient colors;
        [SerializeField] private TweenMode tweenMode;
        [SerializeField] private float tweenSpeed = 50f;
        [SerializeField] private TMP_Text healthText;
        private Slider fill;

        /// <summary>Initializes the health of an actor.</summary>
        /// <param name="actor">The actor whose health is being initialized.</param>
        /// <remarks>This method sets the actor's health points to their maximum value.</remarks>
        public void Init(Actor actor)
        {
            this.actor = actor;
            SetHpInitially();
        }

        /// <summary>Initializes the properties of the GradientTween.</summary>
        /// <param name="actor">The actor to apply the gradient to.</param>
        /// <param name="colors">The gradient colors to apply.</param>
        /// <param name="tweenMode">The mode of the tween.</param>
        /// <param name="tweenSpeed">The speed of the tween.</param>
        public void Init(Actor actor, Gradient colors, TweenMode tweenMode, float tweenSpeed)
        {
            this.actor = actor;
            this.colors = colors;
            this.tweenMode = tweenMode;
         //   this.tweenSpeed = tweenSpeed;

        }

        /// <summary>Called when the script instance is being loaded.</summary>
        /// <remarks>Initializes the fill image component and sets the tween speed.</remarks>
        private void Awake()
        {
           
            tweenSpeed = 900f;
        }

        /// <summary>Starts the execution of the component.</summary>
        protected override void Start()
        {
            base.Start();
        }

        /// <summary>Sets the initial HP value of an actor.</summary>
        /// <remarks>
        /// This method sets the initial HP value of an actor by retrieving the current HP value and dividing it by the maximum HP value.
        /// It then sets the fill amount of the image component to the calculated value and sets the color of the fill based on the HP value.
        /// </remarks>
        private void SetHpInitially()
        {
            if (!fill)
            {
                fill = GetComponent<Slider>();
            }
            if(!fill)
            {
                fill = GetComponentInChildren<Slider>();
            }

            //     actor.OnHPChange.RemoveAllListeners();

            if (actor.HP<=0)
            {
                actor.OnHPDeplete.Invoke();
            }
            actor.OnHPChange.AddListener(UpdateValue);

            float t = (float)actor.HP / actor.MaxHP;
            fill.value = t;
            healthText.text = actor.HP + "/" + actor.MaxHP;
            //fill.color = colors.Evaluate(t);
        }

        /// <summary>Updates the value of the actor's HP and initiates a tween animation to display the change.</summary>
        /// <param name="newHp">The new value of the actor's HP.</param>
        /// <remarks>
        /// The tween animation is initiated based on the current tween mode and speed. If the game object is not active, the method returns without initiating the animation.
        /// </remarks>
        public void UpdateValue(int newHp)
        {

            if (actor.actorComponentHolder.hero)
            {
                PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, actor.ActorID, newHp);
            }
            float t = (float)newHp / actor.MaxHP;


            float tweenTime = tweenMode == TweenMode.Absolute ?
                (float)Mathf.Abs(actor.HP - newHp) / tweenSpeed :
                ((float)Mathf.Abs(actor.HP - newHp) / actor.MaxHP) / tweenSpeed;

            if (!gameObject.activeSelf)
            {
                return;
            }


            StartCoroutine(TweenValueImage((float)actor.HP / actor.MaxHP, t, tweenTime));
            RequestBattleDelay(tweenTime, DelayRequestReason.UIEvent);
        }

        /// <summary>Tweens the value of an image's fill amount and color over time.</summary>
        /// <param name="from">The starting value of the fill amount.</param>
        /// <param name="to">The ending value of the fill amount.</param>
        /// <param name="time">The duration of the tween.</param>
        /// <returns>An IEnumerator that can be used to animate the image's fill amount and color.</returns>
        private IEnumerator TweenValueImage(float from, float to, float time)
        {
            float startTime = Time.time;

            while (Time.time - startTime < time)
            {
                fill.value = from + (to - from) * (Time.time - startTime) / time;
               // fill.color = colors.Evaluate(fill.fillAmount);
                yield return null;
            }

            if (actor.HP <= 0)
            {
                fill.value = to;
            }
            else
            {
                if (fill.value <= 0.07f)
                {
                    fill.value = 0.07f;
                }
                else
                {
                    fill.value = to;

                }
            }
            //fill.color = colors.Evaluate(to);
            healthText.text = actor.HP + "/" + actor.MaxHP;
        }

        //variables to set HP bar position

        //[SerializeField] private BattleBackgroundManager battleBackgroundManager;

        //[SerializeField] private AnchorGameObject.Actor _actor;

        //private Transform referenceTransform;

        //private void Update()
        //{
        //    if (actor != null&&referenceTransform!=null)
        //    {
        //        transform.position = Camera.main.WorldToScreenPoint(new Vector3(referenceTransform.position.x, referenceTransform.position.y + 4));
        //    }
        //}

        //Transform GetReferenceTransform()
        //{
        //    switch (_actor)
        //    {
        //        case AnchorGameObject.Actor.hero_1:
        //            return battleBackgroundManager.battleBackground.heroPosition_1;
        //        case AnchorGameObject.Actor.hero_2:
        //            return battleBackgroundManager.battleBackground.heroPosition_2;
        //        case AnchorGameObject.Actor.hero_3:
        //            return battleBackgroundManager.battleBackground.heroPosition_3;
        //        case AnchorGameObject.Actor.Villain_1:
        //            return battleBackgroundManager.battleBackground.villainPosition_1;
        //        case AnchorGameObject.Actor.Villain_2:
        //            return battleBackgroundManager.battleBackground.villainPosition_2;
        //        case AnchorGameObject.Actor.Villain_3:
        //            return battleBackgroundManager.battleBackground.villainPosition_3;
        //        case AnchorGameObject.Actor.Boss:
        //            return battleBackgroundManager.battleBackground.villainPosition_1;
        //        case AnchorGameObject.Actor.MiniVillain_1:
        //            return battleBackgroundManager.battleBackground.villainPosition_2;
        //        case AnchorGameObject.Actor.MiniVillain_2:
        //            return battleBackgroundManager.battleBackground.villainPosition_3;
        //        default:
        //            return null;
        //    }
        //}
    }
}
