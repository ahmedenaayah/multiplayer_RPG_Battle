using Ares.Examples;
using DaiMangou.ProRadarBuilder.Editor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelWindow : MonoBehaviour
{ 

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

    public Text heroName;
    public  Text levelName;
    public Image levelAccomplishedImage;
    public Image fadeImage;
    public GameObject levelLockParent;


    public GameObject particleEffect;

    public Color classColorLightHealer;
    public Color classColorDarkHealer;


    public Color classColorLightMage;
    public Color classColorDarkMage;


    public Color classColorLightWarrior;
    public Color classColorDarkWarrior;

    public swipe swipeScript;
    private LevelWindow nextWorldWindow;
  
    public void WorldAccomplished(swipe swipeScript, LevelWindow nextWorldWindow)
    {
        swipeScript.audioSource.PlayOneShot(swipeScript.stampOpenSound);

        levelAccomplishedImage.gameObject.SetActive(false);
        levelAccomplishedImage.transform.localScale = new Vector3(2, 2, 2);
        fadeImage.enabled = false;

        this.swipeScript = swipeScript;
        this.nextWorldWindow = nextWorldWindow;

        swipeScript.eventSystemObject.SetActive(false);
        StartCoroutine(StampEffect()); 
    }

    IEnumerator StampEffect()
    {


        if (nextWorldWindow)
        {
            nextWorldWindow.levelLockParent.SetActive(true);
        }
        yield return new WaitForSeconds(0.4f);

        levelAccomplishedImage.gameObject.SetActive(true);

        iTween.ScaleTo(levelAccomplishedImage.gameObject, iTween.Hash(
                  "scale", Vector3.one,           // Target scale (zero for scale down)
                  "time", 0.25f,       // Duration of the effect
                  "easetype", iTween.EaseType.linear // Linear easing for smooth constant speed
              ));
        yield return new WaitForSeconds(0.26f);

        iTween.ShakePosition(swipeScript.shakeParentObject, iTween.Hash(
           "amount", new Vector3(0.2f,0.2f, 0f),   // The intensity of the shake on each axis
           "time", 0.4f,      // Duration of the shake effect
           "easetype", iTween.EaseType.linear // Linear easing for consistent shake
       ));
        swipeScript.audioSource.PlayOneShot(swipeScript.stampSound);

        yield return new WaitForSeconds(0.8f);
       // fadeImage.enabled = true;

        if (PlayerPrefsConfiguration.HasAllHeroesUnlocked())
        {
            yield return new WaitForSeconds(0.5f);
            PlayerPrefsConfiguration.NewMapUnlockStatus(false);
            swipeScript.Referesh();
            var obj = nextWorldWindow.transform.GetChild(0);
            if (obj)
            {
                iTween.Stop(obj.gameObject);
                iTween.ScaleTo(obj.gameObject, iTween.Hash(
          "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
          "time", 0.5f,
          "easeType", iTween.EaseType.easeInOutSine,
          "loopType", iTween.LoopType.pingPong
        ));
            }
            // BattleManager2D.IsFinalBattle = true;
            // SceneLoader.Instance.LoadScene(Strings.POST_FINAL_BOSS_BATTLE_SCENE);

        }
        else
        {

            swipeScript.Referesh();

            yield return new WaitForSeconds(0.7f);
            if (nextWorldWindow)
            {
                nextWorldWindow.levelLockParent.SetActive(false);


                var obj = nextWorldWindow.transform.GetChild(0);
                if (obj)
                {
                    iTween.Stop(obj.gameObject);
                    iTween.ScaleTo(obj.gameObject, iTween.Hash(
              "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
              "time", 0.5f,
              "easeType", iTween.EaseType.easeInOutSine,
              "loopType", iTween.LoopType.pingPong
            ));
                }
            }

        }

        swipeScript.eventSystemObject.SetActive(true);

    }
    public void DisableExtraStuffForAutoScroll()
    {
        levelAccomplishedImage.gameObject.SetActive(false);
        levelLockParent.SetActive(false);
        fadeImage.enabled = false;
    }

}
