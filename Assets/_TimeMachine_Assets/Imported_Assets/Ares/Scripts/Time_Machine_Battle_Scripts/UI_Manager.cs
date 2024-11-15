using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class UI_Manager : MonoBehaviour
{
    [SerializeField] private ScreenFlowConfig victoryScreenInputFlow;
    [SerializeField] private ScreenFlowConfig defeatScreenInputFlow;

    [SerializeField] private GameObject eventSystemObject;
    [SerializeField] private Ares.Examples.BattleManager2D battleManager2D;
    [SerializeField] private Button mapButtonWon;
    [SerializeField] private Button mapButtonLoose;

    [Header("Battle Defeat UI")]
    [SerializeField] private GameObject battleDefeatUI;
    [SerializeField] private GameObject shakeBGBattleLoseUI;
    [SerializeField] private GameObject defeatObject;
    [SerializeField] private TextMeshProUGUI defeatText;

    [SerializeField] private RawImage[] stars;

    [SerializeField] private Button replayButtonBattleLoseUI;
    [SerializeField] private Button mainMenuButtonBattleLoseUI;
    [SerializeField] private Button skipButtonBattleLoseUI;
    [Header("END")]

    [Header("Battle Won UI")]
    [SerializeField] private GameObject battleWonUI;
    [SerializeField] private GameObject shakeBG;
    [SerializeField] private GameObject winObject;
    [SerializeField] private GameObject sunRaysRotateObject;
    [SerializeField] private GameObject shiningObject;

    [SerializeField] private TextMeshProUGUI wonText;
    [SerializeField] private TextMeshProUGUI starsCountText;

    [SerializeField] private RawImage star1;
    [SerializeField] private RawImage star2;
    [SerializeField] private RawImage star3;
    [SerializeField] private Button continueButtonBattleWonUI;
    [Header("END")]
      
    [SerializeField] private GameObject tempObjects;
    public static bool isBattleRestart = false;

    private Vector2 continueButtonOriginalPosition;
    private bool isUIOpened;

    private string[] winMessages = {
    "Victory! The heroes prevailed!",
    "Congratulations! The heroes stand victorious!",
    "Triumph! The battle is won!",
    "Success! The enemies are defeated!",
    "Well done! The heroes have emerged victorious!",
    "The heroes have triumphed over all odds!",
    "Victory achieved! The battle is over!",
    "The heroes conquered the foes!",
    "Congratulations! You have claimed victory!",
    "Glory is yours! The heroes have won!"
};

    private string[] defeatMessages = {
    "Defeat! All heroes have fallen...",
    "All HPs depleted. The battle is lost...",
    "The heroes have been defeated...",
    "Game over. The battle is lost.",
    "The enemies have triumphed over the heroes.",
    "All heroes have fallen in battle.",
    "The heroes could not prevail...",
    "Defeat... The journey ends here.",
    "The battle is lost, but hope is not...",
    "The heroes were overwhelmed by the enemy."
};



    public static UI_Manager Instance;
    #region OTHER
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        tempObjects.SetActive(CSV_DATA_LOADER.enableBattleButtons);


        isUIOpened = false;

        mapButtonLoose.onClick.RemoveAllListeners();
        mapButtonWon.onClick.RemoveAllListeners();

        replayButtonBattleLoseUI.onClick.RemoveAllListeners();
        mainMenuButtonBattleLoseUI.onClick.RemoveAllListeners();

        continueButtonBattleWonUI.onClick.RemoveAllListeners();
        skipButtonBattleLoseUI.onClick.RemoveAllListeners();

      
            //Testing
            mapButtonWon.onClick.AddListener(() =>
        {
            if (!battleManager2D.isFinalBattle)
            {
                if (PlayerPrefsConfiguration.isBossBattleEnabled())
                {
                    PlayerPrefsConfiguration.NewMapUnlockStatus(true);
                }
            }
            PlayerPrefsConfiguration.SetBattleWonStatus(true);
            InvokeBattleWonUI();
              
        });

        mapButtonLoose.onClick.AddListener(() =>
        {
            PlayerPrefsConfiguration.SetBattleWonStatus(false);        
            InvokeBattleLoseUI();

        });
        //END

        replayButtonBattleLoseUI.onClick.AddListener(() =>
        {
            ReplayBattle();
            RemoveButtonListeners();

        });

        mainMenuButtonBattleLoseUI.onClick.AddListener(() =>
        {
            SwitchToMainMenu();
            RemoveButtonListeners();

        });

        continueButtonBattleWonUI.onClick.AddListener(() =>
        {
            if (battleManager2D.isFinalBattle)
            {
                SwitchToMainMenu();
            }
            else
            {
                ContinueToMap();
            }
            RemoveButtonListeners();

        });

        skipButtonBattleLoseUI.onClick.AddListener(() =>
        {
            GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Reward, SkipBattleOnAdWatched);
        });
        

        DisableWinElements();
        DisableDefeatElements();

    }


    private void Update()
    {
        if(CSV_DATA_LOADER.isRecordModeEnabled)
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                battleManager2D.battle.CleanUpBattleOnGoingBack();
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else if(Input.GetKeyDown(KeyCode.E))
            {
                battleManager2D.battle.CleanUpBattleOnGoingBack();
                SceneManager.LoadScene(Strings.MAIN_SCENE); 
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                CSV_DATA_LOADER.isRecordModeEnabled = true;
            }
        }
    }

    private void SkipBattleOnAdWatched()
    {
        if (!battleManager2D.isFinalBattle)
        {
            if (PlayerPrefsConfiguration.isBossBattleEnabled())
            {
                PlayerPrefsConfiguration.NewMapUnlockStatus(true);
            }
        }
        PlayerPrefsConfiguration.SetBattleWonStatus(true);
        isUIOpened = false;

        InvokeBattleWonUI();
    }
    private void ContinueToMap()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Distinct_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack();

        //PlayerPrefsConfiguration.SetBattleWonStatus(true);
        PlayerPrefsConfiguration.SetIsTransitionFromMap(true);
        SceneLoader.Instance.LoadScene(PlayerPrefsConfiguration.GetCurrentWorldName());
    }


    private void SwitchToMainMenu()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Distinct_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack();
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
    }

    private void ReplayBattle()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.SCRAPE_Metal_on_Metal_Cling_Short_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack();
        isBattleRestart = true;
        print("CLICK TO RESTART GAME......."); 
        SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RemoveButtonListeners()
    {
        mapButtonLoose.onClick.RemoveAllListeners();
        mapButtonWon.onClick.RemoveAllListeners();

        replayButtonBattleLoseUI.onClick.RemoveAllListeners();
        mainMenuButtonBattleLoseUI.onClick.RemoveAllListeners();

        continueButtonBattleWonUI.onClick.RemoveAllListeners();
        skipButtonBattleLoseUI.onClick.RemoveAllListeners();

    }
    #endregion

    #region WIN SCREEN
    public void InvokeBattleWonUI()
    {
        if(isUIOpened)
        {
            return;
        }
        if (battleManager2D.isFinalBattle)
        {
            PlayerPrefsConfiguration.SetFinalBossDefeatStatus(true);
        }

      if(AudioManager.Instance) AudioManager.Instance.PlayWinMusic();
        ScreenFlowManager.SetScreen(victoryScreenInputFlow);

        isUIOpened = true;
        tempObjects.SetActive(false);
        // questItemNumberText.text = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID().ToString();
        BattleWon(2);


    }
    private void DisableWinElements()
    {
        continueButtonOriginalPosition = continueButtonBattleWonUI.GetComponent<RectTransform>().anchoredPosition;

        battleWonUI.SetActive(false);
        winObject.SetActive(false);
        shakeBG.SetActive(false);
        sunRaysRotateObject.SetActive(false);
        shiningObject.SetActive(false);
        star1.gameObject.SetActive(false);
        star2.gameObject.SetActive(false);
        star3.gameObject.SetActive(false);
        continueButtonBattleWonUI.gameObject.SetActive(false);
    }
    private void BattleWon(int starsCount)
    {
        GoogleAdsManager.Instance.EnableGamePlayAds();
        StartCoroutine(WinSequence(starsCount));
    }

    private IEnumerator WinSequence(int starsCount)
    {
        DisableDefeatElements();
        eventSystemObject.SetActive(false);
        DisableWinElements();
        battleWonUI.SetActive(true);
        shakeBG.gameObject.SetActive(true);

        yield return StartCoroutine(TypeText(true));

        yield return new WaitForSeconds(0.35f);

        winObject.transform.localScale = new Vector3(10, 10);
        winObject.SetActive(true);
        var stampTime = 0.15f;
        iTween.ScaleTo(winObject, iTween.Hash(
            "scale", Vector3.one,
            "time", stampTime,
            "easeType", iTween.EaseType.linear
        ));
        yield return new WaitForSeconds(stampTime + 0.15f);

        shakeBG.SetActive(true);
        iTween.ShakePosition(shakeBG, iTween.Hash(
            "amount", new Vector3(10f, 10f, 0f),
            "time", 0.5f,
            "easeType", iTween.EaseType.easeOutQuad
        ));

        shiningObject.SetActive(true);

        sunRaysRotateObject.SetActive(true);
        iTween.RotateBy(sunRaysRotateObject, iTween.Hash(
            "z", 0.5f,
            "time", 5f,
            "loopType", iTween.LoopType.loop,
            "easeType", iTween.EaseType.linear
        ));

       // yield return StartCoroutine(ShowStars(starsCount));

        yield return new WaitForSeconds(0.4f);

        SlideInContinueButton();

        yield return new WaitForSeconds(0.5f);
        eventSystemObject.SetActive(true);
       
        GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Interstitial);
    }


    private IEnumerator ShowStars(int starsCount)
    {
        // Enable stars one by one with pop-up animation
        RawImage[] stars = { star1, star2, star3 };
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].gameObject.SetActive(true);
            stars[i].transform.localScale = Vector3.zero;

            // Set star color to gold or gray based on the star count
            stars[i].color = (i < starsCount) ? Color.yellow : Color.gray;

            // Animate the star popping up
            iTween.ScaleTo(stars[i].gameObject, iTween.Hash(
                "scale", Vector3.one,
                "time", 0.15f,
                "easeType", iTween.EaseType.easeOutBack
            ));

            yield return new WaitForSeconds(0.4f); // Delay between star animations
        }
    }

    private void SlideInContinueButton()
    {
        // Set initial position off the screen (right side)
        RectTransform buttonRectTransform = continueButtonBattleWonUI.GetComponent<RectTransform>();
        buttonRectTransform.anchoredPosition = new Vector2(1000f, continueButtonOriginalPosition.y);

        // Slide the button into its original position
        continueButtonBattleWonUI.gameObject.SetActive(true);

        // Use iTween.ValueTo to animate the anchored position manually
        iTween.ValueTo(gameObject, iTween.Hash(
            "from", buttonRectTransform.anchoredPosition.x,
            "to", continueButtonOriginalPosition.x,
            "time", 0.5f,
            "easetype", iTween.EaseType.easeOutExpo,
            "onupdate", "UpdateButtonPosition"
        ));
    }

    private void UpdateButtonPosition(float newValue)
    {
        // Update the anchored position of the button based on the new value
        RectTransform buttonRectTransform = continueButtonBattleWonUI.GetComponent<RectTransform>();
        buttonRectTransform.anchoredPosition = new Vector2(newValue, continueButtonOriginalPosition.y);
    }
    #endregion


    #region DEFEAT SCREEN
    public void InvokeBattleLoseUI()
    {
        if (isUIOpened)
        {
            return;
        }

        ScreenFlowManager.SetScreen(defeatScreenInputFlow);

        isUIOpened = true;
        tempObjects.SetActive(false);
        StartCoroutine(DefeatSequence());

    }

    private void DisableDefeatElements()
    {
        battleDefeatUI.SetActive(false);
        defeatObject.SetActive(false);
        shakeBGBattleLoseUI.SetActive(false);
        foreach (var star in stars) star.gameObject.SetActive(false);
        mainMenuButtonBattleLoseUI.gameObject.SetActive(false);
        skipButtonBattleLoseUI.gameObject.SetActive(false);
        replayButtonBattleLoseUI.gameObject.SetActive(false);
    }
     
    private IEnumerator DefeatSequence()
    {
        eventSystemObject.SetActive(false);
        DisableDefeatElements();

        battleDefeatUI.SetActive(true);
        shakeBGBattleLoseUI.gameObject.SetActive(true);

        yield return StartCoroutine(TypeText(false));

        yield return new WaitForSeconds(0.35f);

        defeatObject.transform.localScale = new Vector3(10, 10);
        defeatObject.SetActive(true);
        var stampTime = 0.15f;
        iTween.ScaleTo(defeatObject, iTween.Hash(
            "scale", Vector3.one,
            "time", stampTime,
            "easeType", iTween.EaseType.linear
        ));
        yield return new WaitForSeconds(stampTime + 0.15f);

        shakeBGBattleLoseUI.SetActive(true);
        iTween.ShakePosition(shakeBGBattleLoseUI, iTween.Hash(
            "amount", new Vector3(10f, 10f, 0f),
            "time", 0.5f,
            "easeType", iTween.EaseType.easeOutQuad
        ));
        yield return new WaitForSeconds(0.3f);

       // foreach (var star in stars) star.gameObject.SetActive(true);

       // yield return new WaitForSeconds(0.6f);

        replayButtonBattleLoseUI.transform.localScale = Vector3.zero;
        mainMenuButtonBattleLoseUI.transform.localScale = Vector3.zero;

        replayButtonBattleLoseUI.gameObject.SetActive(true);
        mainMenuButtonBattleLoseUI.gameObject.SetActive(true);

        iTween.ScaleTo(replayButtonBattleLoseUI.gameObject, iTween.Hash(
       "scale", Vector3.one,
       "time", 0.5f,
       "easeType", iTween.EaseType.easeOutBack
   ));

        iTween.ScaleTo(mainMenuButtonBattleLoseUI.gameObject, iTween.Hash(
            "scale", Vector3.one,
            "time", 0.5f,
            "delay", 0.2f, // Delay for staggered animation
            "easeType", iTween.EaseType.easeOutBack
        ));

        skipButtonBattleLoseUI.gameObject.SetActive(!battleManager2D.isFinalBattle);


        yield return new WaitForSeconds(0.5f);

        eventSystemObject.SetActive(true);
        if (!battleManager2D.isFinalBattle)
        {
            iTween.ScaleTo(skipButtonBattleLoseUI.gameObject, iTween.Hash(
       "scale", Vector3.one * 1.04f, // Slightly larger scale for highlight
       "time", 0.3f,
       "easeType", iTween.EaseType.easeInOutSine,
       "loopType", iTween.LoopType.pingPong
   ));
        }
        GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Interstitial);
        //isUIOpened = false;
        //tempObjects.SetActive(true);
    }


    #endregion


    private IEnumerator TypeText(bool won)
    {
        string text = won ? winMessages[Random.Range(0, winMessages.Length)] : defeatMessages[Random.Range(0, defeatMessages.Length)];
        var textComp = won ? wonText : defeatText;
        textComp.text = "";
        foreach (char letter in text)
        {
            textComp.text += letter;
            yield return new WaitForSeconds(0.025f); // Typing speed
        }
    }
}
