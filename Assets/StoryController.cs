using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Make sure you have TextMeshPro installed and set up

public class StoryController : MonoBehaviour
{
    public Image backgroundImage;
    public TextMeshProUGUI storyText;
    public Button skipButton;
    public List<Sprite> storyImages;
    public List<string> storyLines;
    public float fadeDuration = 2.0f;
    public float displayTime = 5.0f;

    private int currentIndex = 0;

    void Start()
    {
        skipButton.onClick.AddListener(SkipStory);
        StartCoroutine(DisplayStory());
    }

    IEnumerator DisplayStory()
    {
        for (currentIndex = 0; currentIndex < storyImages.Count; currentIndex++)
        {
            backgroundImage.sprite = storyImages[currentIndex];
            storyText.text = storyLines[currentIndex];

            // Fade in
            yield return StartCoroutine(FadeImage(true));
            yield return new WaitForSeconds(displayTime);
            // Fade out
            yield return StartCoroutine(FadeImage(false));
        }
        // Optionally, load a new scene or reset the story index
    }

    IEnumerator FadeImage(bool fadeIn)
    {
        float timer = 0;
        float startAlpha = fadeIn ? 0 : 1;
        float endAlpha = fadeIn ? 1 : 0;
        Color currentColor = backgroundImage.color;

        while (timer <= fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeDuration);
            backgroundImage.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
            storyText.color = new Color(storyText.color.r, storyText.color.g, storyText.color.b, alpha);
            yield return null;
        }
    }

    void SkipStory()
    {
        StopAllCoroutines();
        // Jump to the last part or end the story immediately
        currentIndex = storyImages.Count - 1;
        StartCoroutine(FadeImage(true));
    }
}
