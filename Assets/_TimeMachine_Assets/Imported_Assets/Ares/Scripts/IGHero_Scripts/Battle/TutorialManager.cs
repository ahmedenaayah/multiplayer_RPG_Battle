using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Ares.Examples;
using TMPro;

/// <summary>Manages the tutorial.</summary>
public class TutorialManager : MonoBehaviour
{
    public Text centerAlighnedText;
    public TMP_Text tmpText; // Assign DialogueText in the Inspector

    public GameObject uiBars;
    public Button hintButton;
    public GameObject hintScreen;
    public int[] villainsTargetSort;
    [SerializeField] private Image chartImage;

    [SerializeField] private GameObject actorTypeInstructionUI;
    [SerializeField] private Button actorTypeUiBackButton;
    [SerializeField] private Button forwardButton;
    [SerializeField] private GameObject forwardButtonDisable;
    [SerializeField] private GameObject backwardButtonDisable;


    [SerializeField] private Button backwardButton;
    [SerializeField] private Text actorTypeInstructionText;
    public int currentActorTypeInstructionCount = 0;



    [SerializeField] private GameObject[] UI_Profiles;


    [SerializeField] private HeroVillainTypeInstructionsInfo[] heroVillainTypeInstructionsInfo;

    [SerializeField] private BattleManager2D battleManager2D;
    [SerializeField] private Transform helpArrow;

    [SerializeField] private GameObject instructionUI;
    [SerializeField] private GameObject backgroundHideUI;

    [SerializeField] private Button instructionContinueButton;
    [SerializeField] private Text instructionText;
    [SerializeField] private InstructionsInfo[] instructionsInfos;
    [SerializeField] private AbilityButton[] instructionButtons;
    //[SerializeField] private Button backButton;
    [SerializeField] private GameObject healImage;


    public int currentInstructionCount = 0;
    public int currentInstructionButtonCount = 0;

    public static bool enableInstructionDuringBattle;
    public static InstrucionType instructionsOf;

    public static bool targetSelectEvent;
    public static bool VillainCanUseSpecialAttack;
    public static bool villainCanAttackRandomHero;

    public static bool hitPlasma;
    public static int tutorialTargetSelectFlag = 0;
    public static bool exitToxyFromBattle;
    private int fontSize;

    private bool tutorialBattle;

    public static bool tutorialInProgress;

    private static TutorialManager Instance;

    [HideInInspector] public static UnityEvent OnInstructionsNeeded;

    public GestureTutorial currentGestureTutorial = GestureTutorial.None;

    /// <summary>Enumerates the types of game events that can occur.</summary>
    public enum InstrucionType
    {
        AbilitySelectEvent, TargetSelectEvent, HeroTurnEvent, VillainTurnEvent, None
    }


    [System.Serializable]
    /// <summary>Represents information about instructions.</summary>
    /// <remarks>This is a struct type.</remarks>
    private struct InstructionsInfo
    {
        [TextArea(5, 20)] public string instruction;
        public bool centerAlign;

        public bool replaceName;

        public InstrucionType instrucionType;
        public AbilityButton abilityButton;
        public int[] itemIds;
        public GestureTutorial gestureTutorial;



        public GameObject[] highlightUI;
        public bool enableChartInstruction;

        public bool exitToxy;
        public bool hitPlasma;
        public bool hitRandom;

        public bool finalTutorialsStarts;

    }

    [System.Serializable]
    /// <summary>Contains information about a hero or villain type's instructions.</summary>
    /// <remarks>This is a struct, which is a value type.</remarks>
    private struct HeroVillainTypeInstructionsInfo
    {
        [TextArea(6, 30)] public string instruction;

        public Sprite instrucionImage;
    }

    /// <summary>Represents the different types of gestures used in the tutorial.</summary>
    public enum GestureTutorial
    {
        None,
        attack,
        specialAttack,
        heal,
        defend,
        shield,
        CombatButton,
    }

