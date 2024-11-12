using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares;
using Ares.Examples;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using Ares.ActorComponents;
using UnityEditor;
using DamageNumbersPro;
namespace Ares.Examples
{

    /// <summary>Class for holding an actor component.</summary>
    /// <remarks>
    /// This class is used to attach an actor component to a game object in Unity.
    /// </remarks>
    public class ActorComponentHolder : MonoBehaviour
    {
        public bool ShouldKeepOutlineEnabled = false;
         public GameObject healerImage;

        public GameObject actorEducationPopup;
        public TextMeshProUGUI actorEducationDialogText;

        public GameObject actorPopup;
        public TextMeshProUGUI actorDialogText;


        public RectTransform popupPosition;
        public RectTransform educationPopupPosition;


        public GameObject abilityButtonPosition;
        public ActorsGestureCollider[] actorsGestureColliders;

        public int ActorNumber;

        //public ActorExitPopUpEvent actorExitPopUpEvent;
        public Vector3 actorSize = Vector3.one;
        #region private field
        [SerializeField] private bool setLayer;
        [SerializeField] private int layer;
        [SerializeField] private Button iGBuyButton;
        [SerializeField] private GameObject actorShadow;
        #endregion private field

        #region public field
       // public Image actorTypeImage;
        public TextMeshProUGUI actorNameText;
        public AfflictionData[] afflictions;
        public AbilityData[] healAbility;
        public AbilityData[] abilites;
        public AbilityData[] regularAttackAbilities;
         public IGBar igBar;
        public HPBar hpBar;
        public Image actorProfileImage;
        #endregion public field
        public Actor actor;
        public BattleDelayElement battleDelayElement;
 
        public bool SetLayer => setLayer;
        public int Layer => layer;

        public BattleManager2D battleManager;
        private string[] dialougesForHeros;
        private string[] dialougesForVillans;

        //   public PlayScript naniNovelPlayScript;

        public GestureControlData gestureControlData;

        public bool isThisActorValidForActiveTurnActorAbility;
        public InputType playerInputType;

        public string debugString;

        private bool tutorialBattle = false;

        public Character heroCharacterData;
        public VillainCharacter villainCharacterData;

        // new add
        public bool hasParticipatedInBattle;

        public bool actorInBattle;

        public int[] minionsSpawnChance;
        public int currentMinionSpawnIndex = 0;
        [SerializeField] private GameObject entryEffect;
        [SerializeField] private GameObject exitEffect;
        [SerializeField] private GameObject healEffect;
        [SerializeField] private GameObject cureStatusEffect;
        public bool heroInBattle;

        public GameObject heroShield;
        public HeroDefend heroDefend;


        [Space]
        public GameObject confusion_Status;
        public GameObject tiredness_Status;
        public GameObject slowness_Status;

        public DamageNumber takeDamageAmountText;
        public DamageNumber healedAmountText;
        public DamageNumber coinDropText;
        public DamageNumber gemDropText;
        public DamageNumber xpDropText;
        public DamageNumber levelText;
        public DamageNumber statusEffectText;

        //public Transform takeDamageAmountTextTransform;
        //public Transform healedAmountTextTransform;
        //public Transform coinDropTextTransform;
        //public Transform gemDropTextTransform;
        //public Transform xpDropTextTransform;
        //public Transform levelTextTransform;

        public Animator actorAnimator;

        [HideInInspector] public int parentIndex;
        [HideInInspector] public int friendlyActorIndex;

        [HideInInspector] public GameObject targetHitEffect;

        public int actorID;


        public bool minion;
        public bool isboss;

        public bool hero;
        public bool villain;

        private GameObject entryEffectRef;
        private GameObject exitEffectRef;

        public GameObject sheildIcon;
        public TMP_Text defendText;



        public enum InputType
        {
            Gesture, Button, SwipeButton, None
        }
        public SpriteRenderer actorSpriteRenderer;

        public OutlineActor characterOutline;
        public Material characterMaterial;
         /// <summary>Initializes the game object.</summary>
        /// <remarks>
        /// Sets the player input type to button, initializes the dialogues, and calls the Init method.
        /// Also checks if the tutorial is enabled and sets the tutorialBattle flag accordingly.
        /// </remarks>
        private void Awake()
        {
            entryEffectRef = Instantiate(entryEffect,transform);

            regularAttackAbilities = abilites;
         //   exitEffectRef = Instantiate(exitEffect, transform);

            entryEffectRef.SetActive(false);
           // exitEffectRef.SetActive(false);

            currentMinionSpawnIndex = 0;

            playerInputType = InputType.Button;
            Dialouges();
            Init();
            tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();

         
        }
        private GameObject healLaunched;

        public void LaunchHealingEffect()
        {
           // if (healLaunched== null)
            {
                healLaunched = Instantiate(healEffect.gameObject);
                healLaunched.transform.position = transform.position;
            }
          //  else
            {
               // healLaunched.SetActive(false);
              //  healLaunched.SetActive(true);
            }
        }


        /// <summary>Initializes the GestureControlData and sets up the IGButtonEvent and actorProfileImage button click listeners.</summary>
        private void Init()
        {
            gestureControlData = new GestureControlData();

           
            actorProfileImage.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
         //   actorProfileImage.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(() => ShowCodex());
        }
        private void Start()
        {
            StartCoroutine(LoadIcons()); 
        }
        private IEnumerator LoadIcons()
        {
            yield return new WaitForSeconds(0.01f);
            if (hero)
            {
                if (PlayerPrefsConfiguration.GetCurrentWorldID() != 1)
                {
                   hpBar.actorImage.sprite = heroCharacterData.icon;
                } 
            }
            else
            {
                hpBar.actorImage.sprite = villainCharacterData.icon;

            }

        }

        /// <summary>Fills the IG (in-game) currency.</summary>
        /// <remarks>
        /// This method calls the BuyIg method of the actor component holder to fill the in-game currency.
        /// </remarks>
        /// 

        public void LaunchEntryExitEffect(bool entry)
        {
            entryEffectRef.SetActive(false);

            entryEffectRef.SetActive(true);

            if(entry)
            {
                StartCoroutine(LoadIcons());
            }
            //if (entryEffect)
            //{
            //    entryEffectRef.SetActive(true); 
            //}
            //else
            //{
            //    exitEffectRef.SetActive(true);
            //}
           // StartCoroutine(DisableEntryExitEffect());
        }

