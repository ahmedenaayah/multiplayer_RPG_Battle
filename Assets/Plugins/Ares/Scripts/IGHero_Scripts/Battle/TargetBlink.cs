using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ares.Examples
{
    /// <summary>
    /// blinks actor whenever actor gets hit 
    /// </summary>
    public class TargetBlink : MonoBehaviour
    {

        [SerializeField] private float Max_Intensity;
        [SerializeField] private float duration;
        [SerializeField] private int Max_Counts = 3;

        [HideInInspector] public Material targetMaterial;
        private SpriteRenderer actorSprite;
        private Actor actor;

        /// <summary>
        /// link references
        /// </summary>
        private void Start()
        {// todo later
            /*
            actorSprite = GetComponent<SpriteRenderer>();
            actor = GetComponent<Actor>();
            actor.OnHPChange.AddListener(newHP =>
            {
                if (newHP < actor.HP)
                {
                   // StartCoroutine(Blink());
                }
            });*/
        }
        
        /// <summary>
        /// blink actor on hit
        /// </summary>
        /// <returns></returns>
        private IEnumerator Blink()
        {
            targetMaterial = actorSprite.material;
            if (!actor.hasMaterial)
            {
                yield break;
            }

            float intensity = 0;
            var t = 0f;
            var count = 0;
            var tempIntensity = Max_Intensity;
            Max_Counts = 2;

            while (count < Max_Counts)
            {
                while (t < 1)
                {
                    t += (Time.deltaTime / duration);
                    intensity = Mathf.Lerp(targetMaterial.GetFloat("_HitEffectBlend"), tempIntensity, t);
                    targetMaterial.SetFloat("_HitEffectBlend", intensity);
                    yield return null;
                }
                t = 0;
                count++;
                tempIntensity = targetMaterial.GetFloat("_HitEffectBlend") > 0 ? 0 : Max_Intensity;
            }
            targetMaterial.SetFloat("_HitEffectBlend", 0);
        }
    }
}
