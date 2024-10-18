using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Handles a loading effect with a fill amount and continuous rotation of an Image component.
/// </summary>
/// <remarks>
/// The class provides a loading animation by progressively filling the image and then rotating it continuously.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-07-26</date>
public class LoadingImageEffect : MonoBehaviour
{
    public Image loadingImage; // Reference to the Image component
    public float loadingSpeed = 1.0f; // Speed at which loading progresses
    public float rotationSpeed = 100.0f; // Speed of rotation

    private void OnEnable()
    {
        // Reset the fill amount when the object is enabled
        loadingImage.fillAmount = 0f;

        // Reset the rotation of the RectTransform
        loadingImage.rectTransform.localRotation = Quaternion.identity;

        // Start the loading coroutine
        StartCoroutine(LoadingCoroutine());
    }

    private IEnumerator LoadingCoroutine()
    {
        float fillAmount = 0f; // Initial fill amount

        // Continue loading until fill amount reaches 1
        while (fillAmount < 1.0f)
        {
            // Update fill amount based on time
            fillAmount += Time.deltaTime * loadingSpeed;

            // Keep fill amount within 0 to 1 range
            fillAmount = Mathf.Clamp01(fillAmount);

            // Update the fill amount of the loading image
            loadingImage.fillAmount = fillAmount;

            // Wait for the next frame
            yield return null;
        }

        // Once fill amount reaches 1, start continuous rotation
        while (true)
        {
            // Rotate the image clockwise
            loadingImage.rectTransform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);

            // Wait for the next frame
            yield return null;
        }
    }
}