    /// <summary>Initializes the instance of the class.</summary>
    /// <remarks>
    /// This method sets the instance of the class to the current instance, initializes the tutorialBattle variable
    /// by checking if the tutorial is enabled in the player preferences, and sets the tutorialInProgress variable
    /// to true if tutorialBattle is true, and false otherwise. It also calls the ResetUIProfiles method.
    /// </remarks>
    private void Awake()
    {
        Instance = this;

        tutorialTargetSelectFlag = 0;


        tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();
        tutorialInProgress = tutorialBattle ? true : false;

        ResetUIProfiles();
    }


    /// <summary>Starts the game.</summary>
    /// <remarks>If the tutorial is enabled, it starts the tutorial. Otherwise, it stops the instructions and actor type instructions.</remarks>
    private void Start()
    {
        if (PlayerPrefsConfiguration.isTutorialEnabled() == true)
        {
            StartTutorial();

        }
        else
        {
            StopInstructions();
            StopActorTypeInstructions();
        }
    }
    private bool skipFlag = false;

    /// <summary>Sets the skip flag to true and updates the current instruction count.</summary>
    /// <remarks>
    /// If the current instruction is an ability select event, villain turn event, or hero turn event, enables instructions during battle.
    /// </remarks>
    public static void SkipTutorial()
    {
        if (Instance.skipFlag == false)
        {
            Instance.skipFlag = true;

            instructionsOf = (Instance.currentInstructionCount + 1) < Instance.instructionsInfos.Length ? Instance.instructionsInfos[Instance.currentInstructionCount + 1].instrucionType : InstrucionType.None;


            if (instructionsOf == InstrucionType.AbilitySelectEvent || instructionsOf == InstrucionType.VillainTurnEvent || instructionsOf == InstrucionType.HeroTurnEvent)
            {
                enableInstructionDuringBattle = true;
            }
            else
            {
                enableInstructionDuringBattle = false;
            }
            Instance.currentInstructionCount++;


        }
    }
    /// <summary>Enables the tutorial for selecting a villain.</summary>
    /// <remarks>
    /// If the skip flag is set, the current instruction count is decremented.
    /// </remarks>
    public static void EnableSelectVillainTutorial()
    {
        if (Instance.skipFlag)
        {
            Instance.currentInstructionCount--;
        }
    }

    /// <summary>Gets the IDs of the items associated with the current tutorial step.</summary>
    /// <returns>An array of integers representing the IDs of the items associated with the current tutorial step.</returns>
    public static int[] GetCurrentTutorialItemsId()
    {
        return Instance.instructionsInfos[Instance.currentInstructionCount - 1].itemIds;
    }

    /// <summary>Starts the tutorial.</summary>
    /// <remarks>
    /// This method sets up the tutorial UI and initializes the tutorial instructions.
    /// </remarks>    
    private void StartTutorial()
    {
        var btnImage = hintButton.GetComponent<Image>();
        Color btnColor = btnImage.color;
        btnColor.a = btnColor.a / 2;
        btnImage.color = btnColor;

        hintButton.interactable = false;

        StopActorTypeInstructions();
        //  fontSize = instructionText.fontSize;

        OnInstructionsNeeded = new UnityEvent();
        OnInstructionsNeeded.AddListener(() => ShowInstructions("OnInstructionsNeeded Call Back"));

        instructionContinueButton.onClick.RemoveAllListeners();
        instructionContinueButton.onClick.AddListener(() => ShowInstructions("instructionContinueButton CALL BACK"));

        instructionUI.SetActive(true);
        backgroundHideUI.SetActive(true);

        instructionText.text = instructionsInfos[0].instruction;

        currentInstructionCount = 1;
        // currentInstructionButtonCount = 0;
        VillainCanUseSpecialAttack = false;

        actorTypeUiBackButton.onClick.RemoveAllListeners();
        actorTypeUiBackButton.onClick.AddListener(() =>
        {
            StopActorTypeInstructions();
            instructionUI.SetActive(true);

            ShowInstructions("continue after chart tutorial");
        });
    }


