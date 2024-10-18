using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Ares.Examples;
using UnityEngine.SceneManagement;
/// <summary>Represents the level up screen.</summary>
/// <remarks>This class is responsible for managing the level up screen's behavior and appearance.</remarks>

public class LevelUpScreen : MonoBehaviour
{
    [SerializeField] private Button endingScreenContinueButton;
    [SerializeField] private GameObject[] endingScreens;
    [Space]
    [SerializeField] private Slider xpSlider;
    [SerializeField] private Text xpNextThresholdText;
    [SerializeField] private BattleManager2D battleManager2D;
    [SerializeField] private GameObject levelUpScreen;

    [SerializeField] private Text xpText;
    [SerializeField] private Text hpText;
    [SerializeField] private Text igText;
    [Space]
    [SerializeField] private Text strengthText;
    [SerializeField] private Text defenseText;
    [SerializeField] private Text speedText;
    [Space]
    [SerializeField] private Text levelUpText;
    [SerializeField] private Text heroNameText;

    [SerializeField] private Image heroImage;
    [Space]
    [SerializeField] private Button continueButton;

    private int currentHeroStat;
    private int endingScreenCount = -1;



    /// <summary>Enables the tutorial.</summary>
    /// <remarks>
    /// If the tutorial is not enabled, sets up the continue button to show hero level upgrade stats and the ending screen continue button to enable the ending screen.
    /// </remarks>
    private void OnEnable()
    {
        if (PlayerPrefsConfiguration.isTutorialEnabled() == false)
        {
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(() => ShowHeroLevelUpgradeStats());

            ShowHeroLevelUpgradeStats();

            endingScreenContinueButton.onClick.RemoveAllListeners();
            endingScreenContinueButton.onClick.AddListener(() => EndingScreenEnable());

        }

    }
    /// <summary>Displays the upgrade stats of the hero.</summary>
    /// <remarks>
    /// This method retrieves the current player ID and the hero ID of the hero whose stats are to be displayed.
    /// It then retrieves the hero's current level, XP thresholds, HP, IG power, attack strength, defense strength, and speed from the player preferences.
    /// The method then sets the values of the UI elements to display the retrieved stats.
    /// If all heroes' stats have been displayed, the method sets the click event of the continue button to either go back to the map or show the ending screen.
    /// </remarks>
    private void ShowHeroLevelUpgradeStats()
    {
        //for (var i = 0; i < GameManager.Instance.HeroParticipatedIds.Count; i++)
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Click_Jigsaw_Crop_02_stereo_OneShot, 0f);
            var playerId = PlayerPrefsConfiguration.currentPlayerId;
            var heroId = GameManager.Instance.HeroParticipatedIds[currentHeroStat++];

