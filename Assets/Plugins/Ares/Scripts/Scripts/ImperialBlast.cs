using System.Collections;
using UnityEngine;

namespace Ares.Examples
{
    public class ImperialBlast : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1f;
        [SerializeField] private float textureSpeed = 1f;
        [SerializeField] private float startSize = .2f;
        [SerializeField] private float endSize = 1f;
        [SerializeField] private float growTime = .5f;
#pragma warning disable CS0108, CS0114
        private Renderer renderer;
#pragma warning restore CS0108, CS0114
        private float offset;

        private void Awake()
        {
            renderer = GetComponent<Renderer>();

            transform.localScale = new Vector3(startSize, startSize, startSize);

            StartCoroutine(CRGrow());
        }

        private IEnumerator CRGrow()
        {
            float startTime = Time.time;
            float endTime = startTime + growTime;

            while (Time.time < endTime)
            {
                float t = (Time.time - startTime) / growTime;
                float s = Mathf.Lerp(startSize, endSize, t);

                transform.localScale = new Vector3(s, s, s);

                yield return null;
            }
        }

        private void Update()
        {
            transform.Translate(-transform.forward * moveSpeed * Time.deltaTime);

            offset = (offset + textureSpeed * Time.deltaTime) % 1f;
            renderer.material.SetTextureOffset("_MainTex", new Vector2(0f, -offset));
        }
    }
}
