using Ares.ActorComponents;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
//using static TeamCompositionData;
//using static UnityEngine.GraphicsBuffer;
using TMPro;
//using log4net.Core;
//using System.Security.Policy;
//using UnityEditor.Graphs;
using DamageNumbersPro;
using System;

namespace Ares.Examples
{
    /// <summary>
    /// manages battle and  handle all the inputs from the user
    /// </summary>
    public class BattleManager2D : MonoBehaviour
    {
        public bool playTutorialBattle = false;
        public bool playBossBattle = false;
        public bool playRegularBattle = false;
        [Space]
        [Header("Exclude this 0,2,5,10,11,22,23,33,32,35")]
        public bool specificVillainLaunch = true;
        public int villain_1;
        public int villain_2;
        public int villain_3;


        [Header("Include this 2,5,10,11,23,32,35")]
        public bool launchBossVillain;

        public int bossID;
        [Space]
        public GameObject[] hideComBatUiOnBattleFinish;
        public BattlePopUpsManager battlePopUpsManager;
        [SerializeField] private Transform parent;
        [SerializeField] private GameObject swapHeroPrefab;

        [SerializeField] private GameObject gestureShieldButtonHide;

        [SerializeField] private GameObject gestureSpecialAttackButtonHide;
        [Space]

        [SerializeField] private Button gestureRegularAttackButton;
        [SerializeField] private Button gestureSpecialAttackButton;
        [SerializeField] private Button gestureDefendButton;
        [SerializeField] private Button gestureItemButton;
        [SerializeField] private Button gestureSwapButton;
        [SerializeField] private Button gestureShieldButton;


        public GameObject selectTeamUI;
        [SerializeField] private GameObject continueText;
        [SerializeField] private GameObject continueButton;

        [SerializeField] private SpeedManager speedManager;

        [SerializeField] private int[] heroId;
        [SerializeField] public GameObject battleUIBars;
        [SerializeField] private GameObject itemButtonPrefab;
        [SerializeField] private Transform itemButtonParent;
        [SerializeField]
        private Transform[] tutorialHeroesParent;
        [SerializeField] private Transform[] heroesParent, villainsParent;
        [SerializeField]
        private Transform bossParent;
        [SerializeField]
        private Transform[] bossMiniVillainsParent;

        [SerializeField, Header("Battle")] private BattleRules rules;
        [SerializeField] public List<Actor> friendlyActors;
        [SerializeField] public List<Actor> enemyActors;
        [SerializeField] private BattleDelayElement[] battleDelayElements;
        [SerializeField] private AbilityButton[] abilityButtons;
        [SerializeField] private Sprite attackButtomSprite;
        [SerializeField] private Sprite healButtonSprite;
        [SerializeField] private TextMeshProUGUI regularButtonText;

        [SerializeField] private Button shieldButton;
        [SerializeField] private GameObject healButton;
        [SerializeField] private GameObject healGestureButton;
        [SerializeField] private TMPro.TextMeshProUGUI regularAttackGestureButtonText;


        [SerializeField] private List<ItemProfile> itemButtons;
        [SerializeField] private TargetButton[] targetButtons;
        [SerializeField] private Button swapButton;
        [SerializeField] private Button itemButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Image abilitiesMask;
        [SerializeField] private Image targetsMask;
        [SerializeField] private Image itemsMask;
        [SerializeField] private Image swapHeroMask;
        [SerializeField] private Image actorInfoCardMask;
        [SerializeField] private Image endBattleOverlay;
        [SerializeField] private Text endBattleText;
        [SerializeField, Header("UI Controls")] private float eventTextScrollSpeed;
        [SerializeField] private float eventTextHoldTime;
        [SerializeField] private float endBattleFadeTime;
        [SerializeField] private float endBattleTextGrowTime;
        [SerializeField] private Color endBattleFadeColor;


        [HideInInspector] public Battle battle;
        [HideInInspector] public Inventory inventory;


        private float textOffsetBottom;
        private float textOffsetDisplay;
        private float textOffsetTop;
        private int currentEventText;
        private int currentEventTextMargin;
        private int currentEventTextsActive;
        //private Text actorNameText;
        private bool switchFromBackButton = false;
        private bool isRotatingNamePanel = false;
        private ActionInput actionInputSpecialAttackRef;
        public BattleGroup playerGroup;
        public BattleGroup enemyGroup;
        private bool itemAction;
        private Item itemSelected;
        public SwapHero[] swapHeroProfiles;
        public SwapHero[] SwapHeroProfiles { set { swapHeroProfiles = value; } }
        public static Button specialAttackButton;

        private int[] tutorialActorsSpeed = { 105, 106, 103, 104, 102, 101 };
        public static int[] tutorialNextRoundActorsSpeed = { 106, 103, 104, 105, 102, 101 };

        public static bool tutorialBattle;
        public bool enableEndPartTutorial;
        private bool reviveHeroAvailble = false;

        private List<int> bossMiniVillainParentsIndexes = new List<int>();

        [SerializeField] private BattleBackgroundManager battleBackgroundManager;

        [Space]
        [SerializeField] private SwapHero actorInfoCard;

        public DamageNumber coinsText;
        public DamageNumber gemsText;


        // speed check panel variable
        [Space]
        [SerializeField] private Button speedCheckPanelButton;
        [SerializeField] private Transform actorIconsParent;

        /// <summary>Initializes the battle scene.</summary>
        /// <remarks>
        /// This method sets up the battle scene by configuring various UI elements and game objects.
        /// </remarks>
        private void Awake()
        {
            SetSpeedCheckPanel();
            //if (playTutorialBattle)
            //{
            //    PlayerPrefsConfiguration.SetBossBattleEnabled(false);

            //    PlayerPrefsConfiguration.SetTutorialStatus(true);
            //}
            //else if (playBossBattle)
            //{
            //    PlayerPrefsConfiguration.SetTutorialStatus(false);

            //    PlayerPrefsConfiguration.SetBossBattleEnabled(  true);
            //}
            //else if (playRegularBattle)
            //{
            //    PlayerPrefsConfiguration.SetTutorialStatus(false);
            //    PlayerPrefsConfiguration.SetBossBattleEnabled( false);
            //}

            if (playBossBattle)
            {
                PlayerPrefsConfiguration.SetBossBattleEnabled(true);

                PlayerPrefsConfiguration.SetTutorialStatus(false);
            }
            else if (playRegularBattle)
            {
                PlayerPrefsConfiguration.SetBossBattleEnabled(false);

                PlayerPrefsConfiguration.SetTutorialStatus(false);
            }


            tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();

            //            print(PlayerPrefsConfiguration.isBossBattleEnabled() + " .. BOSS batttle ");
            //     print(tutorialBattle+" .. tutorila batttle ");

            if (tutorialBattle)
            {
                heroesParent = tutorialHeroesParent;

                if (tutorialBattle)

                {
                    GestureButtonAccessibility(false);


                }
            }

            battleBackgroundManager.SetRandomBackground();
            enableEndPartTutorial = tutorialBattle;
            battleUIBars.SetActive(false);
            swapHeroMask.gameObject.SetActive(false);
        }

        /// <summary>Enables or disables the accessibility of the gesture buttons.</summary>
        /// <param name="enable">True to enable the buttons, false to disable them.</param>
        public void GestureButtonAccessibility(bool enable)
        {

            gestureRegularAttackButton.interactable = enable;

            gestureSpecialAttackButton.interactable = enable;



            gestureItemButton.interactable = enable;

            gestureSwapButton.interactable = enable;



            gestureDefendButton.interactable = enable;

            gestureShieldButton.interactable = enable;
        }

        /// <summary>Starts the battle.</summary>
        /// <remarks>
        /// This method creates swap hero profiles, sets battle player preferences, plays battle music, creates a new battle instance, sets up event listeners for input and status text, generates an inventory, adds player and enemy groups, launches actors, links delay elements to the battle, and sets up the energy shield configuration.
        /// </remarks>
        private void Start()
        {
            CreateSwapHeroProfiles();

            SetBattlePlayerPref(true);
            PlayBattleMusic();
            //if(tutorialBattle)
            //         {
            //	GameManager.Instance.currentUserItemids = new int[] { 1,2,3};
            //         }

            //Set up battle
            battle = new Battle(rules);

            //Set up battle delegates and events
            battle.OnActorNeedsActionInput.AddListener(ShowActionInput);
            battle.OnActorNeedsSingleTargetInput.AddListener(ShowTargetInput);
            battle.OnActorNeedsActorsTargetInput.AddListener(ShowTargetInput);
            battle.OnActorNeedsGroupTargetInput.AddListener(ShowTargetInput);

            SetUpStatusTextCallbacks(battle);
            battle.OnActorHasGivenAllNeededInput.AddListener(OnActorHasGivenAllNeededInput);


            coinsText.number = PlayerPrefsConfiguration.GetCoins(PlayerPrefsConfiguration.currentPlayerId);
            gemsText.number = PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId);

            //Set up groups, actors and actor event listeners

            inventory = GetComponent<InventoryBuilder>().GenerateInventory();

            playerGroup = battle.AddGroup("The Invaders");
            enemyGroup = battle.AddGroup("The Protectors");

            playerGroup.OnDefeat.AddListener(() => EndBattle(false));
            enemyGroup.OnDefeat.AddListener(() => EndBattle(true));

            // for testing purpose only    PlayerPrefs.SetInt("set_one_to_one_battle",1);
            if (tutorialBattle)
            {
                LaunchTutorialBattleActors();
            }
            else
            {
                LaunchBattleActors();
            }
            foreach (var delayer in battleDelayElements)
            {
                delayer.LinkToBattle(battle);
            }

            var setSpeedType = PlayerPrefs.GetInt("set_one_to_one_battle", 1);

            if (setSpeedType == 1)
            {
                PlayerPrefs.SetInt("set_one_to_one_battle", 0);
            }

            if (battle != null)
            {
                //battle.OnVillainsTurnDeplete.AddListener(delegate
                //{
                //    if (GameManager.Instance.hasShieldActivated)
                //    {
                //        GameManager.Instance.currentShieldRoundCount++;

                //        if (GameManager.Instance.currentShieldRoundCount >= GameManager.Instance.shieldActiveInRoundCount)
                //        {
                //            DisableHeroesShield();
                //        }
                //    }
                //});

                battle.OnTurnStart.AddListener(delegate
                {
                    EnergyShieldConfig();
                });
            }
            //battlePopUpsManager.LinkReferences(battle);
            //BattleSoundManager.Instance.PlayBattleBackgroundMusic();
        }

        /// <summary>Creates swap hero profiles based on the hero codex data.</summary>
        /// <remarks>
        /// This method instantiates SwapHero prefabs and sets their image, text, and other properties based on the hero codex data.
        /// </remarks>
        private void CreateSwapHeroProfiles()
        {
            var unlockedHereosIds = PlayerPrefsConfiguration.GetUnlockedHeroes();

            var swapHeroProfiles = new SwapHero[unlockedHereosIds.Length];

            for (var i = 0; i < swapHeroProfiles.Length; i++)
            {
                var hero = Instantiate(swapHeroPrefab, parent).GetComponent<SwapHero>();

                var HeroScript = GameManager.Instance.heroesData.data[unlockedHereosIds[i] - 1];
                hero.SetHeroData(HeroScript);
                swapHeroProfiles[i] = hero;

                //hero.isHeroAvailable = PlayerPrefsConfiguration.IsHeroAvailable(HeroScript.heroId);
                //hero.gameObject.SetActive(hero.isHeroAvailable);

                //hero.alreadyInBattle.SetActive(false);
                //hero.noHealth.SetActive(false);

                //hero.actorTypeImage.sprite = GameManager.Instance.actorTypeMap.GetActorTypeIcon(HeroScript.actorType);

                //  print(HeroScript.characterClass+"  hlr  "+HeroScript.characterName );
                //hero.healerImage.gameObject.SetActive(HeroScript.characterClass == CharacterClass.Healer);

            }
            SwapHeroProfiles = swapHeroProfiles;


        }