    /// <summary>Starts the tutorial for selecting hero or villain type.</summary>
    /// <remarks>
    /// This method pauses the gameplay, displays the actor type instruction UI, and sets up the forward and backward buttons to show the instructions.
    /// </remarks>
    public void StartHeroVillainTypeTutorial()
    {
        Debug.LogError("... StartHeroVillainTypeTutorial Help");
        PauseGamePlay(true);


        actorTypeInstructionUI.SetActive(true);
        currentActorTypeInstructionCount = -1;

        ShowHeroVillainTypeInstructions(true);

        forwardButton.onClick.RemoveAllListeners();
        forwardButton.onClick.AddListener(() => ShowHeroVillainTypeInstructions(true));

        backwardButton.onClick.RemoveAllListeners();
        backwardButton.onClick.AddListener(() => ShowHeroVillainTypeInstructions(false));

    }
    /// <summary>Handles the event of closing the combat button.</summary>
    /// <remarks>
    /// If there are still instructions to be shown, the current gesture tutorial is set to none and the instructions for the ability button close event are shown.
    /// </remarks>
    public static void CombatButtonCloseEvent()
    {
        if (Instance.currentInstructionCount != 0 || Instance.currentInstructionCount < Instance.instructionsInfos.Length)
        {
            Instance.currentGestureTutorial = GestureTutorial.None;
            Instance.ShowInstructions("Ability button close event ");
        }
    }

