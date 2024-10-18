using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Include the TextMeshPro namespace
using Ares.Examples;

public class TargetSelectionCard : MonoBehaviour
{
    [Header("Common Fields For Both Hero And Villain")]
    public TMP_Text ActorName;
    public Image ActorImage;
    public ActorTypeMap.ActorType actorClass;
    public Image ActorClassImage;
    public Slider healthBarSlider;
    public TMP_Text healthSliderText;
    public TMP_Text actorDescription;
    public TMP_Text attackStrengthText;
    public TMP_Text defendStrengthText;
    public TMP_Text speedText;

    [Space]

    public Image OuterFrameOutline;
    public Image OuterFrameOutlineOuterMost;
    public Image ActorImageOutline;
    public Image ActorImageOutline1;
    public Image ActorImageOutline2;
    public Image ActorClassOutline;
    public Image LevelOutline1;
    public Image BGImage;
    public Image BGImageBackground;

    [Space]

    public Color healerColorsForOuterOutlines1;
    public Color healerColorsForOuterOutlines2;
    public Color healerColorsForActorImageOutlines1;
    public Color healerColorsForActorImageOutlines2;
    public Color healerColorsForActorImageOutlines3;

    public Color mageColorsForOuterOutlines1;
    public Color mageColorsForOuterOutlines2;
    public Color mageColorsForActorImageOutlines1;
    public Color mageColorsForActorImageOutlines2;
    public Color mageColorsForActorImageOutlines3;

    public Color warriorColorsForOuterOutlines1;
    public Color warriorColorsForOuterOutlines2;
    public Color warriorColorsForActorImageOutlines1;
    public Color warriorColorsForActorImageOutlines2;
    public Color warriorColorsForActorImageOutlines3;
    Color colorsForOuterOutlines1;
    Color colorsForOuterOutlines2;
    Color colorsForActorImageOutlines1;
    Color colorsForActorImageOutlines2;
    Color colorsForActorImageOutlines3;


    [Space]

    [Header("Sprites For Villain")]
    public Sprite villainHealerIcon;
    public Sprite villainHealerBG;

    public Sprite villainMageIcon;
    public Sprite villainMageBG;

    public Sprite villainWarriorIcon;
    public Sprite villainWarriorBG;

    [Space]

    [Header("Sprites For Hero")]
    public Sprite heroHealerIcon;
    public Sprite heroHealerBG;

    public Sprite heroMageIcon;
    public Sprite heroMageBG;

    public Sprite heroWarriorIcon;
    public Sprite heroWarriorBG;

    [Header("Checks if Actor is Hero or not")]
    public bool isHero = false;


    //[Header("Hero Specific Fields")]
    //public TMP_Text lvlText;
    //public TMP_Text xpText;
    //public TMP_Text previousXpThresholdText;
    //public TMP_Text nextXpThresholdText;
    //public Slider xpSlider;



    private int health;
    private int maxHealth = 100;
    private int xp;
    private int previousXpThreshold;
    private int nextXpThreshold;
    private float animationDuration = 1.5f;
    
    void OnEnable()
    {
        //UpdateTextFields();
        //UpdateSlidersInstantly();
        //StartSliderAnimations();
        UpdateOutlines();
    }