        public void ActorInfoButtonListner_Hero(Character hero)
        {
            actorInfoCard.SetHeroData(hero);

            actorInfoCardMask.gameObject.SetActive(true);

            StartCoroutine(CRTweenImageFill(abilitiesMask, abilitiesMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(actorInfoCardMask, 0f, 1f, 0.2f));
            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 0, 0.2f, 0.2f));
        }

        public void ActorInfoButtonListner_Villain(VillainCharacter villain)
        {
            actorInfoCard.SetVillainData(villain);

            actorInfoCardMask.gameObject.SetActive(true);

            StartCoroutine(CRTweenImageFill(abilitiesMask, abilitiesMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(actorInfoCardMask, 0f, 1f, 0.2f));
            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 0, 0.2f, 0.2f));
        }


        /// <summary>Plays the appropriate battle music based on whether it's a boss battle or not.</summary>
        /// <remarks>
        /// If it's a boss battle, the music played is the one associated with boss battles.
        /// If it's not a boss battle, the music played is the one associated with regular battles.
        /// </remarks>
        private void PlayBattleMusic()
        {
            var isBossBattle = PlayerPrefsConfiguration.isBossBattleEnabled();
            if (isBossBattle)
            {
                //AudioManager.Instance.PlayMusic(AudioClipId.BossBattle);
            }
            else if (!isBossBattle)
            {
                //AudioManager.Instance.PlayMusic(AudioClipId.RegularBattle);
            }
        }

        /// <summary>Sets the player preferences for the battle.</summary>
        /// <param name="setLocal">A boolean indicating whether to set the local player preferences.</param>
        /// <remarks>
        /// If setLocal is true, the selected heroes, current HP, IG power, and speed of the local player are set to their current values.
        /// If setLocal is false, the selected heroes, current HP, IG power, and speed of the remote player are set to their current values.
        /// </remarks>
        private void SetBattlePlayerPref(bool setLocal)
        {
            var playerID = PlayerPrefsConfiguration.currentPlayerId;

            if (setLocal)
            {
                var hero1 = PlayerPrefsConfiguration.GetSelectedHero1(playerID);
                var hero2 = PlayerPrefsConfiguration.GetSelectedHero2(playerID);
                var hero3 = PlayerPrefsConfiguration.GetSelectedHero3(playerID);
                PlayerPrefsConfiguration.SetSelectedHero1(playerID, hero1);
                PlayerPrefsConfiguration.SetSelectedHero2(playerID, hero2);
                PlayerPrefsConfiguration.SetSelectedHero3(playerID, hero3);

            }
            else
            {
                var hero1 = PlayerPrefsConfiguration.GetSelectedHero1(playerID);
                var hero2 = PlayerPrefsConfiguration.GetSelectedHero2(playerID);
                var hero3 = PlayerPrefsConfiguration.GetSelectedHero3(playerID);
                PlayerPrefsConfiguration.SetSelectedHero1(playerID, hero1);
                PlayerPrefsConfiguration.SetSelectedHero2(playerID, hero2);
                PlayerPrefsConfiguration.SetSelectedHero3(playerID, hero3);
            }

            //Recharging local HP of all heroes before starting the battle
            for (int i = 1; i <= GameManager.Instance.heroesData.data.Count; i++)
            {
                var heroId = i;
                if (setLocal)
                {
                    var heroLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(playerID, heroId);
                    var heroXp = PlayerPrefsConfiguration.GetCurrentXpOfHero(playerID, heroId);
                    var currentHP = PlayerPrefsConfiguration.GetCurrentHpOfHero(playerID, heroId);
                    var currentMaxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(playerID, heroId);
                  //  var currentIG = PlayerPrefsConfiguration.GetIgPowerOfHero(playerID, heroId);
                    var baseAttackStrength = PlayerPrefsConfiguration.GetAttackStrengthOfHero(playerID, heroId);
                    var baseDefendStrength = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(playerID, heroId);
                    var speed = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(playerID, heroId);
                    // PlayerPrefsConfiguration.SetHeroUpgradeLevel(playerID, hero.heroId, hero.heroUpgradeLevel, true);
                    // PlayerPrefsConfiguration.SetCurrentXpOfHero(playerID, hero.heroId, heroXp, true);
                    PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, heroId, currentHP, true);
                    // PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID, hero.heroId, currentMaxHP, true);
                  //  PlayerPrefsConfiguration.SetIgPowerOfHero(playerID, heroId, currentIG, true);
                    // PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, hero.heroId, baseAttackStrength, true);
                    // PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, hero.heroId, baseDefendStrength, true);
                    PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, heroId, speed, true);
                }
                else
                {

                    // PlayerPrefsConfiguration.GetHeroUpgradeLevel(playerID, hero.heroId, true),
                    // heroXp = PlayerPrefsConfiguration.GetCurrentXpOfHero(playerID, hero.heroId, true),
                    var currentHP = PlayerPrefsConfiguration.GetCurrentHpOfHero(playerID, heroId, true);
                    // currentMaxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(playerID, hero.heroId, true),

                    var currentIG = PlayerPrefsConfiguration.GetIgPowerOfHero(playerID, heroId, true);
                    // baseAttackStrength = PlayerPrefsConfiguration.GetAttackStrengthOfHero(playerID, hero.heroId, true),
                    // baseDefendStrength = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(playerID, hero.heroId, true),
                    var speed = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(playerID, heroId, true);
                    // PlayerPrefsConfiguration.SetCurrentXpOfHero(playerID, hero.heroId, heroXp, false,true);
                    PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, heroId, currentHP, false, true);
                    // PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID, hero.heroId, currentMaxHP, false, true);
                    PlayerPrefsConfiguration.SetIgPowerOfHero(playerID, heroId, currentIG, false, true);
                    // PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, hero.heroId, baseAttackStrength, false, true);
                    // PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, hero.heroId, baseDefendStrength, false, true);
                    PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, heroId, speed, false, true);
                }
            }
        }


        /// <summary>Launches a tutorial battle with pre-selected hero actors.</summary>
        /// <remarks>
        /// This method retrieves the IDs of the pre-selected hero actors from the player's preferences and creates
        /// the corresponding hero actors. It then adds the hero actors to the player group and sets up status text callbacks.
        /// It also creates villain actors, adds them to the enemy group, and sets up status text callbacks. Finally, it starts
        /// the battle, activates the battle UI bars, and assigns the battle to the speed manager.
        /// </remarks>
        private void LaunchTutorialBattleActors()
        {
            // List<Hero> heroes = new List<Hero>(GameManager.Instance.gameTeam.heroes);

            int hero1 = 3;// = heroIDs.IndexOf();
            int hero2 = 5;//= heroIDs.IndexOf(PlayerPrefsConfiguration.GetSelectedTutorialHero2(PlayerPrefsConfiguration.currentPlayerId));
            int hero3 = 6;// = heroIDs.IndexOf(PlayerPrefsConfiguration.GetSelectedTutorialHero3(PlayerPrefsConfiguration.currentPlayerId));

            //  for (int i = 1; i <= 11; i++)
            {
                //  if (i == PlayerPrefsConfiguration.GetSelectedTutorialHero1(PlayerPrefsConfiguration.currentPlayerId))
                {
                    hero1 = PlayerPrefsConfiguration.GetSelectedTutorialHero1(PlayerPrefsConfiguration.currentPlayerId);
                }

                // if (i == PlayerPrefsConfiguration.GetSelectedTutorialHero2(PlayerPrefsConfiguration.currentPlayerId))
                {
                    hero2 = PlayerPrefsConfiguration.GetSelectedTutorialHero2(PlayerPrefsConfiguration.currentPlayerId);
                }

                //if (i == PlayerPrefsConfiguration.GetSelectedTutorialHero3(PlayerPrefsConfiguration.currentPlayerId))
                {
                    hero3 = PlayerPrefsConfiguration.GetSelectedTutorialHero3(PlayerPrefsConfiguration.currentPlayerId);
                }
            }

          
            CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId), 0, null);
            CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId), 1, null);
            CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId), 2, null);

            foreach (var actor in friendlyActors)
            {
                playerGroup.AddActor(actor, true);
                SetUpStatusTextCallbacks(actor);
            }
            CreateVillainActors();
            foreach (var actor in enemyActors)
            {
                enemyGroup.AddActor(actor, true);
                SetUpStatusTextCallbacks(actor);
            }

            battle.Start(true);
            battleUIBars.SetActive(true);

            speedManager.AssignBattle(battle);
        }

        public void TestHighlights(int type)
        {
            for (int i = 0; i < battle.queuedActors.Count; i++)
            {
                if (type == 0)
                {
                    GameManager.Instance.actorHighlighter.ActorHighlight(battle.queuedActors[i], ActorHighlighter.HighlightType.Attack);
                }
                else if (type == 1)
                {
                    GameManager.Instance.actorHighlighter.ActorHighlight(battle.queuedActors[i], ActorHighlighter.HighlightType.Target);
                }
                else if (type == 2)
                {
                    //GameManager.Instance.actorHighlighter.TargetBlink(battle.queuedActors[i], ActorHighlighter.HighlightType.Blink);
                }
                else if (type == 3)
                {
                    GameManager.Instance.actorHighlighter.ActorHighlight(battle.queuedActors[i], ActorHighlighter.HighlightType.Default);
                }
            }
        }



        /// <summary>Launches the battle actors.</summary>
        /// <remarks>
        /// This method creates and sets up the hero actors for the battle. It retrieves the selected heroes from the player preferences and creates actors for them. If a selected hero is not available or has no health points, the method selects another available hero. If no available hero is found, the actor components for the hero are hidden. The method also creates and sets up the villain actors for the battle. Finally, it assigns the actors to their respective groups, sets up status text callbacks, and starts the battle.
        /// </remarks>
        private void LaunchBattleActors()
        {
            /*

            HashSet<int> allHeroIDs = new HashSet<int>();
            for (int i = 1; i <= 11; i++)
            {
                allHeroIDs.Add(i);
            }
            HashSet<int> selectedHeroIDs = new HashSet<int>();

            int firstTimeHero1 = 1;// = heroIDs.IndexOf();
            int firstTimeHero2 = 2;//= heroIDs.IndexOf(PlayerPrefsConfiguration.GetSelectedTutorialHero2(PlayerPrefsConfiguration.currentPlayerId));
            int firstTimeHero3 = 3;// = heroIDs.IndexOf(PlayerPrefsConfiguration.GetSelectedTutorialHero3(PlayerPrefsConfiguration.currentPlayerId));


            int hero1 = PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, true);
            int hero2 = PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, true);
            int hero3 = PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, true);


            selectedHeroIDs.Add(hero1);
            selectedHeroIDs.Add(hero2);
            selectedHeroIDs.Add(hero3);

            for (int unSelectedHero = 1; unSelectedHero <= 11; unSelectedHero++)
            {
                if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, unSelectedHero, true) <= 0 ||
                    PlayerPrefsConfiguration.IsHeroAvailable(unSelectedHero) == false)//unSelectedHero.heroId) < 5)
                {
                    selectedHeroIDs.Add(unSelectedHero);

                    //allHeroIDs.Remove(unSelectedHeroID);
                    Debug.Log(unSelectedHero + "  remove this hero ID");
                }


            }
            if (allHeroIDs.Count > 0)
            {
                allHeroIDs.ExceptWith(selectedHeroIDs);
            }

            if (PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, true) == 0)
            {
                PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroId[0], true);
                CreateHeroActor(firstTimeHero1, 0, null, true);

                //selectedHeroIDs.Add(PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroId[0]));
            }
            else
            {
                if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, true), true) <= 0)
                {
                    if (allHeroIDs.Count > 0)
                    {
                        CreateHeroActor(allHeroIDs.ElementAt<int>(0), 0, null, true);
                        PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, allHeroIDs.ElementAt<int>(0), true);

                        allHeroIDs.Remove(allHeroIDs.ElementAt<int>(0));

                    }
                    else
                    {
                        //  heroesParent[0].GetComponent<ActorComponentHolder>().actorShadow.SetActive(false);
                        heroesParent[0].GetComponent<ActorComponentHolder>().igBar.gameObject.SetActive(false);
                        heroesParent[0].GetComponent<ActorComponentHolder>().hpBar.gameObject.SetActive(false);
                        heroesParent[0].GetComponent<ActorComponentHolder>().actorProfileImage.gameObject.SetActive(false);
                        heroesParent[0].GetComponent<ActorComponentHolder>().actorNameText.transform.parent.gameObject.SetActive(false);

                        heroesParent[0].GetComponent<ActorComponentHolder>().healerImage.SetActive(false);
                        heroesParent[0].GetComponent<ActorComponentHolder>().actorTypeImage.gameObject.SetActive(false);



                    }
                }
                else
                {
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, true), 0, null, true);


                }
            }


            if (PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, true) == 0)
            {
                PlayerPrefsConfiguration.SetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, heroId[1], true);
                CreateHeroActor(firstTimeHero2, 1, null, true);
                //selectedHeroIDs.Add(PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroId[0]));
            }
            else
            {
                if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, true), true) <= 0)
                {
                    if (allHeroIDs.Count > 0)
                    {
                        CreateHeroActor(allHeroIDs.ElementAt<int>(0), 1, null, true);
                        PlayerPrefsConfiguration.SetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, allHeroIDs.ElementAt<int>(0), true);

                        allHeroIDs.Remove(allHeroIDs.ElementAt<int>(0));
                    }
                    else
                    {
                        //  heroesParent[0].GetComponent<ActorComponentHolder>().actorShadow.SetActive(false);
                        heroesParent[1].GetComponent<ActorComponentHolder>().igBar.gameObject.SetActive(false);
                        heroesParent[1].GetComponent<ActorComponentHolder>().hpBar.gameObject.SetActive(false);
                        heroesParent[1].GetComponent<ActorComponentHolder>().actorProfileImage.gameObject.SetActive(false);
                        heroesParent[1].GetComponent<ActorComponentHolder>().actorNameText.transform.parent.gameObject.SetActive(false);

                        heroesParent[1].GetComponent<ActorComponentHolder>().healerImage.SetActive(false);
                        heroesParent[1].GetComponent<ActorComponentHolder>().actorTypeImage.gameObject.SetActive(false);

                    }
                }
                else
                {
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, true), 1, null, true);


                }
            }


            if (PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, true) == 0)
            {
                PlayerPrefsConfiguration.SetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, heroId[2], true);
                CreateHeroActor(firstTimeHero3, 2, null, true);

                //selectedHeroIDs.Add(PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroId[0]));
            }
            else
            {
                if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, true), true) <= 0)
                {

                    if (allHeroIDs.Count > 0)
                    {
                        CreateHeroActor(allHeroIDs.ElementAt<int>(0), 2, null, true);

                        PlayerPrefsConfiguration.SetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, allHeroIDs.ElementAt<int>(0), true);


                        allHeroIDs.Remove(allHeroIDs.ElementAt<int>(0));
                    }
                    else
                    {
                        //  heroesParent[0].GetComponent<ActorComponentHolder>().actorShadow.SetActive(false);
                        heroesParent[2].GetComponent<ActorComponentHolder>().igBar.gameObject.SetActive(false);
                        heroesParent[2].GetComponent<ActorComponentHolder>().hpBar.gameObject.SetActive(false);
                        heroesParent[2].GetComponent<ActorComponentHolder>().actorProfileImage.gameObject.SetActive(false);
                        heroesParent[2].GetComponent<ActorComponentHolder>().actorNameText.transform.parent.gameObject.SetActive(false);

                        heroesParent[2].GetComponent<ActorComponentHolder>().healerImage.SetActive(false);
                        heroesParent[2].GetComponent<ActorComponentHolder>().actorTypeImage.gameObject.SetActive(false);

                    }

                }
                else
                {
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, true), 2, null, true);


                }
            }*/

            for (var i = 0; i < heroesParent.Length; i++)
            {
                var villainIndex = PlayerPrefs.GetInt("HeroCount", -1);

                if (villainIndex >= GameManager.Instance.heroesData.data.Count)
                {
                    villainIndex = -1;
                }
                //do
                //{
                villainIndex++;
                //}// while (GameManager.Instance.villainsData.data == Villain.VillainType.Boss);
                PlayerPrefs.SetInt("HeroCount", villainIndex);

                //                Debug.Log("VillainIndex" + villainIndex);
                var randomPlayers = UnityEngine.Random.Range(0, villainIndex);   // For Random Players

                //CreateHeroActor(randomPlayers, i);
                if(i==0)
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId), 0, null);
                if (i == 1)
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId), 1, null);
                if (i == 2)
                    CreateHeroActor(PlayerPrefsConfiguration.GetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId), 2, null);
               
            }
            //Added on Nove 22                

            foreach (var actor in friendlyActors)
            {
                playerGroup.AddActor(actor, true);
                SetUpStatusTextCallbacks(actor);
            }
            CreateVillainActors();
            foreach (var actor in enemyActors)
            {
                enemyGroup.AddActor(actor, true);
                SetUpStatusTextCallbacks(actor);
            }

            battleUIBars.SetActive(true);

            speedManager.AssignBattle(battle);

            Invoke("DelayBattleStart", .8f);
        }

        /// <summary>Delays the start of a battle.</summary>
        /// <remarks>
        /// This method starts a battle with a delay. The delay is implemented using a separate thread.
        /// </remarks>
        private void DelayBattleStart()
        {
            battle.Start(true);
        }

        //public int villainTurnCount = 0;
        //public int villainsInBattleCount = 0;
        private Actor activatedEnergyShieldActor;

        /// <summary>Configures the energy shield.</summary>
        /// <remarks>
        /// If the energy shield is activated, this method increments the villain turn count if the current actor is a villain.
        /// If the villain turn count is equal to the number of villains in battle, the heroes' shield is disabled.
        /// </remarks>
        private void EnergyShieldConfig()
        {
            if (GameManager.Instance.hasShieldActivated)
            {
                if (battle.GetCurrentActor() == activatedEnergyShieldActor)
                {
                    DisableHeroesShield();
                }
                //if (villainTurnCount < villainsInBattleCount)
                //{
                //    if (battle.GetCurrentActor().villain)
                //    {
                //        villainTurnCount++;
                //    }
                //}
                //else
                //{
                //    DisableHeroesShield();
                //}
            }
        }

        /// <summary>Updates the count of villains in battle when a villain exits the shield.</summary>
        /// <remarks>Decrements the count of villains in battle if the shield is currently activated.</remarks>
        public void VillainExitShieldConfig()
        {
            //if (GameManager.Instance.hasShieldActivated)
            //{
            //    villainsInBattleCount--;
            //}
        }

        /// <summary>Invokes the shield ability for a given actor.</summary>
        /// <param name="actor">The actor invoking the shield ability.</param>
        /// <remarks>
        /// This method plays a sound effect, counts the number of villains in battle, reduces the actor's IG, activates the shield for all friendly actors, and starts a coroutine to animate the shield's activation. It also sets the GameManager's shield activation flag and current shield round count, and schedules the end of the turn.
        /// </remarks>
        private void InvokeShieldAbility(Actor actor)
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Armor_Hard_RR2_mono_OneShot, 0f);

            //villainsInBattleCount = 0;
            //villainTurnCount = 0;

            //for (int i = 0; i < enemyActors.Count; i++)
            //{
            //    if (enemyActors[i].HP > 0)
            //    {
            //        villainsInBattleCount++;
            //    }
            //}
            activatedEnergyShieldActor = actor;
            actor.LooseIG();

            GameManager.Instance.hasShieldActivated = true;
            GameManager.Instance.currentShieldRoundCount = 0;

            //for (int i = 0; i < friendlyActors.Count; i++)
            //{
            //    friendlyActors[i].actorComponentHolder.heroShield.SetActive(true);
            //}

            actor.actorComponentHolder.heroShield.SetActive(true);

            StartCoroutine(CRTweenImageFill(abilitiesMask, 1f, 0f, 0.2f));
            Invoke(nameof(DelayEndTurn), 1);
        }

        /// <summary>Delays the end of the hero's turn.</summary>
        /// <remarks>
        /// This method is used to delay the end of the hero's turn in a battle. It calls the EndHeroTurn method of the battle object.
        /// </remarks>
        private void DelayEndTurn()
        {
            battle.EndHeroTurn();


        }

        /// <summary>Disables the hero's shield.</summary>
        /// <remarks>
        /// This method sets the GameManager's hasShieldActivated flag to false and the currentShieldRoundCount to 0.
        /// It also deactivates the hero's shield for all friendly actors.
        /// </remarks>
        public void DisableHeroesShield()
        {
            GameManager.Instance.hasShieldActivated = false;
            GameManager.Instance.currentShieldRoundCount = 0;

            for (int i = 0; i < friendlyActors.Count; i++)
            {
                friendlyActors[i].actorComponentHolder.heroShield.SetActive(false);
            }
        }

        private bool combatButtonFlag = false;


        /// <summary>Displays the action input for a given actor.</summary>
        /// <param name="actor">The actor whose action input is being displayed.</param>
        /// <param name="actionInput">The action input to be displayed.</param>
        /// <exception cref="InvalidOperationException">Thrown when the actor is tired.</exception>
        private void ShowActionInput(Actor actor, ActionInput actionInput)
        {

            battle.ResetGestureData();



            itemAction = false;

            itemSelected = null;

            if (actor.AfflictionType == AfflictionData.AfflictionType.Tiredness)

            {

                battle.EndHeroTurn();

                return;

            }



            shieldButton.interactable = actor.HasIG();



            actor.actorComponentHolder.actorsGestureColliders[1].collider.enabled = true;

            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing action input for {0}", actor));

            actionInputSpecialAttackRef = actionInput;



            if (actor.Abilities.Length >= 3)

            {

                actor.Abilities[2].SetAbilityEnabled(actor.HasIG());

                // abilityButtons[2].SetAppearance(actor.GetComponent<Hero>().specialAttackButton);

            }



            gestureSpecialAttackButtonHide.SetActive(!actor.HasIG());

            gestureShieldButtonHide.SetActive(!actor.HasIG());





            var hasHealer = actor.actorComponentHolder.heroCharacterData.characterClass == CharacterClass.Healer;

            // healButton.SetActive(hasHealer);

            healGestureButton.SetActive(hasHealer);

            regularButtonText.text = hasHealer ? "HEAL" : "ATTACK";
            abilityButtons[0].GetComponent<Image>().sprite = hasHealer ? healButtonSprite : attackButtomSprite;


            regularAttackGestureButtonText.text = hasHealer ? "HEAL" : "ATTACK";



            for (var i = 0; i < actor.Abilities.Length; i++)

            {

                if (!actor.Abilities[i].Enabled)

                {

                    abilityButtons[i].interactable = false;

                    continue;

                }

                else

                {

                    var ability = actor.Abilities[i];

                    var actionType = ability.Data.Actions[0].Action;



                    abilityButtons[i].interactable = true;

                    abilityButtons[i].onClick.RemoveAllListeners();

                    abilityButtons[i].onClick.AddListener(() => { SelectAbility(actor, ability, actionInput.AbilitySelectCallback); });



                    if (abilityButtons[i].name == "Attack")

                    {



                        abilityButtons[i].onClick.AddListener(() =>

                        {

                            if (hasHealer)

                            {

                                //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Flame_02_mono_OneShot, 0f);

                            }



                            else

                            {

                                //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Sword_Hard_RR10_mono_OneShot, 0f);



                            }

                        });

                        gestureRegularAttackButton.onClick.RemoveAllListeners();

                        gestureRegularAttackButton.onClick.AddListener(() =>
                        {

                            if (hasHealer)

                            {

                                //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Flame_02_mono_OneShot, 0f);

                            }



                            else

                            {

                                //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Sword_Hard_RR10_mono_OneShot, 0f);



                            }

                            SelectAbility(actor, ability, actionInput.AbilitySelectCallback);
                        });





                        actor.actorComponentHolder.gestureControlData.regularAttackAbilityEvent.RemoveAllListeners();

                        actor.actorComponentHolder.gestureControlData.regularAttackAbilityEvent.AddListener(() => { SelectAbility(actor, ability, actionInput.AbilitySelectCallback); });

                    }

                    else if (abilityButtons[i].name == "Defend")

                    {

                        abilityButtons[i].onClick.AddListener(() =>

                        {

                            //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Armor_Hard_RR2_mono_OneShot, 0f);

                        });

                        gestureDefendButton.onClick.RemoveAllListeners();

                        gestureDefendButton.onClick.AddListener(() =>
                        {

                            //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Armor_Hard_RR2_mono_OneShot, 0f);

                            SelectAbility(actor, ability, actionInput.AbilitySelectCallback);
                        });



                        actor.actorComponentHolder.gestureControlData.defendAbilityEvent.RemoveAllListeners();

                        actor.actorComponentHolder.gestureControlData.defendAbilityEvent.AddListener(() =>
                        {

                            // AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Whoosh_Hit_Armor_Hard_RR2_mono_OneShot, 0f);

                            SelectAbility(actor, ability, actionInput.AbilitySelectCallback);
                        });

                    }



                    if (abilityButtons[i].name == "SpecialAttack")

                    {

                        abilityButtons[i].onClick.AddListener(() =>

                        {

                            //AudioManager.Instance.PlaySfx(AudioClipId.CHARGE_Complex_Wet_12_Semi_Up_500ms_stereo_OneShot, 0f);

                        });

                        actor.actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains = actor.actorComponentHolder.abilites[2].TargetType == BattleInteractorData.TargetType.AllActors;



                        if (actor.actorComponentHolder.gestureControlData.hasAbilityToAttackAllVillains == false)

                        {

                            actor.actorComponentHolder.gestureControlData.specialAttackTargetsCount = 1;

                        }

                        else

                        {

                            var count = 0;

                            for (int e = 0; e < enemyActors.Count; e++)

                            {

                                if (enemyActors[e].HP > 0)

                                {

                                    count++;

                                }

                            }

                            actor.actorComponentHolder.gestureControlData.specialAttackTargetsCount = count;

                        }





                        actor.actorComponentHolder.gestureControlData.hasIgSpecialAttack = true;



                        gestureSpecialAttackButton.onClick.RemoveAllListeners();

                        gestureSpecialAttackButton.onClick.AddListener(() =>
                        {

                            //AudioManager.Instance.PlaySfx(AudioClipId.CHARGE_Complex_Wet_12_Semi_Up_500ms_stereo_OneShot, 0f);



                            SelectAbility(actor, ability, actionInput.AbilitySelectCallback);
                        });





                        actor.actorComponentHolder.gestureControlData.specialAttackAbilityEvent.RemoveAllListeners();

                        actor.actorComponentHolder.gestureControlData.specialAttackAbilityEvent.AddListener(() => { SelectAbility(actor, ability, actionInput.AbilitySelectCallback); });



                        abilityButtons[i].gameObject.SetActive(true);

                        specialAttackButton = abilityButtons[i];

                        specialAttackButton.transform.GetChild(0).GetComponent<Text>().text = string.Format("{0} /n specialAttack", actor.actorComponentHolder.heroCharacterData.characterName);



                        //if (TutorialManager.tutorialInProgress)

                        //{

                        //    if (actor.DisplayName != "Toxy")

                        //    {

                        //        abilityButtons[i].onClick.RemoveAllListeners();

                        //        abilityButtons[i].onClick.AddListener(() => { SelectAbility(actor, actor.Abilities[0], actionInput.AbilitySelectCallback); });

                        //    }

                        //}

                    }

                }

            }



            for (var i = actor.Abilities.Length; i < abilityButtons.Length; i++)

            {

                abilityButtons[i].interactable = false;

            }



            gestureShieldButton.onClick.RemoveAllListeners();

            gestureShieldButton.onClick.AddListener(() => { InvokeShieldAbility(actor); });





            shieldButton.interactable = true;
            shieldButton.onClick.RemoveAllListeners();

            shieldButton.onClick.AddListener(() =>
            {
                shieldButton.interactable = false;
                InvokeShieldAbility(actor);
            });



            actor.actorComponentHolder.gestureControlData.shieldAbilityEvent.RemoveAllListeners();

            actor.actorComponentHolder.gestureControlData.shieldAbilityEvent.AddListener(() => { InvokeShieldAbility(actor); });



            //if (!(actor.Group.Inventory is StackedInventory))

            //{

            //    Debug.LogError("The example Battle Manager only works with Stacked Inventories. Please change the inventory type" +

            //        "on the manager object's InventoryBuilder component.");

            //    return;

            //}

            //inventory = GetComponent<InventoryBuilder>().GenerateInventory();

            StackedItem[] items = null;

            items = ((StackedInventory)inventory).GetCurrentUserItems();





            //            Debug.LogError(inventory+"  item group");

            //switch (rules.ItemComsumptionMoment)

            //{

            //    case BattleRules.RoundStartModeItemComsumptionMoment.OnRoundStart:

            //        items = ((StackedInventory)actor.Group.Inventory).GetFilteredItems(Inventory.Filter.All);

            //        break;

            //    case BattleRules.RoundStartModeItemComsumptionMoment.OnTurn:

            //        items = ((StackedInventory)actor.Group.Inventory).GetFilteredItems(Inventory.Filter.All);

            //        break;

            //    case BattleRules.RoundStartModeItemComsumptionMoment.OnTurnButMarkPendingOnSelect:

            //        items = ((StackedInventory)actor.Group.Inventory).GetFilteredItems(Inventory.Filter.ExcludePending);

            //        break;

            //}

            //Debug.LogError(items.Length+" ...............");

            itemButton.interactable = items.Length > 0;


            gestureItemButton.onClick.RemoveAllListeners();// commented on sept 19           

            gestureItemButton.onClick.AddListener(() =>

            {



                ShowItemInput(actor, items, actionInput);

                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });



            itemButton.onClick.RemoveAllListeners();// commented on sept 19           

            itemButton.onClick.AddListener(() =>

            {

                actor.actorComponentHolder.actorsGestureColliders[1].collider.enabled = false;

                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_07_mono_OneShot, 0f);

                ShowItemInput(actor, items, actionInput);

                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });

            actor.actorComponentHolder.gestureControlData.itemAbilityEvent.RemoveAllListeners();

            actor.actorComponentHolder.gestureControlData.itemAbilityEvent.AddListener(() =>

            {



                ShowItemInput(actor, items, actionInput);

                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });







            swapButton.interactable = GetSwapHeroSelectionStatus();



            gestureSwapButton.onClick.RemoveAllListeners();

            gestureSwapButton.onClick.AddListener(() =>

            {
                ShowSwapHeroesSelection(actor, actionInput);
                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });



            swapButton.onClick.RemoveAllListeners();

            swapButton.onClick.AddListener(() =>
            {
                actor.actorComponentHolder.actorsGestureColliders[1].collider.enabled = false;

                //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Clean_with_Tail_mono_OneShot, 0f);
                ShowSwapHeroesSelection(actor, actionInput);
                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
            });

            actor.actorComponentHolder.gestureControlData.swapAbilityEvent.RemoveAllListeners();

            actor.actorComponentHolder.gestureControlData.swapAbilityEvent.AddListener(() =>

            {
                ShowSwapHeroesSelection(actor, actionInput);
                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
            });





            backButton.onClick.RemoveAllListeners();

            backButton.onClick.AddListener(() =>

            {

                //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Click_Jigsaw_Crop_01_stereo_OneShot, 0f);



                switchFromBackButton = true;

                StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0.2f));

                StartCoroutine(CRSwitchToActionInput(() => { ShowActionInput(actor, actionInput); }));

                //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });



            actor.actorComponentHolder.gestureControlData.abilityCancelledEvent.RemoveAllListeners();

            actor.actorComponentHolder.gestureControlData.abilityCancelledEvent.AddListener(() =>

            {

                switchFromBackButton = true;

                StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0.2f));

                StartCoroutine(CRSwitchToActionInput(() => { ShowActionInput(actor, actionInput); }));

                //                BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

            });





            targetsMask.gameObject.SetActive(false);
            itemsMask.gameObject.SetActive(false);
            abilitiesMask.gameObject.SetActive(true);
            swapHeroMask.gameObject.SetActive(false);
            actorInfoCardMask.gameObject.SetActive(false);

            StartCoroutine(CRTweenImageFill(abilitiesMask, 0f, 1f, 0.2f));


            for (var i = 0; i < itemButtons.Count; i++)

            {

                Destroy(itemButtons[i].gameObject);

                //itemButtons[i].itemButton.onClick.RemoveAllListeners();

                //itemButtons[i].itemButton.interactable = false;

            }

            itemButtons = new List<ItemProfile>(0);



            switchFromBackButton = false;





        }


        /// <summary>Uses the IG (Instant Gratification) ability of the given actor.</summary>
        /// <param name="actor">The actor that will use the ability.</param>
        /// <remarks>
        /// This method checks if the given actor is the current actor in the battle. If so, the IG ability is used.
        /// </remarks>
        private void UseIG(Actor actor)
        {
            if (actor == battle.GetCurrentActor())
            {
                //	ShowActionInput(actor, actionInputSpecialAttackRef);
            }
        }


        /// <summary>Sets the interactability of the swap hero profile buttons and updates their bars.</summary>
        /// <remarks>
        /// The interactability of a swap hero profile button is determined by whether the corresponding hero is available and not already in battle.
        /// If the hero is not available, the button is not interactable and the "already in battle" indicator is shown.
        /// If the hero is available but already in battle or has less than 50% health, the button is not interactable and the "already in battle" indicator is shown.
        /// Otherwise, the button is interactable and the "already in battle" indicator is hidden.
        /// </remarks>
        private bool GetSwapHeroSelectionStatus()
        {
            List<int> actorsAvailableToSwap = new List<int>();
            for (int i = 0; i < swapHeroProfiles.Length; i++)
            {
                actorsAvailableToSwap.Add(0);
            }

            // print(actorsAvailableToSwap.Count + " befre  availbe heroes");
            for (var i = 0; i < swapHeroProfiles.Length; i++)
            {
                float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, swapHeroProfiles[i].HeroId, true);
                swapHeroProfiles[i].gameObject.SetActive(true);

                if (health > 0)
                {
                    swapHeroProfiles[i].SwapHeroProfileButton.interactable = true;
                    for (var k = 0; k < friendlyActors.Count; k++)
                    {
                        if (friendlyActors[k].ActorID == swapHeroProfiles[i].HeroId)
                        {
                            //print("heroesi n battle lock");
                            swapHeroProfiles[i].gameObject.SetActive(false);
                            actorsAvailableToSwap.RemoveAt(0);
                            break;
                        }
                    }

                }
                else
                {
                    print("health away");
                    //Temporary
                    //swapHeroProfiles[i].gameObject.SetActive(false);
                    actorsAvailableToSwap.Remove(0);
                }
            }

            print("in GetSwapHeroSelectionStatus " + actorsAvailableToSwap.Count + "  availbe heroes");

            if (actorsAvailableToSwap.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>Displays the swap heroes selection screen.</summary>
        /// <param name="actor">The actor whose hero is being swapped.</param>
        /// <param name="actionInput">The input action that triggered the swap.</param>
        /// <remarks>
        /// This method sets the swap heroes interactable and displays the available heroes for swapping.
        /// It also sets up the swap hero profile buttons and their corresponding actions.
        /// </remarks>
        private void ShowSwapHeroesSelection(Actor actor, ActionInput actionInput)
        {
            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing item input for {0}", actor));

            GetSwapHeroSelectionStatus();
            for (var i = 0; i < swapHeroProfiles.Length; i++)
            {
                var id = swapHeroProfiles[i].HeroId;

                //swapHeroProfiles[i].HpIgImageEnable(true);

                // swapHeroProfiles[i].hpBar.gameObject.SetActive(true);
                // swapHeroProfiles[i].igBar.gameObject.SetActive(true);

                //swapHeroProfiles[i].gameObject.SetActive(PlayerPrefsConfiguration.IsHeroAvailable(id));

                swapHeroProfiles[i].SwapHeroProfileButton.onClick.RemoveAllListeners();
                swapHeroProfiles[i].SwapHeroProfileButton.onClick.AddListener(() =>
                {
                    StartCoroutine(SwapManager(actor, actionInput, id));
                    //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);
                });
            }
            swapButton.onClick.RemoveAllListeners();

            abilitiesMask.gameObject.SetActive(false);
            swapHeroMask.gameObject.SetActive(true);

            StartCoroutine(CRSwitchToSwapHeroInput());
        }

        /// <summary>Enables the hero roaster and sets up the swap hero profiles.</summary>
        /// <param name="actor">The actor whose hero is being swapped.</param>
        /// <remarks>
        /// This method sets the swap hero profiles to be interactable and active based on whether the corresponding hero is available.
        /// It also sets the HP and IG bars to be visible and sets up the SwapHeroProfileButton to call the SwapDefeatHero method with the actor and hero ID as parameters.
        /// Finally, it sets the appropriate masks to be active and switches to the swap hero input.
        /// </remarks>
        public void EnableHeroesRoaster(Actor actor)
        {
            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing item input for {0}", actor));

            GetSwapHeroSelectionStatus();
            for (var i = 0; i < swapHeroProfiles.Length; i++)
            {
                var id = swapHeroProfiles[i].HeroId;
                swapHeroProfiles[i].gameObject.SetActive(PlayerPrefsConfiguration.IsHeroAvailable(id));

                swapHeroProfiles[i].SwapHeroProfileButton.onClick.RemoveAllListeners();
                swapHeroProfiles[i].SwapHeroProfileButton.onClick.AddListener(() => SwapDefeatHero(actor, id));
            }


            itemsMask.gameObject.SetActive(false);
            targetsMask.gameObject.SetActive(false);
            abilitiesMask.gameObject.SetActive(false);
            swapHeroMask.gameObject.SetActive(true);

            StartCoroutine(CRSwitchToSwapHeroInput(false));

            //backButton.onClick.RemoveAllListeners();
            // backButton.onClick.AddListener(() => HideHeroRoaster());


        }

        private BattleDelayElement exittedActorBattleDelayElement;
        bool flag = false;

        /// <summary>Swaps a defeated hero with a new one.</summary>
        /// <param name="actor">The actor whose hero is being swapped.</param>
        /// <param name="heroSpawnId">The ID of the hero to be spawned.</param>
        /// <remarks>
        /// This method hides the hero roaster, exits the hero swap pop-up, and sets the actor's entry in battle.
        /// It then creates a new hero actor, sets its speed, and adds it to the player group.
        /// Finally, it sets up status text callbacks, initiates the hero exit and entry animation delay, and releases the battle after a delay.
        /// </remarks>
        private void SwapDefeatHero(Actor actor, int heroSpawnId)
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);

            HideHeroRoaster();

            actor.actorComponentHolder.OnHeroSwapExitHidePopUp();
            actor.actorComponentHolder.ActorEntryInBattle();

            var preActor = actor.actorComponentHolder.actor;
            exittedActorBattleDelayElement = preActor.actorComponentHolder.battleDelayElement;

            var reviveGameObject = CreateHeroActor(heroSpawnId, actor.actorComponentHolder.parentIndex, preActor); // todo

            SetActorSpeedOnSwapAndRevive(reviveGameObject.GetComponent<Actor>());
            var reviveActor = reviveGameObject.GetComponent<Actor>();

            //if (TutorialManager.tutorialInProgress && flag == false)
            //{
            //    flag = true;
            //    reviveActor.LooseIG();
            //}

            reviveActor.gameObject.SetActive(false);
            reviveActor.actorComponentHolder.actorAnimator.enabled = false;


            friendlyActors[reviveActor.actorComponentHolder.friendlyActorIndex] = reviveActor;
            playerGroup.AddActor(reviveActor, true, true, preActor);
            SetUpStatusTextCallbacks(reviveActor);
            preActor.actorComponentHolder.actorAnimator.SetTrigger("Exit");


            SpeedManager.Instance.nextRoundSpeedBars.sortObjects();

            StartCoroutine(HeroExitAndEntryAnimationDelay(preActor, reviveActor));
            Invoke(nameof(DelayReleaseBattle), 1.4f);

        }

        /// <summary>Delays the exit and entry animation of two actors.</summary>
        /// <param name="preActor">The actor that is currently on stage.</param>
        /// <param name="newActor">The actor that will replace the current actor on stage.</param>
        /// <returns>An IEnumerator that can be used to delay the exit and entry animation of two actors.</returns>
        private IEnumerator HeroExitAndEntryAnimationDelay(Actor preActor, Actor newActor)
        {
            yield return null;
            swapHeroMask.gameObject.SetActive(false);
            yield return new WaitForSeconds(1);
            preActor.gameObject.SetActive(false);


            newActor.gameObject.SetActive(true);
            newActor.actorComponentHolder.actorAnimator.enabled = true;

        }

        /// <summary>Releases the battle delay lock and exits the next actor.</summary>
        private void DelayReleaseBattle()
        {
            exittedActorBattleDelayElement.ReleaseBattleDelayLock("mngr " + exittedActorBattleDelayElement.name);
            GameManager.Instance.ExitNextActor();

        }

        /// <summary>Hides the hero roaster by animating the swapHeroMask and backButton.</summary>
        /// <remarks>
        /// This method uses coroutines to animate the swapHeroMask and backButton. The swapHeroMask's fill amount is tweened from 1 to 0 over 0.2 seconds.
        /// The backButton's Y rotation is tweened from 90 to 0 over 0 seconds.
        /// </remarks>
        private void HideHeroRoaster()
        {
            StartCoroutine(CRTweenImageFill(swapHeroMask, 1f, 0f, 0.2f));

            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0, 0));
        }


        /// <summary>Displays a list of items for the player to select from.</summary>
        /// <param name="actor">The actor selecting the item.</param>
        /// <param name="items">The list of items to display.</param>
        /// <param name="actionInput">The action input to be executed after an item is selected.</param>
        private void ShowItemInput(Actor actor, StackedItem[] items, ActionInput actionInput)
        {
            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing item input for {0}", actor));
            itemButtons = new List<ItemProfile>();

            var actorClass = actor.Hero.actor_Type;
            var consumableItems = GameManager.Instance.heroesData.consumable_Items;

            for (var i = 0; i < items.Length; i++)
            {
                var isApplicableOnActor = false;

                if (i < consumableItems.Count)
                {
                    var itemClassesArray = consumableItems[i].itemClasses;
                    foreach (var Class in itemClassesArray)
                    {
                        if (actor.Hero.actor_Type == Class)
                        {
                            isApplicableOnActor = true;
                            break;
                        }
                    }
                }

                if (isApplicableOnActor)
                {
                    var item = items[i].Item;
                    var itemCard = Instantiate(itemButtonPrefab, itemButtonParent).GetComponent<ItemProfile>();
                    itemCard.ItemClass = actor.Hero.actor_Type;

                    itemCard.SetItemButtonData(items[i].Item.Data, items[i]);
                    itemCard.consumableItemEffectManager.InitReferences(item.Data.LaunchEffect);

                    itemCard.itemButton.interactable = items[i].GetFilteredAmount(Inventory.Filter.ExcludePending) > 0;
                    itemCard.itemButton.onClick.RemoveAllListeners();
                    Debug.Log(" actor.Hero.actor_Type=" + actor.Hero.actor_Type);
                    var itemProfile = itemCard;
                    itemCard.itemButton.onClick.AddListener(() =>
                    {
                        SelectItem(actor, item, actionInput.ItemSelectCallback);


                        //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_12_mono_OneShot, 0f);
                    });

                    var itemValidTargets = CheckItemValidTargets(item);
                    //print(i + "   " + !itemValidTargets + " checker item valid targets");
                    //itemCard.noValidTarget.SetActive(!itemValidTargets);

                    //if (!itemCard.noValidTarget.activeSelf)
                    //{
                    //    itemCard.noValidTarget.SetActive(!itemCard.itemButton.interactable);
                    //}

                    //itemCard.itemButton.interactable = !itemCard.noValidTarget.activeSelf;


                    var itemAmount = PlayerPrefsConfiguration.GetConsumableItemAmount(item.Data.item_Id);
                    if (itemAmount <= 0)
                    {
                        //itemCard.noValidTarget.SetActive(true);
                        itemCard.itemButton.interactable = false;
                    }
                    itemButtons.Add(itemCard);
                }
            }
            if (TutorialManager.tutorialInProgress)
            {
                for (var i = 0; i < items.Length; i++)
                {
                    //itemButtons[i].noValidTarget.SetActive(true);

                    var currentTutorialItems = TutorialManager.GetCurrentTutorialItemsId();
                    for (var j = 0; j < currentTutorialItems.Length; j++)
                    {
                        if (currentTutorialItems[j] == items[i].Item.Data.item_Id)
                        {
                            //itemButtons[i].noValidTarget.SetActive(false);

                        }
                    }
                    //itemButtons[i].itemButton.enabled = !itemButtons[i].noValidTarget.activeSelf;

                }
            }
            itemButton.onClick.RemoveAllListeners();

            itemsMask.gameObject.SetActive(true);
            StartCoroutine(CRSwitchToItemInput());
        }


        /// <summary>Checks if an item has valid targets.</summary>
        /// <param name="item">The item to check.</param>
        /// <returns>True if the item has valid targets, false otherwise.</returns>
        /// <remarks>
        /// This method checks if an item has valid targets based on its type and properties. If the item is a healing item and has the ability to revive heroes, it will check if there are any dead heroes to revive. If the item is a curing item, it will check if the target has the affliction that the item can cure. If the item is an IG-increasing item, it will check if the target's IG is less than its maximum IG. If the item is a healing item,
        private bool CheckItemValidTargets(Item item)
        {
            if (item.Data.Actions[0].Action == ChainEvaluator.ActionType.Heal && (item.Data.reviveHero == true || item.Data.halfReviveHero))
            {
                for (int i = 1; i <= 11; i++)
                {
                    if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, i, true) <= 0
                         && PlayerPrefsConfiguration.IsHeroAvailable(i))
                    {
                        reviveHeroAvailble = true;
                        return true;
                    }
                    else
                    {
                        reviveHeroAvailble = false;
                    }

                }
                if (reviveHeroAvailble == false)
                {
                    return false;
                }
            }

            //for(int i = 0;i<validTargets.Length;i++)
            //Debug.LogError(validTargets[i].DisplayName+" Valid Targets for item");
            var validTargets = battle.GetItemValidTargets(item);
            foreach (var target in validTargets)
            {
                //todo
                //if (target.actorComponentHolder.heroDefend == null)
                //{
                //    return false;
                //}



                if (item.Data.Actions[0].Action == ChainEvaluator.ActionType.Heal)
                {
                    if (target.HP < target.MaxHP)
                    {
                        return true;
                        //	Debug.LogError(target.DisplayName + " not valid for item action");

                    }
                }
                else if (item.Data.Actions[0].Action == ChainEvaluator.ActionType.Damage)
                {
                    //if (target.villain)
                    {
                        print("damge item target");
                        return true;
                        //	Debug.LogError(target.DisplayName + " not valid for item action");

                    }
                }
            }
            return false;
        }
        private bool actorRevivedInTheBattle = false;

        /// <summary>Displays the heroes that can be revived and handles the revival process.</summary>
        /// <remarks>
        /// This method iterates through the swapHeroProfiles array and checks if a hero can be revived. If a hero can be revived, the corresponding SwapHeroProfileButton is made interactable and its HpIgImageEnable, hpBar, igBar, noHealth, and alreadyInBattle GameObjects are set to false. The SwapHeroProfileButton's onClick event is then set to handle the revival process. If no hero can be revived, the corresponding SwapHeroProfileButton is set to inactive. After all heroes have been checked, the itemsMask and abilitiesMask GameObjects are set to inactive, and the swapHeroMask GameObject is
        private void ShowReviveTargets()
        {
            for (int hero = 0; hero < swapHeroProfiles.Length; hero++)
            {
                var target = swapHeroProfiles[hero].HeroId;// GameManager.Instance.gameTeam.heroes[swapHeroProfiles[hero].heroId - 1];

                if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target, true) <= 0
                    && PlayerPrefsConfiguration.IsHeroAvailable(target))
                {
                    var i = hero;

                    swapHeroProfiles[i].SwapHeroProfileButton.interactable = true;

                    //swapHeroProfiles[i].noHealth.SetActive(false);
                    //swapHeroProfiles[i].alreadyInBattle.SetActive(false);
                    //swapHeroProfiles[i].noHealth.SetActive(false);

                    swapHeroProfiles[i].SwapHeroProfileButton.onClick.RemoveAllListeners();
                    swapHeroProfiles[i].SwapHeroProfileButton.onClick.AddListener(delegate
                    {
                        for (int b = 0; b < swapHeroProfiles.Length; b++)
                        {
                            swapHeroProfiles[i].SwapHeroProfileButton.interactable = false;
                        }

                        StartCoroutine(CRTweenImageFill(swapHeroMask, 1f, 0f, 0.2f));

                        StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0, 0));
                        /* if (itemSelected.Data.halfReviveHero)
                        {

                            int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId);

                            PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId, maxHP / 2);
                            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0, 0));
                            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();

                            itemSelected.Consume(1);
                            for (int i = 0; i < targetButtons.Length; i++)
                            {
                                targetButtons[i].onClick.RemoveAllListeners();
                                targetButtons[i].interactable = false;
                            }

                            StartCoroutine(CRTweenImageFill(targetsMask, 1f, 0f, 0.2f));
                            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
                            battle.EndHeroTurn();
                        }
                        else*/
                        {
                            //                                Debug.LogError("111111111111111111actor Revived while all heroes in the scene");
                            actorRevivedInTheBattle = false;
                            for (int heroParent = 0; heroParent < heroesParent.Length; heroParent++)
                            {
                                ActorComponentHolder actorComponentHolder = heroesParent[heroParent].GetComponent<ActorComponentHolder>();
                                if (actorComponentHolder.actor == null || actorComponentHolder.actor.HP <= 0)
                                {
                                    actorRevivedInTheBattle = true;
                                    var preActor = actorComponentHolder.actor;



                                    int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target);
                                    if (itemSelected.Data.reviveHero)
                                    {
                                        PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target, maxHP, true);
                                    }
                                    else if (itemSelected.Data.halfReviveHero)
                                    {
                                        PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target, maxHP / 2, true);
                                    }


                                    // Debug.LogError(target.heroName + "   " + hero + "    " + heroParent + " Setting this For Item Acction");

                                    actorComponentHolder.ActorEntryInBattle();

                                    var reviveGameObject = CreateHeroActor(target, heroParent, actorComponentHolder.actor ? actorComponentHolder.actor : null);
                                    SetActorSpeedOnSwapAndRevive(reviveGameObject.GetComponent<Actor>());
                                    var reviveActor = reviveGameObject.GetComponent<Actor>();

                                    friendlyActors[reviveActor.actorComponentHolder.friendlyActorIndex] = reviveActor;
                                    playerGroup.AddActor(reviveActor, true, true, preActor);
                                    SetUpStatusTextCallbacks(reviveActor);
                                    if (preActor)
                                    {
                                        preActor.gameObject.SetActive(false);
                                    }
                                    SpeedManager.Instance.nextRoundSpeedBars.sortObjects();

                                    //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);


                                    // SpeedManager.Instance.ChangeCurrentSpeedBarImage(reviveActor, preActor.hero.heroId);

                                    break;
                                }
                            }
                            if (actorRevivedInTheBattle == false)
                            {
                                //   Debug.LogError(target.heroName + "  (Hp)  -  " + PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId)
                                //+ "   (IG) - " + PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId));

                                //  Debug.LogError("actor Revived while all heroes in the scene");
                                if (itemSelected.Data.reviveHero)
                                {
                                    var maxHp = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target);
                                    PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target, maxHp, true);
                                }
                                else if (itemSelected.Data.halfReviveHero)
                                {
                                    var maxHp = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target);

                                    PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target, maxHp / 2, true);
                                }
                                // PlayerPrefsConfiguration.SetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId, target.maxHP);

                                //         Debug.LogError(target.heroName + "  (Hp)  -  " + PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId)
                                //  + "   (IG) - " + PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, target.heroId));

                            }
                            //                                Debug.LogError(".. ending turn hero ");
                            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0, 0));
                            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();


                            itemSelected.Consume(1);
                            for (int i = 0; i < targetButtons.Length; i++)
                            {
                                targetButtons[i].onClick.RemoveAllListeners();
                                targetButtons[i].interactable = false;
                            }

                            StartCoroutine(CRTweenImageFill(targetsMask, 1f, 0f, 0.2f));



                            Invoke(nameof(DelayNextTurn), 1);



                        }
                        //SelectTarget(actor, target, targetInput.TargetSelectCallback);
                    });


                    swapHeroProfiles[i].gameObject.SetActive(true);
                }
                else
                {
                    swapHeroProfiles[hero].gameObject.SetActive(false);
                }

            }



            itemsMask.gameObject.SetActive(false);
            abilitiesMask.gameObject.SetActive(false);
            swapHeroMask.gameObject.SetActive(true);
            StartCoroutine(CRSwitchToSwapHeroInput());



        }

        /// <summary>Delays the next turn of the hero in the battle.</summary>
        /// <remarks>
        /// This method is called when a hero is revived in the battle and needs to wait until their next turn.
        /// </remarks>
        private void DelayNextTurn()
        {
            battle.EndHeroTurn(actorRevivedInTheBattle);

        }

        /// <summary>Plays a sound effect for when the hero exits.</summary>
        /// <remarks>
        /// This method plays a specific sound effect using the AudioManager singleton instance.
        /// </remarks>
        public void PlaySfxHeroExit()
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);

        }


        /// <summary>Displays the target input for a given actor.</summary>
        /// <param name="actor">The actor for whom the target input is being displayed.</param>
        /// <param name="targetInput">The target input to be displayed.</param>
        /// <exception cref="InvalidOperationException">Thrown when the application isn't in foreground.</exception>
        private void ShowTargetInput(Actor actor, TargetInputSingleActor targetInput)
        {
            //            Debug.Log("Display Targets PopUp  " + actor.actorComponentHolder.playerInputType);
            #region Revive Target Input
            if (reviveHeroAvailble && itemAction && (itemSelected.Data.reviveHero || itemSelected.Data.halfReviveHero))
            {
                ShowReviveTargets();
                return;

            }
            #endregion Revive Target Input

            var targetCount = 0;
            //var setItemHPIncreaseValue = false;
            if ((actor.AfflictionType == AfflictionData.AfflictionType.Confusion || actor.hasRandomTarget) && itemAction == false)
            {
                var sortedValidTargets = SortActorsByPosition(targetInput.ValidTargets);

                var actionTarget = sortedValidTargets.ElementAt(UnityEngine.Random.Range(0, sortedValidTargets.Count()));

                if (actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Gesture)
                {
                    actor.actorComponentHolder.gestureControlData.isActorConfused = true;

                    actor.actorComponentHolder.gestureControlData.confusedActorTargetsEvent.RemoveAllListeners();
                    actor.actorComponentHolder.gestureControlData.confusedActorTargetsEvent.AddListener(delegate
                    {
                        SelectTarget(actor, actionTarget, targetInput.TargetSelectCallback);
                    });
                }
                else
                {
                    SelectTarget(actor, actionTarget, targetInput.TargetSelectCallback);
                }
            }
            else //if( (actor.AfflictionType == AfflictionData.AfflictionType.None || actor.AfflictionType == AfflictionData.AfflictionType.Tiredness
                 //|| actor.AfflictionType == AfflictionData.AfflictionType.Slowness )&& !actor.hasRandomTarget)
            {
                //Ares.VerboseLogger.Log(string.Format("[Manager] Showing single target input for {0}", actor));

                //                print(tutorialBattle + "  1111111111111111111111111111");
                var sortedValidTargets = SortActorsByPosition(targetInput.ValidTargets);

                if (itemAction)
                {
                    if (itemSelected.Data.hasRandomTarget)
                    {
                        var actionTarget = sortedValidTargets.ElementAt(UnityEngine.Random.Range(0, sortedValidTargets.Count()));
                        SelectTarget(actor, actionTarget, targetInput.TargetSelectCallback);
                        return;
                    }
                }


                if (tutorialBattle)
                {
                    //if (actor.hero.heroClass == Hero.HeroClass.Healer)
                    //{
                    //    if (actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Button)
                    //    {
                    //        SelectTarget(actor, sortedValidTargets[1], targetInput.TargetSelectCallback);
                    //    }
                    //    else if (actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Gesture)
                    //    {
                    //        actor.actorComponentHolder.gestureControlData.targetActors.Add(sortedValidTargets[1]);

                    //        sortedValidTargets[1].actorComponentHolder.gestureControlData.selectedTargetEvent.RemoveAllListeners();
                    //        sortedValidTargets[1].actorComponentHolder.gestureControlData.selectedTargetEvent.AddListener(delegate { SelectTarget(actor, sortedValidTargets[1], targetInput.TargetSelectCallback); });


                    //    }

                    //    return;
                    //}
                }
                //for (int i = 0; i < sortedValidTargets.Length; i++) Debug.LogError(".... Actor target - "+ sortedValidTargets[i].DisplayName);
                var setOff = new List<TargetButton>();
                var gestureInput = actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Gesture;

                if (gestureInput)
                {
                    actor.actorComponentHolder.gestureControlData.targetActors = new List<Actor>();

                }
                for (var i = 0; i < sortedValidTargets.Length; i++)
                {
                    var target = sortedValidTargets[i];
                    if (gestureInput)
                    {
                        actor.actorComponentHolder.gestureControlData.targetActors.Add(target);

                        //if (actor.hero.heroClass == Hero.HeroClass.Healer)
                        //{
                        //    //GameManager.Instance.actorHighlighter.GestureHighlight(target, ActorHighlighter.HighlightType.ActiveHealTargets);

                        //}
                        //else
                        //{
                        //    //GameManager.Instance.actorHighlighter.GestureHighlight(target, ActorHighlighter.HighlightType.ActiveAttackTargets);
                        //}
                        if (target.actorComponentHolder.heroDefend)
                        {
                            //disabling defend collider when healer ability starts     target.actorComponentHolder.actorsGestureColliders[0].collider.enabled = true;
                            target.actorComponentHolder.actorsGestureColliders[1].collider.enabled = true;

                        }
                        else
                        {
                            target.actorComponentHolder.actorsGestureColliders[0].collider.enabled = true;

                        }
                    }
                    targetButtons[i].name = target.DisplayName + " SelectTarget";


                    if (itemAction)
                    {
                        if (itemSelected.Data.Actions[0].Action == ChainEvaluator.ActionType.Cure)
                        {
                            if (target.afflictionOnThisActor)
                            {
                                if ((itemSelected.Data.removeStatusEffect == ItemData.RemoveStatusEffect.Confusion &&
                                     target.afflictionOnThisActor.AfflictionStatus != AfflictionData.AfflictionType.Confusion) ||
                                     (itemSelected.Data.removeStatusEffect == ItemData.RemoveStatusEffect.Tiredness &&
                                     target.afflictionOnThisActor.AfflictionStatus != AfflictionData.AfflictionType.Tiredness) ||
                                     (itemSelected.Data.removeStatusEffect == ItemData.RemoveStatusEffect.Slowness &&
                                     target.afflictionOnThisActor.AfflictionStatus != AfflictionData.AfflictionType.Slowness))
                                {
                                    //Debug.LogError(target.DisplayName + " not valid for item action");
                                    setOff.Add(targetButtons[i]);
                                    continue;
                                }
                            }
                            else
                            {
                                //Debug.LogError(target.DisplayName + " not valid for item action");
                                setOff.Add(targetButtons[i]);
                                continue;
                            }
                        }
                        else if (itemSelected.Data.increaseIg)
                        {
                            if (target.IG >= target.MaxIG)
                            {
                                setOff.Add(targetButtons[i]);
                                //	Debug.LogError(target.DisplayName + " not valid for item action");
                                continue;
                            }
                        }
                        else if (itemSelected.Data.Actions[0].Action == ChainEvaluator.ActionType.Heal && !itemSelected.Data.increaseIg)
                        {
                            if (TutorialManager.tutorialInProgress)
                            {
                                SelectTarget(actor, sortedValidTargets[0], targetInput.TargetSelectCallback);


                                return;
                            }
                            if (target.HP >= target.MaxHP)
                            {
                                setOff.Add(targetButtons[i]);
                                //	Debug.LogError(target.DisplayName + " not valid for item action");
                                continue;
                            }
                            //else
                            //                     {
                            //	setItemHPIncreaseValue = true;
                            //                     }
                        }
                    }
                    //targetButtons[i].SetAppearance(abilityButtonTargetColors.Evaluate((float)target.HP / target.MaxHP), target.DisplayName);

                    var targetSelectionCard = targetButtons[i].GetComponent<TargetSelectionCard>();

                    if (target.actorComponentHolder.heroDefend == null)
                    {
                        var villainData = target.actorComponentHolder.villainCharacterData;
                        targetSelectionCard.SetDataForVillain(villainData);
                    }
                    else
                    {
                        var heroData = target.actorComponentHolder.heroCharacterData;
                        targetSelectionCard.SetDataForHero(heroData);
                    }

                    //Debug.LogError(target.DisplayName+" Setting this For Item Acction");
                    targetButtons[i].interactable = true;

                    target.actorComponentHolder.isThisActorValidForActiveTurnActorAbility = true;

                    targetButtons[i].onClick.RemoveAllListeners();

                    targetButtons[i].onClick.AddListener(delegate
                    {
                        SelectTarget(actor, target, targetInput.TargetSelectCallback);
                        //if (itemAction)
                        //{
                        //    //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_04_mono_OneShot, 0f);
                        //}

                        //else if (actor.hero.heroClass == Hero.HeroClass.Healer)
                        //{
                        //    //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Flanger_Bright_Tail_stereo_OneShot, 0f);
                        //}

                        //else
                        //{
                        //    //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Flame_04_mono_OneShot, 0f);
                        //}
                    });

                    target.actorComponentHolder.gestureControlData.selectedTargetEvent.RemoveAllListeners();
                    target.actorComponentHolder.gestureControlData.selectedTargetEvent.AddListener(delegate { SelectTarget(actor, target, targetInput.TargetSelectCallback); });

                    //if(setItemHPIncreaseValue)
                    //               {
                    //	itemSelected.Data.Actions[0].powerFormula = "TARGET_MAX_HP";

                    //}


                    targetButtons[i].gameObject.SetActive(true);
                    targetButtons[i].targetActor = target;

                }

                for (var i = sortedValidTargets.Length; i < targetButtons.Length; i++)
                {
                    targetButtons[i].gameObject.SetActive(false);
                    //targetButtons[i].SetAppearance(Color.white, "");
                    targetButtons[i].interactable = false;
                }

                for (var i = 0; i < setOff.Count; i++)
                {
                    // Debug.LogError(setOff[i].name + " not valid for item action");
                    setOff[i].gameObject.SetActive(false);
                    //targetButtons[i].SetAppearance(Color.white, "");
                    setOff[i].interactable = false;
                }
                var targetButtonNum = 0;
                for (var i = 0; i < targetButtons.Length; i++)
                {
                    if (targetButtons[i].gameObject.activeSelf)
                    {
                        if (targetCount == 0)
                        {
                            targetButtonNum = i;
                        }

                        targetCount++;
                        //Debug.LogError(targetButtons [i].name+targetButtons[i].gameObject.activeSelf + targetCount+" target count");
                        if (targetCount >= 2)
                        {
                            break;
                        }
                    }
                }
                if (targetCount == 1)
                {
                    if (actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Gesture)
                    {
                        targetButtons[targetButtonNum].targetActor.actorComponentHolder.gestureControlData.selectedTargetEvent.RemoveAllListeners();
                        targetButtons[targetButtonNum].targetActor.actorComponentHolder.gestureControlData.selectedTargetEvent.AddListener(delegate
                        {
                            SelectTarget(actor, targetButtons[targetButtonNum].targetActor, targetInput.TargetSelectCallback);
                        });
                    }
                    else
                    {
                        SelectTarget(actor, targetButtons[targetButtonNum].targetActor, targetInput.TargetSelectCallback);
                    }


                }
                else
                {
                    backButton.interactable = true;
                    if (actor.actorComponentHolder.playerInputType != ActorComponentHolder.InputType.Gesture)
                    {
                        targetsMask.gameObject.SetActive(true);
                        StartCoroutine(CRSwitchToTargetInput());
                    }
                }
            }
            if (TutorialManager.targetSelectEvent)
            {
                if (actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Button)
                {
                    TutorialManager.EnableSelectVillainTutorial();

                    TutorialManager.OnInstructionsNeeded.Invoke();
                }
                else
                {
                    TutorialManager.SkipTutorial();
                }

            }

        }

        /// <summary>Displays a target input for the given actor and target input parameters.</summary>
        /// <param name="actor">The actor for which to display the target input.</param>
        /// <param name="targetInput">The target input parameters.</param>
        /// <remarks>
        /// The target input allows the player to select one or more targets from a list of valid targets.
        /// The number of targets to choose is determined by the minimum of the number of targets required and the number of valid targets.
        /// The valid targets are sorted by position.
        /// The player can select a target by clicking on a button associated with the target.
        /// Once the player has selected the required number of targets, the SelectTargets method is called with the chosen targets
        private void ShowTargetInput(Actor actor, TargetInputNumActors targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing multi-target input for {0}", actor));

            //print("22222222222222222222");

            int actorsToChoose = Mathf.Min(targetInput.TargetsRequired, targetInput.ValidTargets.Length);
            Actor[] chosenTargets = new Actor[actorsToChoose];
            int chooseTargetIndex = 0;

            Actor[] sortedValidTargets = SortActorsByPosition(targetInput.ValidTargets);

            for (int i = 0; i < sortedValidTargets.Length; i++)
            {
                Actor target = sortedValidTargets[i];

                //targetButtons[i].SetAppearance(abilityButtonTargetColors.Evaluate((float)target.HP / target.MaxHP), target.DisplayName);
                targetButtons[i].interactable = true;
                targetButtons[i].onClick.RemoveAllListeners();

                int cachedI = i;
                targetButtons[i].onClick.AddListener(() =>
                {
                    chosenTargets[chooseTargetIndex] = target;
                    chooseTargetIndex++;

                    targetButtons[cachedI].interactable = false;

                    if (chooseTargetIndex == actorsToChoose)
                    {
                        SelectTargets(actor, chosenTargets, targetInput.TargetSelectCallback);
                    }
                });

                for (int j = sortedValidTargets.Length; j < targetButtons.Length; j++)
                {
                    targetButtons[j].SetAppearance(Color.white, "");
                    targetButtons[j].interactable = false;
                }

                targetsMask.gameObject.SetActive(true);
                StartCoroutine(CRSwitchToTargetInput());
            }
        }

        /// <summary>Displays the target input UI for a given actor and target input group.</summary>
        /// <param name="actor">The actor selecting a target.</param>
        /// <param name="targetInput">The target input group containing the valid targets.</param>
        /// <remarks>
        /// This method sets up the target buttons for each valid target in the target input group, and disables any remaining buttons.
        /// It also sets the appearance of each target button based on the average health percentage of the target's actors.
        /// Finally, it activates the targets mask and switches to the target input UI.
        /// </remarks>
        private void ShowTargetInput(Actor actor, TargetInputGroup targetInput)
        {
            //Ares.VerboseLogger.Log(string.Format("[Manager] Showing group target input for {0}", actor));
            // print("3333333333333333333333333");
            for (int i = 0; i < targetInput.ValidTargets.Length; i++)
            {
                BattleGroup target = targetInput.ValidTargets[i];

                float averageHealthPercentage = target.Actors.Sum(a => a.HP) / (float)target.Actors.Sum(a => a.MaxHP);

                //	targetButtons[i].SetAppearance(abilityButtonTargetColors.Evaluate(averageHealthPercentage), target.Name);
                targetButtons[i].interactable = true;
                targetButtons[i].onClick.RemoveAllListeners();
                targetButtons[i].onClick.AddListener(delegate { SelectTarget(actor, target, targetInput.TargetSelectCallback); });
            }

            for (int i = targetInput.ValidTargets.Length; i < targetButtons.Length; i++)
            {
                targetButtons[i].SetAppearance(Color.white, "");
                targetButtons[i].interactable = false;
            }

            targetsMask.gameObject.SetActive(true);
            StartCoroutine(CRSwitchToTargetInput());
        }

        /// <summary>Selects an ability for an actor and executes the corresponding actions.</summary>
        /// <param name="actor">The actor who is selecting the ability.</param>
        /// <param name="ability">The ability to be selected.</param>
        /// <param name="selectCallback">A callback function that determines whether the ability can be selected.</param>
        /// <remarks>
        /// If the ability can be selected, the actor's gesture collider is disabled, and the corresponding actions are executed.
        /// If the ability is a regular or special attack, the actor's throw attack is set to the ability's data.
        /// If the ability is a special attack, the actor's hero's special attack sound is played.
        /// If the ability has a random
        private void SelectAbility(Actor actor, Ability ability, System.Func<Ability, bool> selectCallback)
        {
            if (selectCallback(ability))
            {
                actor.actorComponentHolder.actorsGestureColliders[1].collider.enabled = false;
                if (ability.Data.abilityType == BattleInteractorData.AbilityType.Regular || ability.Data.abilityType == BattleInteractorData.AbilityType.Special)
                {
                    if (ability.Data.abilityType == BattleInteractorData.AbilityType.Regular)
                    {
                        var buttonInput = actor.actorComponentHolder.playerInputType == ActorComponentHolder.InputType.Button;
                        /*if (buttonInput)
                        {
                            AudioManager.Instance.PlaySfx(AudioClipId.IMPACT_Energy_Solid_02_mono_OneShot, 0.45f);
                        }*/
                    }

                    else if (ability.Data.abilityType == BattleInteractorData.AbilityType.Special)
                    {
                        //AudioManager.Instance.PlaySfx(actor.hero.SpecialAttackSoundId, 0.55f);
                    }

                    actor.throwAttack.actorAbility = ability.Data;


                }
                else
                {
                    actor.throwAttack.actorAbility = null;
                }

                actor.hasRandomTarget = ability.Data.hasRandomTarget;

                //if (ability.Data.abilityType == BattleInteractorData.AbilityType.Special)
                //{
                //    if (ability.Data.Actions[1].Action == ChainEvaluator.ActionType.Afflict)
                //    {
                //        if (actor.actorComponentHolder.heroCharacterData.heroAbilityAction_SpecialAttack[1].afflictionType == AfflictionData.AfflictionType.Random)
                //        {
                //            Debug.Log(actor.DisplayName + " Throwing Random Status Effect ");

                //            var afflictions = heroesParent[actor.actorComponentHolder.parentIndex].GetComponent<ActorComponentHolder>().afflictions;
                //            ability.Data.Actions[1].Affliction = afflictions[Random.Range(0, afflictions.Length)];
                //        }
                //    }
                //    actor.itemDropped = false;
                //}
                for (var i = 0; i < abilityButtons.Length; i++)
                {
                    abilityButtons[i].onClick.RemoveAllListeners();

                    itemButton.onClick.RemoveAllListeners();
                    swapButton.onClick.RemoveAllListeners();

                    abilityButtons[i].interactable = false;

                    swapButton.interactable = false;
                }

                StartCoroutine(CRTweenImageFill(abilitiesMask, 1f, 0f, 0.2f));
            }
            else
            {

            }

            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
        }

        /// <summary>Selects an item and performs a callback if the item is selected.</summary>
        /// <param name="actor">The actor selecting the item.</param>
        /// <param name="item">The item to be selected.</param>
        /// <param name="selectCallback">The callback to be performed if the item is selected.</param>
        /// <remarks>
        /// Disables all item buttons and starts a coroutine to tween the image fill of the items mask.
        /// </remarks>
        private void SelectItem(Actor actor, Item item, System.Func<Item, bool> selectCallback)
        {
            if (selectCallback(item))
            {
                itemAction = true;

                itemSelected = item;

                for (var i = 0; i < itemButtons.Count; i++)
                {
                    itemButtons[i].itemButton.enabled = false;
                }

                StartCoroutine(CRTweenImageFill(itemsMask, 1f, 0f, 0.2f));
            }
            else
            {

            }

            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
        }


        /// <summary>Manages the swapping of heroes during battle.</summary>
        /// <param name="actor">The actor performing the swap.</param>
        /// <param name="actionInput">The input action triggering the swap.</param>
        /// <param name="selectedSwapHeroId">The ID of the hero to swap with.</param>
        /// <returns>An IEnumerator for coroutine execution.</returns>
        /// <remarks>
        /// This method swaps the current hero with the selected hero, updates the friendly actors list, and sets up status text callbacks.
        /// </remarks>
        private IEnumerator SwapManager(Actor actor, ActionInput actionInput, int selectedSwapHeroId)
        {

            for (int i = 0; i < swapHeroProfiles.Length; i++)
            {
                swapHeroProfiles[i].SwapHeroProfileButton.onClick.RemoveAllListeners();
            }

            swapHeroMask.gameObject.SetActive(false);
            StartCoroutine(CRTweenImageFill(swapHeroMask, 1f, 0f, 0.2f));

            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0, 0));

            bool isHeroSwapped = false;
            int currHeroId = actor.actorComponentHolder.actorID;
            Actor newActor = null;


            isHeroSwapped = true;

            Actor swappingHeroActor = actor;

            GameObject newHero = CreateHeroActor(selectedSwapHeroId, 0, actor);

            newActor = newHero.GetComponent<Actor>();
            SetActorSpeedOnSwapAndRevive(newActor);
            // commented on 16 NOV newActor.Stats["speed"].baseValue = actor.Stats["speed"].baseValue;


            newActor.gameObject.SetActive(false);

            friendlyActors[newActor.actorComponentHolder.friendlyActorIndex] = newActor;

            playerGroup.AddActor(newActor, true, true, actor);
            SetUpStatusTextCallbacks(newActor);

            PlaySfxHeroExit();
            swappingHeroActor.actorComponentHolder.actorAnimator.SetTrigger("Exit");
            swappingHeroActor.actorComponentHolder.heroShield.SetActive(false);
            Destroy(actor.gameObject, 1);
            if (isHeroSwapped)
            {
                yield return new WaitForSeconds(1f);

                //AudioManager.Instance.PlaySfx(AudioClipId.MAGIC_SPELL_Ghost_Metallic_Whoosh_stereo_OneShot, 0f);

                newActor.gameObject.SetActive(true);
                if (actor)
                {
                    Destroy(actor.gameObject);
                }
            }

            yield return new WaitForSeconds(2.5f); // delay for villain turn

            if (isHeroSwapped)
            {
                battle.EndHeroTurn();


                SpeedManager.Instance.nextRoundSpeedBars.sortObjects();

            }
            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
        }


        /// <summary>Creates a hero actor and initializes its properties.</summary>
        /// <param name="heroIndex">The index of the hero.</param>
        /// <param name="parentIndex">The index of the parent.</param>
        /// <param name="swappingHeroActor">The hero actor to be swapped.</param>
        /// <param name="firstTimeBattleLaunched">A flag indicating whether the battle is launched for the first time.</param>
        /// <returns>The created hero actor.</returns>
        private GameObject CreateHeroActor(int heroID, int parentIndex, Actor swappingHeroActor = null, bool firstTimeBattleLaunched = false)
        {
            Character heroCharacterData = GameManager.Instance.heroesData.data[0];

            foreach (Character c in GameManager.Instance.heroesData.data)
            {
                if (c.heroId == heroID)
                {
                     heroCharacterData = c;
                    Debug.Log(""+heroCharacterData.characterName);
                }
            }

            var actorComponentHolder = heroesParent[swappingHeroActor ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex].GetComponent<ActorComponentHolder>();
            actorComponentHolder.LaunchEntryExitEffect(true);
            actorComponentHolder.battleManager = this;

            //  print(heroIndex+" .. "+ heroCharacterData.charaterPrefab.name);

            var index = swappingHeroActor ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex;
            var parent = heroesParent[index];
            var hero = Instantiate(heroCharacterData.charaterPrefab, parent);

            // Resources.UnloadAsset(heroPrefab);

            actorComponentHolder.actorSpriteRenderer = hero.GetComponent<SpriteRenderer>();

            var heroActor = hero.AddComponent<PlayerActor>();
            // var heroAct = hero.GetComponent<Hero>();

            heroActor.ActorID = heroCharacterData.heroId;
            hero.name = heroCharacterData.characterName;
            //todo actorComponentHolder.abilityButtonPosition = heroAct.abilityButtonPosition.gameObject;

            // heroAct.actorComponentHolder = actorComponentHolder;
            //            print(heroActor +"  anim..."+ heroCharacterData+ actorComponentHolder);
            actorComponentHolder.hero = true;
            actorComponentHolder.villain = false;
            actorComponentHolder.InitReferences(heroActor, heroCharacterData, swappingHeroActor ? true : false);
            actorComponentHolder.SetHeroAbility();

            actorComponentHolder.parentIndex = swappingHeroActor ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex;
            actorComponentHolder.friendlyActorIndex = swappingHeroActor ? swappingHeroActor.actorComponentHolder.friendlyActorIndex : parentIndex;



            heroActor.throwAttack = hero.GetComponent<ThrowAttack>();
            heroActor.heroDefend = actorComponentHolder.heroDefend;
            heroActor.throwAttack.InitReference(heroActor, heroCharacterData.regularTargetHitEffectPrefab, heroCharacterData.specialTargetHitEffectPrefab);

            // heroAct.SetActorSpriteRenderers();

            actorComponentHolder.actorNameText.text = hero.name;
            //actorComponentHolder.actorTypeImage.sprite = GameManager.Instance.actorTypeMap.GetActorTypeIcon(heroAct.actorType);
            GameManager.Instance.AddParticipatedHeroInBattle(actorComponentHolder);

            // actorComponentHolder.healerImage.SetActive(heroCharacterData.characterClass == CharacterClass.Healer);

            //heroAct.heroReference = GameManager.Instance.game.heroes[heroIndex];

            //Create stats and ability arrays and initialize the Actor component first
            var heroAbilities = actorComponentHolder.abilites.Select(a => new Ability(a)).ToArray();

            //int speed = 100 + (parentIndex == 0 ? parentIndex : parentIndex * 2);
            var setSpeedType = PlayerPrefs.GetInt("set_one_to_one_battle", 1);

            var speed = 105;
            if (setSpeedType == 1)
            {
                if (parentIndex == 1)
                {
                    speed = 103;
                }
                else if (parentIndex == 2)
                {
                    speed = 101;
                }
            }
            else
            {
                speed = (int)heroCharacterData.speed; // speed from CSV
            }

            var heroStats = new Dictionary<string, int>(){
                {"attack",  PlayerPrefsConfiguration.GetAttackStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId)},
                {"defense",  PlayerPrefsConfiguration.GetDefenceStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId)},
                {"speed", PlayerPrefsConfiguration.GetCurrentSpeedOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId,true)}};

            //var heroStats = new Dictionary<string, int>(){
            //    {"attack", (int)heroCharacterData.strength},
            //    {"defense", (int)heroCharacterData.defensePower},
            //    {"speed",(int)heroCharacterData.speed}};

            if (PlayerPrefsConfiguration.isTutorialEnabled())
            {
                speed = tutorialActorsSpeed[swappingHeroActor ? 0 : parentIndex];

                heroStats = new Dictionary<string, int>(){
                {"attack", 50},
                {"defense", 50},
                {"speed", speed}
                }
                ;
                int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId);

                heroActor.Init(heroCharacterData.characterName, heroCharacterData, 300, 300, 100, 100,
             heroStats, heroAbilities, null, null, null);
            }
            else
            {

                if ((swappingHeroActor != null ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex) == 0)
                {
                    PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId);

                }
                if ((swappingHeroActor != null ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex) == 1)
                {
                    PlayerPrefsConfiguration.SetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId);

                }
                if ((swappingHeroActor != null ? swappingHeroActor.actorComponentHolder.parentIndex : parentIndex) == 2)
                {
                    PlayerPrefsConfiguration.SetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId);

                }
                // int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroAct.heroId, true);

                //if (firstTimeBattleLaunched)
                //{
                //    Debug.LogError("first");
                //    heroActor.Init(heroAct.heroName,
                //PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroAct.heroId), PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroAct.heroId),
                //PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, heroAct.heroId), heroAct.maxIG,
                // heroStats, heroAbilities, null, null, null);
                //}
                //else
                {

                    heroActor.Init(heroCharacterData.characterName, heroCharacterData,
                PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId, true), PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId),
                PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, heroCharacterData.heroId, true), heroCharacterData.IG,
                 heroStats, heroAbilities, null, null, null);

                    //       heroActor.Init(heroCharacterData.characterName,
                    // (int)heroCharacterData.maxHP, (int)heroCharacterData.maxHP,
                    //(int)heroCharacterData.magicPower, (int)heroCharacterData.magicPower,
                    //   heroStats, heroAbilities, null, null, null);

                }
            }
            heroActor.nextRoundSpeed = speed;






            actorComponentHolder.heroDefend.InitReferences(heroActor);


            /* 
             *  int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroAct.heroId);

             * heroActor.Init(GameManager.Instance.game.heroes[heroIndex].heroName,
		 PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, GameManager.Instance.game.heroes[heroIndex].heroId), maxHP,
		 GameManager.Instance.game.heroes[heroIndex].maxIG, GameManager.Instance.game.heroes[heroIndex].maxIG,

			 heroStats, heroAbilities, null, null, null);*/

            //Add the necessary components and set them up

            //hero.GetComponent<Animator>().runtimeAnimatorController = GameManager.Instance.game.heroes[heroIndex].heroAssets.heroAnimator;

            var heroAnimation = hero.AddComponent<ActorAnimation>();
            var heroAudio = hero.AddComponent<ActorAudio>();

            actorComponentHolder.SetActorComponents(hero.GetComponent<Animator>());

            //Initialize the component before accessing its callbacks and setting their effects
            heroAnimation.Init(true, true, true, true);

            var animationCallbackTakeDamage = heroAnimation.GetEventCallback(EventCallbackType.TakeDamage);
            var animationCallbackHeal = heroAnimation.GetEventCallback(EventCallbackType.Heal);
            //  var animationCallbackDie = heroAnimation.GetEventCallback(EventCallbackType.Die);

            animationCallbackTakeDamage.Effect.SetAsTrigger("Defend");
            animationCallbackTakeDamage.Effect.SetAsAnimationDelay(0);
            animationCallbackTakeDamage.Enabled = true;

            animationCallbackHeal.Effect.SetAsTrigger("Defend");
            animationCallbackHeal.Effect.SetAsAnimationDelay(0);
            animationCallbackHeal.ignoreEvents = EventIgnoreFlags.Abilities | EventIgnoreFlags.Items;
            animationCallbackHeal.Enabled = true;

            //  animationCallbackDie.Effect.SetAsTrigger("exit");
            //  animationCallbackDie.Effect.SetAsNoDelay();
            // animationCallbackDie.Enabled = true;

            //Repeat for all needed components
            heroAudio.Init(true, ActorAbilityCallbackMode.AlongsideDefault, true, ActorAbilityCallbackMode.AlongsideDefault, true, ActorAbilityCallbackMode.AlongsideDefault);

            //var audioCallbackTakeDamage = heroAudio.GetEventCallback(EventCallbackType.TakeDamage);
            //audioCallbackTakeDamage.Effect.Set(heroAct.takeDamageSound, AudioPlayPosition.Target, 1f, 0f);
            //audioCallbackTakeDamage.Enabled = true;

            //var audioCallbackHeal = heroAudio.GetEventCallback(EventCallbackType.Heal);
            //audioCallbackHeal.Effect.Set(heroAct.healSound, AudioPlayPosition.Target, 1f, 0f);
            //audioCallbackHeal.Enabled = true;

            //var audioCallbackDie = heroAudio.GetEventCallback(EventCallbackType.Die);
            //audioCallbackDie.Effect.Set(heroAct.exitSound, AudioPlayPosition.Target, 1f, 0f);
            //audioCallbackDie.Enabled = true;

            //Almost there, let's hook up the HP bar and unparent it

            //actorComponentHolder.actorProfileImage.sprite = heroCharacterData.icon;
            actorComponentHolder.actor = heroActor;

            actorComponentHolder.hpBar.Init(heroActor);
            actorComponentHolder.igBar.Init(heroActor);
            heroActor.OnIGBlowUp.RemoveAllListeners();
            heroActor.OnIGBlowUp.AddListener(() => { UseIG(heroActor); });
            actorComponentHolder.SetActorExitRef();
            actorComponentHolder.SetActorSize();
            if (swappingHeroActor)
            {
                //actorComponentHolder.hpBar.SetHpAfterSwap();

            }
            if (actorComponentHolder.SetLayer)
            {


                SetActorCollidersForNewActor(actorComponentHolder);
            }

            if (!swappingHeroActor)
            {
                friendlyActors.Add(heroActor);
            }

            return hero;
        }

        /// <summary>Sets the colliders for a new actor.</summary>
        /// <param name="actorComponentHolder">The holder of the actor's components.</param>
        /// <remarks>
        /// This method sets the sorting order of the actor's gesture colliders to be one greater than the actor's layer,
        /// and disables the sprite renderer and collider components of each gesture collider.
        /// </remarks>
        private void SetActorCollidersForNewActor(ActorComponentHolder actorComponentHolder)
        {
            foreach (var gestureCollider in actorComponentHolder.actorsGestureColliders)
            {
                gestureCollider.spriteRenderer.sortingOrder = actorComponentHolder.Layer + 1;
                gestureCollider.spriteRenderer.enabled = false;
                gestureCollider.collider.enabled = false;
            }
        }


        /// <summary>Sets the speed of an actor to 3000 and stores their previous speed for later use.</summary>
        /// <param name="actor">The actor whose speed is being set.</param>
        private void SetActorSpeedOnSwapAndRevive(Actor actor)
        {

            actor.nextRoundSpeed = actor.Stats["speed"].baseValue;

            actor.Stats["speed"].baseValue = 3000;//todo keeping speed at max (so that actor should not participate in the current round)(battle.queuedActors[0].Stats["speed"].baseValue + 1);

            //            Debug.LogError(actor.DisplayName + " next round speed " + actor.nextRoundSpeed+"  cu actro  " + actor.Stats["speed"].baseValue);
        }

        /// <summary>Determines if a boss mini-villain can be spawned.</summary>
        /// <returns>True if a boss mini-villain can be spawned, false otherwise.</returns>
        /// <remarks>
        /// This method checks if the boss's health percentage is less than the spawn percentage of the mini-villain.
        /// If the spawn percentage is not -1, it checks if the boss has any dead mini-villains.
        /// If there are more than one dead mini-villains, the spawn chance is updated and the method returns true.
        /// </remarks>
        public bool CanSpawnBossMiniVillain()
        {
            Actor bossActor = bossParent.GetComponent<ActorComponentHolder>().actor;

            float healthPercentage = (float)((float)bossActor.HP / (float)bossActor.MaxHP);


            //Debug.LogError(healthPercentage + "  min " + bossActor.HP + "  max  " + bossActor.MaxHP);

            healthPercentage *= 100;
            healthPercentage = (int)healthPercentage;
            //Debug.LogError(healthPercentage + "  Boss Healt ");

            var spawnPercentage = bossActor.actorComponentHolder.GetMinionSpawnChance();
            Debug.Log("current minion chance  " + spawnPercentage);
            if (spawnPercentage != -1)
            {
                if (healthPercentage < spawnPercentage)
                {
                    bossMiniVillainParentsIndexes = new List<int>();
                    for (int villainParent = 0; villainParent < bossMiniVillainsParent.Length; villainParent++)
                    {
                        ActorComponentHolder actorComponentHolder = bossMiniVillainsParent[villainParent].GetComponent<ActorComponentHolder>();
                        if (actorComponentHolder.actor)
                        {
                            if (actorComponentHolder.actor.HP <= 0)
                            {
                                bossMiniVillainParentsIndexes.Add(villainParent);
                            }
                        }
                        else
                        {
                            bossMiniVillainParentsIndexes.Add(villainParent);
                        }
                    }
                    if (bossMiniVillainParentsIndexes.Count > 1)
                    {
                        bossActor.actorComponentHolder.UpdateMinionSpawnChance();
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Launches the boss mini-villain.</summary>
        /// <remarks>
        /// This method creates the villain actors, sorts the speed bars, and ends the hero turn.
        /// </remarks>
        public void LaunchBossMiniVillain()
        {
            CreateVillainActors(true);


            //preActor.gameObject.SetActive(false);

            SpeedManager.Instance.nextRoundSpeedBars.sortObjects();
            // SpeedManager.Instance.ChangeCurrentSpeedBarImage(reviveActor, preActor.hero.heroId);

            battle.EndHeroTurn(true, true);
        }


        /// <summary>Creates villain actors for the battle.</summary>
        /// <param name="launchBossMiniVillains">Whether to launch boss mini villains.</param>
        /// <remarks>
        /// This method creates villain actors for the battle. It randomly selects a villain from the available pool of villains and instantiates it as a game object. It then sets up the villain's properties such as its name, abilities, stats, etc. based on the current stage level and the average level of all heroes. If the launchBossMiniVillains parameter is true, it launches boss mini villains instead of regular villains. It also sets up the villain's animation and audio components, and adds it to the list of enemy actors for the battle.
        /// </
        private void CreateVillainActors(bool launchBossMiniVillains = false)
        {

            //PlayerPrefs.SetInt("villain_index_count", -1);
            var preVillainIndex = new int[2];
            var isBossBattle = PlayerPrefsConfiguration.isBossBattleEnabled();

            //            print( isBossBattle+"  .. is boss battle");
            var createVillainCount = villainsParent.Length;
            if (launchBossMiniVillains)
            {
                createVillainCount = bossMiniVillainParentsIndexes.Count;
            }
            var villainsLaunchedArr = new List<int>();
            for (var i = 0; i < createVillainCount; i++)
            {
                var villainIndex = i;
                /*  if (isBossBattle == false)
                  {
                      var checkForOtherVillain = false;
                      do
                      {
                          checkForOtherVillain = false;
                          villainIndex = Random.Range(1, 42);


                          foreach (var launchedVillain in villainsLaunchedArr)
                          {
                              if (launchedVillain == villainIndex)
                              {
                                  checkForOtherVillain = true;
                                  break;
                              }
                          }
                          if (checkForOtherVillain == false)
                          {
                              if (villainIndex == 2 || villainIndex == 5 || villainIndex == 23 || villainIndex == 22 || villainIndex == 10 || villainIndex == 11
                                  || villainIndex == 32 || villainIndex == 35)
                              {
                                  checkForOtherVillain = true;
                              }
                          }

                      } while (checkForOtherVillain);

                  }*/

                var villain = gameObject;
                ActorComponentHolder actorComponentHolder;
                VillainCharacter villainCharacterData = null;

                if (specificVillainLaunch)
                {
                    if (i == 0) villainIndex = villain_1;
                    else if (i == 1) villainIndex = villain_2;
                    else if (i == 2) villainIndex = villain_3;

                    launchBossVillain = false;
                }
                if (launchBossVillain)
                {
                    isBossBattle = true;
                    villainIndex = bossID;

                }


                if (isBossBattle == false)
                {
                    villainCharacterData = GameManager.Instance.villainsData.Data[villainIndex];

                    villain = Instantiate(villainCharacterData.characterPrefab, villainsParent[i]);

                    actorComponentHolder = villainsParent[i].GetComponent<ActorComponentHolder>();
                    actorComponentHolder.LaunchEntryExitEffect(true);

                    actorComponentHolder.isboss = false;

                }
                else if (launchBossMiniVillains)
                {
                    villainIndex = PlayerPrefsConfiguration.GetCurrentActiveTeamBossID() - 1;

                    villainCharacterData = GameManager.Instance.villainsData.Data[villainIndex];


                    villain = Instantiate(villainCharacterData.characterPrefab, bossMiniVillainsParent[bossMiniVillainParentsIndexes[i]]);
                    actorComponentHolder = bossMiniVillainsParent[bossMiniVillainParentsIndexes[i]].GetComponent<ActorComponentHolder>();
                    actorComponentHolder.LaunchEntryExitEffect(true);


                    actorComponentHolder.isboss = false;
                    actorComponentHolder.minion = true;
                }
                else
                {
                   // villainIndex = PlayerPrefsConfiguration.GetCurrentActiveTeamBossID() - 1;

                    villainCharacterData = GameManager.Instance.villainsData.Data[villainIndex];

                    if (launchBossVillain)
                    {
                        isBossBattle = true;
                        villainIndex = bossID;

                    }

                    villain = Instantiate(villainCharacterData.characterPrefab, bossParent);
                    actorComponentHolder = bossParent.GetComponent<ActorComponentHolder>();
                    actorComponentHolder.LaunchEntryExitEffect(true);


                    actorComponentHolder.isboss = true;
                }

                //  villainData.SetActorSpriteRenderers();


                villainsLaunchedArr.Add(villainIndex);
                actorComponentHolder.actorSpriteRenderer = villain.GetComponent<SpriteRenderer>();
                //                Debug.LogError(villainData.villainId + "  - villain encountered  ");
                PlayerPrefsConfiguration.SetVillainIndexCount(PlayerPrefsConfiguration.currentPlayerId, 0);

                PlayerPrefsConfiguration.SetVillainEncounteredInBattle(PlayerPrefsConfiguration.currentPlayerId, villainCharacterData.villainId, true);

                #region Villain Data Set
                actorComponentHolder.battleManager = this;
                actorComponentHolder.ActorEntryInBattle();
                //				Debug.LogError(villainIndex+" ///////");
                villain.name = villainCharacterData.villainName;

                var villainActor = villain.AddComponent<AIActor>();

                villainActor.ActorID = villainCharacterData.villainId;

                GameManager.Instance.AddParticipatedVillainInBattle(actorComponentHolder);

                //	vilainAct.villainActorId = GameManager.Instance.game.villains[villainIndex].villainId;
                actorComponentHolder.parentIndex = i;


                actorComponentHolder.actorNameText.text = launchBossMiniVillains ? villain.name : villain.name;
                actorComponentHolder.actor = villainActor;
                //actorComponentHolder.actorTypeImage.gameObject.SetActive(true);

                //actorComponentHolder.actorTypeImage.sprite = GameManager.Instance.actorTypeMap.GetActorTypeIcon(vilainAct.actorType);
                actorComponentHolder.hero = false;
                actorComponentHolder.villain = true;

                actorComponentHolder.SetActorSize();
                actorComponentHolder.InitVillainReferences(villainActor, villainCharacterData);


                villainActor.throwAttack = villain.GetComponent<ThrowAttack>();
                villainActor.throwAttack.InitReference(villainActor, villainCharacterData.regularTargetHitEffectPrefab, villainCharacterData.specialTargetHitEffectPrefab);

                //vilainAct = GameManager.Instance.game.villains[villainIndex];
                //Create stats and ability arrays and initialize the Actor component first


                var vilainAbilities = actorComponentHolder.abilites.Select(a => new Ability(a)).ToArray();

                actorComponentHolder.SetVillainAbility();



                var setSpeedType = PlayerPrefs.GetInt("set_one_to_one_battle", 1);
                var speed = (int)villainCharacterData.speed;

                if (setSpeedType == 1)
                {
                    if (i == 1)
                    {
                        speed = 102;
                    }
                    else if (i == 2)
                    {
                        speed = 104;
                    }
                }
                else
                {
                    speed = (int)villainCharacterData.speed; // speed from csv
                }


                var playerId = PlayerPrefsConfiguration.currentPlayerId;


                float currHp = villainCharacterData.maxHP;

                //                Debug.LogError(".. " + playerId + "  .. " + villainData.villainId + "  .. " + currHp);
                //var currIG = PlayerPrefsConfiguration.GetIgPowerOfHero(playerId, villain.villainId);

                float currAttackStrength = villainCharacterData.strength;
                float currDefenseStrength = villainCharacterData.defensePower;
                float currSpeed = villainCharacterData.speed;
                if (launchBossMiniVillains)
                {

                    currHp /= 10;

                    currAttackStrength /= 2;

                }
                // Debug.LogError("Enemy ATTACK " + currAttackStrength);
                // Stat = (0.15  Stage Level-1 + Hero_average_level/2)  original_stat 

                var multiplier = 0.07f;
                // Debug.LogError("Enemy ATTACK " + currAttackStrength);
                // Debug.LogError("Enemy HP " + currHp);
                float averageOfAllHeroesCharacterLevel = PlayerPrefsConfiguration.GetCurrentStageAverageHeroCharacterLevel(PlayerPrefsConfiguration.currentPlayerId); //((GetAverageOfAllHeroesCharacterLevel() < 2) ? 2 : GetAverageOfAllHeroesCharacterLevel());


                //if (bossCreated == false && launchBossMiniVillains == false)
                {
                    //                    Debug.LogError("Updating villain Stats According to hero level ");




                    var stageLevel = PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId);
                    //if (bossCreated)
                    //{
                    //     stageLevel = 1;
                    //}

                    //(0.15 * (Stage Level - 1) +Hero_average_level / 2) *original_stat

                    if (stageLevel > 1)
                    {
                        //currHp = (int)Mathf.Round((multiplier * (stageLevel - 1) + averageOfAllHeroesCharacterLevel / 2) * currHp);

                        //currAttackStrength = (int)Mathf.Round((multiplier * (stageLevel - 1) + averageOfAllHeroesCharacterLevel / 2) * currAttackStrength);
                        //currDefenseStrength = (int)Mathf.Round((multiplier * (stageLevel - 1) + averageOfAllHeroesCharacterLevel / 2) * currDefenseStrength);
                        //currSpeed = (int)Mathf.Round((multiplier * (stageLevel - 1) + averageOfAllHeroesCharacterLevel / 2) * currSpeed);
                    }
                }
                //Debug.LogError("Enemy ATTACK after calut  " + currAttackStrength);
                if (launchBossMiniVillains == false)
                {
                    //  Debug.LogError("UpDate Player Prefs");
                    //PlayerPrefsConfiguration.SetCurrentHpOfEnemy(playerId, villainData.villainId, (int)currHp);

                    //PlayerPrefsConfiguration.SetAttackStrengthOfEnemy(playerId, villainData.villainId, (int)currAttackStrength);
                    //PlayerPrefsConfiguration.SetDefenceStrengthOfEnemy(playerId, villainData.villainId, (int)currDefenseStrength);
                    //PlayerPrefsConfiguration.SetCurrentSpeedOfEnemy(playerId, villainData.villainId, (int)currSpeed);
                }

                // Added Till here on 22 Nov
                var villainStats = new Dictionary<string, int>(){
                {"attack", (int)currAttackStrength},
                {"defense", (int)currDefenseStrength},
                {"speed", (int)currSpeed } };


                if (tutorialBattle)
                {
                    speed = tutorialActorsSpeed[3 + i];

                    villainStats = new Dictionary<string, int>(){
                {"attack", 60},
                {"defense", 50},
                {"speed", speed }

                     };

                    currHp = 300;

                }


                villainActor.nextRoundSpeed = speed;

                //  Debug.LogError(villainActor.DisplayName+" create villain speed " + currSpeed);
                //abilityAction.Po
                //Debug.LogError(data.herolist.hero[0].heroName+"     ");
                //erebusAbilityData[0].Actions.Add();

                villainActor.Init(launchBossMiniVillains ? villain.name : villainCharacterData.villainName, null,
                    (int)currHp, (int)currHp,
                  (int)villainCharacterData.magicPower, (int)villainCharacterData.magicPower,
                    villainStats, vilainAbilities, null, null, null);

                // Debug.LogError("actor base speed " + villainActor.Stats["speed"].baseValue);
                //Add the necessary components and set them up

                //villain.GetComponent<Animator>().runtimeAnimatorController = GameManager.Instance.game.villains[villainIndex].villainAnimator;

                var heroAnimation = villain.AddComponent<ActorAnimation>();
                var heroAudio = villain.AddComponent<ActorAudio>();

                actorComponentHolder.SetActorComponents(villain.GetComponent<Animator>());

                //Initialize the component before accessing its callbacks and setting their effects
                heroAnimation.Init(true, true, true, false);

                var animationCallbackTakeDamage = heroAnimation.GetEventCallback(EventCallbackType.TakeDamage);
                //	ActorAnimationEventElement animationCallbackHeal = heroAnimation.GetEventCallback(EventCallbackType.Heal);
                //	ActorAnimationEventElement animationCallbackDie = heroAnimation.GetEventCallback(EventCallbackType.Die);


                animationCallbackTakeDamage.Effect.SetAsTrigger("Defend");
                animationCallbackTakeDamage.Effect.SetAsAnimationDelay(0);
                animationCallbackTakeDamage.Enabled = true;

                /*animationCallbackHeal.Effect.SetAsTrigger("defence");
                animationCallbackHeal.Effect.SetAsAnimationDelay(0);
                animationCallbackHeal.ignoreEvents = EventIgnoreFlags.Abilities | EventIgnoreFlags.Items;
                animationCallbackHeal.Enabled = true;
*/
                /*	animationCallbackDie.Effect.SetAsTrigger("exit");
                    animationCallbackDie.Effect.SetAsNoDelay();
                    animationCallbackDie.Enabled = true;
    */
                //Repeat for all needed components
                heroAudio.Init(true, ActorAbilityCallbackMode.AlongsideDefault, true, ActorAbilityCallbackMode.AlongsideDefault, true, ActorAbilityCallbackMode.AlongsideDefault);

                //var audioCallbackTakeDamage = heroAudio.GetEventCallback(EventCallbackType.TakeDamage);
                //audioCallbackTakeDamage.Effect.Set(villainData.takeDamageSound, AudioPlayPosition.Target, 1f, 0f);
                //audioCallbackTakeDamage.Enabled = true;

                //Almost there, let's hook up the HP bar and unparent it


                // actorComponentHolder.actorProfileImage.sprite = villainCharacterData.icon;
                actorComponentHolder.actor = villainActor;
                actorComponentHolder.hpBar.Init(villainActor);
                // actorComponentHolder.igBar.Init(villainActor);
                if (actorComponentHolder.SetLayer)
                {
                    SetActorCollidersForNewActor(actorComponentHolder);
                }
                //And finally, add Erebus to our friendly Actor list

                actorComponentHolder.SetActorExitRef();
                #endregion Villain Data Set

                if (launchBossMiniVillains == false)
                {
                    enemyActors.Add(villainActor); // To Check OUt
                    if (isBossBattle == true)
                    {
                        for (int parent = 0; parent < villainsParent.Length; parent++)
                        {

                            villainsParent[parent].GetComponent<ActorComponentHolder>().SetOffActorStuff();

                        }

                        for (int parent = 0; parent < bossMiniVillainsParent.Length; parent++)
                        {
                            bossMiniVillainsParent[parent].GetComponent<ActorComponentHolder>().SetOffActorStuff();
                        }
                        //actorComponentHolder.actorTypeImage.gameObject.SetActive(true);
                        break;
                    }
                    else
                    {
                        if (i == 0)
                        {
                            bossParent.GetComponent<ActorComponentHolder>().SetOffActorStuff();

                            for (int parent = 0; parent < bossMiniVillainsParent.Length; parent++)
                            {
                                bossMiniVillainsParent[parent].GetComponent<ActorComponentHolder>().SetOffActorStuff();
                            }
                            // actorComponentHolder.actorTypeImage.gameObject.SetActive(true);

                        }
                    }
                }
                else
                {
                    // actorComponentHolder.actorTypeImage.gameObject.SetActive(true);

                    SetActorSpeedOnSwapAndRevive(villainActor);

                    enemyActors.Add(villainActor);
                    enemyGroup.AddActor(villainActor, true, true);
                    SetUpStatusTextCallbacks(villainActor);
                    actorComponentHolder.hpBar.Init(villainActor);

                }

            }
        }

        /// <summary>Selects a target actor and handles the target selection UI.</summary>
        /// <param name="actor">The actor initiating the target selection.</param>
        /// <param name="target">The target actor to be selected.</param>
        /// <param name="selectCallback">A function that takes an actor and returns a boolean value indicating whether the actor is selected.</param>
        /// <remarks>The function calls the selectCallback function with the target actor as an argument and passes the result to the HandleTargetSelectUI function.</remarks>
        private void SelectTarget(Actor actor, Actor target, System.Func<Actor, bool> selectCallback)
        {
            //            Debug.Log(string.Format("Selected target actor {0}", target));

            HandleTargetSelectUI(selectCallback(target));
        }

        /// <summary>Selects targets for an actor and handles the target selection UI.</summary>
        /// <param name="actor">The actor selecting the targets.</param>
        /// <param name="targets">The available targets.</param>
        /// <param name="selectCallback">A callback function that selects the targets.</param>
        /// <remarks>The selected targets are passed to the selectCallback function.</remarks>
        private void SelectTargets(Actor actor, Actor[] targets, System.Func<Actor[], bool> selectCallback)
        {
            Debug.Log(string.Format("Selected target actors {0}", string.Join(", ", targets.Select(a => a.DisplayName).ToArray())));

            HandleTargetSelectUI(selectCallback(targets));
        }

        /// <summary>Selects a target for an actor.</summary>
        /// <param name="actor">The actor selecting the target.</param>
        /// <param name="target">The target battle group.</param>
        /// <param name="selectCallback">A callback function to handle the selected target.</param>
        /// <remarks>This method logs the selected target group and passes the selected target to the provided callback function.</remarks>
        private void SelectTarget(Actor actor, BattleGroup target, System.Func<BattleGroup, bool> selectCallback)
        {
            Debug.Log(string.Format("Selected target group {0}", target));

            HandleTargetSelectUI(selectCallback(target));
        }

        /// <summary>Sorts an array of actors by their position along the x-axis.</summary>
        /// <param name="actors">The array of actors to sort.</param>
        /// <returns>The sorted array of actors.</returns>
        /// <remarks>The sorting is done based on the actors' transform position along the x-axis. The sorting is done in ascending order.</remarks>
        private Actor[] SortActorsByPosition(Actor[] actors)
        {
            System.Array.Sort(actors, (a, b) => (int)(a.transform.position.x * 10000f) - (int)(b.transform.position.x * 10000f));

            return actors;
        }

        /// <summary>Handles the UI for selecting a target.</summary>
        /// <param name="success">Whether or not the target selection was successful.</param>
        /// <remarks>
        /// If the target selection was successful, disables all target buttons and starts a coroutine to tween the fill of the targets mask.
        /// If the target selection was unsuccessful, does nothing.
        /// </remarks>
        private void HandleTargetSelectUI(bool success)
        {
            if (success)
            {

                for (int i = 0; i < targetButtons.Length; i++)
                {
                    targetButtons[i].onClick.RemoveAllListeners();
                    targetButtons[i].interactable = false;
                }

                StartCoroutine(CRTweenImageFill(targetsMask, 1f, 0f, 0.2f));
            }
            else
            {
            }

            //BattleSoundManager.Instance.PlayOneShotBattleButtonClick();
        }

        /// <summary>Ends the battle and hides the combat UI.</summary>
        /// <param name="playerWon">A boolean indicating whether the player won the battle.</param>
        /// <remarks>
        /// This method hides the combat UI by setting the active state of each object in the hideComBatUiOnBattleFinish list to false.
        /// It then starts the coroutine CREndBattle, passing an empty string if the player won the battle, or an empty string otherwise.
        /// </remarks>
        private void EndBattle(bool playerWon)
        {
            foreach (var obj in hideComBatUiOnBattleFinish)
            {
                obj.SetActive(false);
            }
            StartCoroutine(CREndBattle(playerWon ? "" : "", playerWon));
        }

        /// <summary>Handles the end of a battle.</summary>
        /// <param name="endReason">The reason for the end of the battle.</param>
        /// <remarks>If the battle ended due to running out of turns, a coroutine is started to display a message indicating a tie.</remarks>
        private void OnBattleEnd(Battle.EndReason endReason)
        {
            if (endReason == Battle.EndReason.OutOfTurns)
            {
                StartCoroutine(CREndBattle("The battle was a tie!\n\nYou were equally matched.", false));
            }
        }

        /// <summary>Callback function called when an actor has given all needed input.</summary>
        /// <param name="actor">The actor that has given all needed input.</param>
        /// <remarks>
        /// If the given actor is a friendly actor, this function starts a coroutine to hide the action bar.
        /// </remarks>
        private void OnActorHasGivenAllNeededInput(Actor actor)
        {
            if (friendlyActors.Contains(actor))
            {
                StartCoroutine(CRHideActionBar());
            }
        }

        /// <summary>Hides the action bar by rotating the back button and filling the ability and target masks.</summary>
        /// <returns>An IEnumerator that can be used to wait for the coroutine to finish.</returns>
        private IEnumerator CRHideActionBar()
        {
            //after	 StartCoroutine(CRRotateRectTransformY(itemButton.transform as RectTransform, 90f, 0.2f));
            //after 	if (swapHeroEnable) StartCoroutine(CRRotateRectTransformY(swapButton.transform as RectTransform, 90f, 0.2f));

            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 90f, 0.2f, 0.2f));
            StartCoroutine(CRTweenImageFill(abilitiesMask, abilitiesMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(targetsMask, targetsMask.fillAmount, 0f, 0.2f));

            yield return new WaitForSeconds(0.2f);

        }

        /// <summary>Coroutine that shows the actor name panel with the given text.</summary>
        /// <param name="text">The text to display in the actor name panel.</param>
        /// <returns>An IEnumerator that can be used with StartCoroutine.</returns>

        /// <summary>Switches to the target input mode.</summary>
        /// <returns>An IEnumerator that can be used to wait for the switch to complete.</returns>
        private IEnumerator CRSwitchToTargetInput()
        {
            StartCoroutine(CRTweenImageFill(abilitiesMask, abilitiesMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(itemsMask, itemsMask.fillAmount, 0f, 0.2f));
            yield return new WaitForSeconds(0.2f);
            StartCoroutine(CRTweenImageFill(targetsMask, targetsMask.fillAmount, 1f, 0.2f));
            //StartCoroutine(CRRotateRectTransformY(itemButton.transform as RectTransform, 90f, 0.2f));

            //if (swapHeroEnable) StartCoroutine(CRRotateRectTransformY(swapButton.transform as RectTransform, 90f, 0.2f));

            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 0f, 0.2f, 0.2f));
        }

        /// <summary>Switches to the swap hero input mode.</summary>
        /// <param name="enableBackButton">Whether to enable the back button.</param>
        /// <returns>An IEnumerator that can be used to wait for the switch to complete.</returns>
        private IEnumerator CRSwitchToSwapHeroInput(bool enableBackButton = true)
        {
            StartCoroutine(CRTweenImageFill(targetsMask, 1f, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(abilitiesMask, 1f, 0f, 0.2f));
            yield return new WaitForSeconds(0.2f);
            StartCoroutine(CRTweenImageFill(swapHeroMask, 0f, 1f, 0.2f));

            //StartCoroutine(CRRotateRectTransformY(swapHeroMask.transform as RectTransform, 90f, 0.2f));

            //if (swapHeroEnable) StartCoroutine(CRRotateRectTransformY(swapButton.transform as RectTransform, 90f, 0.2f));

            if (enableBackButton)
            {
                StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 0f, 0.2f, 0.2f));
            }
        }

        /// <summary>Switches to the item input mode.</summary>
        /// <returns>An IEnumerator that can be used to wait for the switch to complete.</returns>
        /// <remarks>
        /// This method starts a coroutine to tween the fill of the abilities mask from 1 to 0, and the fill of the items mask from 0 to 1,
        /// over a duration of 0.2 seconds. It also starts a coroutine to rotate the back button's RectTransform around the Y-axis to 0 degrees,
        /// over a duration of 0.2 seconds.
        /// </remarks>
        private IEnumerator CRSwitchToItemInput()
        {
            StartCoroutine(CRTweenImageFill(abilitiesMask, 1f, 0f, 0.2f));
            yield return new WaitForSeconds(0.2f);
            StartCoroutine(CRTweenImageFill(itemsMask, 0f, 1f, 0.2f));

            //	StartCoroutine(CRRotateRectTransformY(itemButton.transform as RectTransform, 90f, 0.2f));

            //if (swapHeroEnable) StartCoroutine(CRRotateRectTransformY(swapButton.transform as RectTransform, 90f, 0.2f));


            StartCoroutine(CRRotateRectTransformY(backButton.transform as RectTransform, 0f, 0.2f, 0.2f));
        }

        /// <summary>Switches to action input mode.</summary>
        /// <param name="onComplete">The action to perform when the switch is complete.</param>
        /// <returns>An IEnumerator that performs the switch.</returns>
        /// <remarks>
        /// This method starts several coroutines to animate the switch to action input mode.
        /// </remarks>
        private IEnumerator CRSwitchToActionInput(System.Action onComplete)
        {
            StartCoroutine(CRTweenImageFill(itemsMask, itemsMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(swapHeroMask, swapHeroMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(targetsMask, targetsMask.fillAmount, 0f, 0.2f));
            StartCoroutine(CRTweenImageFill(actorInfoCardMask, actorInfoCardMask.fillAmount, 0f, 0.2f));

            yield return new WaitForSeconds(0.2f);
            onComplete();
        }

        /// <summary>Coroutine that animates the fill amount of an image from a start value to an end value over a specified time.</summary>
        /// <param name="image">The image to animate.</param>
        /// <param name="start">The starting fill amount.</param>
        /// <param name="end">The ending fill amount.</param>
        /// <param name="time">The duration of the animation.</param>
        /// <returns>An IEnumerator that can be used with StartCoroutine.</returns>
        private IEnumerator CRTweenImageFill(Image image, float start, float end, float time)
        {
            float startTime = Time.time;

            while (Time.time - startTime < time)
            {
                image.fillAmount = start + (end - start) * (Time.time - startTime) / time;
                yield return null;
            }

            image.fillAmount = end;

        }

        /// <summary>Rotates a RectTransform around the y-axis.</summary>
        /// <param name="rectTransform">The RectTransform to rotate.</param>
        /// <param name="end">The end rotation angle.</param>
        /// <param name="time">The duration of the rotation.</param>
        /// <param name="delay">The delay before starting the rotation.</param>
        /// <returns>An IEnumerator that performs the rotation.</returns>
        /// <remarks>
        /// If the RectTransform is the backButton, and a tutorial is in progress, the backButton will be disabled during the rotation.
        /// </remarks>
        private IEnumerator CRRotateRectTransformY(RectTransform rectTransform, float end, float time, float delay = 0f)
        {
            if (backButton.transform == rectTransform)
            {
                if (TutorialManager.tutorialInProgress)
                {
                    backButton.interactable = false;
                }
                else
                {
                    if (backButton.interactable == false)
                    {
                        backButton.interactable = true;
                    }
                }
            }
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            float startTime = Time.time;
            Quaternion startRotation = rectTransform.localRotation;
            Quaternion endRotation = Quaternion.Euler(new Vector3(startRotation.eulerAngles.x, end, startRotation.eulerAngles.z));

            while (Time.time - startTime < time)
            {
                rectTransform.localRotation = Quaternion.Lerp(startRotation, endRotation, (Time.time - startTime) / time);
                yield return null;
            }

            rectTransform.localRotation = endRotation;
        }

        /// <summary>Hides the UI bars after a delay.</summary>
        /// <remarks>This method is intended to be used as a callback for a delay timer.</remarks>
        private void DelayHideUiBars()
        {
            battleUIBars.SetActive(false);
        }

        /// <summary>Ends the battle and performs various actions based on whether the player won or lost.</summary>
        /// <param name="endText">The text to display at the end of the battle.</param>
        /// <param name="playerWon">Whether the player won the battle.</param>
        /// <returns>An IEnumerator for the coroutine.</returns>
        private IEnumerator CREndBattle(string endText, bool playerWon)
        {
            battle.EndBattle(Battle.EndReason.WinLoseConditionMet, 2f);

            yield return new WaitForSeconds(2f);

            foreach (var holder in heroesParent)
            {
                holder.GetComponent<ActorComponentHolder>().SetOffActorStuff();
            }
            if (PlayerPrefsConfiguration.isBossBattleEnabled())
            {
                foreach (var holder in bossMiniVillainsParent)
                {
                    holder.GetComponent<ActorComponentHolder>().SetOffActorStuff();
                }
                bossParent.GetComponent<ActorComponentHolder>().SetOffActorStuff();

            }
            else
            {
                foreach (var holder in villainsParent)
                {
                    holder.GetComponent<ActorComponentHolder>().SetOffActorStuff();
                }
            }

            if (playerWon)
            {
                //AudioManager.Instance.PlayMusic(AudioClipId.BattleWinOneShot, AudioClipId.RegularBattleWin);
            }
            else if (!playerWon)
            {
                //AudioManager.Instance.PlayMusic(AudioClipId.BattleDefeatOneShot, AudioClipId.BattleDefeat);
            }


            DisableHeroesShield();


            abilitiesMask.gameObject.SetActive(false);

            SpeedManager.Instance.currentRoundSpeedBars.gameObject.SetActive(false);
            SpeedManager.Instance.nextRoundSpeedBars.gameObject.SetActive(false);

            if (enableEndPartTutorial)
            {
                enableEndPartTutorial = false;
                GameManager.Instance.tutorialManagerInstance.ShowInstructions("Final tutorial");
            }
            else
            {
                battleUIBars.SetActive(false);
                //  Invoke("DelayHideUiBars", 4);
            }
            //var count = 0;
            if (PlayerPrefsConfiguration.isTutorialEnabled() == true)
            {
                //GameManager.Instance.tutorialCompleteUI.SetActive(true);

            }
            else if (playerWon)
            {

                GameManager.Instance.recievedItemsIds.Add(6); // Add Revive Item To Collecte Reward Screen  

                // If battle triggered from quest item and player won the battle give ig to heroes
                var igAvailable = PlayerPrefsConfiguration.IsSpecialIgRewardAvailable();
                Debug.Log(igAvailable + " ig avalability Map Id " + PlayerPrefsConfiguration.currentMapId);
                if (igAvailable)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        GameManager.Instance.recievedItemsIds.Add(4); // Add IG Item To Collecte Reward Screen  

                    }
                    PlayerPrefsConfiguration.SetSpecialIgRewardAvailability(false);
                }

                PlayerPrefsConfiguration.SetBattleWonStatus(true);


                if (PlayerPrefsConfiguration.isBossBattleEnabled()) // boss battle win
                {
                    PlayerPrefsConfiguration.NewMapUnlockStatus(true);
                    for (int i = 0; i < 5; i++)
                    {
                        GameManager.Instance.recievedItemsIds.Add(4); // Add IG Item To Collecte Reward Screen   
                    }
                    RechargeHeroesHpAndIg();

                    if (PlayerPrefs.GetInt("test_boss_play", 0) == 0)
                    {
                        PlayerPrefsConfiguration.SetCurrentMapID(PlayerPrefsConfiguration.currentPlayerId, 1, "testBossPlay");
                        PlayerPrefsConfiguration.SetTeamAcomplishment(PlayerPrefsConfiguration.currentPlayerId,  // set team acomplishment
                                PlayerPrefsConfiguration.GetCurrentActiveTeamID(PlayerPrefsConfiguration.currentPlayerId), true);

                        PlayerPrefsConfiguration.SetTeamAcomplish(PlayerPrefsConfiguration.currentPlayerId, true);

                        PlayerPrefsConfiguration.SetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId, (PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) + 2));

                    }
                    else
                    {
                        if (PlayerPrefsConfiguration.IsAllMapsAcomplished(PlayerPrefsConfiguration.currentPlayerId)) // all maps completed
                        {
                            PlayerPrefsConfiguration.SetTeamAcomplishment(PlayerPrefsConfiguration.currentPlayerId,  // set team acomplishment

                                PlayerPrefsConfiguration.GetCurrentActiveTeamID(PlayerPrefsConfiguration.currentPlayerId), true);

                            PlayerPrefsConfiguration.SetTeamAcomplish(PlayerPrefsConfiguration.currentPlayerId, true);

                        }
                        PlayerPrefsConfiguration.SetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId, (PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) + 1));

                    }

                    PlayerPrefsConfiguration.SetCurrentStageAverageHeroCharacterLevel(PlayerPrefsConfiguration.currentPlayerId,
                        PlayerPrefsConfiguration.GetAverageOfAllHeroesCharacterLevel(PlayerPrefsConfiguration.currentPlayerId));
                }

                UI_Manager.Instance.InvokeBattleWonUI();

            }
            else
            {
                PlayerPrefsConfiguration.SetSpecialIgRewardAvailability(false);
                PlayerPrefsConfiguration.SetBattleWonStatus(false);

                UI_Manager.Instance.InvokeBattleLoseUI();

            }
        }

        /// <summary>Recharges the HP and IG of all available heroes for the current player.</summary>
        /// <remarks>
        /// This method iterates through all available heroes for the current player and sets their current HP to their maximum HP,
        /// and their IG power to their maximum IG power.
        /// </remarks>
        private void RechargeHeroesHpAndIg()
        {
            for (int i = 1; i <= 11; i++)
            {
                if (PlayerPrefsConfiguration.IsHeroAvailable(i))
                {
                    var playerId = PlayerPrefsConfiguration.currentPlayerId;
                    var maxHp = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(playerId, i);
                    var maxIg = PlayerPrefsConfiguration.GetMaxIgOfHero(playerId, i);

                    PlayerPrefsConfiguration.SetCurrentHpOfHero(playerId, i, maxHp);
                    PlayerPrefsConfiguration.SetIgPowerOfHero(playerId, i, maxIg);
                }
            }
        }


        /// <summary>Upgrades the level and XP of heroes after a battle.</summary>
        /// <remarks>
        /// Calculates the XP to reward at the end of the battle and adds it to the current XP of each hero that participated in the battle.
        /// If a hero's XP exceeds the XP threshold for the next level, the hero's level is increased and the XP threshold is updated.
        /// The hero's stats update status is set to true if the hero's level has increased.
        /// </remarks>
        ///
        public int CalculateXPForLevel(int level)
        {
            int baseXP = 100;  // The base XP required for the first level-up.
            float growthRate = 1.05f;  // This is the growth rate per level; 15% increase per level.

            // Calculate XP required for the given level using exponential growth formula
            if (level == 1)
            {
                return baseXP - 99;  // Level 1 to Level 2 XP threshold
            }
            else
            {
                return (int)Math.Floor(baseXP * Math.Pow(growthRate, level - 1)) - 99;
            }
        }

        public void HeroLevelAndXpUpgrade(Actor heroActor, int heroID, int xpIncrease)
        {
        
            int heroLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, heroID);
            int current_xp = PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroID);
            int next_xp_threshold = PlayerPrefsConfiguration.GetNextXpThresholdOfHero(PlayerPrefsConfiguration.currentPlayerId, heroID);

            current_xp += xpIncrease; // Add the XP increase to the current total XP
            PlayerPrefsConfiguration.SetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroID, current_xp); // Update the total XP in PlayerPrefs

            while (current_xp >= next_xp_threshold)
            {
                heroLevel++; // Increment level
                PlayerPrefsConfiguration.SetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, heroID, heroLevel);

                int previous_xp_threshold = next_xp_threshold;
                next_xp_threshold = CalculateXPForLevel(heroLevel);
                PlayerPrefsConfiguration.SetPreviousXpThresholdOfHero(PlayerPrefsConfiguration.currentPlayerId, heroID, previous_xp_threshold);
                PlayerPrefsConfiguration.SetNextXpThresholdOfHero(PlayerPrefsConfiguration.currentPlayerId, heroID, next_xp_threshold);

                StartCoroutine(UpdateHeroStats(heroLevel, heroActor, heroID)); // Update hero stats asynchronously
                heroActor.actorComponentHolder.actorAnimator.SetTrigger("LevelUpgrade"); // Trigger level-up animation

                Debug.Log($"Level up! New level: {heroLevel}, Current XP: {current_xp}, Previous XP Threshold: {previous_xp_threshold}, Next XP Threshold: {next_xp_threshold}");
            }

            Debug.Log("XP updated. Current XP: " + current_xp);


        }


        /// <summary>Updates the stats of all heroes that participated in the game.</summary>
        /// <remarks>
        /// The stats of a hero are updated if the hero is still alive and if the hero's stats have not been updated yet.
        /// The updated stats are calculated by adding 5% of the current value to the current value.
        /// </remarks>
        ///
        static float Sigmoid(double value)
        {
            return (float)(1.0 / (1.0 + Math.Exp(-value)));
        }

        static float CalculateMultiplier(int level, double curveSteepness, double curveMidpoint)
        {
            // Adjust level by subtracting the midpoint to center the curve around the midpoint level
            return Sigmoid(curveSteepness * (level - curveMidpoint));
        }
        private IEnumerator UpdateHeroStats(int level, Actor heroActor, int heroID)
        {

            var playerId = PlayerPrefsConfiguration.currentPlayerId;




            var currHp = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(playerId, heroID);
            //   var currIG = PlayerPrefsConfiguration.GetIgPowerOfHero(playerId, hero.heroId);

            var currAttackStrength = PlayerPrefsConfiguration.GetAttackStrengthOfHero(playerId, heroID);
            var currDefenseStrength = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(playerId, heroID);
            var currSpeed = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(playerId, heroID, true);

            //Stat = 0.20 * previous_stat + previous_stat 
            float hpMultiplier = CalculateMultiplier(level, 0.3, 15);  // Steeper curve for HP
            float attackMultiplier = CalculateMultiplier(level, 0.25, 15);  // Adjust as needed
            float defenseMultiplier = CalculateMultiplier(level, 0.2, 15);  // Slightly less steep
            float speedMultiplier = CalculateMultiplier(level, 0.15, 15);  // Least steep for speed


            var increasedHp = (int)Math.Round(hpMultiplier * currHp + currHp);
            var increasedAttackStrength = (int)Math.Round(attackMultiplier * currAttackStrength + currAttackStrength);
            var increasedDefenseStrength = (int)Math.Round(defenseMultiplier * currDefenseStrength + currDefenseStrength);
            var increasedSpeed = (int)Math.Round(speedMultiplier * currSpeed + currSpeed);


            currHp = (int)Mathf.Round(hpMultiplier * currHp + currHp);

            currAttackStrength = (int)Mathf.Round(attackMultiplier * currAttackStrength + currAttackStrength);
            currDefenseStrength = (int)Mathf.Round(defenseMultiplier * currDefenseStrength + currDefenseStrength);
            currSpeed = (int)Mathf.Round(speedMultiplier * currSpeed + currSpeed);



            PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerId, heroID, currHp);
            PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerId, heroID, currAttackStrength);
            PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerId, heroID, currDefenseStrength);
            PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerId, heroID, currSpeed, true);


            heroActor.actorComponentHolder.levelText.Spawn(new Vector3(heroActor.actorComponentHolder.gameObject.transform.position.x - 0.1f, heroActor.actorComponentHolder.gameObject.transform.position.y + 3.4f, heroActor.actorComponentHolder.gameObject.transform.position.z), "HP +" + increasedHp);
            yield return new WaitForSeconds(0.5f);
            heroActor.actorComponentHolder.levelText.Spawn(new Vector3(heroActor.actorComponentHolder.gameObject.transform.position.x, heroActor.actorComponentHolder.gameObject.transform.position.y + 3.4f, heroActor.actorComponentHolder.gameObject.transform.position.z), "Attack Strength +" + increasedAttackStrength);
            yield return new WaitForSeconds(0.5f);
            heroActor.actorComponentHolder.levelText.Spawn(new Vector3(heroActor.actorComponentHolder.gameObject.transform.position.x + 0.1f, heroActor.actorComponentHolder.gameObject.transform.position.y + 3.4f, heroActor.actorComponentHolder.gameObject.transform.position.z), "Defense +" + increasedDefenseStrength);
            yield return new WaitForSeconds(0.5f);
            heroActor.actorComponentHolder.levelText.Spawn(new Vector3(heroActor.actorComponentHolder.gameObject.transform.position.x + 0.2f, heroActor.actorComponentHolder.gameObject.transform.position.y + 3.4f, heroActor.actorComponentHolder.gameObject.transform.position.z), "Speed +" + increasedSpeed);

        }



        /// <summary>Updates the stats of the villains based on the current stage level and the average level of the participating hero characters.</summary>
        /// <remarks>
        /// The stats that are updated are the attack strength, defense strength, and speed of each villain that has participated in the game.
        /// </remarks>
        private void UpdateVillainStats()
        {
            foreach (var villain in GameManager.Instance.VillainParticipatedIds)    // Hero Participated in the battle 
            {
                var playerId = PlayerPrefsConfiguration.currentPlayerId;


                if (PlayerPrefsConfiguration.GetCurrentHpOfEnemy(playerId, villain.actorID) > 0) // HP of heroes should not be less than or equal to zero 
                {
                    float currHp = PlayerPrefsConfiguration.GetCurrentHpOfEnemy(playerId, villain.actorID);
                    //var currIG = PlayerPrefsConfiguration.GetIgPowerOfHero(playerId, villain.villainId);

                    float currAttackStrength = PlayerPrefsConfiguration.GetAttackStrengthOfEnemy(playerId, villain.actorID);
                    float currDefenseStrength = PlayerPrefsConfiguration.GetDefenceStrengthOfEnemy(playerId, villain.actorID);
                    float currSpeed = PlayerPrefsConfiguration.GetCurrentSpeedOfEnemy(playerId, villain.actorID);

                    // Stat = (0.15  Stage Level-1 + Hero_average_level/2)  original_stat 

                    var multiplier = 0.15f;

                    //currHp = (int)Mathf.Round(multiplier * PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) - 1 + GetAverageOfParticipatedHeroCharacterLevel() / 2 * currHp);

                    currAttackStrength = (int)Mathf.Round(multiplier * PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) - 1 + GetAverageOfParticipatedHeroCharacterLevel() / 2 * currAttackStrength);
                    currDefenseStrength = (int)Mathf.Round(multiplier * PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) - 1 + GetAverageOfParticipatedHeroCharacterLevel() / 2 * currDefenseStrength);
                    currSpeed = (int)Mathf.Round(multiplier * PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) - 1 + GetAverageOfParticipatedHeroCharacterLevel() / 2 * currSpeed);

                    PlayerPrefsConfiguration.SetCurrentHpOfEnemy(playerId, villain.actorID, (int)currHp);

                    PlayerPrefsConfiguration.SetAttackStrengthOfEnemy(playerId, villain.actorID, (int)currAttackStrength);
                    PlayerPrefsConfiguration.SetDefenceStrengthOfEnemy(playerId, villain.actorID, (int)currDefenseStrength);
                    PlayerPrefsConfiguration.SetCurrentSpeedOfEnemy(playerId, villain.actorID, (int)currSpeed);
                }
            }
        }

        /// <summary>Calculates the average level of all heroes that participated in the game.</summary>
        /// <returns>The average level of all heroes that participated in the game.</returns>
        private int GetAverageOfParticipatedHeroCharacterLevel()
        {
            var sum = 0;

            foreach (var heroId in GameManager.Instance.HeroParticipatedIds)
            {
                var heroCharacterLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, heroId.actorID);
                sum += heroCharacterLevel;

            }
            var average = sum / GameManager.Instance.HeroParticipatedIds.Count;
            return (int)Mathf.Round(average);
        }

        /// <summary>Calculates the average character level of all heroes.</summary>
        /// <returns>The average character level of all heroes.</returns>
        private float GetAverageOfAllHeroesCharacterLevel()
        {
            float sum = 0;

            for (var i = 1; i <= 11; i++)
            {
                var heroCharacterLevel = PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, i);
                sum += heroCharacterLevel;
            }
            float average = sum / 11;
            //            Debug.Log("Average - " + average);

            return average;

        }

        /// <summary>Displays the final won screen.</summary>
        /// <remarks>
        /// This method sets the next level button, main menu button, and final won background to active, allowing the user to proceed to the next level or return to the main menu.
        /// </remarks>

        /// <summary>Sets up event callbacks for displaying status text.</summary>
        /// <param name="actor">The actor to set up the callbacks for.</param>
        /// <remarks>
        ///     <para>Displays status text for various events, such as item usage, ability misses, affliction acquisition, stat buffs, and HP changes.</para>
        ///     <para>Uses the ShowEventText method to display the status text.</para>
        /// </remarks>
        private void SetUpStatusTextCallbacks(Actor actor)
        {

            //actor.OnIGBlowUp.AddListener(() => ShowEventText(string.Format("{0} has been defeated!", actor.DisplayName)));

            actor.OnItemStart.AddListener((item, targets) => ShowEventText(string.Format("{0} used {1} on {2}!", actor.DisplayName, WithIndefiniteArticle(item.Data.DisplayName), string.Join(", ", targets.Select(t => t.DisplayName).ToArray()))));
            actor.OnAbilityActionMiss.AddListener((target, abilityInfo, action) => ShowEventText(string.Format("{0} attack missed!", AsPossessive(actor.DisplayName))));
            actor.OnAfflictionObtain.AddListener((affliction) => ShowEventText(string.Format("{0} has been afflicted with {1}!", actor.DisplayName, WithIndefiniteArticle(affliction.Data.DisplayName))));
            actor.OnAfflictionActionProcess.AddListener((affliction, afflictionAction) => ShowEventText(string.Format("{0} was affected by their {1}!", actor.DisplayName, affliction.Data.DisplayName)));
            actor.OnStatBuff.AddListener((stat, stage) => ShowEventText(string.Format("{0} {1} has increased!", AsPossessive(actor.DisplayName), stat.Data.DisplayName)));

            actor.OnHPDeplete.AddListener(() => ShowEventText(string.Format("{0} has been defeated!", actor.DisplayName)));


            actor.OnAbilityPreparationStart.AddListener((ability, message) => ShowEventText(message));
            actor.OnAbilityPreparationUpdate.AddListener((ability, turnsRemaining, message) => ShowEventText(message));
            actor.OnAbilityPreparationEnd.AddListener((ability, interrupted) => { if (interrupted) { ShowEventText(string.Format("{0} was interrupted!!", ability.Data.DisplayName)); } });
            //			actor.OnAbilityRecoveryStart.AddListener((ability, message) => ShowEventText(message));
            actor.OnAbilityRecoveryUpdate.AddListener((ability, turnsRemaining, message) => ShowEventText(message));
            actor.OnAbilityRecoveryEnd.AddListener((ability, interrupted) => { if (interrupted) { ShowEventText(string.Format("{0} was interrupted!!", ability.Data.DisplayName)); } });
            actor.OnItemPreparationStart.AddListener((item, message) => ShowEventText(message));
            actor.OnItemPreparationUpdate.AddListener((item, turnsRemaining, message) => ShowEventText(message));
            actor.OnItemPreparationEnd.AddListener((item, interrupted) => { if (interrupted) { ShowEventText(string.Format("{0} was interrupted!!", item.Data.DisplayName)); } });
            //			actor.OnItemRecoveryStart.AddListener((item, message) => ShowEventText(message));
            actor.OnItemRecoveryUpdate.AddListener((item, turnsRemaining, message) => ShowEventText(message));
            actor.OnItemRecoveryEnd.AddListener((item, interrupted) => { if (interrupted) { ShowEventText(string.Format("{0} was interrupted!!", item.Data.DisplayName)); } });

            actor.OnHPChange.AddListener((newHP) => ShowEventText(
                newHP < actor.HP ?
                string.Format("{0} took {1} damage!", actor.DisplayName, actor.HP - newHP) :
                newHP > actor.HP ?
                string.Format("{0} restored {1} health!", actor.DisplayName, newHP - actor.HP) :
                string.Format("{0} was unaffected!", actor.DisplayName)
            ));
        }

        /// <summary>Sets up callbacks for displaying status text during a battle.</summary>
        /// <param name="battle">The battle object.</param>
        /// <remarks>
        /// This method sets up callbacks for displaying status text during a battle. Specifically, it sets up a callback for when a
        /// character skips their turn, and a callback for when a battle group is defeated.
        /// </remarks>
        private void SetUpStatusTextCallbacks(Battle battle)
        {
            battle.OnTurnSkip.AddListener((actor, voluntarySkip) => ShowEventText(string.Format("{0} {1} their turn!", actor.DisplayName, voluntarySkip ? "skipped" : "was forced to skip")));

            foreach (BattleGroup group in battle.Groups)
            {
                group.OnDefeat.AddListener(() => ShowEventText(string.Format("{0} were defeated!", group.Name)));
            }

            /*battle.OnEnvironmentVariableSet.AddListener((envVar) => {
				switch (envVar.Data.name.ToLower())
				{
					case "darkness": ShowEventText("Darkness has befallen the land!"); return;
					case "neutral zone": ShowEventText("A neutral zone has been established!"); return;
					default: ShowEventText(string.Format("{0} has begun!", envVar.Data.DisplayName)); return;
				}
			});*/

            /*battle.OnEnvironmentVariableUnset.AddListener((envVar) => {
				switch (envVar.Data.name.ToLower())
				{
					case "darkness": ShowEventText("Light has returned!"); return;
					case "neutral zone": ShowEventText("The neutral zone has been lifted!"); return;
					default: ShowEventText(string.Format("{0} has ended!", envVar.Data.DisplayName)); return;
				}
			});*/
        }

        /// <summary>Displays event text.</summary>
        /// <param name="text">The text to display.</param>
        private void ShowEventText(string text)
        {
            text = "";
            //StartCoroutine(CRShowEventText(text));
        }

        /// <summary>Coroutine that shows event text.</summary>
        /// <param name="text">The text to display.</param>
        /// <returns>An IEnumerator that can be used to run the coroutine.</returns>
        /// <remarks>
        /// This coroutine displays the given text in a scrolling fashion, moving it from the bottom of the screen to the top.
        /// </remarks>
        //private IEnumerator CRShowEventText(string text)
        //{
        //    Text eventText = eventTexts[currentEventText];
        //    float goalOffset = textOffsetDisplay - eventText.GetPixelAdjustedRect().height * 1.2f * currentEventTextMargin;
        //    float offset;
        //    float speedMultiplier;

        //    eventText.text = text;
        //    eventText.rectTransform.offsetMin = new Vector2(eventText.rectTransform.offsetMin.x, textOffsetBottom);
        //    eventText.rectTransform.offsetMax = new Vector2(eventText.rectTransform.offsetMax.x, textOffsetBottom);

        //    currentEventText = (currentEventText + 1) % eventTexts.Length;
        //    currentEventTextMargin++;
        //    currentEventTextsActive++;

        //    while (goalOffset - eventText.rectTransform.offsetMin.y > .02f)
        //    {
        //        speedMultiplier = Mathf.Lerp(.03f, 1f, Mathf.Pow(Mathf.Min(0f, eventText.rectTransform.offsetMin.y - goalOffset) / textOffsetBottom, .7f));
        //        // ReSharper disable once PossibleNullReferenceException
        //        // ReSharper disable once Unity.PerformanceCriticalCodeCameraMain
        //        offset = Mathf.MoveTowards(eventText.rectTransform.offsetMin.y, goalOffset, eventTextScrollSpeed * Camera.main.pixelHeight * speedMultiplier * Time.deltaTime);

        //        eventText.rectTransform.offsetMin = new Vector2(eventText.rectTransform.offsetMin.x, offset);
        //        eventText.rectTransform.offsetMax = new Vector2(eventText.rectTransform.offsetMax.x, offset);

        //        yield return null;
        //    }

        //    yield return new WaitForSeconds(eventTextHoldTime);

        //    currentEventTextsActive--;

        //    if (currentEventTextsActive == 0)
        //    {
        //        currentEventTextMargin = 0;
        //    }

        //    while (textOffsetTop - eventText.rectTransform.offsetMin.y > .02f)
        //    {
        //        speedMultiplier = Mathf.Lerp(.03f, 1f, Mathf.Pow(Mathf.Min(0f, eventText.rectTransform.offsetMin.y - textOffsetTop) / textOffsetBottom, .7f));
        //        // ReSharper disable once PossibleNullReferenceException
        //        // ReSharper disable once Unity.PerformanceCriticalCodeCameraMain
        //        offset = Mathf.MoveTowards(eventText.rectTransform.offsetMin.y, textOffsetTop, eventTextScrollSpeed * Camera.main.pixelHeight * speedMultiplier * Time.deltaTime);
        //        eventText.rectTransform.offsetMin = new Vector2(eventText.rectTransform.offsetMin.x, offset);
        //        eventText.rectTransform.offsetMax = new Vector2(eventText.rectTransform.offsetMax.x, offset);

        //        yield return null;
        //    }
        //}

        //Utility methods
        private string AsPossessive(string name)
        {
            return name + (name[name.Length - 1].ToString().ToLower() == "s" ? "'" : "'s");
        }
        private string WithIndefiniteArticle(string subject)
        {
            return ("aeiou".IndexOf(subject[0].ToString().ToLower()) > -1 ? "an " : "a ") + subject;
        }

        //speed check panel Function 

        private void SetSpeedCheckPanel()
        {
            for (int i = 0; i < actorIconsParent.childCount; i++)
            {
                actorIconsParent.GetChild(i).gameObject.SetActive(false);
            }
            actorIconsParent.gameObject.SetActive(false);
            speedCheckPanelButton.onClick.AddListener(() => StartCoroutine(SetActorIcons(true)));
        }

        IEnumerator SetActorIcons(bool status)
        {
            if(status)
                actorIconsParent.gameObject.SetActive(true);

            for (int i = 0; i < actorIconsParent.childCount; i++) 
            {
                actorIconsParent.GetChild(i).gameObject.SetActive(status);
                yield return new WaitForSeconds(0.01f);
            }

            if(!status)
                actorIconsParent.gameObject.SetActive(false);

            speedCheckPanelButton.onClick.RemoveAllListeners();
            speedCheckPanelButton.onClick.AddListener(() => StartCoroutine(SetActorIcons(!status)));

            var arrowImage = speedCheckPanelButton.GetComponentInChildren<Image>().transform;
            arrowImage.rotation = status ? Quaternion.identity : Quaternion.Euler(0, 0, 180);
        }
    }
}
