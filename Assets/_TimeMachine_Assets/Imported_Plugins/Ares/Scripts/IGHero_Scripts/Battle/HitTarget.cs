using System.Collections;
using UnityEngine;

namespace Ares.Examples
{

    /// <summary>Represents a hit target in the game.</summary>
    /// <remarks>
    /// This class is responsible for handling collisions with projectiles and updating the score when hit.
    /// </remarks> 
    public class HitTarget : MonoBehaviour
    {
        [HideInInspector] public Transform target;
        [HideInInspector] public float duration;
        [HideInInspector] public GameObject targetHitEffect;
        [HideInInspector] public ThrowAttack throwAttack;


        /// <summary>Starts the movement of an object towards a target position.</summary>
        /// <remarks>
        /// This method starts a coroutine that moves the object towards the target position over a specified duration.
        /// </remarks>
        private void Start()
        {
            StartCoroutine(moveToPosition(transform, target.transform.position, duration));
        }


        /// <summary>Moves a transform to a specified position over a specified time.</summary>
        /// <param name="transform">The transform to move.</param>
        /// <param name="position">The position to move the transform to.</param>
        /// <param name="timeToMove">The time it takes to move the transform to the position.</param>
        /// <returns>An IEnumerator that moves the transform to the position.</returns>
        private IEnumerator moveToPosition(Transform transform, Vector3 position, float timeToMove)
        {
            var currentPos = transform.position;
            var t = 0f;

            while (t < 1)
            {
                t += (Time.deltaTime / timeToMove);
                transform.position = Vector3.Lerp(currentPos, position, t);
                var distance = Vector2.Distance(transform.position, target.transform.position);
                if (distance <= 10.5f)
                {
                    LaunchEffect();
                    yield break;
                }
                yield return null;
            }
        }
        /// <summary>Launches the effect of an attack.</summary>
        /// <remarks>
        /// If a throw attack is present, its ability delay is managed.
        /// If a target hit effect is present, it is instantiated at the target's position and destroyed after 1 second.
        /// The game object is then destroyed.
        /// </remarks>
        private void LaunchEffect()
        {
            if (throwAttack)
            {
                throwAttack.AbilityDelayManage();
            }

            if (targetHitEffect)
            {
                var effect = Instantiate(targetHitEffect.gameObject);
                effect.transform.position = target.position;
                Destroy(effect.gameObject, 1);
            }
            Destroy(gameObject);

        }
    }
}
