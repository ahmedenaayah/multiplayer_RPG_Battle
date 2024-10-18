using UnityEngine;
using Ares.ActorComponents;
using System.Collections.Generic;
using System.Linq;

namespace Ares.Examples
{


    /// <summary>Represents a hero character in the game.</summary>
    public partial class Hero: MonoBehaviour
    {
        [SerializeField] private GameObject heroGameObject;
       // [SerializeField] private AudioClipId specialAttackSoundId;
        //public AudioClipId SpecialAttackSoundId => specialAttackSoundId;
        public Transform abilityButtonPosition;
        public float AttackDuration = .5f;
        public GameObject attackThrowPrefab;
        [Space]
        public GameObject regularTargetHitEffectPrefab;
        public GameObject specialTargetHitEffectPrefab;
        [Space]
        public Sprite heroProfileIcon;
        public Sprite specialAttackButton;
        [Space]
        public GameObject confusion_Status;
        public GameObject tiredness_Status;
        public GameObject slowness_Status;
        [Space]

        public int heroId;
        [HideInInspector] public int parentIndex;
        [HideInInspector] public int friendlyActorIndex;
        [Space]
        public string heroName;
        public GameObject heroPrefab;
        [Space]
        [HideInInspector] public HeroClass heroClass;
        public HeroType heroType;
        public ActorTypeMap.ActorType actorType;
        public int heroLevel;
        [HideInInspector] public string heroDescription;
        [HideInInspector] public string roleinImmuneSystem;
        public int baseHP;
        public int maxHP;
        [HideInInspector] public int baseIG;
        [HideInInspector] public int maxIG;
        public int heroXp;
        [HideInInspector] public int baseAttackStrength;
        [HideInInspector] public int baseDefendStrength;
        public int speed;
        public int heroUpgradeLevel;
        [HideInInspector] public string heroEquipped;
        [HideInInspector] public string equipmentName;
        [HideInInspector] public string specialPowerName;
        [HideInInspector] public string equipmentDescription;
        [HideInInspector] public bool isHeroAvailable;
        [HideInInspector] public GameObject targetHitEffect;
        [HideInInspector] public Animator heroAnimator;
        [HideInInspector] public ActorComponentHolder actorComponentHolder;
        public HeroAbilityAction[] heroAbilityAction_SpecialAttack;
        public HeroAbilityAction[] heroAbilityAction_RegularAttack;

        public string accessoryName;
        public Sprite accessoryIcon;
        public bool hasParticipatedInBattle;
        public Actor actor;
        public bool heroInBattle;

        public GameObject heroShield;

        /// <summary>Represents the different classes a hero can belong to.</summary>
        public enum HeroClass
        {
            /// <summary>A hero that specializes in healing.</summary>
            Healer,
            /// <summary>A hero that specializes in dealing damage.</summary>
            DPS,
            /// <summary>A hero that specializes in magic.</summary>
            Mage,
            /// <summary>A hero that specializes in absorbing damage.</summary>
            Tank,
            /// <summary>A hero that doesn't belong to any class.</summary>
            None
        }

