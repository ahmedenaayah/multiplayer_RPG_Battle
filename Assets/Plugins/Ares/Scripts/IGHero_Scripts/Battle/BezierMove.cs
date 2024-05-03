using System.Collections;
using UnityEngine;

public class BezierMove : MonoBehaviour
{
    
    private void Start()
    {
     
    }

    private IEnumerator MoveAlongCurve(Transform startTransform, Transform endTransform, float duration, float heightOffset)
    {
        Vector3 p0 = startTransform.position;
        Vector3 p3 = endTransform.position;
        Vector3 p1 = p0 + Vector3.up * heightOffset; // Control point 1
        Vector3 p2 = p3 + Vector3.up * heightOffset; // Control point 2
        float startTime = Time.time;

        while (true)
        {
            float t = (Time.time - startTime) / duration;
            if (t >= 1.0f)
            {
                t = 1.0f;
                this.transform.position = p3;
                Destroy(this.gameObject); // Optionally destroy the parent object too if needed
                yield break;
            }

            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * t;

            Vector3 position = uuu * p0 + 3 * uu * t * p1 + 3 * u * tt * p2 + ttt * p3;
            this.transform.position = position;
            yield return null;
        }
    }
}
