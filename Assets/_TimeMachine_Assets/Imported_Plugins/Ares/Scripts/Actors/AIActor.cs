using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Ares
{
    [AddComponentMenu("IH/AI Actor", 1)]
    public class AIActor : Actor
    {

        private Examples.Villain villainActor; // #region IG_Hero Change
        public Examples.ThrowAttack throwAttack; //#region IG_Hero Change

        private bool isBossBattle;
        private bool tutorialBattle;

        private void Start()
        {
            villainActor = GetComponent<Examples.Villain>();//#region IG_Hero Change

            isBossBattle = PlayerPrefsConfiguration.isBossBattleEnabled();

            tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();
        }
        #region IG_Hero Change - > for villain special attack method modified
        /// <summary>Selects an action for an actor based on the given input.</summary>
        /// <param name="actionInput">The input for selecting an action.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is out of range.</exception>
        public virtual void SelectAction(ActionInput actionInput)
        {
            //Ares.VerboseLogger.Log("Selecting AI action");

            //Simplistically select a random valid ability or item to cast. If one does not
            //exist the turn will be skipped. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.
            //&& Random.Range(0, 5) > 3
            /* if (isBossBattle)
             {
                 if (villainActor.isboss)
                 {
                     if (Examples.GameManager.Instance.battleManager2D.CanSpawnBossMiniVillain())
                     {
                         Examples.GameManager.Instance.battleManager2D.LaunchBossMiniVillain();
                     }
                 }
             }
             else*/
            {
                if (actionInput.ValidAbilities.Length > 0)
                {
                    /*if (HasIG())
                    {
                        AfflictionData[] afflictions = villainActor.villainReference.villainAssets.villainSpecialAbilitiyAffliction;
                        actionInput.ValidAbilities[1].Data.Actions[0].Affliction = afflictions[Random.Range(0,afflictions.Length)];



                        actionInput.AbilitySelectCallback(actionInput.ValidAbilities[1]); 
                    }
                    else*/

                    //else
                    {

                        if (HasIG() == true)
                        {
                            if (tutorialBattle)
                            {
                                if (TutorialManager.VillainCanUseSpecialAttack == true)
                                {
                                    if (TutorialManager.tutorialInProgress)
                                    {
                                        TutorialManager.VillainCanUseSpecialAttack = false;
                                    }
                                    if (actionInput.ValidAbilities.Length >= 2)
                                    {
                                        throwAttack.actorAbility = actionInput.ValidAbilities[1].Data;
                                    }
                                    actionInput.AbilitySelectCallback(actionInput.ValidAbilities[1]);
                                }
                                else
                                {
                                    throwAttack.actorAbility = actionInput.ValidAbilities[0].Data;
                                    actionInput.AbilitySelectCallback(actionInput.ValidAbilities[0]);
                                }
                            }
                            else
                            {
                                if (actionInput.ValidAbilities.Length >= 2)
                                {
                                    throwAttack.actorAbility = actionInput.ValidAbilities[1].Data;
                                }
                                actionInput.AbilitySelectCallback(actionInput.ValidAbilities[1]);
                            }
                        }
                        else
                        {
                            throwAttack.actorAbility = actionInput.ValidAbilities[0].Data;
                            actionInput.AbilitySelectCallback(actionInput.ValidAbilities[0]);

                        }
                    }
                }
                else if (actionInput.ValidAbilities.Length > 0)
                {
                    actionInput.ItemSelectCallback(actionInput.ValidItems[Random.Range(0, actionInput.ValidItems.Length)]);
                }
                else
                {
                    print("skipping actor 1");
                    actionInput.SkipCallback();
                }
            }

        }
        #endregion IG_Hero Change
        /// <summary>Selects a target for the given ability and target input.</summary>
        /// <param name="ability">The ability being used.</param>
        /// <param name="targetInput">The target input for the ability.</param>
        /// <remarks>If a tutorial is in progress, the target selection may be predetermined based on the tutorial's progress.</remarks>
        public virtual void SelectTarget(Ability ability, TargetInputSingleActor targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI target for ability {0}", ability.Data.DisplayName));

            //Select a random valid target to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.
            // Debug.LogError(DisplayName + " AI   ,,,, boss launch mini villlains//////////////");
            /* if (isBossBattle && villainActor.isboss && Examples.GameManager.Instance.battleManager2D.CanSpawnBossMiniVillain())
             {
                 Debug.LogError(DisplayName+ "  ,,,, boss launch mini villlains//////////////");
                 Examples.GameManager.Instance.battleManager2D.LaunchBossMiniVillain();
                 targetInput.TargetSelectCallback(targetInput.ValidTargets[0]);
             }
             else*/
            {
                var target = 0;
                if (TutorialManager.tutorialInProgress)
                {
                    //				Debug.LogError("... villain Tutorial target");
                    target = TutorialManager.villainCanAttackRandomHero ? Random.Range(0, targetInput.ValidTargets.Length) : 1;

                    if (TutorialManager.hitPlasma)
                    {

                        if (TutorialManager.tutorialTargetSelectFlag == 0)
                        {
                            print(" in selecting toxy...");
                            target = 2;
                            TutorialManager.tutorialTargetSelectFlag = 1;
                        }
                        else if (TutorialManager.tutorialTargetSelectFlag == 1)

                        {
                            TutorialManager.tutorialTargetSelectFlag = 2;

                            print(" in selecting plasma...");
                            target = 2;
                        }

                    }
                    else if (TutorialManager.exitToxyFromBattle)
                    {
                        print(" in selecting TOXY   KKKKKKKKKKK ...");

                        target = 1;
                    }


                }
                else
                {
                    //	Debug.LogError("... villain random target");
                    target = Random.Range(0, targetInput.ValidTargets.Length);
                }
                targetInput.TargetSelectCallback(targetInput.ValidTargets[target]);
            }
        }

        public virtual void SelectTargets(Ability ability, TargetInputNumActors targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI targets for ability {0}", ability.Data.DisplayName));

            //Select random valid targets to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.

            List<int> availableTargetIndices = Enumerable.Range(0, targetInput.ValidTargets.Length).ToList();
            Actor[] chosenTargets = new Actor[Mathf.Min(targetInput.TargetsRequired, targetInput.ValidTargets.Length)];

            for (int i = 0; i < chosenTargets.Length; i++)
            {
                int chosenIndex = Random.Range(0, availableTargetIndices.Count);

                chosenTargets[i] = targetInput.ValidTargets[availableTargetIndices[chosenIndex]];
                availableTargetIndices.RemoveAt(chosenIndex);
            }

            targetInput.TargetSelectCallback(chosenTargets);
        }

        public virtual void SelectTargets(Ability ability, TargetInputGroup targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI target for ability {0}", ability.Data.DisplayName));

            //Select a random valid target to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.

            targetInput.TargetSelectCallback(targetInput.ValidTargets[Random.Range(0, targetInput.ValidTargets.Length)]);
        }

        public virtual void SelectTarget(Item item, TargetInputSingleActor targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI target for item {0}", item.Data.DisplayName));

            //Select a random valid target to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.

            targetInput.TargetSelectCallback(targetInput.ValidTargets[Random.Range(0, targetInput.ValidTargets.Length)]);
        }

        public virtual void SelectTargets(Item item, TargetInputNumActors targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI targets for item {0}", item.Data.DisplayName));

            //Select random valid targets to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.

            List<int> availableTargetIndices = Enumerable.Range(0, targetInput.ValidTargets.Length).ToList();
            Actor[] chosenTargets = new Actor[targetInput.TargetsRequired];

            for (int i = 0; i < targetInput.TargetsRequired; i++)
            {
                int chosenIndex = Random.Range(0, availableTargetIndices.Count);

                chosenTargets[i] = targetInput.ValidTargets[availableTargetIndices[chosenIndex]];
                availableTargetIndices.ToList().RemoveAt(chosenIndex);
            }

            targetInput.TargetSelectCallback(chosenTargets);
        }

        public virtual void SelectTargets(Item item, TargetInputGroup targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("Selecting AI target for item {0}", item.Data.DisplayName));

            //Select a random valid target to cast the ability on. You will likely want to override or
            //otherwise extend this method to create some more intelligent decision-making.

            targetInput.TargetSelectCallback(targetInput.ValidTargets[Random.Range(0, targetInput.ValidTargets.Length)]);
        }
    }
}
