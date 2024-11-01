using TMPro;
using UnityEngine;

namespace Ares.Examples
{
    /// <summary>
    /// Hero Defend Functionality
    /// </summary>
    public class HeroDefend : MonoBehaviour
    {
        public AbilityData defendAbility;
        public GameObject defend_Effect_Parent;
        public GameObject effect;

        public int TOTAL_DEFEND_ROUNDS_COUNT = 3;
        public int currentDefendRoundCount = 0;
        public Actor actor;
        /// <summary>
        /// link reference
        /// </summary>       
        public void InitReferences(Actor actorRef)
        {
            actor = actorRef;
            defendAbility = actor.Abilities[1].Data;
            actor.OnAbilityStart.AddListener(OnAbilityStart);
            defend_Effect_Parent.SetActive(false);
            effect.SetActive(false);
            var actorComponentHolder = gameObject.GetComponentInParent<ActorComponentHolder>();
        }

        /// <summary>
        /// on defend ability starts
        /// </summary>
        /// <param name="ability"></param>
        /// <param name="targets"></param>
        private void OnAbilityStart(Ability ability, Actor[] targets)
        {
            if (ability.Data == defendAbility)
            {
                actor.defendActive = true;
                LaunchEffect();
            }
        }

        /// <summary>
        /// update defend shield value according to current hero defend value
        /// </summary>
        public void UpdateDefendShield()
        {
           /* if (defendText)
            {
                defendText.text = actor.currentDefend.ToString();
            }*/
        }

        /// <summary>
        /// on hero defend < 0 destroy defend shield
        /// </summary>
        public void DestroyDefendShield()
        {
           // currentDefendRoundCount++;

            print(" defend removing ......");
          //  if (currentDefendRoundCount < TOTAL_DEFEND_ROUNDS_COUNT)
            {

            }
          //  else
          {
                actor.defendActive = false;

                iTween.Stop(defend_Effect_Parent);
                defend_Effect_Parent.SetActive(false);
                effect.SetActive(false);


                GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Default);

            }
        }

        /// <summary>
        /// launch defend shield on hero 
        /// </summary>
        public void LaunchEffect()
        {
          
            actor.currentDefend = actor.Stats["defense"].baseValue;

            GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Defend);

           // defendText.text = actor.currentDefend.ToString();
            currentDefendRoundCount = 0;

            defend_Effect_Parent.transform.localEulerAngles = Vector3.zero;
            defend_Effect_Parent.SetActive(true);
            effect.SetActive(true);

            iTween.Stop(defend_Effect_Parent);
            iTween.RotateBy(defend_Effect_Parent,iTween.Hash("y",1f,"easetype", iTween.EaseType.linear,"looptype",iTween.LoopType.loop));
        }

        public void Invisible_Defense()
        {
            actor.currentDefend = actor.Stats["defense"].baseValue;
            GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Defend);
        }
    }

}
