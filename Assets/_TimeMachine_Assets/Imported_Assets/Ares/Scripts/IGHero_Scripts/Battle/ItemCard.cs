using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Include the TextMeshPro namespace

public class ItemCard : MonoBehaviour
{

   

    public Image itemImage;
    public Image itemClassImage;


    public Sprite itemClassImageForHealer;
    public Sprite itemClassImageForMage;
    public Sprite itemClassImageForWarrior;


    public Sprite itemClassBGImageForHealer;
    public Sprite itemClassBGImageForMage;
    public Sprite itemClassBGImageForWarrior;

    public Image OuterFrameOutline;
    public Image OuterFrameOutlineOuterMost;
    public Image itemImageOutline;
    public Image itemImageOutline1;
    public Image itemImageOutline2;
    public Image itemClassOutline;
    public Image AvailabilityCountOutline1;
    public Image BGImage;
    public Image BGImageBackground;


    public TMP_Text itemName;
    public TMP_Text itemDescription;
    public TMP_Text itemAvailabilityCountText;

    //public Slider healthBarSlider;
    //public TMP_Text healthText;

    //public TMP_Text attackStrengthText;
    //public TMP_Text defendStrengthText;
    //public TMP_Text speedText;

    //public TMP_Text lvlText;

    //public TMP_Text xpText;
    //public TMP_Text previousXpThresholdText;
    //public TMP_Text nextXpThresholdText;
    //public Slider xpSlider;

    public ActorTypeMap.ActorType itemClass;


    [HideInInspector]public string itemNameString;
    [HideInInspector]public string itemDescriptionString;
    [HideInInspector] public string itemAvailabilityCountString;
    //  [HideInInspector]public int speed;
    //  [HideInInspector]public int attackStrength;
    //   [HideInInspector]public int defendStrength;
    //   [HideInInspector]public int lvl;
    //   [HideInInspector]public int health;
    //   [HideInInspector]public int maxHealth = 100; // Assuming a max health value for normalization
    //    [HideInInspector]public int xp;
    //    [HideInInspector]public int previousXpThreshold;
    //   [HideInInspector]public int nextXpThreshold;
    //    [HideInInspector]public bool isBoss;
    //   [HideInInspector]public int xpDrop;
    //[HideInInspector]public int baseXP = 100;
    //[HideInInspector]public float levelFactor = 1.5f;
    //[HideInInspector]public float animationDuration = 1.5f;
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
    void OnEnable()
    {
        UpdateTextFields();
        //UpdateSlidersInstantly();
        //StartSliderAnimations();
        UpdateOutlines();
    }
 
 

    void UpdateTextFields()
    {
        itemName.text = itemNameString;
        itemDescription.text = itemDescriptionString;
        itemAvailabilityCountText.text = itemAvailabilityCountString;

        //attackStrengthText.text = attackStrength.ToString();
        //defendStrengthText.text = defendStrength.ToString();
        //speedText.text = speed.ToString("F2");
        //healthText.text = health.ToString();
        //xpText.text = xp.ToString();
        //previousXpThresholdText.text =  previousXpThreshold.ToString();
        //nextXpThresholdText.text =  nextXpThreshold.ToString();
        //lvlText.text = ""+lvl;
    }

    //  void UpdateSlidersInstantly()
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
        // colorsForOuterOutlines1 = new Color(198E1C);  // Red



        if (itemClass == ActorTypeMap.ActorType.Healer)
        {
            colorsForOuterOutlines1 = healerColorsForOuterOutlines1;
            colorsForOuterOutlines2 = healerColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = healerColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = healerColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = healerColorsForActorImageOutlines3;
            itemClassImage.sprite = itemClassImageForHealer;

            BGImage.sprite = itemClassBGImageForHealer;
          

        }
        if (itemClass == ActorTypeMap.ActorType.Mage)
        {
            colorsForOuterOutlines1 = mageColorsForOuterOutlines1;
            colorsForOuterOutlines2 = mageColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = mageColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = mageColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = mageColorsForActorImageOutlines3;
            itemClassImage.sprite = itemClassImageForMage;

            BGImage.sprite = itemClassBGImageForMage;

        }
        if (itemClass == ActorTypeMap.ActorType.Warrior)
        {
            colorsForOuterOutlines1 = warriorColorsForOuterOutlines1;
            colorsForOuterOutlines2 = warriorColorsForOuterOutlines2;
            colorsForActorImageOutlines1 = warriorColorsForActorImageOutlines1;
            colorsForActorImageOutlines2 = warriorColorsForActorImageOutlines2;
            colorsForActorImageOutlines3 = warriorColorsForActorImageOutlines3;
            itemClassImage.sprite = itemClassImageForWarrior;
            BGImage.sprite = itemClassBGImageForWarrior;


        }

        if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines1.ToHexString(), out colorsForOuterOutlines1))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
           // Debug.Log("Failed to parse color.");
        }


        if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines2.ToHexString(), out colorsForOuterOutlines2))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
           // Debug.Log("Failed to parse color.");
        }


        if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines1.ToHexString(), out colorsForActorImageOutlines1))
        {
           // Debug.Log("Color parsed successfully!");
        }
        else
        {
          //  Debug.Log("Failed to parse color.");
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
          //  Debug.Log("Failed to parse color.");
        }
        

        if (OuterFrameOutline != null)
        {
            OuterFrameOutline.color = colorsForOuterOutlines1;
           // Debug.Log("OuterFrameOutline color set to " + colorsForOuterOutlines1);
        }
        else
        {
           // Debug.Log("OuterFrameOutline is null");
        }

        if (OuterFrameOutlineOuterMost != null)
        {
            OuterFrameOutlineOuterMost.color = colorsForOuterOutlines2;
          //  Debug.Log("OuterFrameOutlineOuterMost color set to " + colorsForOuterOutlines2);
        }
        else
        {
         //   Debug.Log("OuterFrameOutlineOuterMost is null");
        }

        if (itemImageOutline != null)
        {
            itemImageOutline.color = colorsForActorImageOutlines1;
          //  Debug.Log("ActorImageOutline color set to " + colorsForActorImageOutlines1);
        }
        else
        {
         //   Debug.Log("ActorImageOutline is null");
        }

        if (itemImageOutline1 != null)
        {
            itemImageOutline1.color = colorsForActorImageOutlines2;
          //  Debug.Log("ActorImageOutline1 color set to " + colorsForActorImageOutlines2);
        }
        else
        {
         //   Debug.Log("ActorImageOutline1 is null");
        }

        if (itemImageOutline2 != null)
        {
            itemImageOutline2.color = colorsForActorImageOutlines3;
          //  Debug.Log("ActorImageOutline2 color set to " + colorsForActorImageOutlines3);
        }
        else
        {
           // Debug.Log("ActorImageOutline2 is null");
        }

        if (itemClassOutline != null)
        {
            itemClassOutline.color = colorsForActorImageOutlines1;
          //  Debug.Log("ActorClassOutline color set to " + colorsForActorImageOutlines1);
        }
        else
        {
          //  Debug.Log("ActorClassOutline is null");
        }

        if (AvailabilityCountOutline1 != null)
        {
            AvailabilityCountOutline1.color = colorsForActorImageOutlines1;
           // Debug.Log("LevelOutline1 color set to " + colorsForActorImageOutlines1);
        }
        else
        {
//Debug.Log("LevelOutline1 is null");
        }

        // Add other outlines as necessary
    }
}

