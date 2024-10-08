//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;
//using static TeamCompositionData;

///// <summary>Represents a team composition.</summary>
//public class TeamCompostion : MonoBehaviour
//{
//    public float scrollBarValue = 0f;

//    public Scrollbar verticalScrollBar;

//    public int moveTo;
//    public float offset = 100;
//    public ScrollRect scrollRect;
//    public RectTransform content;
//    public RectTransform viewPort;

//    public float upPosition;
//    public float downPosition;

//    public List<RectTransform> scrollViewObjects = new List<RectTransform>();

//    [SerializeField] private GameObject selectTeamUI;
//    [SerializeField] private GameObject TeamDisplayUI;

//    [Header("Select Team UI")]
//    [SerializeField] private Button closeButton;
//    [SerializeField] private SelectTeamUI[] selectTeamUIs;

//    [Header("Display Team UI")]
//    [SerializeField] private Button backButton;
//    [SerializeField] private Button continueButton;
//    [SerializeField] private TextMeshProUGUI teamNameText;
//    [SerializeField] private TextMeshProUGUI teamDescriptionText;
//    [SerializeField] private TextMeshProUGUI heroesExcludeDescriptionText;
//    [SerializeField] private Image[] heroImages;

//    public TeamCompositionData teamCompositionData;

//    public Dictionary<TeamCompositionData.Team, TeamCompositionData.TeamInfo> teamMap = new Dictionary<TeamCompositionData.Team, TeamCompositionData.TeamInfo>();

//    public bool selectTeamFlag;

//    /// <summary>Represents the different states of the team composition UI.</summary>
//    public enum TeamCompositionUI
//    {
//        SelectUI, DisplayUI, None
//    }

//    [System.Serializable]
//    /// <summary>Represents the user interface for selecting a team.</summary>
//    private class SelectTeamUI
//    {
//        [SerializeField] private Image teamIcon;
//        [SerializeField] private Image batch;
//        [SerializeField] private GameObject acomplished;
//        [SerializeField] private Button selectButton;
//        [SerializeField] private TextMeshProUGUI teamNameText;
//        [SerializeField] private TextMeshProUGUI teamDescriptionText;
//        [SerializeField] private TextMeshProUGUI heroesExcludeDescriptionText;
//        [SerializeField] private Image[] heroIcons;
//        [SerializeField] private GameObject greyOut;

//        public Button SelectButton => selectButton;
//        public TextMeshProUGUI TeamNameText => teamNameText;
//        public TextMeshProUGUI TeamDescriptionText => teamDescriptionText;
//        public TextMeshProUGUI HeroesExcludeDescriptionText => heroesExcludeDescriptionText;
//        public Image[] HeroIcons => heroIcons;
//        public GameObject GreyOut => greyOut;

//        public Image TeamIcon => teamIcon;
//        public Image Batch => batch;
//        public GameObject Acomplished => acomplished;

//        public bool accomplished = false;
//        public bool currentActiveTeam = false;
//    }


//    /// <summary>Initializes the object when it is loaded.</summary>
//    /// <remarks>
//    /// This method sets the initial values of some variables, hides some UI elements, and sets the data for the team selection UI.
//    /// </remarks>
//    private void Awake()
//    {
//        selectTeamFlag = false;
//        PlayerPrefs.SetInt("test_boss_play", 1);

//        selectTeamUI.SetActive(false);
//        TeamDisplayUI.SetActive(false);
//        SetSelectTeamData();
//    }

//    /// <summary>Sets the status of the team.</summary>
//    /// <remarks>
//    /// This method sets the status of the team, including the current active team, the accomplished teams, and the greyed-out teams.
//    /// It also sets the position of the team scroll view and updates the team cells accordingly.
//    /// </remarks>
//    public void SetTeamStatus()
//    {
//        selectTeamFlag = false;

//        var playerID = PlayerPrefsConfiguration.currentPlayerId;
//        var currentTeamInfo = teamMap[PlayerPrefsConfiguration.GetCurrentActiveTeam(playerID)];

//        var fullIGTeamAccomplished = PlayerPrefsConfiguration.IsTeamAcomplished(playerID, 1);
//        var currentActiveTeamAccomplished = PlayerPrefsConfiguration.IsTeamAcomplished(playerID, currentTeamInfo.TeamID);

