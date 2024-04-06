//using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GrayScale : MonoBehaviour
{
    public SpriteRenderer sr;
    public Image image;

    private float duration = 1f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            StartCoroutine(GrayScaleRoutine(duration, true));
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            StartCoroutine(GrayScaleRoutine(duration, false));
        }
    }

    private IEnumerator GrayScaleRoutine(float duration, bool isGray)
    {
        float time = 0;

        while (duration > time) 
        {
            float durationFrame = Time.deltaTime;
            float ratio = time / duration;
            float grayAmount = isGray ? ratio : 1 - ratio;
            SetGrayScale(grayAmount);
            time += durationFrame;
            print(grayAmount);
            yield return null;
        }
        SetGrayScale(isGray ? 1 : 0);
    }
    private void SetGrayScale(float amount = 1)
    {
        sr.material.SetFloat("_GrayscaleAmount", amount);
        image.material.SetFloat("_GrayscaleAmount", amount);
    }

}
