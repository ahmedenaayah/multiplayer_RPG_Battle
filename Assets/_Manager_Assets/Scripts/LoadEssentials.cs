using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LoadEssentials : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image loadImage; // Reference to the loading image
    [SerializeField] private GameObject[] essentials; // Essential game objects to load

    private AsyncOperation sceneLoadOperation; // To track the scene loading progress

    private void Awake()
    {
        // Deactivate all essential objects at the start
        foreach (var obj in essentials)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    private void Start()
    {
        // Start the loading of the next scene asynchronously
        sceneLoadOperation = SceneManager.LoadSceneAsync(1);
        sceneLoadOperation.allowSceneActivation = false; // Prevent immediate scene activation

        // Start enabling essentials and filling the loading image
        StartCoroutine(LoadEssentialsAndFillImageCoroutine());
    }

    private IEnumerator LoadEssentialsAndFillImageCoroutine()
    {
        float fillAmount = 0f;

        // Enable all essential objects and update the loading progress
        foreach (var obj in essentials)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }

            // Increase the fill amount incrementally based on the number of essentials
            fillAmount += 1f / essentials.Length;
            if (loadImage != null)
            {
                loadImage.fillAmount = Mathf.Clamp01(fillAmount);
            }

            // Wait for the next frame to ensure smooth updates
            yield return null;
        }

        // Wait until the scene has completely loaded
        while (!sceneLoadOperation.isDone)
        {
            // Update loading image based on scene load progress
            if (loadImage != null)
            {
                loadImage.fillAmount = Mathf.Clamp01(fillAmount + sceneLoadOperation.progress);
            }

            // Break the loop if the scene is ready to activate
            if (sceneLoadOperation.progress >= 0.9f)
            {
                break;
            }

            yield return null;
        }

        // Ensure loading image is fully filled
        if (loadImage != null)
        {
            loadImage.fillAmount = 1f;
        }

        // Activate the next scene now that everything is ready
        sceneLoadOperation.allowSceneActivation = true;
    }
}
