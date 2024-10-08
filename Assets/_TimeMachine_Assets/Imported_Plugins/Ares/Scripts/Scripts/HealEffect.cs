using UnityEngine;
using System.Linq;

namespace Ares.Examples
{
    public class HealEffect : InstantiationEffectInstance
    {
        [SerializeField] private float startScale = .5f;
        [SerializeField] private float endScale = 10f;
        [SerializeField] private float endRotationY = 10f;
        [SerializeField] private float animationTime = 4f;
        [SerializeField] private AnimationCurve animationProgression;
        [SerializeField] private AnimationCurve softFactorOverTime;
        private Vector3 startScaleV3;
        private Vector3 endScaleV3;
        private Quaternion startRotation;
        private Quaternion endRotation;
        private float startTime;
        private Material[] mats;

        private void Start()
        {
            startScaleV3 = Vector3.one * startScale;
            endScaleV3 = Vector3.one * endScale;
            startRotation = transform.rotation;
            endRotation = Quaternion.Euler(startRotation.eulerAngles.x, endRotationY, startRotation.eulerAngles.z);
            startTime = Time.time;

            mats = GetComponentsInChildren<MeshRenderer>().Select(r => r.material).ToArray();

            Update();
        }

        private void Update()
        {
            float t = (Time.time - startTime) / animationTime;
            float _t = animationProgression.Evaluate(t);

            transform.rotation = Quaternion.Lerp(startRotation, endRotation, _t);
            transform.localScale = Vector3.Lerp(startScaleV3, endScaleV3, _t);

            foreach (Material mat in mats)
            {
                mat.SetFloat("_InvFade", softFactorOverTime.Evaluate(t));
            }
        }
    }
}
