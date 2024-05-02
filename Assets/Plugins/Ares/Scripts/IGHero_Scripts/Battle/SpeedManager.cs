using UnityEngine;
using UnityEngine.UI;
namespace Ares.Examples
{
    /// <summary>
    /// manages current and next round bars whenever rounds starts 
    /// </summary>
    public class SpeedManager : MonoBehaviour
    {

        [SerializeField] public Text currentRoundText;
        [SerializeField] public SpeedBars currentRoundSpeedBars;
        [SerializeField] public SpeedBars nextRoundSpeedBars;
        public static SpeedManager Instance;
        private Battle battle;


        private void Awake()
        {
            Instance = this;
        }


        /// <summary>Assigns a battle to the current object.</summary>
        /// <param name="ab">The battle to assign.</param>
        /// <remarks>
        /// This method assigns the given battle to the current object and sets up event listeners to update the roundbars and speedbars
        /// for the current and next rounds.
        /// </remarks>
        public void AssignBattle(Battle ab)
        {
            battle = ab;
            battle.OnNewRoundStart.AddListener(SetCurrentRoundbars);
           // battle.OnNewRoundStart.AddListener(SetNextRoundbars);

           // battle.OnNewRoundStart.AddListener(nextRoundSpeedBars.sortObjects);
        }


        /// <summary>Sets the current round speed bars for the actors in the battle.</summary>
        /// <remarks>
        /// This method sets the current round speed bars for the actors in the battle by iterating through the queued actors and
        /// setting the corresponding actor image, actor ID, actor, and name for each speed bar. If there are fewer queued actors than
        /// speed bars, the remaining speed bars are deactivated.
        /// </remarks>
        public void SetCurrentRoundbars()
        {
            if (battle.queuedActors != null)
            {
                if (battle.queuedActors.Count > 0)
                {
                    for (var i = 0; i < battle.queuedActors.Count; i++)
                    {
                        currentRoundSpeedBars.nextRoundSpeed[i].gameObject.SetActive(true);

                        var actorComponentHolder = battle.queuedActors[i].actorComponentHolder;

                        currentRoundSpeedBars.nextRoundSpeed[i].actorImage.sprite = actorComponentHolder.hero ? actorComponentHolder.heroCharacterData.icon : actorComponentHolder.villainCharacterData.icon;
                        var actorInfoCard = currentRoundSpeedBars.battleManager2D.ActorInfoCard;
                        currentRoundSpeedBars.nextRoundSpeed[i].button.onClick.RemoveAllListeners();
                        if(actorComponentHolder.hero)
                        {
                            currentRoundSpeedBars.nextRoundSpeed[i].button.onClick.AddListener(() => actorInfoCard.SetHeroData(actorComponentHolder.heroCharacterData));
                        }
                        else
                        {
                            currentRoundSpeedBars.nextRoundSpeed[i].button.onClick.AddListener(() => actorInfoCard.SetVillainData(actorComponentHolder.villainCharacterData));
                        }
                        currentRoundSpeedBars.nextRoundSpeed[i].button.onClick.AddListener(() => actorInfoCard.transform.parent.gameObject.SetActive(true));

                        currentRoundSpeedBars.nextRoundSpeed[i].actorId = actorComponentHolder.actorID;
                        currentRoundSpeedBars.nextRoundSpeed[i].actor = battle.queuedActors[i];
                        currentRoundSpeedBars.nextRoundSpeed[i].name = battle.queuedActors[i].DisplayName + " Bar";
                    }

                    for (int i = battle.queuedActors.Count; i < currentRoundSpeedBars.nextRoundSpeed.Count; i++)
                    {
                        currentRoundSpeedBars.nextRoundSpeed[i].gameObject.SetActive(false);
                    }

                }
            }
        }
        /// <summary>Sets the next round speed bars for the actors in the battle.</summary>
        /// <remarks>
        /// This method sets the next round speed bars for the actors in the battle. It loops through the queued actors and sets the
        /// corresponding speed bar for each actor. If there are more speed bars than queued actors, the remaining speed bars are hidden.
        /// </remarks>
        public void SetNextRoundbars()
        {
            //if (battle.queuedActors != null)
            //{
            //    if (battle.queuedActors.Count > 0)
            //    {
            //        for (var i = 0; i < battle.queuedActors.Count; i++)
            //        {
            //            nextRoundSpeedBars.nextRoundSpeed[i].gameObject.SetActive(true);

            //            var hero = battle.queuedActors[i].hero;
            //            var villain = battle.queuedActors[i].villain;

            //            nextRoundSpeedBars.nextRoundSpeed[i].actorImage.sprite = hero ? hero.heroProfileIcon : villain.villainProfileIcon;
            //            //speedText nextRoundSpeedBars.nextRoundSpeed[i].transform.GetChild(0).GetComponent<Text>().text = battle.queuedActors[i].Stats["speed"].baseValue.ToString();

            //            nextRoundSpeedBars.nextRoundSpeed[i].actorId = hero ? hero.heroId : villain.villainId;
            //            nextRoundSpeedBars.nextRoundSpeed[i].actor = battle.queuedActors[i];
            //            nextRoundSpeedBars.nextRoundSpeed[i].name = battle.queuedActors[i].DisplayName + " Bar";
            //        }

            //        for (int i = battle.queuedActors.Count; i < currentRoundSpeedBars.nextRoundSpeed.Count; i++)
            //        {
            //            nextRoundSpeedBars.nextRoundSpeed[i].gameObject.SetActive(false);
            //        }

            //    }
            //}
        }


        /// <summary>Applies a slowness status effect to an actor, reducing their speed by half.</summary>
        /// <param name="slowActor">The actor to apply the status effect to.</param>
        /// <remarks>
        /// The actor's next round speed is set to half of the base speed of the last actor in the battle queue.
        /// The speed bars are sorted to reflect the new order.
        /// </remarks>
        public void ApplySlownessStatusEffect(Actor slowActor)
        {
            slowActor.nextRoundSpeed = (battle.queuedActors[battle.queuedActors.Count - 1].Stats["speed"].baseValue / 2);
            nextRoundSpeedBars.sortObjects();
        }
    }
}
