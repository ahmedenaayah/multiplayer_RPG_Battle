using UnityEngine;
using Ares.Examples;

public class ActorsGestureCollider : MonoBehaviour
{
    public ActorComponentHolder actorComponentHolder;
    public ActorColliderType actorColliderType;

    public SpriteRenderer spriteRenderer;
#pragma warning disable CS0108, CS0114
    public Collider2D collider;
#pragma warning restore CS0108, CS0114

    public enum ActorColliderType
    {
        SelectTarget, Defend
    }
}
