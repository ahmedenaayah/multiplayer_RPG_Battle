using System.Collections;
using UnityEngine;
using Ares.Extensions;

namespace Ares.Examples
{
    public class NeutralZoneDome : MonoBehaviour
    {
        ///  [SerializeField] private AnimationCurve initRotationAndEmission;
        // [SerializeField] private AnimationCurve initTransparency;
        [SerializeField] private float metallicAndSmoothnessLerpTime;
        [SerializeField] private float rotationSpeedMultiplier;
        [SerializeField] private float maxEmissionValue;
        [SerializeField] private float initTime;
        private float spawnTime;
        private Material material;
        private Color originalColor;
        private Color transparentColor;
        private Color originalEmission;
        private Color highestEmission;
        private float originalMetallic;
        private float originalSmoothness;


        private void Update()
        {
            transform.Rotate(Vector3.up * rotationSpeedMultiplier * Time.deltaTime);
        }

        private IEnumerator CRInit(bool forward)
        {
            float startTime = Time.time;
            float t1 = 0f;
            float t2 = 0f;
            float t3 = 0f;
            bool done = false;

            while (!done)
            {
                t1 = (Time.time - startTime) / initTime;
                t2 = t1;
                t3 = (Time.time - startTime) / metallicAndSmoothnessLerpTime;
                done = t1 >= 1f || t3 >= 1f;

                if (forward)
                {
                    //  material.SetColor("_EmissionColor", Color.Lerp(originalEmission, highestEmission, initRotationAndEmission.Evaluate(t1)));
                }
                else
                {
                    t1 = 1f - t1;
                    t2 = t1 - .5f;
                    t3 = 1f - t3;
                }

                //  material.color = Color.Lerp(transparentColor, originalColor, initTransparency.Evaluate(t2));
                material.SetFloat("_Glossiness", Mathf.Lerp(1f, originalSmoothness, t3));
                material.SetFloat("_Metallic", Mathf.Lerp(0f, originalMetallic, t3));

                yield return null;
            }

            if (!forward)
            {
                Destroy(gameObject);
            }
        }
    }
}
