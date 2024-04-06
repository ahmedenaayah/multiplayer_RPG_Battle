using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Represents an image that blinks on and off.</summary>
public class BlinkingImage : MonoBehaviour
{
    public float blinkTime = 0.5f;
    public int blinkCycles = 0; // 0 = infinite
    private Graphic image;
    private Color transparent;
    private Color opaque;
    private bool isBlinking = false;

    /// <summary>Initializes the component.</summary>
    /// <remarks>
    /// This method is called when the component is first created and sets up the component's image and color values.
    /// </remarks>
    private void Awake()
    {
        image = GetComponent<Graphic>();
        transparent = new Color(image.color.r, image.color.g, image.color.b, 0f);
        opaque = new Color(image.color.r, image.color.g, image.color.b, 1f);
    }

    /// <summary>Enables the blinking effect.</summary>
    /// <remarks>Starts the blinking effect.</remarks>
    private void OnEnable()
    {
        StartBlinking();
    }

    /// <summary>Stops the blinking effect when the script is disabled.</summary>
    private void OnDisable()
    {
        StopBlinking();
    }

    /// <summary>Starts the blinking coroutine.</summary>
    /// <remarks>
    /// If the coroutine is already running, this method does nothing.
    /// </remarks>
    private void StartBlinking()
    {
        if (!isBlinking)
        {
            isBlinking = true;
            StartCoroutine(Blink());
        }
    }

    /// <summary>Stops the blinking animation of an image.</summary>
    /// <remarks>
    /// If the image is currently blinking, this method will stop the blinking animation and set the image's color to opaque.
    /// </remarks>
    private void StopBlinking()
    {
        if (isBlinking)
        {
            isBlinking = false;
            StopCoroutine(Blink());
            image.color = opaque;
        }
    }

    /// <summary>Blinks an image by fading it in and out repeatedly.</summary>
    /// <returns>An IEnumerator that can be used to start the blink coroutine.</returns>
    /// <remarks>
    /// The blink coroutine will continue to run until it has completed the specified number of cycles, or indefinitely if no number of cycles is specified.
    /// </remarks>
    private IEnumerator Blink()
    {
        int cycles = 0;
        while (blinkCycles == 0 || cycles < blinkCycles)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / blinkTime;
                image.color = Color.Lerp(transparent, opaque, t);
                yield return null;
            }
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / blinkTime;
                image.color = Color.Lerp(opaque, transparent, t);
                yield return null;
            }
            cycles++;
        }
        image.color = opaque;
        isBlinking = false;
    }

    /// <summary>Stops the blinking of an object.</summary>
    public void Stop()
    {
        StopBlinking();
    }
}
