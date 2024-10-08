using Ares;
using Ares.Examples;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Handles gestures for a game object.</summary>
public class GesturesHandler : MonoBehaviour
{
    public TwoFingerGestureInfo twoFingerGesture;
    public enum TwoFingerGestureInfo
    {
        Forward, Backward, None
    }
    public float specialAttackGestureDistance = 14;

    public int distanceBetweenArrows = 3;

    public bool twoFingerGestureDetected = false;
    [SerializeField]
    private GameObject abilityButtonParent;
    [SerializeField]
    private float healerTime = 1.25f;
    [SerializeField]
    private float gestureRecognizeDistance = 2;
    public Gestures gestures;
    [SerializeField]
    private AbilityButtonAnimations abilityButtonAnimations;
    public ActorComponentHolder actorComponentHolder;
    public ActorComponentHolder targetActorComponentHolder;

    public Transform targetPosition;

    private GestureState gestureState;
    private bool abilityStarted;


    public Gestures.GestureType gestureType;
    // private float time = 0;


    public Gestures.GesturesReference gestureReference;

    public SpriteRenderer colliderSprite;
    public int touchID = -1;

    public bool abilityButtonTriggered;

    public bool gestureEncounterFlag;
    public float gestureEncounterTimer;
    private Vector2 touchPosition = Vector2.zero;
    private Vector2 spriteCenter = Vector2.zero;

    private float distanceBetweenSpriteColliderAndTouch = 0;
    private int fingerTouchCount = 0;

    private GestureTriggerInfo[] gestureTriggerInfos = new GestureTriggerInfo[2];



    /// <summary>Stores information about a gesture trigger.</summary>
    /// <remarks>
    /// This struct contains the ID of the finger that triggered the gesture and a flag indicating whether the finger has triggered the gesture.
    /// </remarks>  
    private struct GestureTriggerInfo
    {
        public int fingerTouchID;
        public bool fingerTriggeredFlag;
    }

    /// <summary>Represents the state of a gesture.</summary>   
    public enum GestureState
    {
        Initialized, Dragging, GestureInvokeHealAbility, InvokeGesturesButton, Released, StopGestureDetection
    }

    /// <summary>Initializes the gesture.</summary>
    /// <param name="colliderSprite">The sprite renderer of the collider.</param>
    /// <remarks>
    /// This method resets all gesture-related variables to their default values.
    /// </remarks>
    public void InitializeGesture(SpriteRenderer colliderSprite)
    {
        twoFingerGesture = TwoFingerGestureInfo.None;
        gestureType = Gestures.GestureType.None;

        this.colliderSprite = colliderSprite;
        actorComponentHolder.gestureControlData.hasIgSpecialAttack = actorComponentHolder.actor.HasIG();
        //todo HandleActorCollider(false, true);

        abilityButtonTriggered = false;

        gestureTriggerInfos[0].fingerTouchID = -1;
        gestureTriggerInfos[0].fingerTriggeredFlag = false;

        gestureTriggerInfos[1].fingerTouchID = -1;
        gestureTriggerInfos[1].fingerTriggeredFlag = false;

        abilityStarted = false;
        twoFingerGestureDetected = false;

        touchPosition = Vector2.zero;
        spriteCenter = Vector2.zero;

        distanceBetweenSpriteColliderAndTouch = 0;

        gestureEncounterTimer = 0f;
        fingerTouchCount = 0;

        gestureEncounterFlag = true;
        /*
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                touchPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(i).position);

                spriteCenter = colliderSprite.bounds.center;
                distanceBetweenSpriteColliderAndTouch = Vector2.Distance(touchPosition, spriteCenter);

                //Debug.Log(distanceBetweenSpriteColliderAndTouch + " distance");

                if (distanceBetweenSpriteColliderAndTouch <= 10)
                {
                    touchID = Input.GetTouch(Input.touchCount - 1).fingerId;

                    fingerTouchCount++;
                    if (fingerTouchCount == 2)
                    {
                        break;
                    }

                    // Touch is over the sprite
                }
            }
        }

        Debug.Log(fingerTouchCount + " count " + actorComponentHolder.gestureControlData.hasIgSpecialAttack);

        if (fingerTouchCount == 2 && actorComponentHolder.gestureControlData.hasIgSpecialAttack)
        {
            twoFingerGestureDetected = true;
            Debug.Log("TWo Finger Coount Encountered ");
            gestureState = GesturesHandler.GestureState.Initialized;

        }
        else if (fingerTouchCount == 1)
        {
            gestureState = GesturesHandler.GestureState.Initialized;
        }
        else
        {
            touchID = -1;
        }*/
    }

