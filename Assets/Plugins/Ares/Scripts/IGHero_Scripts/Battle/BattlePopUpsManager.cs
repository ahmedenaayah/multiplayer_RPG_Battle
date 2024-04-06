using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares;
using Ares.Examples;
using System;
using System.Reflection;
/// <summary>Manages the display of battle pop-up messages.</summary>
/// <remarks>This class is a MonoBehaviour and should be attached to a GameObject in the scene.</remarks>
public class BattlePopUpsManager : MonoBehaviour
{
    [SerializeField] private BattlePopUpsData battlePopUpsData;
    public BattlePopUpsData BattlePopUpsDataReference => battlePopUpsData;

    public int currentPopUpCountInBattle;
    public int currentPopUpCountInRound;


    public List<int> currentRoundActorsId;
    public List<int> currentRoundPopUpsActorIds;


    public List<int> actorsShownPopup;



    private Dictionary<int, BattlePopUpsData.PopUpType> heroPopUpsMap = new Dictionary<int, BattlePopUpsData.PopUpType>();
    private Dictionary<int, BattlePopUpsData.PopUpType> villainPopUpsMap = new Dictionary<int, BattlePopUpsData.PopUpType>();

    private Dictionary<ActorTypeMap.ActorType, BattlePopUpsData.VillainTypeVsAnyHero> villainTypeVsAnyHeroPopUpsMap = new Dictionary<ActorTypeMap.ActorType, BattlePopUpsData.VillainTypeVsAnyHero>();


    /// <summary>Initializes the battle pop-up maps and counters.</summary>
    /// <remarks>
    /// The heroPopUpsMap and villainPopUpsMap are initialized with default values.
    /// The villainTypeVsAnyHeroPopUpsMap is initialized with data from the battlePopUpsData.
    /// The currentPopUpCountInBattle and currentPopUpCountInRound counters are set to 0.
    /// </remarks>
    private void Start()
    {
        //for (int i = 0; i < battlePopUpsData.IndividualVillainVsAnyHeroesData.Length; i++)
        //{
        //    battlePopUpsData.IndividualVillainVsAnyHeroesData[i].SetReferences();
        //}
        //for (int i = 0; i < battlePopUpsData.VillainTypeVsAnyHeroData.Length; i++)
        //{
        //    battlePopUpsData.VillainTypeVsAnyHeroData[i].SetReferences();
        //}
        //for (int i = 0; i < battlePopUpsData.IndividualHeroVsAnyVillainsData.Length; i++)
        //{
        //    battlePopUpsData.IndividualHeroVsAnyVillainsData[i].SetReferences();
        //}

        //heroPopUpsMap.Add(0, BattlePopUpsData.PopUpType.IndividualHeroVsAnyVillain);

        //villainPopUpsMap.Add(0, BattlePopUpsData.PopUpType.VillainTypeVsAnyHero);
        //villainPopUpsMap.Add(1, BattlePopUpsData.PopUpType.IndividualVillainVsAnyHero);

        //foreach (var villainTypeData in battlePopUpsData.VillainTypeVsAnyHeroData)
        //{
        //    villainTypeVsAnyHeroPopUpsMap.Add(villainTypeData.ActorType, villainTypeData);

        //}

        currentPopUpCountInBattle = 0;
        currentPopUpCountInRound = 0;


    }
    public void RemoveAt<T>(ref T[] arr, int index)
    {
        for (int a = index; a < arr.Length - 1; a++)
        {
            // moving elements downwards, to fill the gap at [index]
            arr[a] = arr[a + 1];
        }
        // finally, let's decrement Array's size by one
        Array.Resize(ref arr, arr.Length - 1);
    }