    /// <summary>Displays the next instruction in the tutorial.</summary>
    /// <param name="cameFrom">The previous instruction.</param>
    /// <remarks>This method displays the next instruction in the tutorial. It also handles various events and UI elements that are part of the tutorial, such as highlighting UI elements, pausing gameplay, and enabling/disabling buttons.</remarks>
    public void ShowInstructions(string cameFrom)
    {
        Debug.Log(" from  " + cameFrom);
        if (currentInstructionCount < 0 || currentInstructionCount >= instructionsInfos.Length)
        {
            PlayerPrefsConfiguration.SetTutorialBattleStatus(PlayerPrefsConfiguration.currentPlayerId, true);

            uiBars.SetActive(false);
            StopInstructions();
            return;
        }
        if (instructionsInfos[currentInstructionCount].enableChartInstruction)
        {
            StopInstructions();
            // StartHeroVillainTypeTutorial();
            instructionsInfos[currentInstructionCount].enableChartInstruction = false;

            var btnImage = hintButton.GetComponent<Image>();
            Color btnColor = btnImage.color;
            btnColor.a = 255;
            btnImage.color = btnColor;

            hintButton.interactable = true;

            hintButton.onClick.RemoveAllListeners();
            hintButton.onClick.AddListener(() =>
            {
                hintScreen.SetActive(false);
                StartHeroVillainTypeTutorial();
                hintButton.onClick.RemoveAllListeners();


            });

            for (var i = 0; i < instructionButtons.Length; i++)
            {
                instructionButtons[i].interactable = false;
            }
            return;
        }

        if (instructionsInfos[currentInstructionCount].finalTutorialsStarts)
        {
            print("<<<<<<<<<<<<<...");
            HandleActorGestureCollider(true);
            StopInstructions();
            instructionsInfos[currentInstructionCount].finalTutorialsStarts = false;
            return;
        }
        if ((Instance.currentInstructionCount + 1) < Instance.instructionsInfos.Length)
        {
            if (instructionsInfos[currentInstructionCount + 1].finalTutorialsStarts)
            {
                tutorialInProgress = false;
                battleManager2D.GestureButtonAccessibility(true);

            }
        }
        if (currentInstructionCount == 8)
        {
            //  instructionText.fontSize = 32;//32
        }
        else
        {
            //  instructionText.fontSize = fontSize;
        }

        if (currentInstructionCount == 9)
        {
            //    Debug.LogError("MIDDLE LEFFF");
            //instructionText.alignment = TextAnchor.MiddleLeft;//32
        }
        else
        {
            //            Debug.LogError("MIDDLE CENTER");
            //instructionText.alignment = TextAnchor.MiddleCenter;
        }
        ResetUIProfiles();

        if (instructionsInfos[currentInstructionCount].highlightUI.Length > 0)
        {
            for (var i = 0; i < instructionsInfos[currentInstructionCount].highlightUI.Length; i++)
            {
                instructionsInfos[currentInstructionCount].highlightUI[i].gameObject.SetActive(true);
            }
        }
        if (instructionsInfos[currentInstructionCount].centerAlign)
        {
            centerAlighnedText.gameObject.SetActive(true);
            instructionText.gameObject.SetActive(false);

            instructionText.alignment = TextAnchor.MiddleCenter;

            centerAlighnedText.text = instructionsInfos[currentInstructionCount].instruction;

        }
        else
        {
            centerAlighnedText.gameObject.SetActive(false);
            instructionText.gameObject.SetActive(true);

            instructionText.alignment = TextAnchor.MiddleLeft;

            if (instructionsInfos[currentInstructionCount].replaceName)
            {
                System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("\\(\\w+\\)");

                string output = regex.Replace(instructionsInfos[currentInstructionCount].instruction, battleManager2D.friendlyActors[1].DisplayName + "'s");
                instructionText.text = output;
            }
            else
            {
                instructionText.text = instructionsInfos[currentInstructionCount].instruction;
            }

        }

        AssignString(instructionsInfos[currentInstructionCount].instruction);
        instructionsOf = (currentInstructionCount + 1) < instructionsInfos.Length ? instructionsInfos[currentInstructionCount + 1].instrucionType : InstrucionType.None;
        targetSelectEvent = (currentInstructionCount + 1) < instructionsInfos.Length ? (instructionsInfos[currentInstructionCount + 1].instrucionType == InstrucionType.TargetSelectEvent ? true : false) : false;

        hitPlasma = instructionsInfos[currentInstructionCount].hitPlasma;
        exitToxyFromBattle = instructionsInfos[currentInstructionCount].exitToxy;
        villainCanAttackRandomHero = instructionsInfos[currentInstructionCount].hitRandom;

        if (instructionsOf == InstrucionType.AbilitySelectEvent || instructionsOf == InstrucionType.VillainTurnEvent || instructionsOf == InstrucionType.HeroTurnEvent)
        {
            enableInstructionDuringBattle = true;
        }
        else
        {
            enableInstructionDuringBattle = false;
        }


        //        Debug.LogError(cameFrom +"   "+ currentInstructionCount + "  " + instructionsInfos[currentInstructionCount].instrucionType + "  "+ enableInstructionDuringBattle);
        instructionContinueButton.onClick.RemoveAllListeners();
        InstructionDialogBox(true);

        if (instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.AbilitySelectEvent)
        {
            PauseGamePlay(false);
            instructionContinueButton.onClick.RemoveAllListeners();

            instructionContinueButton.onClick.AddListener(() => InstructionDialogBox(false));
            instructionContinueButton.onClick.AddListener(() => StartSelectAbilityEventHelp());
            if (instructionsInfos[currentInstructionCount].highlightUI.Length > 0)
            {
                instructionContinueButton.onClick.AddListener(() => ResetUIProfiles());

            }
            //            Debug.LogError("Ability Help");

        }
        else if (instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.TargetSelectEvent)
        {
            //  Debug.LogError("Target Help");

            //backButton.interactable = false;

            PauseGamePlay(false);
            instructionContinueButton.onClick.RemoveAllListeners();
            instructionContinueButton.onClick.AddListener(() => InstructionDialogBox(false));
        }
        else if (instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.VillainTurnEvent)
        {
            // Debug.LogError("VillainTurn Help");
            PauseGamePlay(true);

            if (currentInstructionCount > 10)
            {
                BattleManager2D.tutorialBattle = false;

            }
            // else
            {
                instructionContinueButton.onClick.RemoveAllListeners();
                instructionContinueButton.onClick.AddListener(() => InstructionDialogBox(false));
                instructionContinueButton.onClick.AddListener(() => PauseGamePlay(false));

            }
        }
        else if (instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.HeroTurnEvent ||
            instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.None)
        {
            // Debug.LogError("HeroTurn Help");
            instructionContinueButton.onClick.RemoveAllListeners();
            instructionContinueButton.onClick.AddListener(() => ShowInstructions("HeroTurnEven Call"));
        }
        //if (currentInstructionCount == instructionsInfos.Length - 1)
        //{
        //    backButton.interactable = true;
        //}



        currentInstructionCount++;
        //if (++currentInstructionCount > instructionsInfos.Length)
        //{
        //    StopInstructions();
        //}

    }
    private void AssignString(string s)
    {
        // Assign Text to TextObject
        tmpText.text = s;

        // Updates the Text-Mesh
        tmpText.ForceMeshUpdate();

        // Get TextBounds and use TextBounds to position the Text-Parent
        Bounds bounds = tmpText.textBounds;
        Vector2 newPos = new Vector2(-bounds.center.x, -bounds.center.y);

        RectTransform rt = tmpText.transform.parent.GetComponent<RectTransform>();
        rt.localPosition = newPos;
    }
    /*  else if (instructionsInfos[currentInstructionCount].instrucionType == InstrucionType.HeroTurnEvent)
        {
            instructionContinueButton.onClick.RemoveAllListeners();
            Debug.LogError(currentInstructionCount +"   "+ instructionsInfos[currentInstructionCount + 1].instrucionType);
         
            if (instructionsInfos[currentInstructionCount + 1].instrucionType == InstrucionType.AbilitySelectEvent)
            {
                instructionContinueButton.onClick.AddListener(() => InstructionDialogBox(false));
            }
            else
            {

                instructionContinueButton.onClick.AddListener(() => ShowInstructions());
            }
            
        }*/

