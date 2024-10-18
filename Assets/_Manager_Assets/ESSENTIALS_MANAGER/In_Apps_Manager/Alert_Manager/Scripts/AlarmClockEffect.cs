using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Manages a fade-in and fade-out effect for an array of RawImage components.
/// </summary>
/// <remarks>
/// This class uses coroutines to create a smooth transition effect by changing the alpha of the images
/// over a specified duration. It alternates between fading in and fading out repeatedly.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-07-26</date>
public class AlarmClockEffect : MonoBehaviour
{
    public float fadeDuration = 1.0f; // Duration of the fade effect in seconds
    public RawImage[] rawImages; // Array of RawImage components to apply the effect to

    private void OnEnable()
    {
        StopAllCoroutines(); // Stop any existing coroutines to prevent conflicts
        // Ensure all RawImages are fully opaque when the effect is enabled
        foreach (var img in rawImages)
            img.color = new Color(img.color.r, img.color.g, img.color.b, 1f);

        // Start the fade-out coroutine
        StartCoroutine(FadeOut());
    }

    private void OnDisable()
    {
        StopAllCoroutines(); // Stop all coroutines when the component is disabled
    }

    /// <summary>
    /// Coroutine to handle the fade-in effect.
    /// </summary>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    private IEnumerator FadeIn()
    {
        float elapsedTime = 0.0f;
        Color initialColor = new Color(1f, 1f, 1f, 0f); // Start with fully transparent
        Color targetColor = new Color(1f, 1f, 1f, 1.0f); // End with fully opaque

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // Interpolate color alpha from initial to target
            foreach (var img in rawImages)
                img.color = Color.Lerp(initialColor, targetColor, elapsedTime / fadeDuration);

            yield return null; // Wait until the next frame
        }

        // Ensure the final color is set
        foreach (var img in rawImages)
            img.color = targetColor;

        // Start the fade-out animation
        StartCoroutine(FadeOut());
    }

    /// <summary>
    /// Coroutine to handle the fade-out effect.
    /// </summary>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    private IEnumerator FadeOut()
    {
        float elapsedTime = 0.0f;
        Color initialColor = new Color(1f, 1f, 1f, 1.0f); // Start with fully opaque
        Color targetColor = new Color(1f, 1f, 1f, 0f); // End with fully transparent

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // Interpolate color alpha from initial to target
            foreach (var img in rawImages)
                img.color = Color.Lerp(initialColor, targetColor, elapsedTime / fadeDuration);

            yield return null; // Wait until the next frame
        }

        // Ensure the final color is set
        foreach (var img in rawImages)
            img.color = targetColor;

        // Start the fade-in animation
        StartCoroutine(FadeIn());
    }
}