        /// <summary>Enumeration of different types of heroes.</summary>
        /// <remarks>Heroes can be Antibodies, Toxins, or Granules.</remarks>
        public enum HeroType
        {
            Antibody, Toxin, Granule
        }
        /// <summary>Initializes the hero object and its components.</summary>
        /// <remarks>
        /// This method sets the hero's animator component, scales the hero's game object, sets the hero's speed to 1,
        /// and initializes the hero's status indicators to false.
        /// </remarks>
        private void Awake()
        {
            //  SetActorType();
            heroAnimator = GetComponent<Animator>();
            // if (useSpriteSheetAnimation)
            {
                var prefab = heroGameObject;// Instantiate(heroPrefab, transform);
                prefab.transform.localScale = new Vector2(1.5f, 1.5f);
                heroAnimator = prefab.GetComponent<Animator>();

            }

            heroAnimator.SetFloat("speed", 1);
            confusion_Status.SetActive(false);
            tiredness_Status.SetActive(false);
            slowness_Status.SetActive(false);
        }
        /// <summary>Starts the hero's battle.</summary>
        /// <remarks>
        /// This method sets the hero in battle mode, sets the hero's participation in battle to true, and initializes the hero's actor and animation components.
        /// It also sets up event listeners for the actor's affliction obtain, end, and cure events, as well as HP depletion and IG change events.
        /// Additionally, it sets up an event listener for HP change events, which launches a healing effect if the hero's HP increases, and removes the hero's status effect if their HP reaches 0.
        /// Finally, it instantiates the hero's shield and sets its active state based on whether the shield is activated in the game manager.
        /// </remarks>
        private void Start()
        {
            heroInBattle = true;

            hasParticipatedInBattle = true;

            actor = GetComponent<Actor>();
            actor.OnAfflictionObtain.AddListener(a => { RemoveStatusEffect(a); SetStatusEffect(a); });
            actor.OnAfflictionEnd.AddListener(a => { RemoveStatusEffect(a); });
            actor.OnAfflictionCure.AddListener(a => { RemoveStatusEffect(a); });
            actor.OnHPDeplete.AddListener(() => RemoveStatusEffect(null));
            
            actor.GetComponent<ActorAnimation>().SetAnimator(heroAnimator);
            actor.throwAttack = heroAnimator.gameObject.GetComponent<ThrowAttack>();
             //if (PlayerPrefsConfiguration.isTutorialEnabled() == false)
            {
                actor.OnHPChange.AddListener(UpdateActorHp);
                actor.OnIGChange.AddListener(UpdateActorIG);
            }
            actor.OnHPChange.AddListener(newHP =>
            {
                print(targetHitEffect + "  healign ..... ");

                if (newHP < actor.HP)
                {

                }
                else if (actor.HP == 0)
                {
                }
                else
                {
                    print(targetHitEffect+"  healign ..... 2");
                    LaunchHealingEffect();
                }
            });


            heroShield = Instantiate(GameManager.Instance.shieldDomeEffect);
            heroShield.transform.position = transform.position;

            heroShield.SetActive(GameManager.Instance.hasShieldActivated);
        }

        /// <summary>Sets the actor type based on the given string value.</summary>
        /// <param name="value">The string value representing the actor type.</param>
        /// <remarks>The value must be one of the following: "ANTIBODY", "TOXIN", or "GRANULE".</remarks>
        public void SetActorType(string value)
        {
            if (value == "Healer")
            {
                actorType = ActorTypeMap.ActorType.Healer;
            }
            else if (value == "Mage")
            {
                actorType = ActorTypeMap.ActorType.Mage;
            }
            else if (value == "Warrior")
            {
                actorType = ActorTypeMap.ActorType.Warrior;
            }
        }


        ///// <summary>Sets the hero class based on a string value.</summary>
        ///// <param name="value">The string value representing the hero class.</param>
        ///// <remarks>The value must be one of the following: "DPS", "HEALER", "MAGE", or "TANK".</remarks>
        //public void SetHeroClass(string value)
        //{
        //    if (value == "DPS")
        //    {
        //        heroClass = HeroClass.DPS;
        //    }
        //    else if (value == "HEALER")
        //    {
        //        heroClass = HeroClass.Healer;
        //    }
        //    else if (value == "MAGE")
        //    {
        //        heroClass = HeroClass.Mage;
        //    }
        //    else if (value == "TANK")
        //    {
        //        heroClass = HeroClass.Tank;
        //    }
        //}


        /// <summary>Sets the hero type based on the given string value.</summary>
        /// <param name="value">The string value representing the hero type.</param>
        /// <remarks>The value must be one of the following: "ANTIBODY", "TOXIN", or "GRANULE".</remarks>
        public void SetHeroType(string value)
        {
            if (value == "Healer")
            {
                actorType = ActorTypeMap.ActorType.Healer;
            }
            else if (value == "Mage")
            {
                actorType = ActorTypeMap.ActorType.Mage;
            }
            else if (value == "Warrior")
            {
                actorType = ActorTypeMap.ActorType.Warrior;
            }
        }

        /// <summary>Removes the status effect from the actor.</summary>
        /// <remarks>
        /// This method removes the status effect from the actor and restores the actor's original abilities and stats.
        /// </remarks>
        private void RemoveStatusEffect(Affliction currentAffliction)
        {
            if (actor.afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }

            confusion_Status.SetActive(false);
            tiredness_Status.SetActive(false);
            slowness_Status.SetActive(false);

            if (actor.afflictionType == AfflictionData.AfflictionType.Confusion)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);
                heroAnimator.SetBool("isConfused", false);