    public void SetDataForVillain(VillainCharacter villain)
    {
        ActorName.text = villain.villainNickName;
        ActorImage.sprite = villain.icon;
        actorClass = villain.actor_Type;
        actorDescription.text = villain.abilityDescription;

        var commonParameter = PlayerPrefsConfiguration.currentPlayerId;
        attackStrengthText.text = PlayerPrefsConfiguration.GetCurrentHpOfEnemy(commonParameter, villain.villainId).ToString();
        defendStrengthText.text = PlayerPrefsConfiguration.GetDefenceStrengthOfEnemy(commonParameter, villain.villainId).ToString();
        speedText.text = PlayerPrefsConfiguration.GetCurrentSpeedOfEnemy(commonParameter, villain.villainId).ToString();

        health = PlayerPrefsConfiguration.GetCurrentHpOfEnemy(commonParameter, villain.villainId);
        maxHealth = PlayerPrefsConfiguration.GetCurrentMaxHpOfEnemy(commonParameter, villain.villainId);
        maxHealth = (maxHealth != 0) ? maxHealth : maxHealth + 1;
        healthBarSlider.value = health / maxHealth;
        healthSliderText.text = health + "/" + maxHealth;

        isHero = false;

     //   xpSlider.transform.parent.gameObject.SetActive(false);
        LevelOutline1.gameObject.SetActive(false);
        MakeDarker(colorsForOuterOutlines1, 1);
        MakeDarker(colorsForOuterOutlines2, 1);
        MakeDarker(colorsForActorImageOutlines1, 1);
        MakeDarker(colorsForActorImageOutlines2, 1);
        MakeDarker(colorsForActorImageOutlines3, 1);
    }
    public void SetDataForHero(Character hero)
    {
        ActorName.text = hero.characterName;
        ActorImage.sprite = hero.icon;
        actorClass = hero.actor_Type;
        actorDescription.text = hero.abilitiesDescription;

        var commonParameter = PlayerPrefsConfiguration.currentPlayerId;
        attackStrengthText.text = PlayerPrefsConfiguration.GetAttackStrengthOfHero(commonParameter, hero.heroId).ToString();
        defendStrengthText.text = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(commonParameter, hero.heroId).ToString();
        speedText.text = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(commonParameter, hero.heroId).ToString();

        health = PlayerPrefsConfiguration.GetCurrentHpOfHero(commonParameter, hero.heroId);
        maxHealth = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(commonParameter, hero.heroId);
        maxHealth = (maxHealth != 0) ? maxHealth : maxHealth + 1;
        healthBarSlider.value = health / maxHealth;
        healthSliderText.text = health + "/" + maxHealth;

        isHero = true;

        //xpSlider.transform.parent.gameObject.SetActive(true);
        //xpText.text = PlayerPrefsConfiguration.GetCurrentXpOfHero(commonParameter, hero.heroId).ToString();
        //previousXpThresholdText.text = "0";
        //nextXpThresholdText.text = "0";
        //xpSlider.value = 0.5f;//(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold);

        //lvlText.text = "0";
    }

    //void UpdateTextFields()
    //{
    //    ActorName.text = villainName;
    //    actorDescription.text = description;
    //    attackStrengthText.text = attackStrength.ToString();
    //    defendStrengthText.text = defendStrength.ToString();
    //    speedText.text = speed.ToString("F2");
    //    healthText.text = health.ToString();
    //    xpText.text = xp.ToString();
    //    previousXpThresholdText.text =  previousXpThreshold.ToString();
    //    nextXpThresholdText.text =  nextXpThreshold.ToString();
    //    lvlText.text = ""+lvl;
    //}

    //void UpdateSlidersInstantly()
    //{
    //    healthBarSlider.value = (float)health / maxHealth;
    //    xpSlider.value = (float)(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold);
    //}

    //void StartSliderAnimations()
    //{
    //    StartCoroutine(AnimateSlider(healthBarSlider, (float)health / maxHealth));
    //    StartCoroutine(AnimateSlider(xpSlider, (float)(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold)));
    //}

