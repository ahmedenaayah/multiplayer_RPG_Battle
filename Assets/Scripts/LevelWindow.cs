using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelWindow : MonoBehaviour
{

    //public GameObject stampImage; // Drag your stamp image here in the inspector
    //                              // Drag your level image here


    public Image levelImage;

    public Sprite classIconSpriteForHealer;
    public Sprite classIconSpriteForMage;
    public Sprite classIconSpriteForWarrior;

    public Sprite lockSpriteForHealer;
    public Sprite lockSpriteForMage;
    public Sprite lockSpriteForWarrior;


    public Sprite unlockedSpriteForHealer;
    public Sprite unlockedSpriteForMage;
    public Sprite unlockedSpriteForWarrior;

    public Image OuterMostFrameOutline;
    public Image outerFrameOutline;
    public Image outerFrameOutline1;

    public Image textBGImage;

    public Image classFrameOutline;


    public Button selectButton;

    public Image checkMark;


    public Image lockImage;

    public Image classImage;

    public TMP_Text heroName;
    public TMP_Text levelName;
    public Image levelAccomplishedImage;

    public GameObject particleEffect;

    public Color classColorLightHealer;
    public Color classColorDarkHealer;


    public Color classColorLightMage;
    public Color classColorDarkMage;


    public Color classColorLightWarrior;
    public Color classColorDarkWarrior;
    ////   public TMP_Text itemAvailabilityCountText;



    //   public Image OuterFrameOutlineOuterMost;
    //   public Image itemImageOutline;
    //   public Image itemImageOutline1;
    //   public Image itemImageOutline2;
    //   public Image itemClassOutline;
    //   public Image AvailabilityCountOutline1;
    //   public Image BGImage;
    //   public Image BGImageBackground;

    // Start is called before the first frame update
    void Start()
    {
    //    StartCoroutine(StampEffect());

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StampLevel()
    {
        StartCoroutine(StampEffect());
    }

    IEnumerator StampEffect()
    {
        // Optionally add a shaking effect
        Vector3 originalPosition = levelImage.transform.position;
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            levelImage.transform.position = originalPosition + Random.insideUnitSphere * 0.1f; // Shake intensity
            yield return null;
        }
        levelImage.transform.position = originalPosition;

        // Show the stamp image
        levelAccomplishedImage.gameObject.SetActive(true);

        // Optionally fade in the stamp image if it starts as transparent
        Image stamp = levelAccomplishedImage;
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            Color c = stamp.color;
            c.a = t; // Adjust alpha to fade in
            stamp.color = c;
            yield return null;
        }
    }
}