//        Debug.Log("full ig Team ACM " + fullIGTeamAccomplished);
//        Debug.Log(currentTeamInfo.team + "   " + currentTeamInfo.TeamID);
//        Debug.Log("  current Team  ACM " + currentActiveTeamAccomplished);


//        var pos = scrollRect.content.localPosition;
//        pos.y = PlayerPrefsConfiguration.GetTeamScrollView(playerID);
//        scrollRect.content.localPosition = pos;

//        print(" scrollRect.normalizedPosition  " + pos.y);

//        //  verticalScrollBar.value = scrollBarValue;

//        /* var scrollToObject = scrollViewObjects[moveTo];
//         upPosition = -scrollToObject.anchoredPosition.y;
//         downPosition = viewPort.rect.width - scrollToObject.anchoredPosition.y;

//         bool inView = RectTransformUtility.RectangleContainsScreenPoint(viewPort, scrollToObject.position);

//         JumpToTargetElement(scrollViewObjects[moveTo]);
//        */
//        //if(inView == false)

//        //{
//        //    if(upPosition> content.anchoredPosition.y)
//        //    {
//        //        content.anchoredPosition = new Vector2(0,upPosition);
//        //    }
//        //    else
//        //    {
//        //        content.anchoredPosition = new Vector2(0,downPosition);

//        //    }
//        //}


//        for (int i = 0; i < selectTeamUIs.Length; i++)
//        {
//            var teamCell = selectTeamUIs[i];
//            var teamInfo = teamCompositionData.TeamInfos[i];

//            teamCell.Batch.enabled = false;
//            teamCell.accomplished = false;
//            teamCell.currentActiveTeam = false;

//            teamCell.Acomplished.SetActive(false);
//            teamCell.SelectButton.gameObject.SetActive(true);

//            if (fullIGTeamAccomplished == false)
//            {
//                if (i == 0)
//                {
//                    teamCell.GreyOut.SetActive(false);
//                }
//                else
//                {
//                    teamCell.GreyOut.SetActive(true);
//                }
//            }
//            else
//            {
//                var teamAccomplished = PlayerPrefsConfiguration.IsTeamAcomplished(playerID, teamInfo.TeamID);
//                if (teamAccomplished)
//                {
//                    // if (teamInfo.TeamID == 1)
//                    {
//                        teamCell.Batch.enabled = true;
//                        //teamCell.Batch.sprite = teamInfo.Batch;
//                    }

//                    teamCell.GreyOut.SetActive(true);
//                    teamCell.currentActiveTeam = false;
//                }
//                // teamCell.Acomplished.SetActive(teamAccomplished);
//                // teamCell.SelectButton.gameObject.SetActive(!teamAccomplished);
//                // teamCell.accomplished = teamAccomplished;

//                if (teamInfo.TeamID == currentTeamInfo.TeamID || currentActiveTeamAccomplished || selectTeamFlag == true)
//                {
//                    if (selectTeamFlag == false && currentActiveTeamAccomplished == true)
//                    {
//                        PlayerPrefsConfiguration.SelectDefaultHeroes(playerID, currentActiveTeamAccomplished);
//                        selectTeamFlag = true;

//                    }

//                    teamCell.GreyOut.SetActive(false);
//                    teamCell.currentActiveTeam = true;
//                }
//                else
//                {
//                    teamCell.GreyOut.SetActive(true);
//                    teamCell.currentActiveTeam = false;
//                }
//            }
//        }
//    }
//    /// <summary>Sets the UI for team composition.</summary>
//    /// <param name="teamCompositionUI">The type of UI to set.</param>
//    /// <remarks>
//    /// If <paramref name="teamCompositionUI"/> is <see cref="TeamCompositionUI.SelectUI"/>, the select team UI is displayed and the team status is set.
//    /// If <paramref name="teamCompositionUI"/> is <see cref="TeamCompositionUI.DisplayUI"/>, the team display UI is displayed.
//    /// If <paramref name="teamCompositionUI"/> is <see cref="TeamCompositionUI.None"/>, both the select team UI and team display UI are hidden and the home screen is saved.
//    /// </remarks>
//    public void SetTeamCompositionUI(TeamCompositionUI teamCompositionUI = TeamCompositionUI.SelectUI)
//    {
//        if (teamCompositionUI == TeamCompositionUI.SelectUI)
//        {
//            SetTeamStatus();
//            selectTeamUI.SetActive(true);
//            TeamDisplayUI.SetActive(false);
//        }
//        else if (teamCompositionUI == TeamCompositionUI.DisplayUI)
//        {
//            selectTeamUI.SetActive(false);
//            TeamDisplayUI.SetActive(true);
//        }
//        else if (teamCompositionUI == TeamCompositionUI.None)
//        {
//            selectTeamUI.SetActive(false);
//            TeamDisplayUI.SetActive(false);
//        }
//    }