    //IEnumerator AnimateSlider(Slider slider, float targetValue)
    //{
    //    float currentValue = slider.value;
    //    float elapsedTime = 0f;
    //    while (elapsedTime < animationDuration)
    //    {
    //        elapsedTime += Time.deltaTime;
    //        slider.value = Mathf.Lerp(currentValue, targetValue, elapsedTime / animationDuration);
    //        yield return null;
    //    }
    //    slider.value = targetValue; // Ensure it ends exactly at the target value
    //}
    void UpdateOutlines()
    {
        if (actorClass == ActorTypeMap.ActorType.Healer)
        {
            colorsForOuterOutlines1 = healerColorsForOuterOutlines1;
            colorsForOuterOutlines2 = healerColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = healerColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = healerColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = healerColorsForActorImageOutlines3;

            var actorClassSprite = isHero ? heroHealerIcon : villainHealerIcon;
            var BgSprite = isHero ? heroHealerBG : villainHealerBG;

            ActorClassImage.sprite = actorClassSprite;
            BGImage.sprite = BgSprite;
        }
        if (actorClass == ActorTypeMap.ActorType.Mage)
        {
            colorsForOuterOutlines1 = mageColorsForOuterOutlines1;
            colorsForOuterOutlines2 = mageColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = mageColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = mageColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = mageColorsForActorImageOutlines3;

            var actorClassSprite = isHero ? heroMageIcon : villainMageIcon;
            var BgSprite = isHero ? heroMageBG : villainMageBG;

            ActorClassImage.sprite = actorClassSprite;
            BGImage.sprite = BgSprite;
        }
        if (actorClass == ActorTypeMap.ActorType.Warrior)
        {
            colorsForOuterOutlines1 = warriorColorsForOuterOutlines1;
            colorsForOuterOutlines2 = warriorColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = warriorColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = warriorColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = warriorColorsForActorImageOutlines3;

            var actorClassSprite = isHero ? heroWarriorIcon : villainWarriorIcon;
            var BgSprite = isHero ? heroWarriorBG : villainWarriorBG;

            ActorClassImage.sprite = actorClassSprite;
            BGImage.sprite = BgSprite;
        }

        
        if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines1.ToHexString(), out colorsForOuterOutlines1))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
            Debug.Log("Failed to parse color.");
        }


        if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines2.ToHexString(), out colorsForOuterOutlines2))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
            Debug.Log("Failed to parse color.");
        }


        if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines1.ToHexString(), out colorsForActorImageOutlines1))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
            Debug.Log("Failed to parse color.");
        }



        if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines2.ToHexString(), out colorsForActorImageOutlines2))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
            Debug.Log("Failed to parse color.");
        }



        if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines3.ToHexString(), out colorsForActorImageOutlines3))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
            Debug.Log("Failed to parse color.");
        }


        if (OuterFrameOutline != null)
        {
            OuterFrameOutline.color = colorsForOuterOutlines1;
           // Debug.Log("OuterFrameOutline color set to " + colorsForOuterOutlines1);
        }
        else
        {
            Debug.Log("OuterFrameOutline is null");
        }

        if (OuterFrameOutlineOuterMost != null)
        {
            OuterFrameOutlineOuterMost.color = colorsForOuterOutlines2;
          //  Debug.Log("OuterFrameOutlineOuterMost color set to " + colorsForOuterOutlines2);
        }
        else
        {
            Debug.Log("OuterFrameOutlineOuterMost is null");
        }

        if (ActorImageOutline != null)
        {
            ActorImageOutline.color = colorsForActorImageOutlines1;
          //  Debug.Log("ActorImageOutline color set to " + colorsForActorImageOutlines1);
        }
        else
        {
            Debug.Log("ActorImageOutline is null");
        }

        if (ActorImageOutline1 != null)
        {
            ActorImageOutline1.color = colorsForActorImageOutlines2;
         //   Debug.Log("ActorImageOutline1 color set to " + colorsForActorImageOutlines2);
        }
        else
        {
            Debug.Log("ActorImageOutline1 is null");
        }

        if (ActorImageOutline2 != null)
        {
            ActorImageOutline2.color = colorsForActorImageOutlines3;
        //    Debug.Log("ActorImageOutline2 color set to " + colorsForActorImageOutlines3);
        }
        else
        {
            Debug.Log("ActorImageOutline2 is null");
        }

        if (ActorClassOutline != null)
        {
            ActorClassOutline.color = colorsForActorImageOutlines1;
          //  Debug.Log("ActorClassOutline color set to " + colorsForActorImageOutlines1);
        }
        else
        {
            Debug.Log("ActorClassOutline is null");
        }

        if (LevelOutline1 != null)
        {
            LevelOutline1.color = colorsForActorImageOutlines1;
          //  Debug.Log("LevelOutline1 color set to " + colorsForActorImageOutlines1);
        }
        else
        {
            Debug.Log("LevelOutline1 is null");
        }

        // Add other outlines as necessary
    }
    Color MakeDarker(Color originalColor, float darkeningFactor)
    {
        // Ensure darkeningFactor is between 0 and 1, where 1 makes no change and 0 makes the color black.
        float r = originalColor.r * darkeningFactor;
        float g = originalColor.g * darkeningFactor;
        float b = originalColor.b * darkeningFactor;
        return new Color(r, g, b, originalColor.a);  // Maintain the original alpha
    }
}

