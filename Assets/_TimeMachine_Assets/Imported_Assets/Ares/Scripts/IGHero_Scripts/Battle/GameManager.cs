using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
//using Codice.CM.Client.Differences;

namespace Ares.Examples
{
    /// <summary>
    /// GameManger manage game 
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public bool finalBattle;
        public SpriteRenderer battleBackground;

        public GameObject shieldDomeEffect;
        public Transform shieldSpawningTransform;

 

        public int TOTAL_SHIELD_ROUNDS_COUNT = 3;
        public int currentShieldRoundCount = 0;
        public bool hasShieldActivated;

        public int[] xpThreshholds;
        public int[] currentUserItemids;
        public GameObject healEffect;
        public ActorHighlighter actorHighlighter;

        public ConsumableItem[] items;

        [Space]
        [Space]
        public Image mapItemImage;
        public TextMeshProUGUI mapItemText;
        public TextMeshProUGUI battleNameText;
        public ActorTypeMap actorTypeMap;
        public Gestures gestures;
        public GesturesHandler gesturesHandler;
        [Space]
        [Space]
        [Space]
        public bool hasHeroExittedInLastTurn = false;
        //  public Canvas battleUiBarCanvas;
        public GameObject homeButton;
        public BattleManager2D battleManager2D;

        [SerializeField] private List<ActorComponentHolder> heroParticipatedIds;
        [SerializeField] private List<ActorComponentHolder> villainParticipatedIds;
        public List<ActorComponentHolder> HeroParticipatedIds => heroParticipatedIds;
        public List<ActorComponentHolder> VillainParticipatedIds => villainParticipatedIds;
        public int xpToRewardAtTheEndOfBattle;
        public TutorialManager tutorialManagerInstance;
        public Transform itemDropPosition;
        public List<int> recievedItemsIds = new List<int>();
        public GameObject finalWonBackground;

        public GameObject hintButton;
        public GameObject mapButton;

        [Space]
        public HeroCodexPanel heroCodexPanel;
        public GameObject bigButton;
        public int currentGame { get; }
        public static GameManager Instance { get; private set; }
        public ActorComponentHolder currentActorComponentHolder;
        public List<ActorComponentHolder> actorComponentHolders = new List<ActorComponentHolder>();
        public int actorExitIndex;
        public bool hasActorExitCourtineStarted;
        public HeroesData heroesData;
        public VillainsData villainsData;
        /// <summary>Handles an actor exiting by adding its component holder to a list and starting a coroutine to handle multiple actors exiting.</summary>
        /// <param name="actorComponentHolder">The component holder of the exiting actor.</param>

        //For Tutorial

        public void ActorExitted(ActorComponentHolder actorComponentHolder)
        {
            actorComponentHolders.Add(actorComponentHolder);

            if (hasActorExitCourtineStarted == false)
            {
                hasActorExitCourtineStarted = true;
                StartCoroutine(MultipleActorsExitHandler());
            }

        }

