using System.Collections;
using UnityEngine;
namespace Ares.Examples
{

    /// <summary>Represents a script for throwing a villain item.</summary>
    public class VillainItemThrow : MonoBehaviour
    {
        [SerializeField] public SpriteRenderer spriteRenderer;
        [HideInInspector] public Transform target;
        [HideInInspector] public float duration;
        [HideInInspector] public GameObject targetHitEffect;
        [HideInInspector] public VillainItemThrowManager throwAttack;



        /// <summary>Starts the movement of the object towards the target position.</summary>
        /// <remarks>
        /// The object will move towards the target position over a specified duration.
        /// </remarks>
        private void Start()
        {
            target = GameManager.Instance.itemDropPosition;
            StartCoroutine(moveToPosition(transform, target.position, duration));
        }


        /// <summary>Moves a transform to a specified position over a specified time.</summary>
        /// <param name="transform">The transform to move.</param>
        /// <param name="position">The position to move the transform to.</param>
        /// <param name="timeToMove">The time it should take to move the transform to the specified position.</param>
        /// <returns>An IEnumerator that moves the transform to the specified position.</returns>
        public IEnumerator moveToPosition(Transform transform, Vector3 position, float timeToMove)
        {
            var currentPos = transform.position;
            var t = 0f;

            while (t < 1)
            {
                t += (Time.deltaTime / timeToMove);
                transform.position = Vector3.Lerp(currentPos, position, t);

                var distance = Vector2.Distance(transform.position, target.transform.position);
                if (distance <= 0)
                {
                    LaunchEffect();
                    yield break;
                }
                yield return null;
            }
        }


        /// <summary>Launches the attack effect.</summary>
        /// <remarks>
        /// This method throws the attack and manages the ability delay. If the target hit effect is set, it instantiates the effect
        /// at the target's position. The game object is destroyed after 3 seconds.
        /// </remarks>
        private void LaunchEffect()
        {
            throwAttack.AbilityDelayManage();
            if (targetHitEffect)
            {
                var effect = Instantiate(targetHitEffect.gameObject);
                effect.transform.position = target.position;
            }
            Destroy(gameObject, 3);
        }
    }
}