        /// <summary>Launches an effect and plays a sound.</summary>
        /// <remarks>
        /// If the object is a minion, a specific sound effect is played.
        /// An entry effect is instantiated at the object's position and destroyed after 1 second.
        /// </remarks>
        /// <returns>An IEnumerator that waits for 0.3 seconds.</returns>
        private IEnumerator DisableEntryExitEffect()
        { 
            yield return new WaitForSeconds(3f);
            entryEffectRef.SetActive(false);
            exitEffectRef.SetActive(false);
        }

        /// <summary>Gets the spawn chance of the current minion.</summary>
        /// <returns>The spawn chance of the current minion.</returns>
        /// <remarks>
        /// If the current minion spawn index is within the bounds of the minionsSpawnChance array,
        /// the spawn chance of the current minion is returned. Otherwise, -1 is returned.
        /// </remarks>
        public float GetMinionSpawnChance()
        {
            if (currentMinionSpawnIndex >= 0 && currentMinionSpawnIndex < minionsSpawnChance.Length)
            {

                return minionsSpawnChance[currentMinionSpawnIndex];
            }
            return -1;
        }

        /// <summary>Updates the chance of spawning a minion.</summary>
        /// <remarks>
        /// This method increments the current minion spawn index and sets it to -1 if it exceeds the length of the minionsSpawnChance array.
        /// </remarks>
        /// <returns>None.</returns>
        public void UpdateMinionSpawnChance()
        {
            currentMinionSpawnIndex++;

            if (currentMinionSpawnIndex >= minionsSpawnChance.Length)
            {
                currentMinionSpawnIndex = -1;
            }
        //    Debug.Log("updated minion chance  " + currentMinionSpawnIndex);
        }

        private void SetActorHpBar(bool swappedHero)
        {
            hpBar.gameObject.SetActive(false);
            var yOffset = (hero && swappedHero == false) ? 2 : 0;

            // Get the character's mesh renderer
            var childerenCharacterMeshRenderer = actor.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
            SkinnedMeshRenderer characterMeshRenderer = null;

            foreach (var child in childerenCharacterMeshRenderer)
            {
                if (child.gameObject.activeSelf)
                {
                    characterMeshRenderer = child.GetComponent<SkinnedMeshRenderer>();
                    break;
                }
            }
            characterMaterial = characterMeshRenderer.materials[0];

            // if (characterMeshRenderer != null)
            {
                // Calculate the character's size
                Vector3 characterSize = characterMeshRenderer.bounds.size;
                // Position the UI image above the character
                Vector3 imagePosition = characterMeshRenderer.transform.position + Vector3.up * (characterSize.y + yOffset);

//                print(imagePosition + "  swap hero mesh " + characterMeshRenderer.name + " offsegt " + yOffset
              //      + characterMeshRenderer.transform.position + " mesh pos " + " size up " + characterSize.y + " multiplier " + (characterSize.y + yOffset));


                Vector3 characterHeadScreenPosition = Camera.main.WorldToScreenPoint(imagePosition);

                hpBar.gameObject.SetActive(true);
                if (PlayerPrefsConfiguration.GetCurrentWorldID() != 1)
                {
                    hpBar.actorImage.sprite = heroCharacterData.icon;
                }
                characterOutline = characterMeshRenderer.gameObject.AddComponent<OutlineActor>();
                // characterOutline.OutlineWidth = 5;
            }
        }
        public void InitReferences(Actor actorRef, Character character, bool swapedHero)
        {
            if (character.actor_Type == ActorTypeMap.ActorType.Healer)
            {
                abilites = healAbility;
            }
            else
            {
                abilites = regularAttackAbilities;
            }

            heroCharacterData = character;

            actorInBattle = true;

            hasParticipatedInBattle = true;

            actor = actorRef;

            SetActorHpBar(swapedHero);
            SetActorReference(true);


            if (PlayerPrefsConfiguration.GetCurrentWorldID() != 1)
            {
                hpBar.buttonCharacterInfo.onClick.AddListener(() => battleManager.ActorInfoButtonListner_Hero(heroCharacterData));
            }
        }
        public void InitVillainReferences(Actor actorRef, VillainCharacter character )
        {
            villainCharacterData = character;

            actorInBattle = true;

            hasParticipatedInBattle = true;

            actor = actorRef;


            SetActorHpBar(false);
            SetActorReference(false);
            hpBar.buttonCharacterInfo.transform.localEulerAngles = new Vector3(0, 180, 0);
            hpBar.buttonCharacterInfo.onClick.AddListener(() => battleManager.ActorInfoButtonListner_Villain(villainCharacterData));

        }
        public void SetActorComponents(Animator anim)
        {
            actorAnimator = anim;
            
            actor.GetComponent<ActorAnimation>().SetAnimator(actorAnimator);
            
            actor.throwAttack = actorAnimator.gameObject.GetComponent<ThrowAttack>();

            //   heroAnimator.SetFloat("speed", 1);
        }

        private void SetActorReference(bool spawnShield)
        {
            heroInBattle = true;

            hasParticipatedInBattle = true;

             actor.OnAfflictionObtain.AddListener(a => { RemovePreviousStatusEffect(a); SetStatusEffect(a); });
            actor.OnAfflictionEnd.AddListener(a => { RemoveStatusEffectOnAfflictionEnd(a); });
            actor.OnAfflictionCure.AddListener(a => { RemoveStatusEffectOnAfflictionCure(a); });
            actor.OnHPDeplete.AddListener(() => RemoveStatusEffectOnActorDeath(null));

            //if (PlayerPrefsConfiguration.isTutorialEnabled() == false)
            
           actor.OnHPChange.AddListener(UpdateActorHp);
      
            if (spawnShield)
            {
                heroShield = Instantiate(GameManager.Instance.shieldDomeEffect);


                heroShield.transform.position = GameManager.Instance.shieldSpawningTransform.position;
                heroShield.transform.localScale = GameManager.Instance.shieldSpawningTransform.localScale;

                heroShield.SetActive(GameManager.Instance.hasShieldActivated);
            }
        }

        /// <summary>Removes the status effect from the actor.</summary>
        /// <remarks>
        /// This method removes the status effect from the actor and restores the actor's original abilities and stats.
        /// </remarks>
        private void RemoveStatusEffectOnAfflictionEnd(Affliction currentAffliction)
        {
            if (actor.afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }

            Debug.Log("In RemoveStatusEffect  " + currentAffliction.Data.AfflictionStatus);

          
            if (actor.afflictionType == AfflictionData.AfflictionType.Confusion)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_All || actor.afflictionType == AfflictionData.AfflictionType.Cure_Confusion)
            {
                actorAnimator.SetBool("isConfused", false);
                actor.actorInConfusionState = false;


            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Slowness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            }
             if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Tiredness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actorAnimator.SetBool("isTired", false);
                if (actor.HP > 0)
                {
                    actor.actorInTirednessState = false;
                }
            }
        