    /// <summary>Deactivates all UI profiles.</summary>
    /// <remarks>
    /// This method iterates through all UI profiles and sets their game object to inactive.
    /// </remarks>
    private void ResetUIProfiles()
    {

        for (var i = 0; i < UI_Profiles.Length; i++)
        {
            UI_Profiles[i].gameObject.SetActive(false);
        }
    }

    /// <summary>Shows instructions for selecting hero or villain type.</summary>
    /// <param name="forward">True if the instructions should be shown in forward order, false if in reverse order.</param>
    /// <remarks>
    /// The method updates the text and image displayed on the screen to show the appropriate instructions for selecting hero or villain type.
    /// If the instructions are being shown in forward order, the current instruction count is incremented. If they are being shown in reverse order, the current instruction count is decremented.
    /// The method also disables the forward button if the current instruction is the last one, and disables the backward button if the current instruction is the first one.
    /// </remarks>
    private void ShowHeroVillainTypeInstructions(bool forward)
    {
        /// <summary>Displays instructions for selecting hero or villain type.</summary>
        /// <param name="forward">True if the instructions should be advanced forward, false if backward.</param>
        /// <remarks>
        /// The method updates the instruction text and image displayed on the screen based on the current instruction count.
        /// It also enables or disables the forward and backward buttons based on the current instruction count.
        /// </remarks>
        if (forward)
        {
            currentActorTypeInstructionCount++;
        }
        else
        {
            currentActorTypeInstructionCount--;
        }

        actorTypeInstructionText.text = heroVillainTypeInstructionsInfo[currentActorTypeInstructionCount].instruction;
        chartImage.gameObject.SetActive(heroVillainTypeInstructionsInfo[currentActorTypeInstructionCount].instrucionImage);
        if (heroVillainTypeInstructionsInfo[currentActorTypeInstructionCount].instrucionImage)
        {
            chartImage.sprite = heroVillainTypeInstructionsInfo[currentActorTypeInstructionCount].instrucionImage;
        }
        if ((currentActorTypeInstructionCount + 1) >= heroVillainTypeInstructionsInfo.Length)
        {
            forwardButtonDisable.SetActive(true);
        }
        else
        {
            forwardButtonDisable.SetActive(false);

        }

        if ((currentActorTypeInstructionCount - 1) <= -1)
        {
            backwardButtonDisable.SetActive(true);

        }
        else
        {
            backwardButtonDisable.SetActive(false);

        }

    }