    /// <summary>Checks if buttons should be enabled based on the number of finger touches and the duration of the gesture.</summary>
    /// <remarks>
    /// If there is only one finger touch and the duration of the gesture is less than 0.5 seconds, the ability button is triggered and the gesture radio buttons are enabled.
    /// </remarks>
    public void CheckForEnablingButtons()
    {
        // Debug.Log(" mouse up " + gestureEncounterTimer);
        if (fingerTouchCount == 1)
        {
            if (gestureEncounterTimer < 0.5f)
            {
                abilityButtonTriggered = true;
                gestureEncounterTimer = 0;
                touchID = -1;
                gestureEncounterFlag = false;
                EnableGestureRadioButtons();
            }
            gestureEncounterTimer = 0;
        }
    }

    /// <summary>Updates the state of the gesture detection system.</summary>
    /// <remarks>
    /// This method is called every frame to update the state of the gesture detection system.
    /// It checks if a gesture has been encountered and if so, it checks if the gesture has been triggered.
    /// If the gesture has been triggered, it sets the gesture state to initialized.
    /// If the gesture state is not set to stop gesture detection, it checks if a touch is detected and
    /// if so, it checks the phase of the touch and performs the appropriate action.
    /// </remarks>
    private void Update()
    {
        if (gestureEncounterFlag)
        {
            gestureEncounterTimer += Time.deltaTime;

            // Debug.Log(gestureEncounterTimer + " tiemr ");

            if (gestureEncounterTimer < 0.2f)
            {
                if (Input.touchCount > 0)
                {
                    for (int i = 0; i < Input.touchCount; i++)
                    {
                        // ReSharper disable once PossibleNullReferenceException
                        // ReSharper disable once Unity.PerformanceCriticalCodeCameraMain
                        touchPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(i).position);

                        spriteCenter = colliderSprite.bounds.center;
                        distanceBetweenSpriteColliderAndTouch = Vector2.Distance(touchPosition, spriteCenter);

                        //Debug.Log(distanceBetweenSpriteColliderAndTouch + " distance");

                        if (distanceBetweenSpriteColliderAndTouch <= 10)
                        {
                            touchID = Input.GetTouch(i).fingerId;

                            //  Debug.Log(i + "  Touch id " + touchID);

                            for (int t = 0; t < gestureTriggerInfos.Length; t++)
                            {
                                if (gestureTriggerInfos[t].fingerTriggeredFlag == false)
                                {
                                    var sameFingerTouch = false;
                                    for (int m = 0; m < gestureTriggerInfos.Length; m++)
                                    {
                                        //   Debug.Log(gestureTriggerInfos[m].fingerTouchID + "  indx " + m + " match ids  " + touchID);

                                        if (gestureTriggerInfos[m].fingerTouchID == touchID)
                                        {
                                            sameFingerTouch = true;
                                            break;
                                        }
                                    }
                                    // Debug.Log(sameFingerTouch + "  same finger touch ");
                                    if (sameFingerTouch == false)
                                    {
                                        //  if (gestureTriggerInfos[t].fingerTouchID != touchID)
                                        {

                                            gestureTriggerInfos[t].fingerTriggeredFlag = true;
                                            gestureTriggerInfos[t].fingerTouchID = touchID;

                                            //  Debug.Log("finger counter increase " + gestureTriggerInfos[t].fingerTouchID);


                                            fingerTouchCount++;


                                            if (fingerTouchCount == 2)
                                            {
                                                gestureEncounterFlag = false;
                                                break;
                                            }

                                        }
                                    }
                                }
                            }

                        }

                    }
                }

            }
            else
            {
                gestureEncounterFlag = false;
            }

        }
        else
        {
            //            Debug.Log(fingerTouchCount + " finger touch count ");

            if (fingerTouchCount > 0 && abilityButtonTriggered == false)
            {
                if (fingerTouchCount == 2)
                {
                    twoFingerGestureDetected = true;
                    gestureState = GesturesHandler.GestureState.Initialized;

                }
                else if (fingerTouchCount == 1)
                {
                    gestureState = GesturesHandler.GestureState.Initialized;
                }
                else
                {
                    touchID = -1;
                }

                fingerTouchCount = 0;
            }
            if (gestureState != GestureState.StopGestureDetection)
            {
                if (touchID >= 0)
                {
                    for (int i = 0; i < Input.touchCount; i++)
                    {
                        // Debug.Log(touchID + " saved  tounch Update mactching " + Input.GetTouch(i).fingerId);
                        if (touchID == Input.GetTouch(i).fingerId)
                        {
                            if (Input.GetTouch(i).phase == TouchPhase.Stationary && gestureState == GestureState.Initialized)
                            {
                                if (gestureEncounterTimer <= healerTime && gestureReference == null)
                                {
                                    gestureEncounterTimer += Time.deltaTime;
                                }
                                if (actorComponentHolder.heroCharacterData.characterClass == CharacterClass.Healer
                                    && twoFingerGestureDetected == false) // stop heal gesture detection if twogesturestarted
                                {
                                    if (gestureEncounterTimer >= healerTime)
                                    {
                                        EnableHealGesture();
                                    }
                                }
                            }

                            if (Input.GetTouch(i).phase == TouchPhase.Moved)
                            {
                                if (twoFingerGestureDetected)
                                {
                                    ManageTwoFingerGesture(i);
                                }
                                else
                                {
                                    DragOneFingerGesture(i);
                                }
                            }
                            else if (Input.GetTouch(i).phase == TouchPhase.Ended)
                            {
                                touchID = -1;
                                GestureRealesed();
                            }
                            break;
                        }
                    }
                }
            }
        }
    }

    /// <summary>Enables the heal gesture if the tutorial allows it.</summary>
    /// <remarks>
    /// If the tutorial doesn't allow the use of the heal gesture, this method does nothing.
    /// Otherwise, it sets the gesture state to GestureInvokeHealAbility and the gesture type to Heal.
    /// It also enables the gesture reference and handles the actor collider.
    /// Finally, it starts the regular attack ability.
    /// </remarks>
    private void EnableHealGesture()
    {
        if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.heal) == false)
        {
            return;
        }
        gestureEncounterTimer = 0;
        gestureState = GestureState.GestureInvokeHealAbility;
        gestureType = Gestures.GestureType.Heal;

        gestureReference = gestures.EnableGesture(gestureType, actorComponentHolder.transform);

        HandleActorCollider(true, false);

        StartAbility(Gestures.GestureType.regularAttack);
        //  Debug.LogError(" Heal Ability  Enabled ");
    }

    /// <summary>Enables gesture radio buttons if the gesture tutorial for the combat button is available.</summary>
    /// <remarks>
    /// If the tutorial is not available, the method returns without doing anything.
    /// The method also resets the gesture encounter timer, sets the gesture state to stop gesture detection,
    /// enables the ability buttons, and disables the actor collider.
    /// </remarks>
    private void EnableGestureRadioButtons()
    {
        if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.CombatButton) == false)
        {
            return;
        }


        gestureEncounterTimer = 0;
        gestureState = GestureState.StopGestureDetection;
        abilityButtonAnimations.EnableAbilityButtons(actorComponentHolder.abilityButtonPosition);
        HandleActorCollider(false, false);
        //  Debug.LogError(" Radio Ability Buttons Enabled ");
    }

    /// <summary>Manages a two-finger gesture.</summary>
    /// <param name="touchIndex">The index of the touch.</param>
    /// <remarks>
    /// This method is responsible for handling the two-finger gesture. It determines the direction of the gesture and performs the appropriate action based on the direction. If the direction is forward and the actor has the ability to perform a special attack, it enables the special attack gesture. If the direction is backward and the actor has the ability to perform an energy shield, it enables the energy shield gesture. If the actor doesn't have the ability to perform the gesture or the gesture is not allowed in the tutorial, the method returns without performing any action.
    /// </remarks>
    public void ManageTwoFingerGesture(int touchIndex)
    {
        if (twoFingerGesture == TwoFingerGestureInfo.None)
        {
            var touch = Input.GetTouch(touchIndex);
            Vector3 endPos = Camera.main.ScreenToWorldPoint(touch.position);

            var spriteCenter = colliderSprite.bounds;

            // Debug.Log(endPos.x + "  cmp  " + (spriteCenter.center.x - spriteCenter.extents.x));

            if (endPos.x < (spriteCenter.center.x - spriteCenter.extents.x))
            {
                twoFingerGesture = TwoFingerGestureInfo.Backward;
                //  Debug.LogError("Left side of sprite");
            }
            else if (endPos.x > (spriteCenter.center.x + spriteCenter.extents.x))
            {
                twoFingerGesture = TwoFingerGestureInfo.Forward;
                // Debug.LogError("Right side of sprite");
            }
        }
        else
        {
            if (twoFingerGesture == TwoFingerGestureInfo.Forward && actorComponentHolder.gestureControlData.hasIgSpecialAttack)
            {
                // Debug.Log("SPecial attack Gesture ");

                if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.specialAttack) == false)
                {
                    return;
                }


                if (gestureReference == null)
                {
                    gestureReference = gestures.EnableSpecialAttackGesture(Gestures.GestureType.SpecialAttack, actorComponentHolder.transform, actorComponentHolder.gestureControlData.specialAttackTargetsCount, !actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains);
                    gestureType = Gestures.GestureType.SpecialAttack;


                    if (abilityStarted == false && actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains == false)
                    {
                        StartAbility(Gestures.GestureType.SpecialAttack);
                    }
                }
                abilityButtonParent.SetActive(false);
                gestureState = GesturesHandler.GestureState.Dragging;

                var touch = Input.GetTouch(touchIndex);
                Vector3 endPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                endPos.z = targetPosition.position.z;

                if (gestureReference != null)
                {
                    if (endPos.x < (colliderSprite.bounds.center.x - colliderSprite.bounds.extents.x))
                    {
                        // Debug.LogError("Discard Special Attack Gesture");
                        CancelAbility();
                        return;
                    }
                    for (int i = 0; i < actorComponentHolder.gestureControlData.specialAttackTargetsCount; i++)
                    {
                        var lineRend = gestureReference.twoFingerGestureLineRenderer[i];
                        var gesture = gestureReference.twoFingerGesture[i];

                        if (lineRend) // for  special attack
                        {
                            //if (i == 1)
                            //{
                            //    endPos.y = endPos.y - distanceBetweenArrows;
                            //}
                            //else if (i == 2)
                            //{
                            //    endPos.y = endPos.y + (distanceBetweenArrows * 2);
                            //}
                            if (actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains)
                            {
                                endPos.y = lineRend.GetPosition(1).y;
                            }
                            lineRend.SetPosition(1, endPos);
                            gesture.transform.position = lineRend.GetPosition(1);
                        }
                    }
                }
                if (actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains || actorComponentHolder.gestureControlData.isActorConfused)
                {
                    var distance = Vector2.Distance(actorComponentHolder.transform.position, endPos);
                    // Debug.LogError(gestureType + "  " + distance + "   " + actorComponentHolder.gestureControlData.confusedActorTargetsEvent.GetPersistentEventCount());

                    if (distance > 20)
                    {
                        HandleActorCollider(false, false);

                        ResetGestures(false);

                        actorComponentHolder.gestureControlData.specialAttackAbilityEvent.Invoke();
                    }
                }
            }
            else if (twoFingerGesture == TwoFingerGestureInfo.Backward && actorComponentHolder.gestureControlData.hasIgSpecialAttack)
            {
                if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.shield) == false)
                {
                    return;
                }
                // Debug.Log("Energy Shiled Ability  Gesture ");

                if (gestureReference == null)
                {
                    gestureReference = gestures.EnableEnergyShieldGesture(Gestures.GestureType.Shield, actorComponentHolder.transform);
                    gestureType = Gestures.GestureType.Shield;
                    HandleActorCollider(false, false);
                }
                abilityButtonParent.SetActive(false);
                gestureState = GesturesHandler.GestureState.Dragging;

                var touch = Input.GetTouch(touchIndex);
                Vector3 endPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                endPos.z = targetPosition.position.z;

                if (gestureReference != null)
                {
                    if (endPos.x > (colliderSprite.bounds.center.x + colliderSprite.bounds.extents.x))
                    {
                        //  Debug.LogError("Discard Shield Gesture");
                        CancelAbility();
                        return;
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        var lineRend = gestureReference.twoFingerGestureLineRenderer[i];
                        var gesture = gestureReference.twoFingerGesture[i];

                        if (lineRend) // for special attack
                        {
                            endPos.y = lineRend.GetPosition(0).y;

                            //if (i == 0)
                            //{
                            //    endPos.y = endPos.y - distanceBetweenArrows;
                            //}
                            //else if (i == 1)
                            //{
                            //    endPos.y = endPos.y + (distanceBetweenArrows);
                            //}
                            lineRend.SetPosition(1, endPos);
                            gesture.transform.position = lineRend.GetPosition(1);
                        }
                    }
                }
            }
        }
    }

    /// <summary>Handles a one-finger drag gesture.</summary>
    /// <param name="touchIndex">The index of the touch event.</param>
    /// <remarks>
    /// If the tutorial is in progress and the gesture is allowed, the gesture is enabled and the ability is started.
    /// If the tutorial is not in progress, the gesture is enabled and the ability is started.
    /// If the hero is a healer and the ability has not started, the heal gesture is enabled if the touch position is to the right of the hero's collider.
    /// If the distance between the actor and the end position of the gesture is greater than the gesture recognize distance, the gesture is enabled and the ability is started.
    /// If the gesture type is not Def
    public void DragOneFingerGesture(int touchIndex)
    {
        if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.attack) == false)
        {
            return;
        }
        if (actorComponentHolder.heroCharacterData.characterClass== CharacterClass.Healer && abilityStarted == false)
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(touchIndex).position);

            if (touchPosition.x > (colliderSprite.bounds.center.x + colliderSprite.bounds.extents.x))
            {
                EnableHealGesture();
            }
        }



        var touch = Input.GetTouch(touchIndex);
        Vector3 endPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
        endPos.z = targetPosition.position.z;

        if (gestureReference != null)
        {
            if (gestureReference.gestureLineRenderer) // for attack defend special attack
            {
                gestureReference.gestureLineRenderer.SetPosition(1, endPos);
                gestureReference.gesture.transform.position = gestureReference.gestureLineRenderer.GetPosition(1);

                float angle1 = calculateAngle(actorComponentHolder.transform.position, gestureReference.gestureLineRenderer.GetPosition(1));
                Quaternion ArrowRotation1 = Quaternion.Euler(0, 0, angle1);
                gestureReference.gesture.transform.rotation = ArrowRotation1;
            }
            else // for healer
            {
                gestureReference.gesture.transform.position = endPos;


            }
        }
        gestureState = GesturesHandler.GestureState.Dragging;


        var distance = Vector2.Distance(actorComponentHolder.transform.position, endPos);

        if (distance > gestureRecognizeDistance)
        {
            if (TutorialManager.tutorialInProgress)
            {
                if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.attack))
                {
                    if (gestureReference == null)
                    {
                        gestureReference = gestures.EnableGesture(Gestures.GestureType.regularAttack, actorComponentHolder.transform);

                        if (abilityStarted == false && actorComponentHolder.heroCharacterData.characterClass != CharacterClass.Healer)
                        {
                            gestureType = Gestures.GestureType.regularAttack;

                            StartAbility(Gestures.GestureType.regularAttack);
                        }
                    }
                }
            }
            else
            {
                if (gestureReference == null)
                {
                    gestureReference = gestures.EnableGesture(Gestures.GestureType.regularAttack, actorComponentHolder.transform);

                    if (abilityStarted == false && actorComponentHolder.heroCharacterData.characterClass != CharacterClass.Healer)
                    {
                        gestureType = Gestures.GestureType.regularAttack;

                        StartAbility(Gestures.GestureType.regularAttack);
                    }
                }
            }
            // Debug.LogError(gestureType+"  "+ distance+"   "+ actorComponentHolder.gestureControlData.confusedActorTargetsEvent.GetPersistentEventCount());
            if (gestureType != Gestures.GestureType.Defend)
            {
                if (distance > 30)
                {
                    if (actorComponentHolder.gestureControlData.isActorConfused)
                    {
                        HandleActorCollider(false, false);

                        ResetGestures(false);

                        actorComponentHolder.gestureControlData.confusedActorTargetsEvent.Invoke();

                    }
                }
            }
            abilityButtonParent.SetActive(false);
        }
    }

    /// <summary>Handles the release of a gesture.</summary>
    /// <remarks>
    /// If a target actor component holder is present, invokes the selected target event and resets the gestures.
    /// If the gesture type is defend, invokes the defend ability event and resets the gestures.
    /// If the gesture type is shield, invokes the shield ability event and resets the gestures.
    /// Otherwise, cancels the ability.
    /// If a tutorial is in progress, handles the gesture ability discard.
    /// </remarks>
    public void GestureRealesed()
    {
        if (targetActorComponentHolder) // check for if target selected through gesture
        {
            targetActorComponentHolder.gestureControlData.selectedTargetEvent.Invoke();
            HandleActorCollider(false, false);
            ResetGestures(false);

        }
        else if (gestureType == Gestures.GestureType.Defend) // check for defend gesture 
        {
            HandleActorCollider(false, false);
            actorComponentHolder.gestureControlData.defendAbilityEvent.Invoke();
            ResetGestures(false);


        }
        else if (gestureType == Gestures.GestureType.Shield) // check for defend gesture 
        {
            HandleActorCollider(false, false);
            actorComponentHolder.gestureControlData.shieldAbilityEvent.Invoke();
            ResetGestures(false);


        }
        else
        {
            CancelAbility();
        }
        if (TutorialManager.tutorialInProgress)
        {
            TutorialManager.HandleGestureAbilityDiscard();
        }
    }

    /// <summary>Resets all gestures and ability buttons.</summary>
    /// <param name="enableAbilityButtons">Whether to enable ability buttons.</param>
    /// <remarks>
    /// This method resets all gestures and ability buttons. It sets the two-finger gesture to None, sets the state of the gesture detection to StopGestureDetection, and sets the player input type to Button. It also turns off all gestures, sets the actor confusion flag to false, and resets the gesture encounter timer and ability button trigger.
    /// </remarks>
    public void ResetGestures(bool enableAbilityButtons)
    {

        twoFingerGesture = TwoFingerGestureInfo.None;
        abilityButtonParent.SetActive(enableAbilityButtons);
        gestureReference = null;
        gestureState = GestureState.StopGestureDetection;
        actorComponentHolder.playerInputType = ActorComponentHolder.InputType.Button;

        gestures.SetOffGestures();

        actorComponentHolder.gestureControlData.isActorConfused = false;
        gestureEncounterTimer = 0;
        abilityButtonTriggered = false;
        //  Debug.Log("RESET ");


    }

    /// <summary>Starts an ability based on the given gesture type.</summary>
    /// <param name="gestureType">The type of gesture that triggered the ability.</param>
    /// <remarks>
    /// Sets the player input type to gesture and invokes the appropriate ability event based on the gesture type.
    /// </remarks>
    private void StartAbility(Gestures.GestureType gestureType)
    {
        abilityStarted = true;
        actorComponentHolder.playerInputType = ActorComponentHolder.InputType.Gesture;

        if (gestureType == Gestures.GestureType.regularAttack)
        {
            actorComponentHolder.gestureControlData.regularAttackAbilityEvent.Invoke();
        }
        else if (gestureType == Gestures.GestureType.SpecialAttack)
        {
            actorComponentHolder.gestureControlData.specialAttackAbilityEvent.Invoke();
        }


        // Debug.LogError("Ability Triggered");

    }

    /// <summary>Cancels the current ability.</summary>
    /// <remarks>
    /// This method resets all gestures, handles the actor collider, and cancels the ability if it was started.
    /// It also removes the highlight from all target actors, clears the list of target actors, and invokes the ability cancelled event.
    /// </remarks>
    public void CancelAbility()
    {
        ResetGestures(true);

        HandleActorCollider(true, true);
        if (abilityStarted)
        {
            abilityStarted = false;
            foreach (var actor in actorComponentHolder.gestureControlData.targetActors)
            {
                //GameManager.Instance.actorHighlighter.GestureHighlight(actor, actor.highlighterApplied);
            }
            actorComponentHolder.gestureControlData.targetActors = new List<Actor>();

            actorComponentHolder.gestureControlData.abilityCancelledEvent.Invoke();


            //   Debug.Log("Cancel Ability");

        }

    }

    /// <summary>Enables or disables the colliders for selecting targets and defending actors.</summary>
    /// <param name="enableTargetSelectCollider">True to enable the collider for selecting targets, false to disable it.</param>
    /// <param name="enableDefendCollider">True to enable the collider for defending actors, false to disable it.</param>
    public void HandleActorCollider(bool enableTargetSelectCollider, bool enableDefendCollider)
    {
        foreach (var collider in actorComponentHolder.actorsGestureColliders)
        {
            if (collider.actorColliderType == ActorsGestureCollider.ActorColliderType.SelectTarget)
            {
                collider.collider.enabled = enableTargetSelectCollider;
            }
            else if (collider.actorColliderType == ActorsGestureCollider.ActorColliderType.Defend)
            {
                collider.collider.enabled = enableDefendCollider;
            }
        }
    }

    /// <summary>Calculates the angle between two points.</summary>
    /// <param name="startPoint">The starting point.</param>
    /// <param name="endPoint">The ending point.</param>
    /// <returns>The angle between the two points, in degrees.</returns>
    private float calculateAngle(Vector2 startPoint, Vector2 endPoint)
    {
        float deltaY = endPoint.y - startPoint.y;
        float deltaX = endPoint.x - startPoint.x;

        float angleInDegrees = Mathf.Atan2(deltaY, deltaX) * 180 / 3.14159f;

        return angleInDegrees;
    }
}