//    /// <summary>Sets the display of the team data.</summary>
//    /// <param name="teamName">The name of the team.</param>
//    /// <exception cref="KeyNotFoundException">Thrown when the team name is not found in the team map.</exception>
//    public void SetDisplayTeamData(TeamCompositionData.Team teamName)
//    {
//        var teamData = teamCompositionData.TeamDatas;
//        var teamInfo = teamMap[teamName];

//        scrollBarValue = scrollRect.content.localPosition.y;

//        PlayerPrefsConfiguration.SetTeamScrollView(PlayerPrefsConfiguration.currentPlayerId, scrollRect.content.localPosition.y);

//        Debug.Log(teamName + "   mmm   " + teamInfo.TeamName);

//        teamNameText.text = teamInfo.TeamName;
//        teamDescriptionText.text = teamInfo.TeamDescription;
//        heroesExcludeDescriptionText.text = teamInfo.HeroesExcludeDescription;

//        backButton.onClick.RemoveAllListeners();
//        backButton.onClick.AddListener(() => SetTeamCompositionUI(TeamCompositionUI.SelectUI));

//        for (int image = 0; image < heroImages.Length; image++)
//        {
//            var setDarkIcon = false;
//            for (int m = 0; m < teamInfo.HeroesExclude.Count; m++)
//            {
//                if (teamData[image].HeroID == teamInfo.HeroesExclude[m])
//                {
//                    setDarkIcon = true;
//                    break;
//                }
//            }
//            if (setDarkIcon)
//            {
//                heroImages[image].sprite = teamData[image].HeroDarkImage;
//            }
//            else
//            {
//                heroImages[image].sprite = teamData[image].HeroImage;
//            }
//        }

//        continueButton.onClick.RemoveAllListeners();
//        continueButton.onClick.AddListener(() =>
//        {
//            Timer.Instance.TimerStart(PlayerPrefsConfiguration.currentPlayerId);

//            SelectTeam(teamInfo);
//            if (PlayerPrefsConfiguration.IsNaniNovelLoadedFirstTime(PlayerPrefsConfiguration.currentPlayerId))
//            {
//                SceneManager.LoadScene(Strings.MAP_SCENE);
//            }
//            else
//            {
//            }

//        });

//    }
//    /// <summary>Sets the data for the team selection UI.</summary>
//    /// <remarks>
//    /// This method sets up the team selection UI by adding listeners to the close button and select buttons, and populating the UI with data from the team composition data.
//    /// </remarks>
//    private void SetSelectTeamData()
//    {
//        var playerID = PlayerPrefsConfiguration.currentPlayerId;
//        closeButton.onClick.RemoveAllListeners();
//        closeButton.onClick.AddListener(() => SetTeamCompositionUI(TeamCompositionUI.None));

//        teamMap.Add(TeamCompositionData.Team.None, teamCompositionData.TeamInfos[0]);

//        for (int i = 0; i < selectTeamUIs.Length; i++)
//        {
//            var team = selectTeamUIs[i];
//            var teamData = teamCompositionData.TeamDatas;
//            var teamInfo = teamCompositionData.TeamInfos[i];

//            teamMap.Add(teamInfo.team, teamInfo);

//            team.TeamNameText.text = teamInfo.TeamName;
//            team.TeamDescriptionText.text = teamInfo.TeamDescription;
//            team.HeroesExcludeDescriptionText.text = teamInfo.HeroesExcludeDescription;
//            team.TeamIcon.sprite = teamInfo.TeamIcon;


//            for (int icon = 0; icon < team.HeroIcons.Length; icon++)
//            {
//                var setDarkIcon = false;
//                for (int m = 0; m < teamInfo.HeroesExclude.Count; m++)
//                {
//                    if (teamData[icon].HeroID == teamInfo.HeroesExclude[m])
//                    {
//                        setDarkIcon = true;
//                        break;
//                    }
//                }
//                if (setDarkIcon)
//                {
//                    team.HeroIcons[icon].sprite = teamData[icon].HeroDarkIcon;
//                }
//                else
//                {
//                    team.HeroIcons[icon].sprite = teamData[icon].HeroIcon;
//                }
//            }

