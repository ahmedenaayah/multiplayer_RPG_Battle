using Ares.Examples;
  
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq; 
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class TreasureChestSpawner : MonoBehaviour
{
    public World worldData;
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
    private void Awake()
    {
        //Currentworld = worldData.worlds[PlayerPrefsConfiguration.GetCurrentWorldID() - 1];

        //ADDING THE CONDITION FOR TEMPORARY PURPOSE, LATER REMOVE THE CONDITION AND UNCOMMENT THE ABOVE LINE

        if(PlayerPrefsConfiguration.HasNewMapUnlocked())
        {
            Currentworld = worldData.worlds[PlayerPrefsConfiguration.GetCurrentWorldID() - 2];
        }
        else
        {
            Currentworld = worldData.worlds[PlayerPrefsConfiguration.GetCurrentWorldID() - 1];
        }


        PlayerSpawningManager();
        SpawnPlayerAndItems_();
        questItemHandler.GetReferenceToManagerScript(this);
    }
    private void PlayerSpawningManager()
    {
        var currentQuestItemId = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID() - 1;

        if (currentQuestItemId < 0 || PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID()))
        {
            if (Currentworld.WorldUse == 1)
            {
                playerPosition = playerSpawningTransform_1.position;
                playerRotation = playerSpawningTransform_1.rotation;
                cameraPosition = CameraTransform_1.position;
            }
            else if (Currentworld.WorldUse == 2)
            {
                playerPosition = playerSpawningTransform_2.position;
                playerRotation = playerSpawningTransform_2.rotation;
                cameraPosition = CameraTransform_2.position;
            }

            print("********* Player spawned At Initial Point of this world **************");
        }
        else
        {
            if (Currentworld.WorldUse == 1)
            {
                UnityEngine.Debug.Log(currentQuestItemId);
                playerPosition = playerRespawningTransforms_1[currentQuestItemId].position; // -1 is because array starts
                playerRotation = playerRespawningTransforms_1[currentQuestItemId].rotation; // from 0 and quest is from 1
            }
            else if (Currentworld.WorldUse == 2)
            {
                playerPosition = playerRespawningTransforms_2[currentQuestItemId].position;
                playerRotation = playerRespawningTransforms_2[currentQuestItemId].rotation;
            }
            print("********* Player spawned near quest item ************");
        }
    }
    private void GetRewardItems_()
    {
        int NumberOfScriptableObjects = Random.Range(3, 5);

        for (int i = 0; i < Currentworld.Battles.Count; i++)
        {
            if (Currentworld.Battles[i].isBattleCompleted == false)
            {
                if (i < NumberOfScriptableObjects)
                {
                    int randomItemIndex = Random.Range(0, worldData.AllItems.Count);
                    var randomItem = worldData.AllItems[randomItemIndex];

                    StatEnhancerItem statEnhancer = new StatEnhancerItem();
                    Consumable_Item consumable = new Consumable_Item();

                    if (randomItem.GetType() == statEnhancer.GetType())
                    {
                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.StatEnhancer;
                        Currentworld.Battles[i].statEnhancerItem = (StatEnhancerItem)randomItem;
                        worldData.AllItems.Remove(randomItem);
                    }
                    else if (randomItem.GetType() == consumable.GetType())
                    {
                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.consumable;
                        Currentworld.Battles[i].consumable_Item = (Consumable_Item)randomItem;
                    }
                }
                else
                {
                    int CoinsOrGems = Random.Range(1, 3);

                    if (CoinsOrGems == 1)
                    {
                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.Coins;
                        int[] coinValues = { 200, 250, 300, 350, 400, 450, 500, 550, 600 };
                        Currentworld.Battles[i].coins = coinValues[UnityEngine.Random.Range(0, coinValues.Length)];
                    }
                    else if (CoinsOrGems == 2)
                    {
                        Currentworld.Battles[i].rewardItem = Battle.RewardItem.Gems;
                        int[] gemsValues = { 30, 40, 50, 60, 70, 80, 90, 100 };
                        Currentworld.Battles[i].gems = gemsValues[UnityEngine.Random.Range(0, gemsValues.Length)];
                    }
                }
            }
        }

        Currentworld.BossBattle.rewardItem = Battle.RewardItem.Hero;
        Currentworld.BossBattle.worldHero = Currentworld.HeroToUnlock;

#if UNITY_EDITOR
        EditorUtility.SetDirty(worldData);

#endif

    }
    private void SpawnPlayerAndItems_()
    {
        gameCamera.transform.position = cameraPosition;
        gameCamera.transform.rotation = cameraRotation;

        PlayerGameObject = Instantiate(PlayerPrefab, playerPosition, playerRotation);
        var target = PlayerGameObject.GetComponentInChildren<MeshFilter>().gameObject;
        gameCamera.GetComponent<CameraFollow>().target = target.transform;

        if (Currentworld.WorldUse == 1)
        {
            SpawnItems(spawnPoints_1, BossBattleSpawningTransform_1);
        }
        else if(Currentworld.WorldUse == 2)
        {
            SpawnItems(spawnPoints_2, BossBattleSpawningTransform_2);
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
                foreach (ReferenceHolder r in heroSpawningTransforms)
                {
                    var parent = r.transform.parent;
                    var hero = Instantiate(Currentworld.HeroToUnlock, r.gameObject.transform.position, r.transform.rotation, parent);
                }

                questItem = BossBattle.GetComponent<LoadBattleScene>();
                questItem.questItemID = questItemID;
                questItemHandler.questItems.Add(questItem);
                questItem.rewardType = Currentworld.BossBattle.rewardItem;
                questItem.isBossBattleItem = true;
            }
            questItem.questItemHandler = questItemHandler;
        }


        if (Currentworld.Battles != null)
        {
            for (int i = 0; i < Currentworld.Battles.Count; i++)
            {
                
            }
        }
    }

    private void Update()
    {
        if (UnityEngine.Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            PlayerPrefsConfiguration.SetPlayerPosition(PlayerGameObject.transform.position);
            PlayerPrefsConfiguration.SetCameraPosition(gameCamera.transform.position);
            print(gameCamera.transform.position);
        }

        if(UnityEngine.Input.GetKeyDown(KeyCode.Space))
        {
            PlayerGameObject.transform.position = PlayerPrefsConfiguration.GetPlayerPosition();
            gameCamera.transform.position = PlayerPrefsConfiguration.GetCameraPosition();
            print(gameCamera.transform.position);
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
}