using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{

    /// <summary>Represents a script that controls the speed bars in a game.</summary>
    public class SpeedBars : MonoBehaviour
    {
        [SerializeField] private Sprite whiteImage;
        [SerializeField] public Color actorExitColor = Color.red;
        [SerializeField] public Color turnOverColor = Color.gray;
        [SerializeField] public Transform currentActorTurnArrow;
        [SerializeField] public List<Transform> nextRoundSpeedIconTransforms;
        [SerializeField] public List<Speed> nextRoundSpeed;

        [SerializeField] public ActorComponentHolder[] actorPostions;
        [SerializeField] public ActorComponentHolder bossActorPostion;
        [SerializeField] public ActorComponentHolder[] bossMiniActorPostions;

        [SerializeField] public BattleManager2D battleManager2D;
        private int currentActorArrowIndex;

        /// <summary>Starts the game.</summary>
        /// <remarks>
        /// If the boss battle is enabled for the current player, the boss and its mini actors are positioned accordingly.
        /// </remarks>
        private void Start()
        {

            if (PlayerPrefsConfiguration.isBossBattleEnabled())
            {
                actorPostions[3] = bossActorPostion;

                for (int i = 0; i < bossMiniActorPostions.Length; i++)
                {
                    actorPostions[4 + i] = bossMiniActorPostions[i];
                }
            }
        }

        /// <summary>Sets the arrow to indicate the current actor in the speed bars.</summary>
        /// <remarks>
        /// The arrow is set on the speed bar of the current actor. If the current actor is not found in the speed bars,
        /// the arrow is not set. Additionally, the material of the actor's image is set to actorExitMaterial if the actor's
        /// HP is less than or equal to 0, otherwise it is set to null.
        /// </remarks>
        public void SetCurrentActorArrow()
        {
            var hasCurrentActorInBars = false;

            var turnOverBoolean = false;

            for (int i = 0; i < nextRoundSpeedIconTransforms.Count; i++)
            {
                Speed speed = nextRoundSpeedIconTransforms[i].GetComponent<Speed>();
                speed.blinkingImage.gameObject.SetActive(false);
                speed.actorImage.color = Color.white;

                if (!turnOverBoolean)
                {
                    speed.actorImage.color = turnOverColor;
                }

                //speed.blinkingImage.StopBlinking();
                if (nextRoundSpeedIconTransforms[i].gameObject.activeInHierarchy)
                {
                    if (speed.actor)
                    {
                        if (hasCurrentActorInBars == false && speed.actor == battleManager2D.battle.GetCurrentActor())
                        {
                            speed.blinkingImage.gameObject.SetActive(true);
                            speed.actorImage.color = Color.white;
                            //speed.blinkingImage.StartBlinking();
                            hasCurrentActorInBars = true;
                            turnOverBoolean = true;
                        }
                    }
                    var image = nextRoundSpeedIconTransforms[i].GetComponent<Speed>().actorImage;

                    if (nextRoundSpeed[i].actor)
                    {
                        if (nextRoundSpeed[i].actor.HP <= 0)
                        {
                            image.color = actorExitColor;
                        }
                        else
                        {
                            image.material = null;
                        }
                    }
                }
            }

        }
        /// <summary>Sets the actor's exit in the bar.</summary>
        /// <remarks>
        /// This method iterates through the list of next round speed icon transforms and checks if the corresponding actor's HP is less than or equal to 0.
        /// If the HP is less than or equal to 0, the actor's image is set to a white image and is deactivated.
        /// </remarks>
        public void SetActorExitInBar()
        {
            for (int i = 0; i < nextRoundSpeedIconTransforms.Count; i++)
            {
                if (nextRoundSpeedIconTransforms[i].gameObject.activeInHierarchy)
                {
                    var image = nextRoundSpeedIconTransforms[i].GetComponent<Speed>().actorImage;
                    if (nextRoundSpeed[i].actor)
                    {
                        if (nextRoundSpeed[i].actor.HP <= 0)
                        {
                            image.gameObject.SetActive(false);

                            image.sprite = whiteImage;
                        }
                        else
                        {
                            //   image.material = null;
                        }
                    }
                }
            }
        }

        /// <summary>Sorts the objects in the scene based on their speed.</summary>
        /// <remarks>
        /// This method sorts the objects in the scene based on their speed and updates their positions accordingly.
        /// </remarks>
        public void sortObjects()
        {
            //for (var i = 0; i < actorPostions.Length; i++)
            //{
            //    if (actorPostions[i].actor == null)
            //    {
            //        continue;
            //    }
            //    nextRoundSpeed[i].actorId = actorPostions[i].actor.hero ? actorPostions[i].actor.hero.heroId : actorPostions[i].actor.villain.villainId;

            //    nextRoundSpeed[i].speed = actorPostions[i].actor.nextRoundSpeed;
            //    nextRoundSpeed[i].actorIcon = actorPostions[i].actorProfileImage;
            //    nextRoundSpeed[i].actor = actorPostions[i].actor;

            //    nextRoundSpeed[i].name = nextRoundSpeed[i].actor.DisplayName + " Bar";

            //    if (actorPostions[i].actor.HP <= 0)
            //    {
            //        nextRoundSpeed[i].actorExit = true;
            //    }
            //    else
            //    {
            //        nextRoundSpeed[i].actorExit = false;
            //    }

            //}

            //for (var i = 0; i < nextRoundSpeed.Count; ++i)
            //{
            //    for (var j = i + 1; j < nextRoundSpeed.Count; ++j)
            //    {
            //        if (nextRoundSpeed[i].speed < nextRoundSpeed[j].speed)
            //        {
            //            var a = nextRoundSpeed[i];
            //            nextRoundSpeed[i] = nextRoundSpeed[j];
            //            nextRoundSpeed[j] = a;
            //        }
            //    }
            //}
            //for (var i = 0; i < nextRoundSpeedIconTransforms.Count; ++i)
            //{
            //    if (nextRoundSpeed[i].actor == null)
            //    {
            //        continue;
            //    }
            //    var image = nextRoundSpeedIconTransforms[i].GetComponent<Speed>().actorImage;

            //    if (nextRoundSpeed[i].actorIcon)
            //    {
            //        image.gameObject.SetActive(true);
            //        image.sprite = nextRoundSpeed[i].actorIcon.sprite;
            //    }

            //    if (nextRoundSpeed[i].actorExit)
            //    {
            //        image.material = actorExitMaterial;
            //    }
            //    else
            //    {
            //        image.material = null;
            //    }

            //}
        }


        /// <summary>Sets the current actor's exit status in the bar.</summary>
        /// <remarks>
        /// This method iterates through all actors and sets their exit status based on their HP.
        /// If an actor's HP is less than or equal to 0, their exit status is set to true.
        /// Otherwise, their exit status is set to false.
        /// The method then updates the material of the corresponding image in the next round speed bar to reflect the actor's exit status.
        /// </remarks>
        public void SetCurrentActorExitInBar()
        {
            for (var i = 0; i < actorPostions.Length; i++)
            {
                if (actorPostions[i].actor.HP <= 0)
                {
                    nextRoundSpeed[i].actorExit = true;
                }
                else
                {
                    nextRoundSpeed[i].actorExit = false;
                }
            }
            for (var i = 0; i < nextRoundSpeedIconTransforms.Count; ++i)
            {
                var image = nextRoundSpeedIconTransforms[i].GetComponent<Image>();
                if (nextRoundSpeed[i].actorExit)
                {
                    image.color = actorExitColor;
                }
                else
                {
                    image.material = null;
                }
            }
        }
    }
}
