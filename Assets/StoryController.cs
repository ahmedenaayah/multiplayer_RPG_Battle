using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class TabContent
{
    public string tabName;
    public List<Sprite> images;
    public List<string> texts;
    public Button tabButton;
    public Slider progressBar;

    public Image focusImage;
    public TextMeshProUGUI tabText;
}

public class StoryController : MonoBehaviour
{
    public GameObject tabPrefab;
    public Transform tabParent;
    public Image displayImage;
    public TextMeshProUGUI displayText;
    public List<TabContent> tabs;
    private int currentTab = 0;
    private int currentContentIndex = 0;
    private Coroutine displayCoroutine;

    void Start()
    {
        InitializeTabs();
    }

    void InitializeTabs()
    {
        foreach (var tab in tabs)
        {
            GameObject tabObject = Instantiate(tabPrefab, tabParent);
            TabContent tabContent = tab;
            
            tabContent.tabButton = tabObject.GetComponent<Button>();
            tabContent.progressBar = tabObject.GetComponent<StoryTabButton>().imageCountSlider;
            tabContent.tabText = tabObject.GetComponent<StoryTabButton>().tabText;
            tabContent.focusImage = tabObject.GetComponent<StoryTabButton>().focusImage;
            tabContent.tabButton.onClick.AddListener(() => SetTab(tabs.IndexOf(tab)));
            tabContent.progressBar.value = 0;
            tabContent.tabText.text = tab.tabName;            
            tabContent.focusImage.gameObject.SetActive(false);
            tabContent.progressBar.gameObject.SetActive(false);
        }
        SetTab(0);
    }

    public void SetTab(int index)
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }
        if (currentTab < tabs.Count)
        {
            tabs[currentTab].progressBar.gameObject.SetActive(false);
        }
        currentTab = index;
        currentContentIndex = 0;
        foreach (var tab in tabs)
        {
            
            tab.focusImage.gameObject.SetActive(false);
          
        }
        tabs[currentTab].focusImage.gameObject.SetActive(true);

        tabs[currentTab].progressBar.gameObject.SetActive(true);
            tabs[currentTab].progressBar.value = (float)(currentContentIndex + 1) / tabs[currentTab].images.Count;
        displayCoroutine = StartCoroutine(DisplayContent());
    }

    IEnumerator DisplayContent()
    {
        while (currentContentIndex < tabs[currentTab].images.Count)
        {
            displayImage.sprite = tabs[currentTab].images[currentContentIndex];
            displayText.text = tabs[currentTab].texts[currentContentIndex];
            yield return StartCoroutine(FadeImage(true));  // Fade in
            yield return new WaitForSeconds(5);            // Display each image for 5 seconds
            yield return StartCoroutine(FadeImage(false)); // Fade out
            tabs[currentTab].progressBar.value = (float)(currentContentIndex + 1) / tabs[currentTab].images.Count;
            currentContentIndex++;
        }
        NextTab();
    }

    IEnumerator FadeImage(bool fadeIn)
    {
        float targetAlpha = fadeIn ? 1.0f : 0.0f;
        float fadeSpeed = 1.0f / 2.0f; // 2 seconds fade time
        while (!Mathf.Approximately(displayImage.color.a, targetAlpha))
        {
            float newAlpha = Mathf.MoveTowards(displayImage.color.a, targetAlpha, fadeSpeed * Time.deltaTime);
            displayImage.color = displayText.color = new Color(1, 1, 1, newAlpha);
            yield return null;
        }
    }

    public void NextTab()
    {
        SetTab((currentTab + 1) % tabs.Count);
    }

    public void NextContent()
    {
        if (currentContentIndex < (tabs[currentTab].images.Count-1))
        {
            StopCoroutine(displayCoroutine);
            displayImage.sprite = tabs[currentTab].images[currentContentIndex];
            displayText.text = tabs[currentTab].texts[currentContentIndex];
            //yield return StartCoroutine(FadeImage(true));  // Fade in
            //yield return new WaitForSeconds(5);            // Display each image for 5 seconds
            //yield return StartCoroutine(FadeImage(false)); // Fade out
            tabs[currentTab].progressBar.value = (float)(currentContentIndex + 1) / tabs[currentTab].images.Count;
            currentContentIndex++;

            displayCoroutine = StartCoroutine(DisplayContent());
        }
        else
        {
            NextTab();
        }
    }

    public void PreviousContent()
    {
        if (currentContentIndex > 1)
        {
            currentContentIndex -= 2; // Go back two indices to show the previous item
            StopCoroutine(displayCoroutine);
            displayCoroutine = StartCoroutine(DisplayContent());
        }
    }
}