            actor.afflictionType = AfflictionData.AfflictionType.None;
            actor.afflictionOnThisActor = null;

            if (currentAffliction != null)
            {
                var afflictionToRemove = currentAffliction;
                foreach (var a in actor.Afflictions)
                {
                    // print(a.Data.DisplayName + "   afflictions on " + actor.DisplayName);

                    if (a != currentAffliction)
                    {
                        // print(a.Data.DisplayName + " Removing theafflictiohn ");
                        afflictionToRemove = a;
                        //actor.Cure(a, -1);
                    }
                }
                actor.Cure(afflictionToRemove, -1);
                Instantiate(cureStatusEffect, actor.transform);



            }

        }

        void UpdateActorHp(int newHP)
        {
            if (newHP > actor.HP && actor.HP != 0)
            {
                PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, actorID, newHP);

               // LaunchHealingEffect();
            }
            else
            {
                PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, actorID, newHP);

            }

        }
        private void RemovePreviousStatusEffect(Affliction currentAffliction)
        {
            if (actor.afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }

            Debug.Log("In RemoveStatusEffect  " + currentAffliction.Data.AfflictionStatus);


            if (actor.afflictionType == AfflictionData.AfflictionType.Confusion)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_All || actor.afflictionType == AfflictionData.AfflictionType.Cure_Confusion)
            {
                actorAnimator.SetBool("isConfused", false);
                actor.actorInConfusionState = false;


            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Slowness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Tiredness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actorAnimator.SetBool("isTired", false);
                if (actor.HP > 0)
                {
                    actor.actorInTirednessState = false;
                }
            }
            //if (actor.afflictionType == AfflictionData.AfflictionType.Random)
            //{
            //    int i = Random.Range(1, 3);
            //    if (i == 1)
            //    {
            //        Instantiate(cureStatusEffect, actor.transform);

            //        actorAnimator.SetBool("isConfused", false);

            //    }
            //    else if (i == 2)

            //    {
            //        Instantiate(cureStatusEffect, actor.transform);

            //        actorAnimator.SetBool("isTired", false);

            //        if (actor.HP > 0)
            //        {
            //            actor.actorInTirednessState = false;
            //        }
            //    }
            //    else if (i == 3)

            //    {
            //        Instantiate(cureStatusEffect, actor.transform);

            //        actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
            //        SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            //    }
            //}
            actor.afflictionType = AfflictionData.AfflictionType.None;
            actor.afflictionOnThisActor = null;

            if (currentAffliction != null)
            {
                var afflictionToRemove = currentAffliction;
                foreach (var a in actor.Afflictions)
                {
                    // print(a.Data.DisplayName + "   afflictions on " + actor.DisplayName);

                    if (a != currentAffliction)
                    {
                        // print(a.Data.DisplayName + " Removing theafflictiohn ");
                        afflictionToRemove = a;
                        //actor.Cure(a, -1);
                    }
                }
                actor.Cure(afflictionToRemove, -1);



            }

        }


        private void RemoveStatusEffectOnActorDeath(Affliction currentAffliction)
        {
            if (actor.afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }

            if (actor.afflictionType == AfflictionData.AfflictionType.Confusion)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_All || actor.afflictionType == AfflictionData.AfflictionType.Cure_Confusion)
            {
                actorAnimator.SetBool("isConfused", false);
                actor.actorInConfusionState = false;


            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Slowness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Tiredness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actorAnimator.SetBool("isTired", false);
                if (actor.HP > 0)
                {
                    actor.actorInTirednessState = false;
                }
            }
       
            actor.afflictionType = AfflictionData.AfflictionType.None;
            actor.afflictionOnThisActor = null;

            if (currentAffliction != null)
            {
                var afflictionToRemove = currentAffliction;
                foreach (var a in actor.Afflictions)
                {
                    // print(a.Data.DisplayName + "   afflictions on " + actor.DisplayName);

                    if (a != currentAffliction)
                    {
                        // print(a.Data.DisplayName + " Removing theafflictiohn ");
                        afflictionToRemove = a;
                        //actor.Cure(a, -1);
                    }
                }
                actor.Cure(afflictionToRemove, -1);
                Instantiate(cureStatusEffect, actor.transform);



            }

        }
        private void RemoveStatusEffectOnAfflictionCure(Affliction currentAffliction)
        {
            if (actor.afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }



            if (actor.afflictionType == AfflictionData.AfflictionType.Confusion)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_All || actor.afflictionType == AfflictionData.AfflictionType.Cure_Confusion)
            {
                actorAnimator.SetBool("isConfused", false);
                actor.actorInConfusionState = false;


            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Slowness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            }
            if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)// || actor.afflictionType == AfflictionData.AfflictionType.Cure_Tiredness || actor.afflictionType == AfflictionData.AfflictionType.Cure_All)
            {

                actorAnimator.SetBool("isTired", false);
                if (actor.HP > 0)
                {
                    actor.actorInTirednessState = false;
                }
            }
            //if (actor.afflictionType == AfflictionData.AfflictionType.Random)
            //{
            //    int i = Random.Range(1, 3);
            //    if (i == 1)
            //    {
            //        Instantiate(cureStatusEffect, actor.transform);

            //        actorAnimator.SetBool("isConfused", false);

            //    }
            //    else if (i == 2)

            //    {
            //        Instantiate(cureStatusEffect, actor.transform);

            //        actorAnimator.SetBool("isTired", false);

            //        if (actor.HP > 0)
            //        {
            //            actor.actorInTirednessState = false;
            //        }
            //    }
            //    else if (i == 3)

            //    {
                Instantiate(cureStatusEffect, actor.transform);

            //        actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
            //        SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            //    }
            //}
            actor.afflictionType = AfflictionData.AfflictionType.None;
            actor.afflictionOnThisActor = null;

            if (currentAffliction != null)
            {
                var afflictionToRemove = currentAffliction;
                foreach (var a in actor.Afflictions)
                {
                    // print(a.Data.DisplayName + "   afflictions on " + actor.DisplayName);

                    if (a != currentAffliction)
                    {
                        // print(a.Data.DisplayName + " Removing theafflictiohn ");
                        afflictionToRemove = a;
                        //actor.Cure(a, -1);
                    }
                }
                actor.Cure(afflictionToRemove, -1);



            }

        }


        /// <summary>Sets the status effect of an affliction on the actor.</summary>
        /// <param name="affliction">The affliction to set.</param>
        /// <remarks>
        /// This method sets the status effect of an affliction on the actor, playing a sound effect and updating the actor's abilities and animations accordingly.
        /// </remarks>
        private void SetStatusEffect(Affliction affliction)
        {

            actor.afflictionOnThisActor = affliction.Data;


            if (actor.defendActive==false)
            {
                Vector3 spawnPosition = new Vector3(this.gameObject.transform.position.x, this.gameObject.transform.position.y + 3.4f, this.gameObject.transform.position.z);




                if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Confusion)
                {
                    //confusion_Status.SetActive(true);
                    //tiredness_Status.SetActive(false);
                    //slowness_Status.SetActive(false);
                    actorAnimator.SetBool("isConfused", true);
                    //transform.localRotation = new Quaternion(1, 1,-1,1);
                    actor.afflictionType = AfflictionData.AfflictionType.Confusion;

                    actor.actorInConfusionState = true;

                    DamageNumber damageNumber = statusEffectText.Spawn(spawnPosition, "Confusion");

                    // actor.Abilities[0].Data = confusionAbilities[0];
                    // actor.Abilities[2].Data = confusionAbilities[1];
                }
                else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Tiredness)
                {
                    actor.actorInTirednessState = true;

                    //confusion_Status.SetActive(false);
                    //tiredness_Status.SetActive(true);
                    //slowness_Status.SetActive(false);
                    actor.afflictionType = AfflictionData.AfflictionType.Tiredness;
                    actorAnimator.SetBool("isTired", true);

                    DamageNumber damageNumber = statusEffectText.Spawn(spawnPosition, "Tired");

                }
                else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Slowness)
                {
                    //confusion_Status.SetActive(false);
                    //tiredness_Status.SetActive(false);
                    //slowness_Status.SetActive(true);
                    actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                    SpeedManager.Instance.ApplySlownessStatusEffect(actor);
                    DamageNumber damageNumber = statusEffectText.Spawn(spawnPosition, "Slowness");

                    //   actorAnimator.SetFloat("speed", .5f);
                }

                if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Random)
                {
                    int i = Random.Range(1, 3);
                    if (i == 1)
                    {
                        confusion_Status.SetActive(true);
                        tiredness_Status.SetActive(false);
                        slowness_Status.SetActive(false);

                        actor.afflictionType = AfflictionData.AfflictionType.Confusion;
                        actorAnimator.SetBool("isConfused", true);
                        actor.actorInConfusionState = true;

                        // actor.Abilities[0].Data = confusionAbilities[0];
                        // actor.Abilities[2].Data = confusionAbilities[1];
                    }
                    else if (i == 2)

                    {
                        actor.actorInTirednessState = true;

                        confusion_Status.SetActive(false);
                        tiredness_Status.SetActive(true);
                        slowness_Status.SetActive(false);
                        actor.afflictionType = AfflictionData.AfflictionType.Tiredness;

                        actorAnimator.SetBool("isTired", true);
                    }
                  /*  else if (i == 3)

                    {
                        confusion_Status.SetActive(false);
                        tiredness_Status.SetActive(false);
                        slowness_Status.SetActive(true);

                        Debug.Log("Slowness Random");
                        actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                        SpeedManager.Instance.ApplySlownessStatusEffect(actor);

                        //  actorAnimator.SetFloat("speed", .5f);
                    }*/
                }
            }
        }

        /// <summary>Instantiates and launches a healing effect at the current position.</summary>
        /// <remarks>
        /// If the target hit effect is null, the method returns without doing anything.
        /// The instantiated effect is destroyed after 1 second.
        /// </remarks>
      /*  private void LaunchHealingEffect()
        {
            if (targetHitEffect==null)
            {
                return;
            }
            var effect = Instantiate(targetHitEffect.gameObject);
            effect.transform.position = transform.position;
           targetHitEffect = null;
           Destroy(effect, 1);
        }*/
        /// <summary>Initializes the dialogue arrays for heroes and villains.</summary>
        /// <remarks>
        /// The dialogue arrays are used to store various phrases that heroes and villains can say during the game.
        /// </remarks>
        private void Dialouges()
        {
            dialougesForHeros = new string[6];

            dialougesForHeros[0] = "I am feeling tired!";
            dialougesForHeros[1] = "I need to go recharge!";
            dialougesForHeros[2] = "I need to take a break!";
            dialougesForHeros[3] = "I am going to go take a nap!";
            dialougesForHeros[4] = "I am being called to go help someone else !";
            dialougesForHeros[5] = "I need to get some rest!";

            dialougesForVillans = new string[3];

            dialougesForVillans[0] = "You got me!";
            dialougesForVillans[1] = "Ouch!";
            dialougesForVillans[2] = "This isn't over!";
        }


        /// <summary>Sets the size of the actor.</summary>
        /// <remarks>This method sets the scale of the actor's transform component to the value of the actorSize field.</remarks>
        public void SetActorSize()
        {
            transform.localScale = actorSize;
        }


        


        /// <summary>Sets the reference to the actor's exit.</summary>
        /// <remarks>
        /// This method sets a listener to the actor's HP depletion event. When the event is triggered, the GameManager's ActorExitted method is called with this object as a parameter.
        /// </remarks>
        public void SetActorExitRef()
        {
            actor.OnHPDeplete.AddListener(() => GameManager.Instance.ActorExitted(this));

            // actor.OnHPDeplete.AddListener(() => StartCoroutine(ExitActorFromBattle()));
        }

        
        /// <summary>Displays the codex information for the current actor.</summary>
        /// <remarks>
        /// This method updates the hero codex panel with information about the current actor, including their name, class, HP, attack, defense, speed, and special attack. If the current actor is a hero, the panel also displays information about their level and XP. If the current actor is a villain, the panel displays information about their minion spawn chance and special villain ability actions.
        /// </remarks>
      
        /// <summary>Gets the hit chance of a hero's status effect ability.</summary>
        /// <param name="abilityAction">An array of HeroAbilityAction objects representing the hero's abilities.</param>
        /// <returns>The hit chance of the hero's status effect ability as a percentage, or "null" if no status effect ability is found.</returns>
        public string GetStatusEffectHitChanceOfHero(Hero.HeroAbilityAction[] abilityAction)
        {
            foreach (var ability in abilityAction)
            {
                if (ability.afflictionType != AfflictionData.AfflictionType.None)
                {
                    return (ability.hitChance * 100).ToString();
                }
            }
            return "null";
        }
        public string GetStatusEffectHitChanceOfVillain(Villain.VillainAbilityAction[] abilityAction)
        {
            foreach (var ability in abilityAction)
            {
                if (ability.afflictionType != AfflictionData.AfflictionType.None)
                {
                    return (ability.hitChance * 100).ToString();
                }
            }
            return "null";
        }

        public string GetSpecialAttackFormulaOfHero(Hero.HeroAbilityAction[] abilityAction)
        {
            foreach (var ability in abilityAction)
            {
                if (ability.actionType == ChainEvaluator.ActionType.Damage)
                {
                    return (ability.powerFormula);
                }
            }
            return "null";
        }
        public string GetSpecialAttackFormulaOfVillain(Villain.VillainAbilityAction[] abilityAction)
        {
            foreach (var ability in abilityAction)
            {
                if (ability.actionType == ChainEvaluator.ActionType.Damage)
                {
                    return (ability.powerFormula);
                }
            }
            return "null";
        }
    

  

     
        /// <summary>Displays the actor's entry in battle.</summary>
        /// <remarks>
        /// This method sets the visibility of various UI elements related to the actor's entry in battle, such as the actor's shadow, HP and IG bars, profile image, name text, and type image.
        /// </remarks>
        public void ActorEntryInBattle()
        {
            actorShadow.SetActive(true);
          //  igBar.gameObject.SetActive(true);
            hpBar.gameObject.SetActive(true);
           // actorProfileImage.gameObject.SetActive(true);
          //  actorNameText.transform.parent.gameObject.SetActive(true);
            //actorTypeImage.gameObject.SetActive(true);

            HandleActorCollider(true);


        }

        /// <summary>Deactivates all visual elements related to an actor.</summary>
        /// <remarks>
        /// This method deactivates the actor popup, actor shadow, HP and IG bars, actor profile image, actor name text, actor type image, healer image (if present), and IG buy button (if present).
        /// </remarks>
        public void SetOffActorStuff()
        {
            actorPopup.SetActive(false);

            actorShadow.SetActive(false);
            igBar.gameObject.SetActive(false);
            hpBar.gameObject.SetActive(false);
            actorProfileImage.gameObject.SetActive(false);
            actorNameText.transform.parent.gameObject.SetActive(false);

            //actorTypeImage.gameObject.SetActive(false);

            if (healerImage)
            {
                healerImage.SetActive(false);
            }

            if (iGBuyButton)
            {
                iGBuyButton.gameObject.SetActive(false);
            }
        }

        /// <summary>Initiates the coroutine to exit the actor from the battle.</summary>
        public void ExitThisActorFromBattle()
        {
            if (actor.actorInTirednessState)
            {
                battleDelayElement.RequestBattleDelayLock("PopUp", DelayRequestReason.AnimationEvent);
            }
            StartCoroutine(ExitActorFromBattle());
        }

        /// <summary>Coroutine that handles the exit of an actor from a battle.</summary>
        /// <returns>An IEnumerator that can be used in a Coroutine.</returns>
        /// <remarks>
        /// This Coroutine performs the following actions:
        /// - Disables the actor's collider.
        /// - Sets the current actor component holder to this component.
        /// - Enables the actor's popup.
        /// - Waits for 2 seconds.
        /// - Calls the ExitActorAfterDialog method.
        /// </remarks>
        private IEnumerator ExitActorFromBattle()
        {
            HandleActorCollider(false);

            //naniNovelPlayScript = battleManager.GetComponent<PlayScript>();

            GameManager.Instance.currentActorComponentHolder = this;

            //  GameManager.Instance.battleUiBarCanvas.renderMode = RenderMode.ScreenSpaceCamera;

            //EnableNaniNovelPopUps();en

          //  EnableActorPopup();

            //// if (actor.villain)
            //{
                yield return new WaitForSeconds(0.00f);
            ExitActor();
            //}
        }
        /// <summary>Enables the actor popup and displays a random dialogue.</summary>
        /// <remarks>
        /// If the actor is a hero, a random dialogue from the array of hero dialogues is selected and displayed.
        /// If the actor is a villain, a random dialogue from the array of villain dialogues is selected and displayed.
        /// If the villain is a boss, a specific sound effect is played.
        /// </remarks>
        private void EnableActorPopup()
        {

            actorDialogText.text = "";
            actorPopup.transform.position = popupPosition.position;

            actorPopup.SetActive(true);
            var newDialouge = "";
            if (hero)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.POP_Mouth_mono_OneShot, 0f);

                newDialouge = heroCharacterData.killLine;
            }
            else
            {
                battleManager.VillainExitShieldConfig();
                //todo
                /*
                if (.villain.villainType == Villain.VillainType.Boss)
                {
                    //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);

                }
                else
                {
                    //AudioManager.Instance.PlaySfx(AudioClipId.POP_Mouth_mono_OneShot, 0f);
                }*/
                newDialouge = villainCharacterData.killLine;

            }
            TextWriter.AddWriter_Static(actorDialogText, newDialouge, 0.06f, true, true, ExitActor);
        }
        /// <summary>Exits the actor.</summary>
        /// <remarks>
        /// This method starts a coroutine that waits for a dialog to finish before exiting the actor.
        /// </remarks>
        private void ExitActor()
        {
            StartCoroutine(ExitActorAfterDialog());
        }
        /// <summary>Enables or disables the colliders of actors that can be selected as targets or used for defense.</summary>
        /// <param name="enable">True to enable the colliders, false to disable them.</param>
        public void HandleActorCollider(bool enable)
        {
            foreach (var collider in actorsGestureColliders)
            {
                if (collider.actorColliderType == ActorsGestureCollider.ActorColliderType.SelectTarget)
                {
                    collider.collider.enabled = enable;
                }
                else if (collider.actorColliderType == ActorsGestureCollider.ActorColliderType.Defend)
                {
                    collider.collider.enabled = enable;
                }
            }
        }


        /// <summary>Exits the actor after a dialog.</summary>
        /// <returns>An IEnumerator object.</returns>
        /// <remarks>
        /// If the actor is a hero, sets the GameManager's hasHeroExittedInLastTurn flag to true and enables the heroes roaster if there are heroes available.
        /// If the actor is not a hero, waits for 1 second and then calls the DelaySetOff method.
        /// </remarks>
        public IEnumerator ExitActorAfterDialog()
        {
            if (hero)// Show Hero Exit PopUp
            {
                GameManager.Instance.hasHeroExittedInLastTurn = true;
                var heroAvailable = false;// HasHeroesAvailable();

                if (heroAvailable)
                {
                    //AudioManager.Instance.PlaySfx(AudioClipId.FABRIC_Movement_Short_RR1_mono_OneShot, 0f);

                    battleManager.EnableHeroesRoaster(actor);

                    if (TutorialManager.tutorialInProgress)
                    {
                        if (TutorialManager.enableInstructionDuringBattle)
                        {
                            TutorialManager.OnInstructionsNeeded.Invoke();
                        }
                    }

                }
                else
                {
                    yield return new WaitForSeconds(1);
                    OnHeroSwapExitHidePopUp();
                    DelaySetOff();
                }
                Debug.Log("Hero GetCurrentXpOfHero" + PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, actor.ActorID));
                
            }
            else
            {
                yield return new WaitForSeconds(1);


                Actor heroToIncreaseXP = battleManager.battle.GetCurrentActor();

                Debug.Log("before update Hero GetCurrentXpOfHero" + PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroToIncreaseXP.ActorID));
                Debug.Log("reward xp " + villainCharacterData.reward_XP);

                battleManager.HeroLevelAndXpUpgrade(heroToIncreaseXP, heroToIncreaseXP.ActorID,villainCharacterData.reward_XP);

                Debug.Log("after update Hero GetCurrentXpOfHero" + PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroToIncreaseXP.ActorID));

                //as we dont need revive item on villain exit    GameManager.Instance.recievedItemsIds.Add(6); // Add Revive Item To Collecte Reward Screen 
                DelaySetOff();

            }
        }


        /// <summary>Delays the deactivation of the actor.</summary>
        /// <remarks>
        /// This method sets off the actor's stuff, plays sound effects, and triggers animations.
        /// If the actor is a hero, it sets the hero's heroInBattle flag to false and releases the battle.
        /// If the actor is a villain, it deactivates the villain's game object, instantiates the villain's entry effect, and resets the camera.
        /// </remarks>
        public void DelaySetOff()
        {

            //Debug.LogError("Exit hero Button clicked");
            SetOffActorStuff();
            if (hero)
            {
                battleManager.PlaySfxHeroExit();
                 heroInBattle = false;

 
            }
            else
            {
                if ( minion)
                {
                    //minion exit sound to play
                    //AudioManager.Instance.PlaySfx(AudioClipId.LOTUS_FLUTE_Whistle_Up_01_mono_OneShot, 0f);
                }
                  
            }

            // actorAnimator.SetTrigger("Die");

            LaunchEntryExitEffect(false);


            Invoke(nameof(DelayResetCamerea), 0.3f);

        }
        /// <summary>Releases the battle delay lock and exits the current actor's turn.</summary>
        private void DelayReleaseBattle()
        {
            battleDelayElement.ReleaseBattleDelayLock(actor.name);
            GameManager.Instance.ExitNextActor();

        }
        /// <summary>Resets the camera after a delay.</summary>
        /// <remarks>
        /// This method releases the battle delay lock for the current actor's name and exits the next actor.
        /// </remarks>
        private void DelayResetCamerea()
        {
            actorAnimator.gameObject.SetActive(false);
            // GameManager.Instance.battleUiBarCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            battleDelayElement.ReleaseBattleDelayLock(actor.name);

            GameManager.Instance.ExitNextActor();
        }

        /// <summary>Determines if there are any heroes available for selection.</summary>
        /// <returns>True if there is at least one hero available for selection, false otherwise.</returns>
        /// <remarks>
        /// A hero is considered available if they are not currently in battle and their HP is greater than 0.
        /// </remarks>
        private bool HasHeroesAvailable()
        {
            for (int i = 1; i <= 11; i++)
            {
                var id = i;
                var isActorInBattle = false;

                for (int j = 0; j < battleManager.friendlyActors.Count; j++)
                {
                    if (battleManager.friendlyActors[j].actorComponentHolder.actorID == id)
                    {
                        isActorInBattle = true;
                    }
                }

                if (PlayerPrefsConfiguration.IsHeroAvailable(id) == false)
                {
                    isActorInBattle = true;
                }
                if (isActorInBattle == false)
                {
                    // Debug.LogError(Id + " matched  ");
                    if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, id) > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>Hides the actor popup when the hero swap exit event is triggered.</summary>
        /// <remarks>The actor popup is set to inactive.</remarks>
        public void OnHeroSwapExitHidePopUp()
        {
            //  naniNovelPlayScript.Play();
            //  GameManager.Instance.battleUiBarCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            actorPopup.SetActive(false);

        }

        /// <summary>Displays a pop-up with dialogue for the actor.</summary>
        /// <param name="newDialogue">The dialogue to display in the pop-up.</param>
        /// <exception cref="NullReferenceException">Thrown when the education popup position or popup position is null.</exception>
        public void ShowActorPopUp(string newDialouge)
        {
            actor.popUpShown = true;

            foreach (var collider in actorsGestureColliders)
            {
                collider.collider.enabled = false;
            }
            battleDelayElement.RequestBattleDelayLock("PopUp", DelayRequestReason.UIEvent);

            actorEducationDialogText.text = "";
            if (educationPopupPosition)
            {
                actorEducationPopup.transform.position = educationPopupPosition.position;

            }
            else
            {
                actorEducationPopup.transform.position = popupPosition.position;
            }
            actorEducationPopup.SetActive(true);

            //todo
            /*
            if (actor.hero)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.POP_Mouth_mono_OneShot, 0f);

            }
            else
            {
                if (actor.villain.villainType == Villain.VillainType.Boss)
                {
                    //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);

                }
                else
                {
                    //AudioManager.Instance.PlaySfx(AudioClipId.POP_Mouth_mono_OneShot, 0f);
                }

            }*/
            actorEducationDialogText.text = newDialouge;
            Invoke(nameof(DelayCloseActorPopUp), battleManager.battlePopUpsManager.BattlePopUpsDataReference.PopUpStayDelay);

            //TextWriter.AddWriter_Static(actorEducationDialogText, newDialouge, battleManager.battlePopUpsManager.BattlePopUpsDataReference.PopUpTypeSpeed, false, true, CloseActorPopUp);

        }
        /// <summary>Closes the actor pop-up after a delay.</summary>
        /// <remarks>
        /// This method invokes the DelayCloseActorPopUp method after a delay specified by the PopUpStayDelay property of the BattlePopUpsDataReference object.
        /// </remarks>
        private void CloseActorPopUp()
        {
            Invoke(nameof(DelayCloseActorPopUp), battleManager.battlePopUpsManager.BattlePopUpsDataReference.PopUpStayDelay);
        }
        /// <summary>Disables the gesture colliders of actors, hides the actor education popup and releases the battle delay lock.</summary>
        /// <remarks>
        /// This method is used to delay the closing of the actor popup. It enables the gesture colliders of actors, hides the actor education popup and releases the battle delay lock.
        /// </remarks>
        private void DelayCloseActorPopUp()
        {
            foreach (var collider in actorsGestureColliders)
            {
                collider.collider.enabled = true;
            }
            actorEducationPopup.SetActive(false);
            battleDelayElement.ReleaseBattleDelayLock("Pop releasing ");
        }

        /// <summary>Sets the abilities and afflictions of a hero.</summary>
        /// <param name="heroAbilities">The abilities of the hero.</param>
        /// <param name="confusionAbilities">The abilities of the hero when confused.</param>
        /// <param name="afflictions">The afflictions of the hero.</param>
        /// <remarks>
        /// This method sets the abilities and afflictions of a hero. It sets the hero's regular attack, defense, and special attack abilities, as well as their confusion counterparts. It also sets the afflictions of the hero. 
        /// </remarks>
        public void SetHeroAbility()
        {
            var heroAbilityAction = heroCharacterData.heroAbilityAction_RegularAttack;
          //  var special_HeroAbilityAction = heroCharacterData.heroAbilityAction_SpecialAttack;

            var heroAbilities = this.abilites;
           // var confusionAbilities = this.confusionAbilities;
          //  var afflictions = this.afflictions;

            // Ability Data Clearing of regular & special 
            for (var h = 0; h < heroAbilities.Length; h += 2)
            {
                for (var k = heroAbilities[h].Actions.Count - 1; k >= 0; k--)
                {
                    heroAbilities[h].Actions.RemoveAt(k);
                }
                heroAbilities[h].Actions.Clear();
            }
          
            //Other Components duration set up 
            for (var h = 0; h < heroAbilities.Length; h++)
            {
                heroAbilities[h].hasRandomTarget = false;
                heroAbilities[h].Instantiation.Delay = heroCharacterData.AttackDuration;
            }
        
            heroAbilities[0].DisplayName = heroCharacterData.characterName + " RegularAttack";
            heroAbilities[0].Description = heroAbilityAction[0].heroAbilityActionName;

           
            //Data Regualar Actions Set Up
            for (var j = 0; j < heroAbilityAction.Length; j++)
            {
                var abilityAction = new AbilityAction();
                abilityAction.HitChance = heroAbilityAction[j].hitChance;
                abilityAction.abilityActionTargetType = heroAbilityAction[j].heroAbilityActionTargetType;
                abilityAction.Action = heroAbilityAction[j].actionType;
                abilityAction.PowerMode = heroAbilityAction[j].powerType;
                abilityAction.power1 = heroAbilityAction[j].power1;
                abilityAction.power2 = heroAbilityAction[j].power2;
                abilityAction.powerFormula = heroAbilityAction[j].powerFormula;

                if (abilityAction.Action == ChainEvaluator.ActionType.Cure)
                {
                    abilityAction.HitChance = 100;
                    abilityAction.stages = -1;
                    abilityAction.HitChance = 1;
                    abilityAction.TargetMode = AbilityAction.TargetType.AllHeroes;
                    abilityAction.abilityActionTargetType = heroAbilityAction[j].heroAbilityActionTargetType;
                  
                    abilityAction.hasDifferentTargets = true;
                    if (j > 0)
                    {
                        abilityAction.IsChildEffect = true;

                    }
                }

                    if (heroAbilityAction[j].afflictionType == AfflictionData.AfflictionType.Random)
                {

                    AfflictionData afflictionData = new AfflictionData();

                    int tempRandom = UnityEngine.Random.Range(1, 4);
                    if (tempRandom == 1)
                    {

                        if (!heroAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Tiredness, out afflictionData))
                        {
                            Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else if (tempRandom == 2)
                    {


                        if (!heroAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Confusion, out afflictionData))
                        {
                            Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else if (tempRandom == 3)
                    {

                        if (!heroAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Slowness, out afflictionData))
                        {
                            Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else
                    {
                        if (!heroAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Confusion, out afflictionData))
                        {
                            Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
                        }
                    }
                    abilityAction.Affliction = afflictionData;

                }
                else {

                    abilityAction.Affliction = heroAbilityAction[j].affliction;
                }

                //if(heroAbilityAction[j].actionType==ChainEvaluator.ActionType.Afflict)
                //{
                //}
                heroAbilities[0].Actions.Add(abilityAction);
                heroAbilities[0].Actions[j].Duration = heroCharacterData.AttackDuration;

              
                SetUpHeroActions(heroAbilityAction[j], j, heroAbilities[0], heroAbilities[0].Actions[j]);
            }
#if UNITY_EDITOR

              EditorUtility.SetDirty(heroAbilities[0]);
#endif
        }


        /// <summary>Sets up the actions for a hero's ability.</summary>
        /// <param name="heroAbilityAction">The hero's ability action.</param>
        /// <param name="j">The index of the action.</param>
        /// <param name="heroAbilities">The hero's abilities.</param>
        /// <param name="abilityAction">The ability action.</param>
        /// <remarks>
        /// This method sets up the target type, valid targets, target mode, and default action delay for a hero's ability action.
        /// </remarks>
        private void SetUpHeroActions(Hero.HeroAbilityAction heroAbilityAction, int j, AbilityData heroAbilities, AbilityAction abilityAction)
        {

            if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.SelectedHero)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.AllHeroes)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.Self)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.AllVillains)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Opponents;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.RandomEnemy)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Opponents;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.SelectedVillain)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Opponents;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.RandomActor)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.All;

            }
            else if (heroAbilities.Actions[0].TargetMode == AbilityAction.TargetType.RandomAlly)
            {

                heroAbilities.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }

            if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.Self)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Self;

                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.Self;
                abilityAction.useDefaultActionDelay = true;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomEnemy)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;// manage separaratyly


                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    if (heroAbilities.Actions[j].hasDifferentTargets)
                    {
                        heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomEnemy;
                    }

                    abilityAction.useDefaultActionDelay = true;
                }
                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
                heroAbilities.hasRandomTarget = true;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomAlly)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Allies; // manage separaratyly

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomAlly;
                heroAbilities.hasRandomTarget = true;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomHero)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf; // manage separaratyly

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.RandomAlly;
                heroAbilities.hasRandomTarget = true;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.SelectedVillain)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.SelectedHero)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf;

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomActor)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.SingleActor;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.All;

                    //abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }

                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;

                heroAbilities.hasRandomTarget = true;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllHeroes)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Allies;

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;

                    heroAbilities.Actions[j].hasDifferentTargets = true;
                    heroAbilities.Actions[j].specialHealTargets = AbilityAction.SpecialHealTargets.Allies;
                    heroAbilities.Actions[j].Duration = heroAbilities.Actions[j].Duration * 1.5f;
                }
                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (heroAbilityAction.heroAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllVillains)
            {
                if (j == 0)
                {
                    heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;

                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;

                    heroAbilities.Actions[j].hasDifferentTargets = true;

                    heroAbilities.Actions[j].specialHealTargets = AbilityAction.SpecialHealTargets.Villains;
                    heroAbilities.Actions[j].Duration = heroAbilities.Actions[j].Duration * 1.5f;
                }
                heroAbilities.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
        }

        
        /// <summary>Sets the abilities and afflictions of a villain.</summary>
        /// <param name="vilainAbilities">The villain's abilities.</param>
        /// <param name="confusionAbilities">The villain's confusion abilities.</param>
        /// <param name="afflictions">The villain's afflictions.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is out of range.</exception>
        public void SetVillainAbility()
        {
            var villainRegularAbilityAction = villainCharacterData.regularVillainAbilityActions;

            var vilainAbilities = this.abilites;

            // Ability Data Clearing of regular & special 
            for (var h = 0; h < vilainAbilities.Length; h++)
            {
                for (var k = vilainAbilities[h].Actions.Count - 1; k >= 0; k--)
                {
                    vilainAbilities[h].Actions.RemoveAt(k);
                }
                vilainAbilities[h].Actions.Clear();
            }
           
            //Other Components duration set up 
            for (var h = 0; h < vilainAbilities.Length; h++)
            {
                vilainAbilities[h].Instantiation.Delay =villainCharacterData.AttackDuration;
            }
          
        
            //Data Regualar Actions Set Up
            for (var j = 0; j < villainRegularAbilityAction.Length; j++)
            {
                var abilityAction = new AbilityAction();
                abilityAction.HitChance = villainRegularAbilityAction[j].hitChance;
                abilityAction.Action = villainRegularAbilityAction[j].actionType;
                abilityAction.PowerMode = villainRegularAbilityAction[j].powerType;
                abilityAction.power1 = villainRegularAbilityAction[j].power1;
                abilityAction.power2 = villainRegularAbilityAction[j].power2;
                abilityAction.powerFormula = villainRegularAbilityAction[j].powerFormula;




                if (villainRegularAbilityAction[j].afflictionType == AfflictionData.AfflictionType.Random)
                {

                    AfflictionData afflictionData = new AfflictionData();

                    int tempRandom = UnityEngine.Random.Range(1, 4);
                    if (tempRandom == 1)
                    {

                        if (!villainRegularAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Tiredness, out afflictionData))
                        {
                            Debug.Log("Tiredness Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else if (tempRandom == 2)
                    {


                        if (!villainRegularAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Confusion, out afflictionData))
                        {
                            Debug.Log("Confusion Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else if (tempRandom == 3)
                    {

                        if (!villainRegularAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Slowness, out afflictionData))
                        {
                            Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
                        }
                    }
                    else
                    {
                        if (!villainRegularAbilityAction[j].afflictionsDictionary.dictionary.TryGetValue(AfflictionData.AfflictionType.Slowness, out afflictionData))
                        {
                            Debug.Log("Slowness Affliction not Set in HeroesData in inspector");
                        }
                    }
                    abilityAction.Affliction = afflictionData;

                }
                else
                {

                    abilityAction.Affliction = villainRegularAbilityAction[j].affliction;
                }


                vilainAbilities[0].Actions.Add(abilityAction);
                vilainAbilities[0].Actions[j].Duration = villainCharacterData.AttackDuration;

                SetUpVillainActions(villainRegularAbilityAction[j], j, vilainAbilities[0], vilainAbilities[0].Actions[j]);
            }
#if UNITY_EDITOR

            EditorUtility.SetDirty(vilainAbilities[0]);
#endif
        }

       
        /// <summary>Sets up the actions for a villain's ability.</summary>
        /// <param name="villainAbilityAction">The villain's ability action.</param>
        /// <param name="j">The index of the action.</param>
        /// <param name="villainAbility">The villain's ability.</param>
        /// <param name="abilityAction">The ability action.</param>
        /// <remarks>
        /// This method sets up the target type, valid targets, target mode, and action delay for a villain's ability action.
        /// </remarks>
        private void SetUpVillainActions(Villain.VillainAbilityAction villainAbilityAction, int j, AbilityData villainAbility, AbilityAction abilityAction)
        {

            if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.SelectedHero)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Opponents;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.AllHeroes)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Opponents;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.Self)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.AllVillains)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.RandomEnemy)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.SelectedVillain)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.RandomActor)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.All;

            }
            else if (villainAbility.Actions[0].TargetMode == AbilityAction.TargetType.RandomAlly)
            {

                villainAbility.ValidTargetGroups = BattleInteractorData.TargetGroupGroups.Allies;

            }
            if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.Self)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Self;

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;


                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.Self;
            }
            else if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomAlly)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Allies; // manage separaratyly

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomHero)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents; // manage separaratyly

                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.RandomActor)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.SingleActor;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.All;

                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllHeroes)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.AllActors;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;
                    abilityAction.useDefaultActionDelay = false;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
            else if (villainAbilityAction.villainAbilityActionTargetType == AbilityAction.AbilityActionTargetType.AllVillains)
            {
                if (j == 0)
                {
                    villainAbility.TargetType = BattleInteractorData.TargetType.AllActors;
                    villainAbility.ValidTargets = BattleInteractorData.TargetGroupActors.AlliesAndSelf;

                    abilityAction.useDefaultActionDelay = true;
                }
                else
                {
                    abilityAction.useDefaultActionDelay = true;
                }
                villainAbility.Actions[j].TargetMode = AbilityAction.TargetType.ChosenTarget;
            }
        }
    }
}
