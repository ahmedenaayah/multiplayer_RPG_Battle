using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Include the TextMeshPro namespace

public class VillainCard : MonoBehaviour
{
    public Image ActorImage;
    public TMP_Text ActorName;
    public TMP_Text actorDescription;

    public Slider healthBarSlider;
    public TMP_Text healthText;

    public TMP_Text attackStrengthText;
    public TMP_Text defendStrengthText;
    public TMP_Text speedText;

    public TMP_Text xpText;
    public TMP_Text previousXpThresholdText;
    public TMP_Text nextXpThresholdText;
    public Slider xpSlider;

    [HideInInspector]public string villainName;
    [HideInInspector]public string description;
    [HideInInspector]public int speed;
    [HideInInspector]public int attackStrength;
    [HideInInspector]public int defendStrength;
    [HideInInspector]public int lvl;
    [HideInInspector]public int health;
    [HideInInspector]public int maxHealth = 100; // Assuming a max health value for normalization
    [HideInInspector]public int xp;
    [HideInInspector]public int previousXpThreshold;
    [HideInInspector]public int nextXpThreshold;
    [HideInInspector]public bool isBoss;
    [HideInInspector]public int xpDrop;
    [HideInInspector]public int baseXP = 100;
    [HideInInspector]public float levelFactor = 1.5f;
    [HideInInspector]public float animationDuration = 1.5f;

    void OnEnable()
    {
        UpdateTextFields();
        UpdateSlidersInstantly();
        StartSliderAnimations();
    }

    void UpdateTextFields()
    {
        ActorName.text = villainName;
        actorDescription.text = description;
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
