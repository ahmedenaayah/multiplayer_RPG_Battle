using UnityEngine;

namespace Ares.Examples
{
    public class Clouds : MonoBehaviour
    {
        [SerializeField] private float rollSpeed = 1f;
        [SerializeField] private float flipSpeed = 1f;
        [SerializeField] private float falloffSpeed = 1f;
        [SerializeField] private AnimationCurve flipCurve;
        private Material material;

        private void Start()
        {
            material = GetComponent<MeshRenderer>().material;
        }

        private void Update()
        {
            material.SetTextureOffset("_MainTex", new Vector2(0f, Time.time * rollSpeed));
            material.SetTextureOffset("_DispTex", new Vector2(0f, Time.time * rollSpeed));
            material.SetFloat("_Flip", flipCurve.Evaluate((Mathf.Sin(Time.time * flipSpeed) + 1) * 0.5f));
            material.SetFloat("_Falloff", (Mathf.Sin(Time.time * falloffSpeed) + 1) * 1.5f);
            GetComponent<MeshFilter>().mesh.RecalculateNormals();
        }
    }
}