//            team.SelectButton.onClick.RemoveAllListeners();
//            team.SelectButton.onClick.AddListener(() =>
//            {
//                SetTeamCompositionUI(TeamCompositionUI.DisplayUI);


//                SetDisplayTeamData(teamInfo.team);

//            });
//        }
//    }

//    /// <summary>Selects a team and sets the selected heroes for the team.</summary>
//    /// <param name="teamInfo">The team to be selected.</param>
//    /// <remarks>
//    /// This method sets the availability of all heroes to true, then sets the availability of heroes in the excluded list to false.
//    /// It then selects the first three available heroes as the selected heroes for the team.
//    /// If the current player has previously selected a non-default team, the method resets the map and sets the deleted profile ID.
//    /// </remarks>
//    private void SelectTeam(TeamInfo teamInfo)
//    {

//        Debug.Log(PlayerPrefsConfiguration.GetCurrentActiveTeam(PlayerPrefsConfiguration.currentPlayerId) + "  pre mmm   " + PlayerPrefsConfiguration.GetCurrentActiveTeamID(PlayerPrefsConfiguration.currentPlayerId));

//        for (int h = 1; h <= 11; h++)
//        {
//            PlayerPrefsConfiguration.SetHeroAvailability(h, true);
//        }
//        for (int m = 0; m < teamInfo.HeroesExclude.Count; m++)
//        {
//            PlayerPrefsConfiguration.SetHeroAvailability(teamInfo.HeroesExclude[m], false);
//        }

//        var hero1Selected = false;
//        var hero2Selected = false;
//        var hero3Selected = false;
//        var playerID = PlayerPrefsConfiguration.currentPlayerId;

//        if (PlayerPrefsConfiguration.IsDefaultHeroesSelected(playerID) == false)
//        {
//            //for (int i = 2; i <= 7; i++)
//            //{
//            //    PlayerPrefsConfiguration.SetTeamAcomplishment(playerID, i, false);
//            //}

//            var currentTeamInfo = teamMap[PlayerPrefsConfiguration.GetCurrentActiveTeam(playerID)];

//            print(currentTeamInfo.team + "   current team.......");

//            if (PlayerPrefsConfiguration.IsTeamAcomplished(playerID, currentTeamInfo.TeamID))
//            {
//                print("map reset after accomplishmebny.....");
//                PlayerPrefsConfiguration.SetCurrentMapID(playerID, 0, "Reset Map after new team selection");

//                PlayerPrefs.SetInt(GetDeletedProfileIdName(playerID), 1);
//            }


//            PlayerPrefsConfiguration.SelectDefaultHeroes(playerID, false);

//            for (int h = 1; h <= 11; h++)
//            {
//                if (hero1Selected == false && hero2Selected == false && hero3Selected == false)
//                {
//                    if (PlayerPrefsConfiguration.IsHeroAvailable(h))
//                    {
//                        //  Debug.Log("Hero One ID -  " + h);
//                        PlayerPrefsConfiguration.SetSelectedHero1(playerID, h, false, true);
//                        hero1Selected = true;
//                    }
//                }
//                else if (hero1Selected == true && hero2Selected == false && hero3Selected == false)
//                {
//                    if (PlayerPrefsConfiguration.IsHeroAvailable(h))
//                    {
//                        //                                Debug.Log("Hero Two ID -  " + h);

//                        PlayerPrefsConfiguration.SetSelectedHero2(playerID, h, false, true);
//                        hero2Selected = true;
//                    }
//                }
//                else if (hero1Selected == true && hero2Selected == true && hero3Selected == false)
//                {
//                    if (PlayerPrefsConfiguration.IsHeroAvailable(h))
//                    {
//                        //  Debug.Log("Hero Three ID -  " + h);

//                        PlayerPrefsConfiguration.SetSelectedHero3(playerID, h, false, true);
//                        hero3Selected = true;
//                        break;
//                    }
//                }

//            }
//        }



//    }
//    private const string deletedProfileIdName = "DeletedProfileId";

//    /// <summary>Generates the name of a deleted profile ID.</summary>
//    /// <param name="id">The ID of the deleted profile.</param>
//    /// <returns>The name of the deleted profile ID.</returns>
//    private string GetDeletedProfileIdName(int id)
//    {
//        return deletedProfileIdName + id.ToString();
//    }
//}
