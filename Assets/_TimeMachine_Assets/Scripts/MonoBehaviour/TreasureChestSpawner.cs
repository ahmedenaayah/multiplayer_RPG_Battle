using Ares.Examples;
using DaiMangou.ProRadarBuilder;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static TreasureChestSpawner;

public class TreasureChestSpawner : MonoBehaviour
{  
  public static int CurrentWorldRecordIndex = -10;

    [SerializeField] private _2DRadar radar;

    [SerializeField] string[] sceneNames;

    //public World worldData;
    public HeroesData heroesData;
    public VillainsData villainsData;

    public World_Data Currentworld;

    [Space]

    public GameObject QuestionMarkCollectable;
    public GameObject CoinsChestCollectable;
    public GameObject GemsChestCollectable;

    [Space]

    public List<Transform> spawnPoints_1 = new List<Transform>();
    public List<Transform> spawnPoints_2 = new List<Transform>();

    [Space]

    public List<Transform> playerRespawningTransforms_1 = new List<Transform>();
    public List<Transform> playerRespawningTransforms_2 = new List<Transform>();

    [Space]

    public GameObject PlayerPrefab;
    private GameObject PlayerGameObject;
    public GameObject gameCamera;

    [Space]

    public Transform playerSpawningTransform_1;
    public Transform CameraTransform_1;

    [Space]

    public Transform playerSpawningTransform_2;
    public Transform CameraTransform_2;

    [Space]

    public Transform BossBattleSpawningTransform_1;
    public Transform BossBattleSpawningTransform_2;

    [Space]

    public GameObject bossBattlePipe;

    //New Variables
    private Vector3 playerPosition;
    private Quaternion playerRotation;

    private Vector3 cameraPosition;
    private Quaternion cameraRotation;

    public QuestItemHandler questItemHandler;
    private Character heroToUnlock;
    private VillainCharacter worldBoss;

    private QuestPrompts questPrompts;
    private BattlePrompts  battlePrompts;

