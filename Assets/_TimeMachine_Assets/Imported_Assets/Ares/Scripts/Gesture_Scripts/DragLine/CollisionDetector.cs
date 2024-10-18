using System.Collections.Generic;
using Ares.Examples;
using UnityEngine;

/// <summary>Class responsible for detecting collisions between game objects.</summary>
public class CollisionDetector : MonoBehaviour
{
    public Gestures gestures;
    public GesturesHandler gesturesHandler;

    public ActorComponentHolder targetActorComponentHolder;

    private Gestures.GestureType switchedGestureAttackToDefend;

    public bool enableCollision = true;

    public List<ActorComponentHolder> selectedActors = new List<ActorComponentHolder>();

    /// <summary>Handles the collision of a collider with a trigger collider.</summary>
    /// <param name="target">The collider that collided with the trigger collider.</param>
    /// <remarks>
    /// This method is called when a collider enters the trigger collider. If collision is disabled, the method returns.
    /// If the collided object has an ActorsGestureCollider component, the method checks if it is of type SelectTarget or Defend.
    /// If it is of type SelectTarget, the method sets the targetActorComponentHolder to the collided object's actorComponentHolder,
    /// switches the gesture type from attack to defend, highlights the selected actors, and sets the targetActorComponentHolder to the
    /// gesturesHandler's targetActorComponentHolder. If it is

    private void OnTriggerEnter2D(Collider2D target)
    {
        if (enableCollision == false)
        {
            return;
        }
        var actorGestureCollider = target.GetComponent<ActorsGestureCollider>();
        if (actorGestureCollider)
        {
            if (actorGestureCollider.actorColliderType == ActorsGestureCollider.ActorColliderType.SelectTarget)
            {
                targetActorComponentHolder = actorGestureCollider.actorComponentHolder;

                if (targetActorComponentHolder)
                {
                    if (targetActorComponentHolder.isThisActorValidForActiveTurnActorAbility)
                    {
                        switchedGestureAttackToDefend = gesturesHandler.gestureType;
                        gesturesHandler.gestureType = switchedGestureAttackToDefend;

                        var asset = gestures.gestureAsset[gesturesHandler.gestureType];
                        if (asset != null)
                        {
                            for (var i = 0; i < selectedActors.Count; i++)
                            {
                                //GameManager.Instance.actorHighlighter.GestureHighlight(selectedActors[i].myActor, asset.activeTargetsHighLight);
                                selectedActors[i] = null;
                            }
                            selectedActors.RemoveAll(s => s == null);

                            selectedActors.Add(targetActorComponentHolder);
                            //GameManager.Instance.actorHighlighter.GestureHighlight(targetActorComponentHolder.myActor, asset.selectTargetsHighLight);

                            var lineRenderer = asset.gestureLineRenderer;
                            if (lineRenderer)
                            {
                                var colorGesture = asset.gestureEndColor;
                                lineRenderer.startColor = colorGesture;
                                lineRenderer.endColor = colorGesture;
                            }
                        }
                        gesturesHandler.targetActorComponentHolder = targetActorComponentHolder;
                    }
                }
            }
            else if (actorGestureCollider.actorColliderType == ActorsGestureCollider.ActorColliderType.Defend)
            {
                if (TutorialManager.CanUseTutorialGesture(TutorialManager.GestureTutorial.defend) == false)
                {
                    return;
                }
                gesturesHandler.gestureType = Gestures.GestureType.Defend;
                var lineRenderer = gestures.gesture[gesturesHandler.gestureType].gestureLineRenderer;
                if (lineRenderer)
                {
                    var colorGesture = gestures.gestureAsset[gesturesHandler.gestureType].gestureEndColor;
                    lineRenderer.startColor = colorGesture;
                    lineRenderer.endColor = colorGesture;
                }

            }
        }
    }

    /// <summary>Called when a collider exits the trigger.</summary>
    /// <param name="target">The collider that exited the trigger.</param>
    /// <remarks>
    /// If enableCollision is false, this method does nothing.
    /// If the collider is an ActorsGestureCollider, it checks the actorColliderType.
    /// If the actorColliderType is SelectTarget, it removes the targetActorComponentHolder from the selectedActors list,
    /// resets the gesture highlight, and sets the targetActorComponentHolder to null.
    /// If the actorColliderType is Defend, it resets the gesture line renderer and switches the gesture type to defend.
    /// </remarks>
    private void OnTriggerExit2D(Collider2D target)
    {
        if (enableCollision == false)
        {
            return;
        }
        var actorGestureCollider = target.GetComponent<ActorsGestureCollider>();

        if (actorGestureCollider)
        {
            var actorComponentHolder = actorGestureCollider.actorComponentHolder;

            if (actorGestureCollider.actorColliderType == ActorsGestureCollider.ActorColliderType.SelectTarget)
            {
                if (targetActorComponentHolder == actorComponentHolder)
                {
                    if (targetActorComponentHolder.isThisActorValidForActiveTurnActorAbility)
                    {
                        var asset = gestures.gestureAsset[gesturesHandler.gestureType];
                        if (asset != null)
                        {
                            //GameManager.Instance.actorHighlighter.GestureHighlight(targetActorComponentHolder.myActor, asset.activeTargetsHighLight);

                            selectedActors.Remove(targetActorComponentHolder);


                            var lineRenderer = asset.gestureLineRenderer;
                            if (lineRenderer)
                            {
                                var colorGesture = asset.gestureInitialColor;
                                lineRenderer.startColor = colorGesture;
                                lineRenderer.endColor = colorGesture;
                            }
                        }
                        gesturesHandler.targetActorComponentHolder = null;

                    }
                }
            }
            else if (actorGestureCollider.actorColliderType == ActorsGestureCollider.ActorColliderType.Defend)
            {
                var lineRenderer = gestures.gesture[gesturesHandler.gestureType].gestureLineRenderer;
                if (lineRenderer)
                {
                    var colorGesture = gestures.gestureAsset[gesturesHandler.gestureType].gestureInitialColor;
                    lineRenderer.startColor = colorGesture;
                    lineRenderer.endColor = colorGesture;
                }
                gesturesHandler.gestureType = switchedGestureAttackToDefend;

            }
        }
    }
}