            var heroLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, heroId.actorID);
            var XPNextThreshold = 5 * ((heroLevel + 1) * (heroLevel + 1)) - (5 * (heroLevel + 1));
            var XPPreviousThreshold = 5 * ((heroLevel) * (heroLevel)) - (5 * (heroLevel));


            //            Debug.LogError(" pre " + XPPreviousThreshold + " next " + XPNextThreshold + "....");

            xpSlider.maxValue = XPNextThreshold - XPPreviousThreshold;
            var xpSlidervalue = PlayerPrefsConfiguration.GetCurrentXpOfHero(playerId, heroId.actorID) - XPPreviousThreshold;
            StartCoroutine(TweenSliderValue(0, xpSlidervalue, 1.3f));


            xpNextThresholdText.text = "XP Next Threshold:  " + XPNextThreshold;
            xpText.text = "XP:   " + PlayerPrefsConfiguration.GetCurrentXpOfHero(playerId, heroId.actorID).ToString();
            hpText.text = "HP:   " + PlayerPrefsConfiguration.GetCurrentHpOfHero(playerId, heroId.actorID).ToString();
            igText.text = "IG:   " + PlayerPrefsConfiguration.GetIgPowerOfHero(playerId, heroId.actorID).ToString();

            strengthText.text = "Strength:   " + PlayerPrefsConfiguration.GetAttackStrengthOfHero(playerId, heroId.actorID).ToString();
            defenseText.text = "Defense:   " + PlayerPrefsConfiguration.GetDefenceStrengthOfHero(playerId, heroId.actorID).ToString();
            speedText.text = "Speed:   " + PlayerPrefsConfiguration.GetCurrentSpeedOfHero(playerId, heroId.actorID).ToString();

            levelUpText.text = "Level - " + PlayerPrefsConfiguration.GetHeroUpgradeLevel(playerId, heroId.actorID).ToString();

            // for (var j = 0; j < GameInfo.Instance.gameTeam.heroes.Length; j++)
            {
                // if (GameInfo.Instance.gameTeam.heroes[j].heroId == heroId)
                {
                    heroNameText.text = heroId.heroCharacterData.characterName;
                    heroImage.sprite = heroId.heroCharacterData.icon;
                    //break;
                }

            }

            if (currentHeroStat >= GameManager.Instance.HeroParticipatedIds.Count)
            {
                continueButton.onClick.RemoveAllListeners();

                if (PlayerPrefsConfiguration.isBossBattleEnabled())
                {
                    if (PlayerPrefsConfiguration.IsAllMapsAcomplished(PlayerPrefsConfiguration.currentPlayerId) == false)
                    {
                        continueButton.onClick.AddListener(() =>
                        {
                            //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Click_Jigsaw_Crop_02_stereo_OneShot, 0f);

                            //if (HomeScreenManager.Instance != null)
                            //{
                            //    Destroy(HomeScreenManager.Instance.gameObject);
                            //}
                            //SceneManager.LoadScene(Strings.MAIN_MENU_SCENE);

                            BackToMap();
                        });
                    }
                    else
                    {
                        continueButton.onClick.AddListener(() =>
                        {
                            gameObject.SetActive(false);
                            //EndingScreenEnable();
                            BackToMap();
                        });
                    }

                    PlayerPrefsConfiguration.SetBossBattleEnabled(false);
                }
                else
                {

                    continueButton.onClick.AddListener(() => BackToMap());


                }

            }
        }


    }
    /// <summary>Enables the next ending screen.</summary>
    /// <remarks>
    /// If there are more ending screens to show, the next one is enabled and the previous one is disabled.
    /// If there are no more ending screens to show, the main menu scene is loaded and the HomeScreenManager instance is destroyed.
    /// </remarks>
    private void EndingScreenEnable()
    {
        endingScreenCount++;

        if (endingScreenCount < endingScreens.Length)
        {
            if (endingScreenCount == 0)
            {

                endingScreens[0].transform.parent.gameObject.SetActive(true);

            }
            else
            {
                endingScreens[endingScreenCount - 1].SetActive(false);

            }
            endingScreens[endingScreenCount].SetActive(true);

        }
        else
        {
            // endingScreenContinueButton.onClick.RemoveAllListeners();
            // endingScreenContinueButton.onClick.AddListener(() =>
            // {

            //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Click_Jigsaw_Crop_02_stereo_OneShot, 0f);

            //if (HomeScreenManager.Instance != null)
            //{
            //    Destroy(HomeScreenManager.Instance.gameObject);
            //}
            //SceneManager.LoadScene(Strings.MAIN_MENU_SCENE);

            //BackToMap();
            // });
            
            SceneManager.LoadScene(Strings.MAIN_MENU_SCENE);
        }

    }
    /// <summary>Loads the main menu scene or the map scene depending on the value of "test_boss_play" in PlayerPrefs.</summary>
    /// <remarks>If "test_boss_play" is 0, the main menu scene is loaded and the HomeScreenManager instance is destroyed. Otherwise, the "IH_MAP" scene is loaded with a delay of 2 seconds.</remarks>
    private void BackToMap()
    {
        /*if (PlayerPrefs.GetInt("test_boss_play", 0) == 0)
        {
            if (HomeScreenManager.Instance != null)
            {
                Destroy(HomeScreenManager.Instance.gameObject);
            }
            SceneManager.LoadScene(Strings.MAIN_MENU_SCENE);


        }
        else*/
        {
            //SceneManager.LoadScene("IH_MAP");
            //FindObjectOfType<MapLoader>().LoadScene(Strings.MAP_SCENE, 2.0f);
        }
    }

    /// <summary>Tweens the value of a slider from a starting value to an ending value over a specified duration.</summary>
    /// <param name="from">The starting value of the slider.</param>
    /// <param name="to">The ending value of the slider.</param>
    /// <param name="time">The duration of the tween animation.</param>
    /// <returns>An IEnumerator that can be used to animate the slider value.</returns>
    private IEnumerator TweenSliderValue(float from, float to, float time)
    {
        float startTime = Time.time;

        while (Time.time - startTime < time)
        {
            xpSlider.value = from + (to - from) * (Time.time - startTime) / time;

            yield return null;
        }

        xpSlider.value = to;



    }
}
