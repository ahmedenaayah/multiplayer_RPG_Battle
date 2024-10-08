using System.Collections;
using UnityEngine;

namespace Ares.Examples
{
    public class DeclarationParticles : MonoBehaviour
    {
        [SerializeField] private float cooldownDelay;
        [SerializeField] private float cooldownTime;

        private IEnumerator Start()
        {
            ParticleSystem.EmissionModule emission = GetComponent<ParticleSystem>().emission;

            yield return new WaitForSeconds(cooldownDelay);

            float startTime = Time.time;
            float endTime = startTime + cooldownTime;
            float emissionRateStart = emission.rateOverTimeMultiplier;

            while (Time.time < endTime)
            {
                float t = (Time.time - startTime) / cooldownTime;
                emission.rateOverTimeMultiplier = Mathf.Lerp(emissionRateStart, 0f, t);
                yield return null;
            }

            emission.rateOverTimeMultiplier = 0f;
        }
    }
}