    private void Awake()
    {
        radar = FindFirstObjectByType<_2DRadar>();

        if(CSV_DATA_LOADER.isRecordModeEnabled)
        {
            if(CurrentWorldRecordIndex != PlayerPrefsConfiguration.GetCurrentWorldID())
            {
                LoadRecordScene(true);
            }
        }

        if (GoogleAdsManager.Instance)
            GoogleAdsManager.Instance.ShowGoogleAd(GoogleAdsManager.AdsType.Banner);

        Currentworld = heroesData.data[PlayerPrefsConfiguration.GetCurrentWorldID() - 1].world;
        heroToUnlock = heroesData.data[PlayerPrefsConfiguration.GetCurrentWorldID() - 1];

        worldBoss = villainsData.Data[PlayerPrefsConfiguration.GetCurrentActiveTeamBossID() - 1];
        questPrompts = new QuestPrompts();
        battlePrompts = new BattlePrompts();
        PlayerSpawningManager();
        SpawnPlayerAndItems_();
        questItemHandler.GetReferenceToManagerScript(this);

#if UNITY_EDITOR || UNITY_STANDALONE
        Invoke(nameof(EnableKeyBoardInput), 1);
#endif
        SetHeroObjectInDescriptionScreen();
    }
    private void Update()
    {
        if (CSV_DATA_LOADER.isRecordModeEnabled)
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                LoadRecordScene(true);
            }
            if (Input.GetKeyDown(KeyCode.P))
            {
                LoadRecordScene(false);
            }
        }
    }
   
    private void LoadRecordScene(bool next)
    {
        // Ensure index stays within bounds
        if (CurrentWorldRecordIndex < 0 || CurrentWorldRecordIndex >= sceneNames.Length)
        {
            CurrentWorldRecordIndex = 0;
        }

        // Increment or decrement index safely
        CurrentWorldRecordIndex = next ? Mathf.Min(++CurrentWorldRecordIndex, sceneNames.Length - 1)
                                       : Mathf.Max(--CurrentWorldRecordIndex, 0);

        // Save the current world ID
        PlayerPrefsConfiguration.SetCurrentWorldID(CurrentWorldRecordIndex);

        // Load the scene by name from sceneNames array
        SceneManager.LoadSceneAsync(sceneNames[CurrentWorldRecordIndex-1]);
    }

    private void SetHeroObjectInDescriptionScreen()
    {
        foreach (var btn in questItemHandler.showDescriptionButtons)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(()=>ShowDescription(false));
        }

        questItemHandler.descriptionPopup.SetActive(false);
    }

    private void EnableKeyBoardInput()
    {
        PlayerGameObject.GetComponent<MalbersAnimations.MalbersInput>().enabled = true;
    }

    private void PlayerSpawningManager()
    {
        var currentQuestItemId = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID() - 1;

        if (currentQuestItemId < 0 || PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID() - 1))
        {
            if (Currentworld.use == World_Data.UseCount._1)
            {
                playerPosition = playerSpawningTransform_1.position;
                playerRotation = playerSpawningTransform_1.rotation;
                cameraPosition = CameraTransform_1.position;
            }
            else if (Currentworld.use == World_Data.UseCount._2)
            {
                playerPosition = playerSpawningTransform_2.position;
                playerRotation = playerSpawningTransform_2.rotation;
                cameraPosition = CameraTransform_2.position;
            }

            //  print("********* Player spawned At Initial Point of this world **************");
        }
        else
        {
            if (Currentworld.use == World_Data.UseCount._1)
            {
                playerPosition = playerRespawningTransforms_1[currentQuestItemId].position; // -1 is because array starts
                playerRotation = playerRespawningTransforms_1[currentQuestItemId].rotation; // from 0 and quest is from 1
            }
            else if (Currentworld.use == World_Data.UseCount._2)
            {
                playerPosition = playerRespawningTransforms_2[currentQuestItemId].position;
                playerRotation = playerRespawningTransforms_2[currentQuestItemId].rotation;
            }
            // print("********* Player spawned near quest item ************");
        }
    }
    //    private void GetRewardItems_()
    //    {
    //        int NumberOfScriptableObjects = Random.Range(3, 5);

    //        for (int i = 0; i < Currentworld.Battles.Count; i++)
    //        {
    //            if (Currentworld.Battles[i].isBattleCompleted == false)
    //            {
    //                if (i < NumberOfScriptableObjects)
    //                {
    //                    int randomItemIndex = Random.Range(0, worldData.AllItems.Count);
    //                    var randomItem = worldData.AllItems[randomItemIndex];

    //                    StatEnhancerItem statEnhancer = new StatEnhancerItem();
    //                    Consumable_Item consumable = new Consumable_Item();

    //                    if (randomItem.GetType() == statEnhancer.GetType())
    //                    {
    //                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.StatEnhancer;
    //                        Currentworld.Battles[i].statEnhancerItem = (StatEnhancerItem)randomItem;
    //                        worldData.AllItems.Remove(randomItem);
    //                    }
    //                    else if (randomItem.GetType() == consumable.GetType())
    //                    {
    //                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.consumable;
    //                        Currentworld.Battles[i].consumable_Item = (Consumable_Item)randomItem;
    //                    }
    //                }
    //                else
    //                {
    //                    int CoinsOrGems = Random.Range(1, 3);

    //                    if (CoinsOrGems == 1)
    //                    {
    //                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.Coins;
    //                        int[] coinValues = { 200, 250, 300, 350, 400, 450, 500, 550, 600 };
    //                        Currentworld.Battles[i].coins = coinValues[UnityEngine.Random.Range(0, coinValues.Length)];
    //                    }
    //                    else if (CoinsOrGems == 2)
    //                    {
    //                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.Gems;
    //                        int[] gemsValues = { 30, 40, 50, 60, 70, 80, 90, 100 };
    //                        Currentworld.Battles[i].gems = gemsValues[UnityEngine.Random.Range(0, gemsValues.Length)];
    //                    }
    //                }
    //            }
    //        }

    //        Currentworld.BossBattle.rewardItem = Battle.RewardItem.Hero;
    //        Currentworld.BossBattle.worldHero = Currentworld.HeroToUnlock;

    //#if UNITY_EDITOR
    //        EditorUtility.SetDirty(worldData);

    //#endif

    //    }
    private void SpawnPlayerAndItems_()
    {
        gameCamera.transform.position = cameraPosition;
        gameCamera.transform.rotation = cameraRotation;

        PlayerGameObject = Instantiate(PlayerPrefab, playerPosition, playerRotation);
        var target = PlayerGameObject.GetComponentInChildren<MeshFilter>().gameObject;
        gameCamera.GetComponent<CameraFollow>().target = target.transform;

        if (!PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID() - 1))
        {
            if (Currentworld.use == World_Data.UseCount._1)
            {
                SpawnItems(spawnPoints_1, BossBattleSpawningTransform_1);
            }
            else if (Currentworld.use == World_Data.UseCount._2)
            {
                SpawnItems(spawnPoints_2, BossBattleSpawningTransform_2);
            }
        }
    }
    private void SpawnItems(List<Transform> spawnPoints, Transform BossBattleSpawningTransform)
    {
        LoadBattleScene questItem;
        int questItemID = 1;

        for (int i = 0; i < Currentworld.Battles.Count + 1; i++) // +1 for boss battle
        {
            if (i != Currentworld.Battles.Count)
            {
                questItem = null;
                if (Currentworld.Battles[i].rewardItem == Battle.RewardItem.StatEnhancer || Currentworld.Battles[i].rewardItem == Battle.RewardItem.consumable)
                {
                    questItem = Instantiate(QuestionMarkCollectable, spawnPoints[i].position, spawnPoints[i].rotation).GetComponent<LoadBattleScene>();
                }
                else if (Currentworld.Battles[i].rewardItem == Battle.RewardItem.Coins)
                {

                    questItem = Instantiate(CoinsChestCollectable, spawnPoints[i].position, spawnPoints[i].rotation).GetComponent<LoadBattleScene>();
                }
                else if (Currentworld.Battles[i].rewardItem == Battle.RewardItem.Gems)
                {

                    questItem = Instantiate(GemsChestCollectable, spawnPoints[i].position, spawnPoints[i].rotation).GetComponent<LoadBattleScene>();
                }
                if (questItem)
                {
                    questItem.questItemID = questItemID++;
                    questItem.rewardType = Currentworld.Battles[i].rewardItem;
                    questItemHandler.questItems.Add(questItem);
                }
            }
            else
            {
                var BossBattle = Instantiate(bossBattlePipe, BossBattleSpawningTransform.position, BossBattleSpawningTransform.rotation);
                var heroSpawningTransforms = BossBattle.GetComponentsInChildren<ReferenceHolder>();

                questItem = BossBattle.GetComponent<LoadBattleScene>();

                foreach (ReferenceHolder r in heroSpawningTransforms)
                {
                    var parent = r.transform.parent;
                    var hero = Instantiate(heroesData.data[PlayerPrefsConfiguration.GetCurrentWorldID() - 1].charaterPrefab, r.gameObject.transform.position, r.transform.rotation, parent);
                    questItem.heroTransfroms.Add(hero.transform);
                }

                questItem.questItemID = questItemID;
                questItemHandler.questItems.Add(questItem);
                questItem.rewardType = Battle.RewardItem.Hero;
                questItem.isBossBattleItem = true;
            }
            questItem.questItemHandler = questItemHandler;
            questItem.treasureChestSpawner = this;
        }

    }

    //private GameObject spawnPoints;
    //private void Start()
    //{
    //    if (Currentworld.WorldUse == 1)
    //    {
    //        var PlayerSpawnPoints = spawnPoints_1[0].transform.parent.gameObject;
    //        spawnPoints = Instantiate(PlayerSpawnPoints);
    //    }
    //    else if(Currentworld.WorldUse == 2)
    //    {
    //        var PlayerSpawnPoints = spawnPoints_2[0].transform.parent.gameObject;
    //        spawnPoints = Instantiate(PlayerSpawnPoints);
    //    }

    //    spawnPoints.name = "PlayerRespawnPoints_" + Currentworld.WorldUse;

    //    var childCount = spawnPoints.transform.childCount;

    //    for (int i = childCount - 3; i < childCount; i++)
    //    {
    //        Destroy(spawnPoints.transform.GetChild(i).gameObject);
    //    }
    //}
    //private void Update()
    //{
    //    SetSpawnPoints();
    //}

    //private void SetSpawnPoints()
    //{
    //    if (UnityEngine.Input.anyKey)
    //    {
    //        for (int i = 0; i < spawnPoints_1.Count; i++)
    //        {
    //            if (UnityEngine.Input.inputString == (i + 1).ToString()) 
    //            {
    //                var child = spawnPoints.transform.GetChild(i);
    //                child.transform.position = PlayerGameObject.transform.position;
    //                child.transform.rotation = PlayerGameObject.transform.rotation;
    //            }
    //        }
    //    }
    //}


    public void ShowDescription(bool isFirstTimePopup)
    {
        ScreenFlowManager.SetScreen(questItemHandler.descriptionScreenFlow);

        questItemHandler.continueButtonText.text = "CONTINUE!";

        questItemHandler.imageComponent.sprite = heroToUnlock.icon;
        questItemHandler.WorldTitleText.text = Currentworld.worldTitle;
        questItemHandler.WorldDescriptionText.text = Currentworld.worldDescription + Currentworld.worldStory;

        questItemHandler.continueButton.onClick.RemoveAllListeners();
        if (isFirstTimePopup)
        {
            questItemHandler.continueButton.onClick.AddListener(delegate { FirstTimePopup(); });
        }
        else
        {
            questItemHandler.continueButton.onClick.AddListener(delegate { ContinueFromDescription(); });
        }
        questItemHandler.DescriptionPanel_ScrollRect.verticalNormalizedPosition = 1f;

        questItemHandler.descriptionPopup.SetActive(true);

        SetChildrenAlpha(questItemHandler.descriptionPopupEffectParent, 0f);
        StartCoroutine(FadeIn(questItemHandler.descriptionPopupEffectParent, fadeDuration));

        iTween.Stop(questItemHandler.continueButton.gameObject);
        iTween.ScaleTo(questItemHandler.continueButton.gameObject, iTween.Hash(
   "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
   "time", 0.5f,
   "easeType", iTween.EaseType.easeInOutSine,
   "loopType", iTween.LoopType.pingPong
));

    }
    private void ContinueFromDescription()
    {
        questItemHandler.descriptionPopup.SetActive(false);
    }
    private void FirstTimePopup()
    {
        questItemHandler.descriptionPopup.SetActive(false);
        radar.HighlightRadar();
    }

    public void ShowBossDescription(Action action)
    {
        var questPopupData = battlePrompts.GetRandomBossPrompt(worldBoss.villainName);
        questItemHandler.continueButtonText.text = questPopupData[2];
        questItemHandler.continueButton.onClick.RemoveAllListeners();
        questItemHandler.continueButton.onClick.AddListener(delegate { action.Invoke(); });
        questItemHandler.DescriptionPanel_ScrollRect.verticalNormalizedPosition = 1f;

        SetupPopup(questPopupData[0], questPopupData[1], worldBoss.icon);
    }
    public void ShowQuestDescription(Action action)
    {
        var questPopupData = questPrompts.GetPrompt();
        questItemHandler.continueButtonText.text = questPopupData[2];
        questItemHandler.continueButton.onClick.RemoveAllListeners();
        questItemHandler.continueButton.onClick.AddListener(delegate { action.Invoke(); });
        questItemHandler.DescriptionPanel_ScrollRect.verticalNormalizedPosition = 1f; 

        SetupPopup(questPopupData[0], questPopupData[1], questItemHandler.questSprite);
    }


    public float fadeDuration = 0.2f;    // Duration for fade-in animation
    public float typeSpeed = 0.02f;      // Speed for typewriter effect
    public float totalDurationsTypeText = 1f;

    // Function to set up the popup data, reset elements, and start animations
    public void SetupPopup(string heading, string description, Sprite image)
    {

        ScreenFlowManager.SetScreen(questItemHandler.descriptionScreenFlow);

        // Set the popup content
        questItemHandler.WorldTitleText.text = heading;
      //  questItemHandler.WorldTitleText.gameObject.transform.localScale = Vector3.zero;

        questItemHandler.WorldDescriptionText.text = "";  // Clear text for typewriter effect
        questItemHandler.imageComponent.sprite = image;
      //  questItemHandler.imagePopup.gameObject.transform.localScale = Vector3.zero;

        // Reset the UI elements
        SetChildrenAlpha(questItemHandler.descriptionPopupEffectParent, 0f);
        questItemHandler.descriptionPopup.SetActive(true);
        questItemHandler.descriptionPopupEffectParent.SetActive(true);

        iTween.Stop(questItemHandler.continueButton.gameObject);
        questItemHandler.continueButton.gameObject.transform.localScale = Vector3.zero;

        // Start the display animation sequence
        StartCoroutine(DisplayPopupSequence(description));
    }

    private IEnumerator DisplayPopupSequence(string fullDescription)
    {
        // Step 1: Fade in effect parent
        yield return StartCoroutine(FadeIn(questItemHandler.descriptionPopupEffectParent, fadeDuration));

        // Step 2: Show title and image with scale-up effect
     //   yield return StartCoroutine(ScaleUp(questItemHandler.WorldTitleText.gameObject, fadeDuration));
     //   yield return StartCoroutine(ScaleUp(questItemHandler.imagePopup.gameObject, fadeDuration));

        // Step 3: Typewriter effect for description text
        yield return StartCoroutine(TypewriterEffect(questItemHandler.WorldDescriptionText, fullDescription, totalDurationsTypeText));

        // Step 4: Enable continue button with a pop-in effect
        yield return StartCoroutine(ScaleUp(questItemHandler.continueButton.gameObject, fadeDuration));

        iTween.ScaleTo(questItemHandler.continueButton.gameObject, iTween.Hash(
     "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
     "time", 0.5f,
     "easeType", iTween.EaseType.easeInOutSine,
     "loopType", iTween.LoopType.pingPong
 ));
    }

    private void SetChildrenAlpha(GameObject parent, float alpha)
    {
        foreach (CanvasRenderer renderer in parent.GetComponentsInChildren<CanvasRenderer>())
        {
            renderer.SetAlpha(alpha);
        }
    }

    private IEnumerator FadeIn(GameObject target, float duration)
    {
        float elapsed = 0f;
        CanvasRenderer[] renderers = target.GetComponentsInChildren<CanvasRenderer>();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            foreach (var renderer in renderers)
            {
                renderer.SetAlpha(alpha);
            }
            yield return null;
        }
    }

    private IEnumerator ScaleUp(GameObject target, float duration)
    {
        Vector3 initialScale = Vector3.zero;
        Vector3 finalScale = Vector3.one;
        float elapsed = 0f;

        target.transform.localScale = initialScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.transform.localScale = Vector3.Lerp(initialScale, finalScale, elapsed / duration);
            yield return null;
        }
        target.transform.localScale = finalScale;
    }

    //private IEnumerator TypewriterEffect(TextMeshProUGUI targetText, string fullText)
    //{
    //    targetText.text = ""; // Clear text to start typing
    //    foreach (char letter in fullText.ToCharArray())
    //    {
    //        targetText.text += letter;
    //        yield return new WaitForSeconds(typeSpeed);
    //    }
    //}

    private IEnumerator TypewriterEffect(TextMeshProUGUI targetText, string fullText, float totalDuration)
    {
        targetText.text = ""; // Clear text to start typing

        int totalCharacters = fullText.Length;
        float typeSpeed = totalDuration / totalCharacters; // Calculate delay per character based on total duration

        foreach (char letter in fullText.ToCharArray())
        {
            targetText.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    public class BattlePrompts
    {
        private string[,] bossPrompts = new string[,]
{
    { "A Call to Arms", "The hero awaits, but (Villain Name) stands in your way. Summon your courage and prepare for battle", "Charge into Battle" },
    { "An Oath of Valor", "To rescue this captive hero, you must face the wrath of (Villain Name). Are you prepared to honor your destiny", "Engage in Combat" },
    { "The Heroes Trial", "A friend is held captive, but (Villain Name) guards the way. Prove your strength and liberate the hero", "Face the Foe" },
    { "A Warriors Challenge", "(Villain Name) is the gatekeeper to this hero's freedom. Only the brave dare to fight. Will you answer the call", "Accept the Challenge" },
    { "A Test of Might", "To save the hero, you must overcome the power of (Villain Name). Only victory will unlock their chains", "Begin Battle" }
};

        // Method to get a prompt by index with a specific villain name
        public string[] GetBossPrompt(int index, string villainName)
        {
            if (index >= 0 && index < bossPrompts.GetLength(0))
            {
                return new string[]
                {
                bossPrompts[index, 0], // Title
                bossPrompts[index, 1].Replace("(Villain Name)", villainName), // Description with villain name replaced
                bossPrompts[index, 2]  // Button text
                };
            }
            return null;
        }

        // Method to get a random prompt with a specific villain name
        public string[] GetRandomBossPrompt(string villainName)
        {
            System.Random random = new System.Random();
            int index = random.Next(0, bossPrompts.GetLength(0));
            return GetBossPrompt(index, villainName);
        }
    }


    private class QuestPrompts
    {
        private string[,] questPrompts = new string[,]
{
    { "Fight for the Prize", "An item lies just beyond your grasp. Defeat your foes to claim it", "Engage in Battle" },
    { "A Test for Treasure", "To unlock this item, you must first prove your strength. Will you take up the challenge", "Enter the Battle" },
    { "The Path is Guarded", "An item of value awaits, but enemies stand in your way. Overcome them to claim your reward", "Start Battle" },
    { "Earn Your Reward", "Only by vanquishing your foes can you unlock this item. Show them your power", "Fight for the Item" },
    { "Battle for the Bounty", "The item is within reach, but your foes wont make it easy. Defeat them to secure it", "Prepare for Combat" }
};


        public string[] GetPrompt()
        {
            System.Random random = new System.Random();
            int index = random.Next(0, questPrompts.GetLength(0)); // Get the number of rows

            if (index >= 0 && index < questPrompts.GetLength(0))
            {
                return new string[]
                {
            questPrompts[index, 0], // Title
            questPrompts[index, 1], // Description
            questPrompts[index, 2]  // Button text
                };
            }
            return null;
        }

    }
}