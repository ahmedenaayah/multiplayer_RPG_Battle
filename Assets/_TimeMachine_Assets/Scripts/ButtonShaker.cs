using System.Collections;
using UnityEngine;

public class ButtonShaker : MonoBehaviour
{
    public enum ShakeType
    {
        Horizontal,
        Vertical,
        Rotate,
        Opacity
    }

    public int numShakes = 3; // Number of shakes to perform simultaneously
    public float shakeDuration = 0.1f; // Duration of each shake
    public float shakeIntensity = 0.1f; // Intensity of shaking
    public ShakeType[] shakeTypes;

    private Vector3 initialPosition; // Store the initial position
    private Quaternion initialRotation; // Store the initial rotation
    private CanvasGroup canvasGroup;
    private void OnEnable()
    {
        // Save the initial position and rotation
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
        canvasGroup = GetComponent<CanvasGroup>();

        // Start the shaking coroutine
        StartCoroutine(ShakeEveryFiveSeconds());
    }
    void Start()
    {
      
    }
    
    IEnumerator ShakeEveryFiveSeconds()
    {
        while (true)
        {
            // Shake the button multiple times
            for (int i = 0; i < numShakes; i++)
            {
                foreach (ShakeType shakeType in shakeTypes)
                {
                    Shake(shakeType);
                }
                yield return new WaitForSeconds(shakeDuration); // Wait for each shake to complete
            }

            // Reset the position and rotation after shaking
            ResetPositionAndRotation();

            // Wait for 5 seconds
            yield return new WaitForSeconds(5f);
        }
    }

    void Shake(ShakeType shakeType)
    {
        switch (shakeType)
        {
            case ShakeType.Horizontal:
                ShakeHorizontal();
                break;
            case ShakeType.Vertical:
                ShakeVertical();
                break;
            case ShakeType.Rotate:
                ShakeRotate();
                break;
            case ShakeType.Opacity:
                ShakeOpacity();
                break;
        }
    }

    void ShakeHorizontal()
    {
        Vector3 shakeOffset = Random.insideUnitSphere * shakeIntensity;
        transform.localPosition = initialPosition + new Vector3(shakeOffset.x, 0, 0);
    }

    void ShakeVertical()
    {
        Vector3 shakeOffset = Random.insideUnitSphere * shakeIntensity;
        transform.localPosition = initialPosition + new Vector3(0, shakeOffset.y, 0);
    }

    void ShakeRotate()
    {
        Quaternion randomRotation = Quaternion.Euler(0, 0, Random.Range(-shakeIntensity * 10, shakeIntensity * 10));
        transform.localRotation = initialRotation * randomRotation;
    }

    void ShakeOpacity()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = Random.Range(0.5f, 1.0f);
        }
    }

    void ResetPositionAndRotation()
    {
        // Reset the position and rotation to their initial values
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
    }
}