        /// <summary>Plays a sound effect for a victory continue button click.</summary>
        /// <remarks>
        /// This method plays a specific sound effect for a victory continue button click. The sound effect is played using the
        /// AudioManager singleton instance.
        /// </remarks>
        public void PlaySfxVictoryContnue()
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Click_Jigsaw_Crop_02_stereo_OneShot, 0f);
        }

        /// <summary>Coroutine that waits for a short period of time before calling the ExitNextActor method.</summary>
        /// <returns>An IEnumerator that can be used in a coroutine.</returns>
        private IEnumerator MultipleActorsExitHandler()
        {
            yield return new WaitForSeconds(.4f);

            ExitNextActor();


        }

        /// <summary>Exits the next actor in the list of actors.</summary>
        /// <remarks>
        /// If there are still actors left in the list, this method will invoke the DelayExitActor method with a delay of 0.3 seconds.
        /// Otherwise, it will reset the actorExitIndex and hasActorExitCourtineStarted fields, and check if the last actor was a hero or a villain.
        /// If it was a hero, it will call the CheckHeroDefeat method, otherwise it will call the CheckVillainDefeat method.
        /// Finally, it will reset the actorComponentHolders list.
        /// </remarks>
        public void ExitNextActor()
        {
            if (actorExitIndex < actorComponentHolders.Count)
            {
                Invoke(nameof(DelayExitActor), 0.3f);
            }
            else
            {
                actorExitIndex = 0;
                hasActorExitCourtineStarted = false;
                if (actorComponentHolders[actorExitIndex].hero)
                {
                    CheckHeroDefeat();
                }
                else
                {
                    CheckVillainDefeat();
                }

                actorComponentHolders = new List<ActorComponentHolder>();
            }
        }

        /// <summary>Exits an actor from battle after a delay.</summary>
        /// <remarks>
        /// This method selects an actor component holder from the array of actor component holders and calls its
        /// ExitThisActorFromBattle method to exit the actor from battle.
        /// </remarks>
        private void DelayExitActor()
        {
            actorComponentHolders[actorExitIndex++].ExitThisActorFromBattle();

        }

        /// <summary>Initializes the battle scene.</summary>
        /// <remarks>
        /// This method sets up the battle scene based on the current game state. It sets the battle background and the text
        /// for the battle name. It also sets the map item image and text if a map item has been collected, or sets the text
        /// to "BOSS BATTLE" or "TUTORIAL BATTLE" if a boss battle or tutorial battle is taking place. It also sets up the
        /// option screen and buttons for replay, main menu, and next level. Finally, it starts the BattleSceneManger coroutine.
        /// </remarks>
        private void Awake()
        {
            // If there is an instance, and it's not me, delete myself.
            if (Instance != null && Instance != this)
            {
                Destroy(this);
            }
            else
            {
                Instance = this;
            }

            if (actorHighlighter)
            {
                //actorHighlighter.SetGesturesMap();
            }


            heroCodexPanel.gameObject.SetActive(false);
            bigButton.gameObject.SetActive(false);
           // actorTypeMap.LinkReferences();
            hasActorExitCourtineStarted = false;
            hasHeroExittedInLastTurn = false;
            PlayerPrefsConfiguration.SetPlayerInCodexScene(false);

            heroCodexPanel.gameObject.SetActive(false);

            if (AudioManager.Instance)
            {
                AudioManager.Instance.PlayBattleBgMusic();
            }
        }
        
        /// <summary>Executes when the application is about to quit.</summary>
        /// <remarks>Sets the tutorial status to false and the last battle won status to 0.</remarks>
        private void OnApplicationQuit()
        {
            PlayerPrefsConfiguration.SetTutorialStatus(false);
            PlayerPrefsConfiguration.SetBattleWonStatus(false);
        }


        /// <summary>Adds a hero to the list of heroes that participated in a battle.</summary>
        /// <param name="heroId">The hero to add.</param>
        /// <remarks>If the hero is already in the list, it will not be added again.</remarks>
        public void AddParticipatedHeroInBattle(ActorComponentHolder hero)
        {
            foreach (var h in heroParticipatedIds)
            {
                if (h.actorID == hero.actorID)
                {
                    return;
                }
            }
            heroParticipatedIds.Add(hero);

        }


        /// <summary>Adds a villain to the list of villains that have participated in a battle.</summary>
        /// <param name="villainId">The villain to add.</param>
        /// <remarks>If the villain is already in the list, it will not be added again.</remarks>
        public void AddParticipatedVillainInBattle(ActorComponentHolder villainId)
        {
            foreach (var id in villainParticipatedIds)
            {
                if (id.actorID == villainId.actorID)
                {
                    return;
                }
            }
            villainParticipatedIds.Add(villainId);

        }

        /// <summary>Replays the battle.</summary>
        /// <remarks>
        /// This method plays a sound effect, cleans up the ongoing battle, hides the map and hint buttons, and loads the "IH_MAP" scene with a delay of 2 seconds.
        /// </remarks>
        public void ReplayBattle()
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.SCRAPE_Metal_on_Metal_Cling_Short_mono_OneShot, 0f);
            battleManager2D.battle.CleanUpBattleOnGoingBack();

            mapButton.SetActive(false);
            hintButton.SetActive(false);

            // SceneLoader.Instance.LoadScene(string, 2.0f);
        }

        /// <summary>Plays a sound effect and loads the map.</summary>
        /// <remarks>The sound effect played is a page turning sound.</remarks>
        //public void Map()
        //{
        //    //AudioManager.Instance.PlaySfx(AudioClipId.BOOK_Turn_Page_01_mono_OneShot, 0f);
        //    LoadMap();
        //}

        /// <summary>Loads the map scene and cleans up the battle.</summary>
        /// <remarks>
        /// This method sets the map and hint buttons to inactive, cleans up the battle, and loads the "IH_MAP" scene with a delay of 2 seconds.
        /// </remarks>
        //private void LoadMap()
        //{
        //    mapButton.SetActive(false);
        //    hintButton.SetActive(false);

        //    battleManager2D.battle.CleanUpBattleOnGoingBack();
        //    PlayerPrefsConfiguration.SetTutorialStatus(false);

        //    //FindObjectOfType<MapLoader>().LoadScene("IH_MAP", 2.0f);
        //    //SceneManager.LoadScene("IH_MAP");
        //}

        /// <summary>Handles the main menu button click event.</summary>
        /// <remarks>
        /// Plays a sound effect, destroys the current home screen manager instance if it exists, loads the "Home" scene, and shows the loading screen.
        /// </remarks>
        public void MainMenuButton()
        {
            //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Distinct_mono_OneShot, 0f);

            SceneManager.LoadScene("Home");
        }

        /// <summary>Advances the player to the next level.</summary>
        /// <remarks>
        /// This method increments the current stage level ID for the current player and loads the map for the new level.
        /// </remarks>
        //public void NextLevelButton()
        //{
        //    //BattleSoundManager.Instance.StopBattleBackgroundMusic();
        //    PlayerPrefsConfiguration.SetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId, (PlayerPrefsConfiguration.GetCurrentStageLevelId(PlayerPrefsConfiguration.currentPlayerId) + 1));
        //    //SceneManager.LoadScene(PlayerPrefsConfiguration.GetCurrentStageLevelName(PlayerPrefsConfiguration.currentPlayerId));
        //    //SceneManager.LoadScene("IH_MAP");
        //    LoadMap();
        //}


        /// <summary>Checks if all villains have been defeated and triggers the appropriate event if so.</summary>
        /// <remarks>
        /// This method iterates through all enemy actors in the battleManager2D's enemyActors list and checks if their HP is greater than 0.
        /// If any enemy actor has HP greater than 0, the hasVillainsDefeated flag is set to false.
        /// If all enemy actors have HP less than or equal to 0, the hasVillainsDefeated flag remains true and the OnDefeat event of the enemy group is triggered.
        /// </remarks>
        private void CheckVillainDefeat()
        {
            // if (Actors.All(a => a.HP <= 0))
            var hasVillainsDefeated = true;
            foreach (var villainActor in battleManager2D.enemyActors)
            {
                if (villainActor.HP > 0)
                {
                    hasVillainsDefeated = false;
                    break;
                }
            }

            if (hasVillainsDefeated)
            {
                battleManager2D.enemyGroup.OnDefeat.Invoke();
            }
        }
        /// <summary>Checks if any heroes have been defeated and invokes the OnDefeat event if so.</summary>
        /// <remarks>
        /// This method checks if any heroes have been defeated by calling the HasHeroesDefeated method of the GameManager instance.
        /// If any heroes have been defeated, the OnDefeat event of the player group managed by the battle manager is invoked.
        /// </remarks>
        private void CheckHeroDefeat()
        {
            // if (Actors.All(a => a.HP <= 0))
            var hasHeroesDefeated = true;// GameManager.Instance.HasHeroesDefeated();
            foreach (var villainActor in battleManager2D.friendlyActors)
            {
                if (villainActor.HP > 0)
                {
                    hasHeroesDefeated = false;
                    break;
                }
            }
            if (hasHeroesDefeated)
            {
                battleManager2D.playerGroup.OnDefeat.Invoke();
            }
        }

        /// <summary>Determines if all heroes have been defeated.</summary>
        /// <returns>True if all heroes have been defeated, false otherwise.</returns>
        /// <remarks>
        /// This method iterates through all heroes and checks if they are available and if their current HP is greater than 0.
        /// If any hero is available and has current HP greater than 0, the method returns false.
        /// If all heroes are unavailable or have current HP equal to 0, the method returns true.
        /// </remarks>
        public bool HasHeroesDefeated()
        {
            for (var heroId = 0; heroId < heroesData.data.Count; heroId++)
            {
                if (PlayerPrefsConfiguration.IsHeroAvailable(heroesData.data[heroId].heroId))
                {
                    if (PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroesData.data[heroId].heroId) > 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public void ResetHeroesData()
        {
            var playerID = PlayerPrefsConfiguration.currentPlayerId;

            for (int i = 0; i < heroesData.data.Count; i++)
            {
                var heroID = heroesData.data[i].heroId;
                PlayerPrefsConfiguration.SetBaseHpOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentMaxHpOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentHpOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetAttackStrengthOfHero(playerID, heroID, (int)heroesData.data[i].strength);
                PlayerPrefsConfiguration.SetDefenceStrengthOfHero(playerID, heroID, heroesData.data[i].maxHP);
                PlayerPrefsConfiguration.SetCurrentSpeedOfHero(playerID, heroID, (int)heroesData.data[i].speed);
                PlayerPrefsConfiguration.SetCurrentXpOfHero(playerID, heroID, 1);
                PlayerPrefsConfiguration.SetPreviousXpThresholdOfHero(playerID, heroID, 1);
                PlayerPrefsConfiguration.SetNextXpThresholdOfHero(playerID, heroID, 2);
                PlayerPrefsConfiguration.SetHeroUpgradeLevel(playerID, heroID, 1);


            }
            PlayerPrefsConfiguration.SetSelectedHero1(PlayerPrefsConfiguration.currentPlayerId, heroesData.data[0].heroId);
            PlayerPrefsConfiguration.SetSelectedHero2(PlayerPrefsConfiguration.currentPlayerId, heroesData.data[1].heroId);
            PlayerPrefsConfiguration.SetSelectedHero3(PlayerPrefsConfiguration.currentPlayerId, heroesData.data[2].heroId);
        }

        private void OnDestroy()
        {
            if (PlayerPrefsConfiguration.GetCurrentWorldID() == 1)
            {
                ResetHeroesData();
            }
        }

    }
      
  
}
