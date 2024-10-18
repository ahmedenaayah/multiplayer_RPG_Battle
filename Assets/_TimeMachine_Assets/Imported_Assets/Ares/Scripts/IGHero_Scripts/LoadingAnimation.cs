using System.Collections;
using System.Collections.Generic;
using Nobi.UiRoundedCorners;
using UnityEngine;
using UnityEngine.UI;

public class LoadingAnimation : MonoBehaviour
{
    public ImageWithRoundedCorners imageWithRoundedCorners;
    private float zoomDuration = 2.0f;     // Total duration of the zoom in or zoom out effect
    private int startRadius = 2500;        // Starting radius of the image
    private int endRadius = 0;           // End radius after zooming in
    private float delayBetweenZooms = 2.0f; // Delay between zoom in and zoom out
    public GameObject particleEffects;
    private void Start()
    {
        //imageWithRoundedCorners.radius = startRadius;
        //StartCoroutine(ZoomEffectCoroutine());
    }
    private void OnEnable()
    {
        imageWithRoundedCorners.Refresh();

        //StartCoroutine(ZoomEffectCoroutine());
    }
    public IEnumerator ZoomInEffect ()
    {
        // Zoom in
        yield return StartCoroutine(ChangeRadius(startRadius, endRadius, zoomDuration));
        yield return new WaitForSeconds(delayBetweenZooms);

    }
    public IEnumerator ZoomOutEffect()
    {
        // Zoom in
        yield return StartCoroutine(ChangeRadius( endRadius, startRadius, zoomDuration));
        yield return new WaitForSeconds(delayBetweenZooms);

    }

    private IEnumerator ChangeRadius(int fromRadius, int toRadius, float duration)
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = t * t * (3f - 2f * t); // Smoother step interpolation
            int currentRadius = (int)Mathf.Lerp(fromRadius, toRadius, t);
            imageWithRoundedCorners.radius = currentRadius;
            imageWithRoundedCorners.Refresh();

            if (currentRadius > 1300 && particleEffects != null)
                particleEffects.SetActive(false);
            if (currentRadius < 1200 && particleEffects != null)
            {
                particleEffects.SetActive(true);
            }

         
            yield return null;
        }
     
        imageWithRoundedCorners.radius = toRadius;
        imageWithRoundedCorners.Refresh();
    }

    private void OnDisable()
    {
        if (particleEffects != null)
            particleEffects.SetActive(false);

    }

}
