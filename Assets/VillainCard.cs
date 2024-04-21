using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VillainCard : MonoBehaviour
{
    public Image villainImage;
    public Image actorImageFrame;
    public Image bgImage;
    public Image frame;
    public string name;
    public string attackDescription;
    public float speed;
    public int attackStrength;
    public int defendStrength;
    public int lvl;
    public int health;
    public Slider healthBarSlider;
    public Image classIcon;
    public string className;
    public int xp;
    public int previousXpThreshold;
    public int nextXpThreshold;
    public Slider xpSlider;
    public bool isBoss;
    public int xpDrop;
    public int baseXP = 100;
    public float levelFactor = 1.5f;
    public float animationDuration = 1.5f;

    // Sprites for each class type
    public Sprite healerSprite;
    public Sprite mageSprite;
    public Sprite warriorSprite;

    void OnEnable()
    {
        StartSliderAnimations();
        UpdateClassIcon();
    }

    void UpdateClassIcon()
    {
        switch (className)
        {
            case "Healer":
                classIcon.sprite = healerSprite;
                break;
            case "Mage":
                classIcon.sprite = mageSprite;
                break;
            case "Warrior":
                classIcon.sprite = warriorSprite;
                break;
            default:
                classIcon.sprite = null; // or a default sprite if you have one
                break;
        }
    }

    void StartSliderAnimations()
    {
        StartCoroutine(AnimateSlider(healthBarSlider, (float)health / 100));
        StartCoroutine(AnimateSlider(xpSlider, (float)(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold)));
    }

    IEnumerator AnimateSlider(Slider slider, float targetValue)
    {
        float currentValue = slider.value;
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            slider.value = Mathf.Lerp(currentValue, targetValue, elapsedTime / animationDuration);
            yield return null;
        }

        slider.value = targetValue;
    }
}
