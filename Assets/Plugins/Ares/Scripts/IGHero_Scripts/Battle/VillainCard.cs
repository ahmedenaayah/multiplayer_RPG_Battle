using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Include the TextMeshPro namespace

public class VillainCard : MonoBehaviour
{
    public Image villainImage;
    public Image actorImageFrame;
    public Image bgImage;
    public Image frame;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI lvlText;
    public TextMeshProUGUI classText;
    public TextMeshProUGUI attackStrengthText;
    public TextMeshProUGUI defendStrengthText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI xpText;
    public TextMeshProUGUI previousXpThresholdText;
    public TextMeshProUGUI nextXpThresholdText;
    public Slider healthBarSlider;
    public Slider xpSlider;
    public string villainName;
    public string description;
    public int speed;
    public int attackStrength;
    public int defendStrength;
    public int lvl;
    public int health;
    public int maxHealth = 100; // Assuming a max health value for normalization
    public int xp;
    public int previousXpThreshold;
    public int nextXpThreshold;
    public bool isBoss;
    public int xpDrop;
    public int baseXP = 100;
    public float levelFactor = 1.5f;
    public float animationDuration = 1.5f;
    private string className;

    void OnEnable()
    {
        UpdateTextFields();
        UpdateSlidersInstantly();
        StartSliderAnimations();
    }

    void UpdateTextFields()
    {
        nameText.text = villainName;
        descriptionText.text = description;
        lvlText.text = lvl.ToString();
        classText.text = className;
        attackStrengthText.text = attackStrength.ToString();
        defendStrengthText.text = defendStrength.ToString();
        speedText.text = speed.ToString("F2");
        healthText.text = health.ToString();
        xpText.text = xp.ToString();
        previousXpThresholdText.text =  previousXpThreshold.ToString();
        nextXpThresholdText.text =  nextXpThreshold.ToString();
    }

    void UpdateSlidersInstantly()
    {
        healthBarSlider.value = (float)health / maxHealth;
        xpSlider.value = (float)(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold);
    }

    void StartSliderAnimations()
    {
        StartCoroutine(AnimateSlider(healthBarSlider, (float)health / maxHealth));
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
        slider.value = targetValue; // Ensure it ends exactly at the target value
    }
}