    /// <summary>Enables or disables the instruction dialog box.</summary>
    /// <param name="enable">True to enable the instruction dialog box, false to disable it.</param>
    private void InstructionDialogBox(bool enable)
    {
        instructionUI.SetActive(enable);
        backgroundHideUI.SetActive(enable);
        helpArrow.gameObject.SetActive(enable);

        if (enable)
        {
            Instance.Invoke(nameof(Instance.DelayCollidersDisable), 0.1f);
        }
    }

    private void DelayCollidersDisable()
    {
        HandleActorGestureCollider(false);
    }


    /// <summary>Handles the gesture ability discard.</summary>
    /// <remarks>Invokes the DelayHideButtons method with a delay of 0.5 seconds.</remarks>
    public static void HandleGestureAbilityDiscard()
    {
        Instance.Invoke(nameof(Instance.DelayHideButtons), 0.5f);
    }
    /// <summary>Delays the hiding of buttons based on the current gesture tutorial.</summary>
    /// <remarks>
    /// If the current gesture tutorial is none, the method returns without doing anything.
    /// Otherwise, it disables all instruction buttons except for the one corresponding to the current instruction count and the current gesture tutorial.
    /// </remarks>
    private void DelayHideButtons()
    {
        if (Instance.currentGestureTutorial == GestureTutorial.None)
        {
            return;
        }
        var index = Instance.currentGestureTutorial == GestureTutorial.attack ? 2 : 1;
        print(index + " indesx .....");

        for (var i = 0; i < Instance.instructionButtons.Length; i++)
        {
            if (Instance.instructionButtons[i] == Instance.instructionsInfos[Instance.currentInstructionCount - index].abilityButton)
            {
                print("enale .....");
                Instance.instructionButtons[i].interactable = true;
            }
            else
            {
                print("disabel ... ");
                Instance.instructionButtons[i].interactable = false;
            }
        }
    }

    /// <summary>Starts the select ability event help.</summary>
    /// <remarks>
    /// This method sets the interactability of the instruction buttons based on the current instruction count.
    /// It also sets the current gesture tutorial and updates the current instruction button count.
    /// If the current instruction button count is 4, it sets the VillainCanUseSpecialAttack flag to true.
    /// </remarks>
    private void StartSelectAbilityEventHelp()
    {
        //  Debug.LogError("StartSelectAbilityEventHelp " + helpArrow.gameObject.activeInHierarchy);
        HandleActorGestureCollider(true);

        for (var i = 0; i < instructionButtons.Length; i++)
        {
            var animator = instructionButtons[i].GetComponent<Animator>();

            if (currentInstructionButtonCount > 2)
            {
                healImage.SetActive(false);
            }

            currentGestureTutorial = instructionsInfos[currentInstructionCount - 1].gestureTutorial;


            if (instructionButtons[i] == instructionsInfos[currentInstructionCount - 1].abilityButton)
            {
                instructionButtons[i].interactable = true;
            }
            else
            {
                instructionButtons[i].interactable = false;
            }
            /*
            if (currentInstructionButtonCount == i)
            {
                if (currentInstructionButtonCount == 2)
                {
                    i = 0;
                    animator = instructionButtons[i].GetComponent<Animator>();
                }
                //   helpArrow.gameObject.SetActive(true);
                // SetCurrentInstructionHelpArrow(instructionButtons[i].transform);
                instructionButtons[i].interactable = true;

                //  animator.enabled = true;

                instructionButtons[i].onClick.AddListener(() => EventHelpButtonClicked(animator));
                if (currentInstructionButtonCount == 2)
                {
                    i = 2;
                }
            }
            else
            {
                animator.enabled = false;
                //Debug.LogError(" "+ helpArrow.gameObject.activeInHierarchy);

                instructionButtons[i].interactable = false;
            }*/
        }
        currentInstructionButtonCount++;

        if (currentInstructionButtonCount == 6)
        {
            // villainCanAttackRandomHero = true;

            /* ShowInstructions("Ability Call Back");
             instructionContinueButton.onClick.RemoveAllListeners();
             instructionContinueButton.onClick.AddListener(() => InstructionDialogBox(false));*/
        }
        else if (currentInstructionButtonCount == 4)
        {
            VillainCanUseSpecialAttack = true;
        }
    }


