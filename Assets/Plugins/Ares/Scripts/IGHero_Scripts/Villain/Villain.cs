using UnityEngine;
using System.Collections;
using static Ares.Examples.Hero;
using Ares.ActorComponents;
using System.Collections.Generic;
using System.Linq;

namespace Ares.Examples
{

    /// <summary>Represents a villain in the game.</summary>
    public partial class Villain : MonoBehaviour
    {
        public Transform statusEffectParent;
        public Transform launchPosition;
        public BattlePosition battlePosition;

        public enum BattlePosition { None, Up, Down }

        public float upPositionValue = 6f;
        public float downPositionValue = -6f;
        [Space]

        public Vector2 villainScale = new Vector2(1.2f, 1.2f);
        // public bool useSpriteSheetAnimation = false;
        [Space]
        [SerializeField] public float AttackDuration = .5f;
        [SerializeField] public GameObject attackThrowPrefab;
        [Space]
        [SerializeField] public GameObject regularTargetHitEffectPrefab;
        [SerializeField] public GameObject specialTargetHitEffectPrefab;
        [Space]
        [SerializeField] public GameObject entryEffect;
        [SerializeField] public GameObject exitEffect; 
        [Space]
        [SerializeField] public Sprite villainProfileIcon;
        [Space]
        [SerializeField] public GameObject confusion_Status;
        [SerializeField] public GameObject tiredness_Status;
        [SerializeField] public GameObject slowness_Status;
        [Space]

        public int villainId;
        [Space]
        public string villainName;
        public GameObject villainPrefab;
        [Space]
        public string villainDescription;
        public string annotation;
        public string roleInImmuneSystem;
        public VillainClass villainClass;
        public VillainType villainType;
        public ActorTypeMap.ActorType actorType;

        public int baseHP;
        public int maxHP;
        public int baseMP;
        public int maxMP;
        public int baseAttackStrength;
        public int baseDefendStrength;
        public int[] minionsSpawnChance;
        public int currentMinionSpawnIndex = 0;
        public string villainLevel;
        public string villainXp;
        public int speed;
        public VillainAbilityAction[] regularVillainAbilityActions;
        public VillainAbilityAction[] specialVillainAbilityActions;
        public int itemDropId;
        public float itemDropChance;
        public int randomItemDropIds;
        public int parentIndex;
        public int villainActorIndex;
        public Animator villainAnimator;
        public GameObject targetHitEffect;
        public bool isVillainAvailable;
        public ActorComponentHolder actorComponentHolder;

        private bool tutorialBattle;
        public Actor actor;

        public bool minion;
        public bool isboss;


        public enum VillainClass
        {
            Bacteria, Virus, Algae, Parasites, Fungi, None
        }


        /// <summary>Represents the type of a villain.</summary>
        /// <remarks>
        /// Villains can be either standard or boss.
        /// </remarks>

        public enum VillainType
        {
            Standard, Boss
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
            Debug.Log("updated minion chance  " + currentMinionSpawnIndex);
        }


        /// <summary>Initializes the villain object.</summary>
        /// <remarks>
        /// This method instantiates the villain prefab, sets its scale and position based on the battle position,
        /// sets the launch position if specified, and initializes the villain's animator.
        /// </remarks>
        private void Awake()
        {
            currentMinionSpawnIndex = 0;
            //var rnd = Random.Range(0, 100);
            //if (rnd < 55)
            //{
            //    actorType = ActorTypeMap.ActorType.Fungi;
            //}
            //else if (rnd > 80)
            //{
            //    actorType = ActorTypeMap.ActorType.Bacteria;
            //}
            //else
            //{
            //    actorType = ActorTypeMap.ActorType.Virus;

            //}

            // SetActorType();
            tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();

            villainAnimator = GetComponent<Animator>();

            // if (useSpriteSheetAnimation)
            {
                var prefab = Instantiate(villainPrefab, transform);

                if (villainType == VillainType.Standard)
                {
                    prefab.transform.localScale = villainScale;
                }

                if (battlePosition == BattlePosition.Up)
                {
                    prefab.transform.localPosition = new Vector2(0, upPositionValue);

                }
                if (battlePosition == BattlePosition.Down)
                {
                    prefab.transform.localPosition = new Vector2(0, downPositionValue);

                }
                villainAnimator = prefab.GetComponent<Animator>();

                 


            }
            villainAnimator.SetFloat("speed", 1);

            confusion_Status.SetActive(false);
            tiredness_Status.SetActive(false);
            slowness_Status.SetActive(false);
        }
        //public void SetActorSpriteRenderers()
        //{
        //    var throwAttackScript = GetComponentInChildren<ThrowAttack>();

