using UnityEngine;

namespace Arex.Examples
{
    public class GhostShieldEffect : MonoBehaviour
    {
        [SerializeField] private float startScale = 25f;
        [SerializeField] private float endScale = 50f;
        [SerializeField] private float endOffset = 1f;
        [SerializeField] private float animationTime = 1f;
        [SerializeField] private AnimationCurve animationProgression;
        private Vector3 startScaleV3;
        private Vector3 endScaleV3;
        private Vector3 startPosition;
        private Vector3 endPosition;
        private float startTime;
        private Color startDiffColor;
        private Color endDiffColor;
        private Color startEmisColor;
        private Color endEmisColor;
        private Material[] mats;

        private void Start()
        {
            startScaleV3 = Vector3.one * startScale;
            endScaleV3 = Vector3.one * endScale;
            startPosition = transform.position;
            endPosition = transform.position + Vector3.forward * endOffset;
            startTime = Time.time;

            mats = GetComponentInChildren<Renderer>().materials;
            startDiffColor = mats[0].color;
            endDiffColor = mats[0].color;
            endDiffColor.a = 0f;
            startEmisColor = mats[0].GetColor("_EmissionColor");
            endEmisColor = Color.black;
        }

        private void Update()
        {
            float t = animationProgression.Evaluate((Time.time - startTime) / animationTime);

            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            transform.localScale = Vector3.Lerp(startScaleV3, endScaleV3, t);

            foreach (Material mat in mats)
            {
                mat.color = Color.Lerp(startDiffColor, endDiffColor, t);
                mat.SetColor("_EmissionColor", Color.Lerp(startEmisColor, endEmisColor, t));
            }
        }
    }
}