    /// <summary>Links the references of the battle object to the current object.</summary>
    /// <param name="battle">The Battle object to link references to.</param>
    /// <remarks>
    /// If the tutorial is not enabled, this method subscribes to the OnNewRoundStartPopUpConfig and OnNewTurnStartPopUpConfig events of the Battle object.
    /// </remarks>
    public void LinkReferences(Battle battle)
    {
        if (PlayerPrefsConfiguration.isTutorialEnabled() == false)
        {
          //  battle.OnNewRoundStartPopUpConfig.AddListener(NewRoundStarts);
          //  battle.OnNewTurnStartPopUpConfig.AddListener(NewTursStarts);
        }
    }
    /// <summary>Starts a new round of the game.</summary>
    /// <param name="actors">The list of actors in the game.</param>
    /// <remarks>
    /// This method selects a random subset of actors from the given list to show pop-ups for in the current round.
    /// If all actors have already had a pop-up shown in the current round, the method repeats the process with all actors.
    /// </remarks>
    private void NewRoundStarts(List<Actor> actors)
    {
        //        print("new round trigger pop up ");
        if (PopUpAvailable(true) == true)
        {
            currentRoundActorsId = new List<int>();
            currentRoundPopUpsActorIds = new List<int>();

            currentPopUpCountInRound = 0;


            var isAlreadyActorSelected = false;
            var randomActorId = 0;
            foreach (var actor in actors)
            {
                if (actor.popUpShown == false && actor.actorInTirednessState == false)
                {
                    currentRoundActorsId.Add(actor.ActorID);
                }
                else
                {
                    //                 print(actor.DisplayName + "  popp shown ");

                }
            }
            if (currentRoundActorsId.Count == 0)
            {
                //    print("all actors pop up shown again repeating ");

                foreach (var actor in actors)
                {
                    if (actor.actorInTirednessState == false)
                    {
                        actor.popUpShown = false;
                        currentRoundActorsId.Add(actor.ActorID);
                    }
                }
            }
            for (int i = 0; i < battlePopUpsData.MaxPopUpsPerRound; i++)
            {
                do
                {
                    isAlreadyActorSelected = false;
                    randomActorId = currentRoundActorsId[UnityEngine.Random.Range(0, currentRoundActorsId.Count)];

                    foreach (var assignedActorId in currentRoundPopUpsActorIds)
                    {
                        if (randomActorId == assignedActorId)
                        {
                            isAlreadyActorSelected = true;
                            break;
                        }
                    }
                } while (isAlreadyActorSelected);
                currentRoundPopUpsActorIds.Add(randomActorId);
            }
        }
    }
    /// <summary>Starts a new turn for the given actors, with the given current actor.</summary>
    /// <param name="actors">The list of actors.</param>
    /// <param name="currentActor">The current actor.</param>
    /// <remarks>This method checks if the current actor has a pop-up, and if so, selects a random pop-up based on the actor's type and the type of pop-up. The selected pop-up is then displayed.</remarks>
    private void NewTursStarts(List<Actor> actors, Actor currentActor)
    {
        if (currentActor.actorInTirednessState)
        {
            //            print("sleeping ......");
            return;
        }

        //   print("''''' new TURN   //// trigger pop up " + currentActor.DisplayName);

        if (ActorHasPopUp(currentActor) == true)
        {
            //   print("pop shwoing for the current actor " + currentActor);

            var popUpType = BattlePopUpsData.PopUpType.None;
            var randomPopUp = "";
            var actorIndex = 0;// currentActor.ActorID - 1;

            if (currentActor.actorComponentHolder.hero)
            {
                popUpType = heroPopUpsMap[UnityEngine.Random.Range(0, heroPopUpsMap.Count)];
            }
            else
            {
                popUpType = villainPopUpsMap[UnityEngine.Random.Range(0, villainPopUpsMap.Count)];

            }

            switch (popUpType)
            {
                case BattlePopUpsData.PopUpType.IndividualVillainVsAnyHero:
                    {
                        actorIndex = currentActor.ActorID - 1;
                        var popUpsArr = battlePopUpsData.IndividualVillainVsAnyHeroesData[actorIndex].ActorPopUps;
                        var index = UnityEngine.Random.Range(0, popUpsArr.Length);
                        randomPopUp = popUpsArr[index];// + "\nPopUpType:Individual Villain Vs Any Hero" + "\n" + battlePopUpsData.IndividualVillainVsAnyHeroesData[actorIndex].ActorName;

                        RemoveAt(ref battlePopUpsData.IndividualVillainVsAnyHeroesData[actorIndex].ActorPopUps, index);
                    }
                    break;
               /* case BattlePopUpsData.PopUpType.VillainTypeVsAnyHero:
                    {
                        var villainTypePopData = villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType];

                        var popUpCategory = UnityEngine.Random.Range(0, 4);
                        string[] popUps = null;

                        if (popUpCategory == 0)
                        {
                            popUps = villainTypePopData.ActorTypePopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 1;

                            }

                        }
                        if (popUpCategory == 1)
                        {
                            popUps = villainTypePopData.ActorTypeSpecificPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 2;

                            }

                        }
                        if (popUpCategory == 2)
                        {
                            popUps = villainTypePopData.ActorTypeInformationPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 3;

                            }

                        }
                        if (popUpCategory == 3)
                        {
                            popUps = villainTypePopData.GameplayInformationPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUps = villainTypePopData.ActorTypeSpecificPopUps;
                                popUpCategory = 4;

                            }
                        }

                        var index = UnityEngine.Random.Range(0, popUps.Length);
                        randomPopUp = popUps[index];// + "\nPopUpType:Villain Type Vs Any Hero " + "\n " + villainTypePopData.ActorType;
                        if (popUpCategory == 0)
                        {
                            RemoveAt(ref villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType].ActorTypePopUps, index);
                        }
                        else if (popUpCategory == 1)
                        {
                            RemoveAt(ref villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType].ActorTypeSpecificPopUps, index);
                        }
                        else if (popUpCategory == 2)
                        {
                            RemoveAt(ref villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType].ActorTypeInformationPopUps, index);
                        }
                        else if (popUpCategory == 3)
                        {
                            RemoveAt(ref villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType].GameplayInformationPopUps, index);
                        }
                        else if (popUpCategory == 4)
                        {
                            RemoveAt(ref villainTypeVsAnyHeroPopUpsMap[currentActor.villain.actorType].ActorTypeSpecificPopUps, index);
                        }
                    }*/
                    break;
                case BattlePopUpsData.PopUpType.IndividualHeroVsAnyVillain:
                    {
                        actorIndex = currentActor.ActorID - 1;

                        var popUpData = battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex];

                        var popUpCategory = UnityEngine.Random.Range(0, 5);
                        string[] popUps = null;

                        if (popUpCategory == 0)
                        {
                            popUps = popUpData.ActorCellSpecificPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 1;

                            }

                        }
                        if (popUpCategory == 1)
                        {
                            popUps = popUpData.ActorSpecificPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 2;

                            }

                        }
                        if (popUpCategory == 2)
                        {
                            popUps = popUpData.ActorTypeInformationPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 3;

                            }

                        }
                        if (popUpCategory == 3)
                        {
                            popUps = popUpData.ActorTypeSpecificInformationPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUpCategory = 4;

                            }

                        }
                        if (popUpCategory == 4)
                        {
                            popUps = popUpData.GameplayInformationPopUps;

                            if (popUps.Length <= 0)
                            {
                                popUps = popUpData.ActorCellSpecificPopUps;
                                popUpCategory = 5;
                            }
                        }

                        var index = UnityEngine.Random.Range(0, popUps.Length);
                        randomPopUp = popUps[index];/// + "\nPopUpType:Individual Hero Vs Any Villain " + "\n " + popUpData.ActorName;

                        if (popUpCategory == 0)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].ActorCellSpecificPopUps, index);
                        }
                        else if (popUpCategory == 1)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].ActorSpecificPopUps, index);
                        }
                        else if (popUpCategory == 2)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].ActorTypeInformationPopUps, index);
                        }
                        else if (popUpCategory == 3)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].ActorTypeSpecificInformationPopUps, index);
                        }
                        else if (popUpCategory == 4)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].GameplayInformationPopUps, index);
                        }
                        else if (popUpCategory == 5)
                        {
                            RemoveAt(ref battlePopUpsData.IndividualHeroVsAnyVillainsData[actorIndex].ActorCellSpecificPopUps, index);
                        }
                    }
                    break;
            }

            if (randomPopUp.Length > 0)
            {
                // launchPopUp

                currentActor.actorComponentHolder.ShowActorPopUp(randomPopUp);

            }
        }
    }
    /// <summary>Determines if an actor has a pop-up available.</summary>
    /// <param name="currentActor">The actor to check for a pop-up.</param>
    /// <returns>True if the actor has a pop-up available, false otherwise.</returns>
    private bool ActorHasPopUp(Actor currentActor)
    {
        // print(currentActor.actorInTirednessState+" ..  actorInTirednessState");
        if (PopUpAvailable(false) == false)
        {
            return false;
        }

        foreach (var assignedActor in currentRoundPopUpsActorIds)
        {
            if (currentActor.ActorID == assignedActor)
            {
                currentRoundPopUpsActorIds.Remove(assignedActor);
                currentPopUpCountInRound++;
                currentPopUpCountInBattle++;
                return true;
            }
        }
        return false;

    }

    /// <summary>Determines if a pop-up is available for display.</summary>
    /// <param name="forBattle">A boolean indicating whether the pop-up is for a battle.</param>
    /// <returns>A boolean indicating whether a pop-up is available for display.</returns>
    private bool PopUpAvailable(bool forBattle)
    {
        if (forBattle)
        {
            if (currentPopUpCountInBattle >= battlePopUpsData.MaxPopUpsPerBattle)
            {
                return false;
            }
            return true;
        }
        else
        {
            if (currentPopUpCountInRound >= battlePopUpsData.MaxPopUpsPerRound)
            {
                return false;
            }
        }
        return true;
    }

}