        //    foreach (var sprite in throwAttackScript.GetComponentsInChildren<SpriteRenderer>())
        //    {
        //        actorSpriteRenderers.Add(sprite);
        //    }
        //}


        /// <summary>Sets the actor type based on a string value.</summary>
        /// <param name="csvActorTypeString">The string value representing the actor type.</param>
        /// <remarks>The actor type is set to one of the values in the ActorTypeMap.ActorType enumeration based on the input string value.</remarks>
        public void SetActorType(string csvActorTypeString)
        {
            if (csvActorTypeString == "Healer")
            {
                actorType = ActorTypeMap.ActorType.Healer;
            }
            else if (csvActorTypeString == "Mage")
            {
                actorType = ActorTypeMap.ActorType.Mage;
            }
            else if (csvActorTypeString == "Warrior")
            {
                actorType = ActorTypeMap.ActorType.Warrior;
            }
          
        }

        /// <summary>Starts the component.</summary>
        /// <remarks>
        /// This method initializes the component by setting up event listeners for the actor's afflictions and HP changes.
        /// It also sets up the actor's animation and throw attack, and launches an effect.
        /// </remarks>
        private void Start()
        {
            actor = GetComponent<Actor>();
 
            if (tutorialBattle == false)
            {
                actor.OnAfflictionObtain.AddListener(a => { RemoveStatusEffect(a); SetStatusEffect(a); });

                actor.OnAfflictionEnd.AddListener(a => { RemoveStatusEffect(a); });
                actor.OnAfflictionCure.AddListener(a => { RemoveStatusEffect(a); });
            }
            actor.OnHPDeplete.AddListener(() => RemoveStatusEffect(null));

            actor.OnHPChange.AddListener(newHP =>
            {

                if (newHP < actor.HP)
                {

                }
                else if (actor.HP == 0)
                {
                }
                else
                {
                    LaunchHealingEffect();
                }
            });
            actor.GetComponent<ActorAnimation>().SetAnimator(villainAnimator);
            actor.throwAttack = villainAnimator.gameObject.GetComponent<ThrowAttack>();
             GetComponent<AIActor>().throwAttack = actor.throwAttack;
            StartCoroutine(LaunchEffect());
        }

        /// <summary>Launches an effect and plays a sound.</summary>
        /// <remarks>
        /// If the object is a minion, a specific sound effect is played.
        /// An entry effect is instantiated at the object's position and destroyed after 1 second.
        /// </remarks>
        /// <returns>An IEnumerator that waits for 0.3 seconds.</returns>
        private IEnumerator LaunchEffect()
        {
            if (minion)
            {
                // minion entry sound to play
                //AudioManager.Instance.PlaySfx(AudioClipId.LOTUS_FLUTE_Whistle_Up_01_mono_OneShot, 0f);
            }
            var effect = Instantiate(entryEffect.gameObject);
            effect.transform.position = transform.position;
            Destroy(effect, 1);
            yield return new WaitForSeconds(0.3f);
            //if (useSpriteSheetAnimation == false)
            // villainSpriteComponent.enabled = true;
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





        /// <summary>Removes the status effect from the actor.</summary>
        /// <remarks>
        /// This method removes the status effect from the actor and restores their original abilities and stats.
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

                //var parentScale = actorComponentHolder.transform.localScale;
                //parentScale.x *= -1;
                //actorComponentHolder.transform.localScale = parentScale;
                villainAnimator.SetBool("isConfused", true);

                actor.Abilities[0].Data = actorComponentHolder.abilites[0];
    //            actor.Abilities[1].Data = actorComponentHolder.abilites[1];
            }
            else if (actor.afflictionType == AfflictionData.AfflictionType.Slowness)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);

