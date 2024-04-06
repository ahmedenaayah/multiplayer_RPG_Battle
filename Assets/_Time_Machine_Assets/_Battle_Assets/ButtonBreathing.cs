using System.Collections;
using UnityEngine;

public class ButtonBreathing : MonoBehaviour
{
    public float minScale = 0.9f; // Minimum scale of the button
    public float maxScale = 1.1f; // Maximum scale of the button
    public float duration = 2f; // Duration of each zoom in/out cycle

    private Vector3 originalScale; // Original scale of the button

    void Start()
    {
        // Save the original scale
        originalScale = transform.localScale;

        // Start the breathing coroutine
        StartCoroutine(Breathe());
    }

    IEnumerator Breathe()
    {
        while (true)
        {
            // Zoom in
            yield return ScaleButton(maxScale, duration);

            // Zoom out
            yield return ScaleButton(minScale, duration);
        }
    }

    IEnumerator ScaleButton(float targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float startTime = Time.time;

        while (Time.time < startTime + duration)
        {
            float progress = (Time.time - startTime) / duration;
            transform.localScale = Vector3.Lerp(startScale, originalScale * targetScale, progress);
            yield return null;
        }

        transform.localScale = originalScale * targetScale;
    }
}
