using TMPro;
using UnityEngine;

namespace Ares.Examples
{
    /// <summary>
    /// Hero Defend Functionality
    /// </summary>
    public class HeroDefend : MonoBehaviour
    {
        [SerializeField] private GameObject defendShieldPrefab;
        public AbilityData defendAbility;
        public GameObject defend_Effect_Parent;
        public Transform defend_Effect_Point;
        private GameObject defendShield;
        public int TOTAL_DEFEND_ROUNDS_COUNT = 3;
        public int currentDefendRoundCount = 0;
        public Actor actor;

        private GameObject sheildIcon;
        private TMP_Text defendText;

        /// <summary>
        /// link reference
        /// </summary>       
        public void InitReferences(Actor actorRef)
        {
            actor = actorRef;
            defendAbility = actor.Abilities[1].Data;
            actor.OnAbilityStart.AddListener(OnAbilityStart);

            var actorComponentHolder = gameObject.GetComponentInParent<ActorComponentHolder>();
            sheildIcon = actorComponentHolder.sheildIcon;
            defendText = actorComponentHolder.defendText;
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
            if (defendText)
            {
                defendText.text = actor.currentDefend.ToString();
            }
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
                if (defendShield)
                {
                    Destroy(defendShield);
                    sheildIcon.SetActive(false);
                }

                GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Default);

            }
        }

        /// <summary>
        /// launch defend shield on hero 
        /// </summary>
        public void LaunchEffect()
        {
            //defendShield = Instantiate(defendShieldPrefab.gameObject);

            if (defendShield == null)
            {
                defendShield = Instantiate(defendShieldPrefab, defend_Effect_Point.position, defend_Effect_Point.rotation, defend_Effect_Parent.transform);
            }
            //defendShield.transform.position = transform.position;
            //defendShield.transform.position = new Vector3(defendShield.transform.position.x - 1, defendShield.transform.position.y - 15, defendShield.transform.position.z);

            actor.currentDefend = actor.Stats["defense"].baseValue;

            GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Defend);

            defendText.text = actor.currentDefend.ToString();
            sheildIcon.SetActive(true);
            currentDefendRoundCount = 0;
        }

        public void Invisible_Defense()
        {
            actor.currentDefend = actor.Stats["defense"].baseValue;
            GameManager.Instance.actorHighlighter.ActorHighlight(actor, ActorHighlighter.HighlightType.Defend);
        }
    }

}