                //   transform.localScale = new Vector2(1, 1);
                actor.Abilities[0].Data = actorComponentHolder.abilites[0];
                actor.Abilities[2].Data = actorComponentHolder.abilites[2];
            }
            else if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);

                actor.nextRoundSpeed = actor.Stats["speed"].baseValue;
                heroAnimator.SetFloat("speed", 1);
                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            }
            else if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);
                heroAnimator.SetBool("isTired", false);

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
            }
        }


        /// <summary>Sets the status effect of an affliction on the actor.</summary>
        /// <param name="affliction">The affliction to set.</param>
        /// <remarks>
        /// This method sets the status effect of an affliction on the actor, playing a sound effect and updating the actor's abilities and animations accordingly.
        /// </remarks>
        private void SetStatusEffect(Affliction affliction)
        {

            //foreach (var a in actor.Afflictions)
            //{
            //    print(a.Data.DisplayName + "  afflictions on " + actor.DisplayName);
            //}

            //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Deep_Tone_Bubbling_Zaps_Subtle_stereo_OneShot, 0f);
            actor.afflictionOnThisActor = affliction.Data;
            if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Confusion)
            {
                confusion_Status.SetActive(true);
                tiredness_Status.SetActive(false);
                slowness_Status.SetActive(false);
                heroAnimator.SetBool("isConfused", true);

                Debug.Log("isConfused");

                //  transform.localScale = new Vector2(-1, 1);
                actor.afflictionType = AfflictionData.AfflictionType.Confusion;


            }
            else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Tiredness)
            {
                actor.actorInTirednessState = true;

                confusion_Status.SetActive(false);
                tiredness_Status.SetActive(true);
                slowness_Status.SetActive(false);
                actor.afflictionType = AfflictionData.AfflictionType.Tiredness;

                heroAnimator.SetBool("isTired", true);
            }
            else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Slowness)
            {
                confusion_Status.SetActive(false);
                tiredness_Status.SetActive(false);
                slowness_Status.SetActive(true);
                actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                SpeedManager.Instance.ApplySlownessStatusEffect(actor);

                heroAnimator.SetFloat("speed", .5f);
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
                    heroAnimator.SetBool("isConfused", true);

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

                    heroAnimator.SetBool("isTired", true);
                }
                else if (i == 3)

                {
                    confusion_Status.SetActive(false);
                    tiredness_Status.SetActive(false);
                    slowness_Status.SetActive(true);
                    actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                    SpeedManager.Instance.ApplySlownessStatusEffect(actor);

                    heroAnimator.SetFloat("speed", .5f);
                }
            }

        }


        /// <summary>Fills the IG (in-game) currency.</summary>
        /// <remarks>
        /// This method calls the BuyIg method of the actor component holder to fill the in-game currency.
        /// </remarks>
        //public void FillIg()
        //{
        //    actorComponentHolder.BuyIg();
        //}


        /// <summary>Updates the current HP of an actor.</summary>
        /// <param name="newHp">The new HP value to set.</param>
        /// <remarks>This method updates the current HP of an actor and saves the new value to the player preferences.</remarks>
        public void UpdateActorHp(int newHp)
        {
            PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, newHp);
        }


        /// <summary>Updates the in-game power of an actor.</summary>
        /// <param name="newIG">The new in-game power value.</param>
        /// <remarks>This method updates the in-game power of an actor and saves the change to the player preferences.</remarks>
        public void UpdateActorIG(int newIG)
        {
            PlayerPrefsConfiguration.SetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, newIG, true);
        }


        /// <summary>Instantiates and launches a healing effect at the current position.</summary>
        /// <remarks>
        /// If the target hit effect is null, the method returns without doing anything.
        /// The instantiated effect is destroyed after 1 second.
        /// </remarks>
        private void LaunchHealingEffect()
        {
            if (!targetHitEffect)
            {
                return;
            }
            var effect = Instantiate(targetHitEffect.gameObject);
            effect.transform.position = transform.position;
            targetHitEffect = null;
            Destroy(effect, 1);
        }


        /// <summary>Sets the abilities and afflictions of a hero.</summary>
        /// <param name="heroAbilities">The abilities of the hero.</param>
        /// <param name="confusionAbilities">The abilities of the hero when confused.</param>
        /// <param name="afflictions">The afflictions of the hero.</param>
        /// <remarks>
        /// This method sets the abilities and afflictions of a hero. It sets the hero's regular attack, defense, and special attack abilities, as well as their confusion counterparts. It also sets the afflictions of the hero. 
        /// </remarks>
        public void SetHeroAbility(AbilityData[] heroAbilities, AbilityData[] confusionAbilities, AfflictionData[] afflictions)
        {
            var heroAbilityAction = heroAbilityAction_RegularAttack;
            var special_HeroAbilityAction = heroAbilityAction_SpecialAttack;

            // Ability Data Clearing of regular & special 
            for (var h = 0; h < heroAbilities.Length; h += 2)
            {
                for (var k = heroAbilities[h].Actions.Count - 1; k >= 0; k--)
                {
                    heroAbilities[h].Actions.RemoveAt(k);
                }
                heroAbilities[h].Actions.Clear();
            }
            // Confusion Ability Data Clearing of regular & special 
            for (var h = 0; h < confusionAbilities.Length; h++)
            {
                for (var k = confusionAbilities[h].Actions.Count - 1; k >= 0; k--)
                {
                    confusionAbilities[h].Actions.RemoveAt(k);
                }
                confusionAbilities[h].Actions.Clear();
            }

            //Other Components duration set up 
            for (var h = 0; h < heroAbilities.Length; h++)
            {
                heroAbilities[h].hasRandomTarget = false;
                heroAbilities[h].Instantiation.Delay = AttackDuration;
            }
            //Confusion Other Components duration set up 
            for (var h = 0; h < confusionAbilities.Length; h++)
            {
                confusionAbilities[h].hasRandomTarget = false;
                confusionAbilities[h].Instantiation.Delay = AttackDuration;
            }
            heroAbilities[0].DisplayName = heroName + " RegularAttack";
            heroAbilities[0].Description = heroAbilityAction[0].heroAbilityActionName;

            heroAbilities[1].DisplayName = heroName + " Defense";
            heroAbilities[1].Description = "Defend Hero From Villain";// heroAbilityAction[0].heroAbilitydescription;

            heroAbilities[2].DisplayName = heroName + "  " + specialPowerName + " SpecialAttack";
            heroAbilities[2].Description = equipmentDescription;

            confusionAbilities[0].DisplayName = heroName + " Confusion RegularAttack";
            confusionAbilities[0].Description = heroAbilityAction[0].heroAbilityActionName;

            confusionAbilities[1].DisplayName = heroName + "  " + specialPowerName + "Confusion SpecialAttack";
            confusionAbilities[1].Description = equipmentDescription;

            for (var i = 0; i < afflictions.Length; i++)
            {
                afflictions[i].DisplayName = afflictions[i].AfflictionStatus.ToString() + " Effect " + heroName;
            }
            //Data Regualar Actions Set Up
            for (var j = 0; j < heroAbilityAction.Length; j++)
            {
                var abilityAction = new AbilityAction();
                abilityAction.HitChance = heroAbilityAction[j].hitChance;
                abilityAction.Action = heroAbilityAction[j].actionType;
                abilityAction.PowerMode = heroAbilityAction[j].powerType;
                abilityAction.power1 = heroAbilityAction[j].power1;
                abilityAction.power2 = heroAbilityAction[j].power2;
                abilityAction.powerFormula = heroAbilityAction[j].powerFormula;

                heroAbilities[0].Actions.Add(abilityAction);
                heroAbilities[0].Actions[j].Duration = AttackDuration;

                confusionAbilities[0].Actions.Add(abilityAction);
                confusionAbilities[0].Actions[j].Duration = AttackDuration;

                SetUpActions(heroAbilityAction[j], j, heroAbilities[0], heroAbilities[0].Actions[j]);
                SetUpActions(heroAbilityAction[j], j, confusionAbilities[0], confusionAbilities[0].Actions[j]);
            }
            heroAbilities[1].Actions[0].Duration = AttackDuration; // defend Action Delay
                                                                   //Data Regualar Actions Set Up 
            for (var j = 0; j < special_HeroAbilityAction.Length; j++)
            {
                var abilityAction = new AbilityAction();
                abilityAction.HitChance = special_HeroAbilityAction[j].hitChance;
                abilityAction.Action = special_HeroAbilityAction[j].actionType;
                abilityAction.PowerMode = special_HeroAbilityAction[j].powerType;
                abilityAction.power1 = special_HeroAbilityAction[j].power1;
                abilityAction.power2 = special_HeroAbilityAction[j].power2;
                abilityAction.powerFormula = special_HeroAbilityAction[j].powerFormula;

                abilityAction.abilityActionTargetType = special_HeroAbilityAction[j].heroAbilityActionTargetType;


                heroAbilities[2].Actions.Add(abilityAction);
                heroAbilities[2].Actions[j].Duration = (AttackDuration) / 2;

                confusionAbilities[1].Actions.Add(abilityAction);
                confusionAbilities[1].Actions[j].Duration = (AttackDuration) / 2;

                SetUpActions(special_HeroAbilityAction[j], j, heroAbilities[2], heroAbilities[2].Actions[j]);
                SetUpAffliction(heroAbilities[2], afflictions, j, special_HeroAbilityAction[j].afflictionType);

                SetUpActions(special_HeroAbilityAction[j], j, confusionAbilities[1], confusionAbilities[1].Actions[j]);
                SetUpAffliction(confusionAbilities[1], afflictions, j, special_HeroAbilityAction[j].afflictionType);
            }
            SetUpConfusionAbility(confusionAbilities[0]);
            SetUpConfusionAbility(confusionAbilities[1]);
        }

        /// <summary>Sets up the confusion ability for a hero.</summary>
        /// <param name="heroAbilities">The abilities of the hero.</param>
        /// <remarks>
        /// If the ability type is Regular, sets the valid targets to All and the target mode to ChosenTarget.
        /// If the ability type is Special and the target type is AllActors, switches the valid targets between Opponents and Allies and sets the target mode to ChosenTarget.
        /// If the ability type is Special and the target type is not AllActors, sets the valid targets to All and the target mode to ChosenTarget.
        /// </remarks>
        private void SetUpConfusionAbility(AbilityData heroAbilities)
        {
            if (heroAbilities.abilityType == BattleInteractorData.AbilityType.Regular)
            {
                heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.All;     // regular ability confusion set up 
                heroAbilities.Actions[0].TargetMode = AbilityAction.TargetType.ChosenTarget; // regular ability confusion set up 
            }
            else if (heroAbilities.abilityType == BattleInteractorData.AbilityType.Special)
            {
                if (heroAbilities.TargetType == BattleInteractorData.TargetType.AllActors)
                {
                    if (heroAbilities.ValidTargets == BattleInteractorData.TargetGroupActors.Opponents)
                    {
                        heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                        heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Allies;
                    }
                    else if (heroAbilities.ValidTargets == BattleInteractorData.TargetGroupActors.Allies)
                    {
                        heroAbilities.TargetType = BattleInteractorData.TargetType.AllActors;
                        heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.Opponents;
                    }
                }
                else
                {
                    heroAbilities.ValidTargets = BattleInteractorData.TargetGroupActors.All;
                }
                heroAbilities.Actions[0].TargetMode = AbilityAction.TargetType.ChosenTarget; // regular ability confusion set up
            }
        }


        /// <summary>Sets up the actions for a hero's ability.</summary>
        /// <param name="heroAbilityAction">The hero's ability action.</param>
        /// <param name="j">The index of the action.</param>
        /// <param name="heroAbilities">The hero's abilities.</param>
        /// <param name="abilityAction">The ability action.</param>
        /// <remarks>
        /// This method sets up the target type, valid targets, target mode, and default action delay for a hero's ability action.
        /// </remarks>
        private void SetUpActions(HeroAbilityAction heroAbilityAction, int j, AbilityData heroAbilities, AbilityAction abilityAction)
        {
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

        /// <summary>Sets up an affliction for an ability.</summary>
        /// <param name="abilityData">The ability data.</param>
        /// <param name="afflictions">The array of affliction data.</param>
        /// <param name="actionNum">The action number.</param>
        /// <param name="afflictionType">The type of affliction to set up.</param>
        /// <remarks>
        /// If the affliction type is None, the function returns without setting up an affliction.
        /// If the affliction type is Confusion, the first affliction in the array is set up.
        /// If the affliction type is Tiredness, the third affliction in the array is set up.
        private void SetUpAffliction(AbilityData abilityData, AfflictionData[] afflictions, int actionNum, AfflictionData.AfflictionType afflictionType)
        {
            if (afflictionType == AfflictionData.AfflictionType.None)
            {
                return;
            }
            else if (afflictionType == AfflictionData.AfflictionType.Confusion)
            {
                abilityData.Actions[actionNum].Affliction = afflictions[0];
            }
            else if (afflictionType == AfflictionData.AfflictionType.Tiredness)
            {
                abilityData.Actions[actionNum].Affliction = afflictions[2];

            }
            else if (afflictionType == AfflictionData.AfflictionType.Slowness)
            {
                abilityData.Actions[actionNum].Affliction = afflictions[1];
            }
            else
            {
                abilityData.Actions[actionNum].Affliction = afflictions[0];

            }


            if (actionNum == 0)
            {
                abilityData.Actions[actionNum].useDefaultActionDelay = false;
            }
            else
            {
                abilityData.Actions[actionNum].useDefaultActionDelay = true;
                abilityData.Actions[actionNum].Duration = abilityData.Actions[actionNum].Duration * 1.5f;
            }
        }
    }
}