    /// <summary>Disables the given animator and hides the help arrow game object.</summary>
    /// <param name="anim">The animator to disable.</param>
    private void EventHelpButtonClicked(Animator anim)
    {
        anim.enabled = false;
        helpArrow.gameObject.SetActive(false);
    }


    /// <summary>Sets the position of the help arrow to point to a target.</summary>
    /// <param name="target">The transform of the target object.</param>
    /// <remarks>The help arrow is positioned above and to the right of the target object.</remarks>
    private void SetCurrentInstructionHelpArrow(Transform target)
    {
        Vector2 position = target.localPosition;
        position.y += 1;
        position.x += 71;
        helpArrow.localPosition = position;
    }


    /// <summary>Stops the instructions and resumes gameplay.</summary>
    /// <remarks>
    /// This method hides the instruction UI, the background hide UI, and the help arrow. It also enables all instruction buttons.
    /// </remarks>
    private void StopInstructions()
    {
        PauseGamePlay(false);

if(helpArrow)        helpArrow.gameObject.SetActive(false);
        instructionUI.SetActive(false);
        backgroundHideUI.SetActive(false);

        //backButton.interactable = true;

     /*   for (var i = 0; i < instructionButtons.Length; i++)
        {
            instructionButtons[i].interactable = true;
        }*/

    }
    /// <summary>Stops the instructions for the current actor type.</summary>
    /// <remarks>
    /// This method hides the actor type instruction UI and resets the current actor type instruction count to zero.
    /// </remarks>
    private void StopActorTypeInstructions()
    {
        PauseGamePlay(false);

        actorTypeInstructionUI.SetActive(false);
        currentActorTypeInstructionCount = 0;


    }


    /// <summary>Pauses or resumes the game play.</summary>
    /// <param name="pause">True to pause the game play, false to resume it.</param>
    /// <remarks>
    /// This method sets the time scale to 0 to pause the game play, and to 1 to resume it.
    /// </remarks>
    public static void PauseGamePlay(bool pause)
    {
        Time.timeScale = pause ? 0 : 1;
    }


    /// <summary>Determines whether a tutorial gesture can be used.</summary>
    /// <param name="gestureTutorial">The tutorial gesture to check.</param>
    /// <returns>True if the tutorial gesture can be used, false otherwise.</returns>
    /// <remarks>
    /// If a tutorial is in progress, the attack gesture can be used if the current gesture tutorial is heal or defend.
    /// Otherwise, the specified gesture tutorial can be used.
    /// </remarks>
    public static bool CanUseTutorialGesture(GestureTutorial gestureTutorial)
    {
        if (tutorialInProgress)
        {
            if (gestureTutorial == GestureTutorial.attack)
            {
                if (Instance.currentGestureTutorial == GestureTutorial.heal)
                {
                    return true;
                }
                if (Instance.currentGestureTutorial == GestureTutorial.defend)
                {
                    return true;
                }
            }

            if (Instance.currentGestureTutorial == gestureTutorial)
            {
                return true;
            }
            return false;
        }
        return true;
    }
    /// <summary>Enables or disables the colliders for selecting targets and defending actors.</summary>
    /// <param name="enableTargetSelectCollider">True to enable the collider for selecting targets, false to disable it.</param>
    /// <param name="enableDefendCollider">True to enable the collider for defending actors, false to disable it.</param>
    public void HandleActorGestureCollider(bool colliderStatus)
    {
        var actorComponentHolder = battleManager2D.battle.GetCurrentActor().actorComponentHolder;
        foreach (var collider in actorComponentHolder.actorsGestureColliders)
        {
            collider.collider.enabled = colliderStatus;

        }
    }
}
