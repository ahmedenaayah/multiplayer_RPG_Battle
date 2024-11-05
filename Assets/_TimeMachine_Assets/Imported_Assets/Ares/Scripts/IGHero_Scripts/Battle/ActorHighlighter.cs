using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares;
using Ares.Examples;
/// <summary>
/// Apply actors Highlighter Effect such as attack , target , defend
/// </summary>
[CreateAssetMenu(fileName = "ActorHighlighter", menuName = "IGHero/ActorHighlighter")]
public class ActorHighlighter : ScriptableObject
{
    [SerializeField] private Color currentActorOutlineColor;
    [SerializeField] private Color targetActorOutlineColor;

  /*  #region Serialized Fields
    [Header("Hero")]
    [SerializeField] private HighlightColor heroAttackHighlightColor;
    [SerializeField] private Material defendHighlighter;
    [SerializeField] private Material heroDistortionHighlight;
    [SerializeField] private Material heroAttackHighlightBlue;
    [SerializeField] private Material heroAttackHighlightWhite;

    [Space]
    [Header("Villain")]
    [SerializeField] private HighlightColor villainAttackHighlightColor;
    [SerializeField] private Material villainDistortionHighlight;
    [SerializeField] private Material villainAttackHighlightBlue;
    [SerializeField] private Material villainAttackHighlightWhite;

    [SerializeField] private Material target_ActorsHighLight_Material;
    [Space]
    [SerializeField] private Material ActorDefaultMaterial;
    private enum HighlightColor { Blue, White, Distortion };*/
    private List<Actor> targetActorRef = new List<Actor>();
    private Actor attackActorRef;
  
    public enum HighlightType { Attack, Target, Defend, Default };


    /// <summary>
    /// Managin all the highliting function when the actors are attacked, defend or target
    /// </summary>
    /// <param name="actor"></param>
    /// <param name="highlight"></param>
    public void ActorHighlight(Actor actor, HighlightType highlight)
    {
        actor.actorComponentHolder.characterOutline.OutlineWidth = 2;

        if (highlight == HighlightType.Attack)
        {
            if (attackActorRef)
            {
                ActorHighlight(attackActorRef, HighlightType.Default);
            }
            if (targetActorRef != null)
            {
                for (var i = 0; i < targetActorRef.Count; i++)
                {
                    if (targetActorRef[i])
                    {
                        ActorHighlight(targetActorRef[i], HighlightType.Default);
                    }
                }
            }

            targetActorRef = null;

            if (actor.actorComponentHolder.characterOutline)
            {
                actor.actorComponentHolder.characterOutline.enabled = true;
                actor.actorComponentHolder.characterOutline.OutlineColor = currentActorOutlineColor;
            }

            attackActorRef = actor;
            actor.actorTurn = true;
        }
        else if (highlight == HighlightType.Target)
        {
            //if (actor.defendActive)
            //{
            //    return;
            //}
            if (targetActorRef == null)
            {
                targetActorRef = new List<Actor>();
            }
            targetActorRef.Add(actor);

            if (actor.actorComponentHolder.characterOutline)
            {
                actor.actorComponentHolder.characterOutline.enabled = true;
                actor.actorComponentHolder.characterOutline.OutlineColor = targetActorOutlineColor;
            }
            actor.hasMaterial = true;
            
        }
        else if (highlight == HighlightType.Defend)
        {
            // heroActor.spriteComponent.material = defendHighlighter;
        }
        else if (highlight == HighlightType.Default)
        {
            if (actor.actorComponentHolder.hero)
            {
                //if (actor.defendActive)
                //{
                //    return;
                //}
                if (actor.actorComponentHolder.characterOutline)
                {
                    if (actor.actorComponentHolder.ShouldKeepOutlineEnabled)
                    {
                        actor.actorComponentHolder.characterOutline.OutlineWidth = 0 ;

                    }
                    else
                    {
                        actor.actorComponentHolder.characterOutline.enabled = false;
                    }
                }


            }
            else
            {
                if (actor.actorComponentHolder.characterOutline)
                {
                    if (actor.actorComponentHolder.ShouldKeepOutlineEnabled)
                    {
                        actor.actorComponentHolder.characterOutline.OutlineColor = Color.white;

                    }
                    else
                    {
                        actor.actorComponentHolder.characterOutline.enabled = false;
                    }
                }
            }
            actor.hasMaterial = false;
            actor.actorTurn = false;
        }
    }
}
