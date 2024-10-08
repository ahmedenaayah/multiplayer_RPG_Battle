using UnityEngine.Events;
using System.Collections.Generic;

// Class that holds data related to gesture control
public class GestureControlData
{
    // Events for different abilities
    public UnityEvent regularAttackAbilityEvent;
    public UnityEvent specialAttackAbilityEvent;
    public UnityEvent defendAbilityEvent;
    public UnityEvent itemAbilityEvent;
    public UnityEvent swapAbilityEvent;

    public UnityEvent shieldAbilityEvent;

    // Event for ability cancellation
    public UnityEvent abilityCancelledEvent;

    // Event for selecting a target
    public UnityEvent selectedTargetEvent;

    // Event for confused actor targets
    public UnityEvent confusedActorTargetsEvent;

    // Flag indicating if the actor is confused
    public bool isActorConfused;

    // List of target actors
    public List<Ares.Actor> targetActors = new List<Ares.Actor>();

    // Flags for special attack configuration
    public bool hasIgSpecialAttack;
    public int specialAttackTargetsCount = 3;
    public bool hasAbilityToAttackAllVillains = false;

    // Constructor
    public GestureControlData()
    {
        // Initialize flags and events
        isActorConfused = false;

        abilityCancelledEvent = new UnityEvent();

        selectedTargetEvent = new UnityEvent();
        shieldAbilityEvent = new UnityEvent();
        regularAttackAbilityEvent = new UnityEvent();
        specialAttackAbilityEvent = new UnityEvent();
        defendAbilityEvent = new UnityEvent();
        itemAbilityEvent = new UnityEvent();
        swapAbilityEvent = new UnityEvent();

        confusedActorTargetsEvent = new UnityEvent();
    }
}