                actor.Stats["speed"].baseValue = 100;
                villainAnimator.SetFloat("speed", 1);
            }
            else if (actor.afflictionType == AfflictionData.AfflictionType.Tiredness)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);

                villainAnimator.SetBool("isConfused", true);

                if (actor.HP > 0)
                {
                    actor.actorInTirednessState = false;
                }
            }




            if (actor.afflictionType == AfflictionData.AfflictionType.Random)
            {
                int i = Random.Range(1, 3);
                if (i == 1)
                {
                    confusion_Status.SetActive(true);
                    tiredness_Status.SetActive(false);
                    slowness_Status.SetActive(false);
                    villainAnimator.SetBool("isConfused", true);

                    //var parentScale = actorComponentHolder.transform.localScale;
                    //parentScale.x *= -1;
                    //actorComponentHolder.transform.localScale = parentScale;

                    actor.afflictionType = AfflictionData.AfflictionType.Confusion;
                }
                else if (i == 2)

                {
                    actor.actorInTirednessState = true;

                    confusion_Status.SetActive(false);
                    tiredness_Status.SetActive(true);
                    slowness_Status.SetActive(false);
                    actor.afflictionType = AfflictionData.AfflictionType.Tiredness;

                    villainAnimator.SetBool("isTired", true);
                }
                else if (i == 3)

                {
                    confusion_Status.SetActive(false);
                    tiredness_Status.SetActive(false);
                    slowness_Status.SetActive(true);
                    actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                    SpeedManager.Instance.ApplySlownessStatusEffect(actor);
                    villainAnimator.SetFloat("speed", .5f);
                }
            }
            actor.afflictionType = AfflictionData.AfflictionType.None;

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
        /// <param name="affliction">The affliction to apply.</param>
        /// <remarks>
        /// This method plays a sound effect and sets the appropriate status effect on the actor based on the type of affliction.
        /// If the affliction is confusion, the actor's abilities are set to the confusion abilities.
        /// If the affliction is tiredness, the actor enters the tiredness state and the villain animator is triggered to play the "Tired" animation.
        /// If the affliction is slowness, the actor's speed is reduced and the villain animator's speed is set to 0.5.
        /// </remarks>
        private void SetStatusEffect(Affliction affliction)
        {
            //foreach (var a in actor.Afflictions)
            //{               
            //    print(a.Data.DisplayName + " curr..... afflictions on " + actor.DisplayName);
            //}


            //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Deep_Tone_Bubbling_Zaps_Subtle_stereo_OneShot, 0f);

            if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Confusion)
            {
                confusion_Status.SetActive(true);
                tiredness_Status.SetActive(false);
                slowness_Status.SetActive(false);

                villainAnimator.SetBool("isConfused",true);

                //var parentScale = actorComponentHolder.transform.localScale;
                //parentScale.x *= -1;
                //actorComponentHolder.transform.localScale = parentScale;

                actor.afflictionType = AfflictionData.AfflictionType.Confusion;

              
            }
            else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Tiredness)
            {
                actor.actorInTirednessState = true;

                confusion_Status.SetActive(false);
                tiredness_Status.SetActive(true);
                slowness_Status.SetActive(false);
                actor.afflictionType = AfflictionData.AfflictionType.Tiredness;
                villainAnimator.SetBool("isTired", true);


            }
            else if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Slowness)
            {
                confusion_Status.SetActive(false);
                tiredness_Status.SetActive(false);
                slowness_Status.SetActive(true);
                actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                SpeedManager.Instance.ApplySlownessStatusEffect(actor);
                villainAnimator.SetFloat("speed", .5f);

            }

            if (affliction.Data.AfflictionStatus == AfflictionData.AfflictionType.Random)
            {
                int i = Random.Range(1, 3);
                if (i == 1)
                {
                    confusion_Status.SetActive(true);
                    tiredness_Status.SetActive(false);
                    slowness_Status.SetActive(false);
                    villainAnimator.SetBool("isConfused", true);

                    //var parentScale = actorComponentHolder.transform.localScale;
                    //parentScale.x *= -1;
                    //actorComponentHolder.transform.localScale = parentScale;

                    actor.afflictionType = AfflictionData.AfflictionType.Confusion;
                }
                else if (i == 2)

                {
                    actor.actorInTirednessState = true;

                    confusion_Status.SetActive(false);
                    tiredness_Status.SetActive(true);
                    slowness_Status.SetActive(false);
                    actor.afflictionType = AfflictionData.AfflictionType.Tiredness;

                    villainAnimator.SetBool("isTired", true);
                }
                else if (i == 3)

                {
                    confusion_Status.SetActive(false);
                    tiredness_Status.SetActive(false);
                    slowness_Status.SetActive(true);
                    actor.afflictionType = AfflictionData.AfflictionType.Slowness;
                    SpeedManager.Instance.ApplySlownessStatusEffect(actor);
                    villainAnimator.SetFloat("speed", .5f);
                }
            }
        }



        /// <summary>Sets the type of the villain.</summary>
        /// <param name="value">The string representation of the villain type.</param>
        /// <remarks>The value must be either "STANDARD" or "BOSS".</remarks>
        public void SetVillainType(string value)
        {
            if (value == "STANDARD")
            {
                villainType = VillainType.Standard;
            }
            else if (value == "BOSS")
            {
                villainType = VillainType.Boss;
            }
        }


        /// <summary>Sets the abilities and afflictions of a villain.</summary>
        /// <param name="vilainAbilities">The villain's abilities.</param>
        /// <param name="confusionAbilities">The villain's confusion abilities.</param>
        /// <param name="afflictions">The villain's afflictions.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is out of range.</exception>
        public void SetVillainAbility(AbilityData[] vilainAbilities, AbilityData[] confusionAbilities, AfflictionData[] afflictions)
        {
            var villainRegularAbilityAction = regularVillainAbilityActions;
            var villainSpecialAbilityAction = specialVillainAbilityActions;

            // Ability Data Clearing of regular & special 
            for (var h = 0; h < vilainAbilities.Length; h++)
            {
                for (var k = vilainAbilities[h].Actions.Count - 1; k >= 0; k--)
                {
                    vilainAbilities[h].Actions.RemoveAt(k);
                }
                vilainAbilities[h].Actions.Clear();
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
            for (var h = 0; h < vilainAbilities.Length; h++)
            {
                vilainAbilities[h].Instantiation.Delay = AttackDuration;
            }
            //Confusion Other Components duration set up 
            for (var h = 0; h < confusionAbilities.Length; h++)
            {
                confusionAbilities[h].hasRandomTarget = false;
                confusionAbilities[h].Instantiation.Delay = AttackDuration;
            }

            vilainAbilities[0].DisplayName = villainName + " RegularAttack";
            vilainAbilities[0].Description = regularVillainAbilityActions[0].villainAbilityActionName;

            vilainAbilities[1].DisplayName = villainName + "  " + specialVillainAbilityActions[0].villainAbilityActionName + " SpecialAttack";
            vilainAbilities[1].Description = specialVillainAbilityActions[0].villainAbilityActionName;

            confusionAbilities[0].DisplayName = villainName + " Confusion RegularAttack";
            confusionAbilities[0].Description = regularVillainAbilityActions[0].villainAbilityActionName;

            confusionAbilities[1].DisplayName = villainName + "  " + "Confusion SpecialAttack";
            confusionAbilities[1].Description = specialVillainAbilityActions[0].villainAbilityActionName;

            for (var i = 0; i < afflictions.Length; i++)
            {
                afflictions[i].DisplayName = afflictions[i].AfflictionStatus.ToString() + " Effect " + villainName;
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

                vilainAbilities[0].Actions.Add(abilityAction);
                vilainAbilities[0].Actions[j].Duration = AttackDuration;

                confusionAbilities[0].Actions.Add(abilityAction);
                confusionAbilities[0].Actions[j].Duration = AttackDuration;

                SetUpVillainActions(villainRegularAbilityAction[j], j, vilainAbilities[0], vilainAbilities[0].Actions[j]);
                SetUpVillainActions(villainRegularAbilityAction[j], j, confusionAbilities[0], confusionAbilities[0].Actions[j]);

            }
            //Data special Actions Set Up
            for (var j = 0; j < villainSpecialAbilityAction.Length; j++)
            {
                var abilityAction = new AbilityAction();
                abilityAction.HitChance = villainSpecialAbilityAction[j].hitChance;
                abilityAction.Action = villainSpecialAbilityAction[j].actionType;
                abilityAction.PowerMode = villainSpecialAbilityAction[j].powerType;
                abilityAction.power1 = villainSpecialAbilityAction[j].power1;
                abilityAction.power2 = villainSpecialAbilityAction[j].power2;
                abilityAction.powerFormula = villainSpecialAbilityAction[j].powerFormula;

                vilainAbilities[1].Actions.Add(abilityAction);
                vilainAbilities[1].Actions[j].Duration = AttackDuration;

                confusionAbilities[1].Actions.Add(abilityAction);
                confusionAbilities[1].Actions[j].Duration = (AttackDuration) / 2;


                //if (j > 0)
                //{
                //    vilainAbilities[1].Actions[j].IsChildEffect = true;
                //}

                SetUpVillainActions(villainSpecialAbilityAction[j], j, vilainAbilities[1], vilainAbilities[1].Actions[j]);

                if (PlayerPrefsConfiguration.isTutorialEnabled())
                {
                    villainSpecialAbilityAction[j].afflictionType = AfflictionData.AfflictionType.Confusion;

                }
                SetUpAffliction(vilainAbilities[1], afflictions, j, villainSpecialAbilityAction[j].afflictionType);

                SetUpVillainActions(villainSpecialAbilityAction[j], j, confusionAbilities[1], confusionAbilities[1].Actions[j]);
                SetUpAffliction(confusionAbilities[1], afflictions, j, villainSpecialAbilityAction[j].afflictionType);
            }
            SetUpConfusionAbility(confusionAbilities[0]);
            SetUpConfusionAbility(confusionAbilities[1]);
        }


        /// <summary>Sets up the confusion ability for a hero.</summary>
        /// <param name="heroAbilities">The abilities of the hero.</param>
        /// <remarks>
        /// If the ability type is Regular, sets the valid targets to All and the target mode to ChosenTarget.
        /// If the ability type is Special, sets the valid targets to All and the target mode to ChosenTarget, 
        /// unless the target type is AllActors, in which case it swaps the valid targets between Opponents and Allies.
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


        /// <summary>Sets up an affliction for an ability.</summary>
        /// <param name="abilityData">The ability data.</param>
        /// <param name="afflictions">The array of affliction data.</param>
        /// <param name="actionNum">The action number.</param>
        /// <param name="afflictionType">The type of affliction to set up.</param>
        /// <remarks>
        /// If the affliction type is None, the method returns without setting up an affliction.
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


        /// <summary>Sets up the actions for a villain's ability.</summary>
        /// <param name="villainAbilityAction">The villain's ability action.</param>
        /// <param name="j">The index of the action.</param>
        /// <param name="villainAbility">The villain's ability.</param>
        /// <param name="abilityAction">The ability action.</param>
        /// <remarks>
        /// This method sets up the target type, valid targets, target mode, and action delay for a villain's ability action.
        /// </remarks>
        private void SetUpVillainActions(VillainAbilityAction villainAbilityAction, int j, AbilityData villainAbility, AbilityAction abilityAction)
        {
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
