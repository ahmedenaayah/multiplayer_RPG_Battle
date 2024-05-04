using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlinkingImage : MonoBehaviour
{
    public float blinkTime = 0.5f;
    public int blinkCycles = 0; // 0 = infinite
    private RectTransform rectTransform;
    private Vector3 originalScale;
    private bool isBlinking = false;

    private void Awake()
    {
        rectTransform = transform.parent.GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    private void OnEnable()
    {
        StartBlinking();
    }

    private void OnDisable()
    {
        StopBlinking();
    }

    public void StartBlinking()
    {
        if (!isBlinking)
        {
            isBlinking = true;
            StartCoroutine(Blink());
        }
    }

    public void StopBlinking()
    {
        if (isBlinking)
        {
            isBlinking = false;
            StopCoroutine(Blink());
            rectTransform.localScale = originalScale;
        }
    }

    private IEnumerator Blink()
    {
        int cycles = 0;
        while (blinkCycles == 0 || cycles < blinkCycles)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / blinkTime;
                rectTransform.localScale = Vector3.Lerp(originalScale * 0.9f, originalScale, t);
                yield return null;
            }
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / blinkTime;
                rectTransform.localScale = Vector3.Lerp(originalScale, originalScale * 0.9f, t);
                yield return null;
            }
            cycles++;
        }
        rectTransform.localScale = originalScale;
        isBlinking = false;
    }
}
