
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadBattleScene : MonoBehaviour
{
    public Battle.RewardItem rewardType;
    [HideInInspector] public QuestItemHandler questItemHandler;
    private GameObject player;

    public int questItemID;

    public bool questItemUnlock = false;

    public GameObject lockUI;
    public GameObject unLockUI;

    public bool isBossBattleItem;

    private bool mapAccomplished;

    public TreasureChestSpawner treasureChestSpawner;

    public List<Transform> heroTransfroms = new List<Transform>();

    private void Update()
    {
        foreach(var hero in  heroTransfroms)
        {
            hero.LookAt(player.transform);
        }
    }

    private void Start()
    {
        player = Camera.main.GetComponent<CameraFollow>().target.gameObject.transform.parent.gameObject;

        questItemUnlock = PlayerPrefsConfiguration.HasCurrentWorldQuestItemAccomplished(questItemID);

        mapAccomplished = PlayerPrefsConfiguration.HasWorldAccomplished(PlayerPrefsConfiguration.GetCurrentWorldID()-1);

        if (questItemUnlock || mapAccomplished)
        {
            UnlockQuestItem();
        }
        else
        {
            LockQuestItem();
        }
    }

    public void UnlockQuestItem()
    {
        // green check mark icon in radar , tesure unlock 

        var slider = questItemHandler.GetSlider(questItemHandler.questItems.Count);
        var value = (float) 1 / questItemHandler.questItems.Count;

       // print("dddddddddd    " + value);

        slider.value += value;

        lockUI.SetActive(false);
        unLockUI.SetActive(true);

        gameObject.tag = "UnlockItem";

        //Debug.Log("Item no. " + questItemID + " is unlocked");

    }

    public void LockQuestItem()
    {
        // yellow icon in radar , tesure lock
        lockUI.SetActive(true);
        unLockUI.SetActive(false);

    }
    private void OnTriggerEnter(Collider target)  // for regular battles
    {
        if (target.tag == "Animal" && questItemUnlock == false)
        {

           // Debug.Log("*************** Player triggered battle no. " + questItemID + " *******************");

            if (isBossBattleItem)
            {
                if (HasAllQuestItemCleared())
                {
                    PlayerPrefsConfiguration.SetBossBattleEnabled(true);
                }
                else
                {
                    questItemHandler.StopPlayerControls();

                    // Array of text variants
                    string[] textVariants = new string[]
                    {
                    "Prepare for the Boss Battle!\nFirst, clear all quest items.\nEnhance your hero's stats and expand your inventory by defeating the formidable boss!",
                    "Boss Battle awaits!\nBegin by clearing all quest items.\nImprove your hero's stats and inventory by conquering the powerful boss!",
                    "The Boss Battle is here!\nTo participate, start by clearing all quest items.\nStrengthen your hero and collect more items by facing the mighty boss!",
                    "Boss Battle time!\nClear all quest items first.\nBoost your hero's stats and gather items by challenging the formidable boss!",
                    };
                    // Randomly select one variant from the array
                    int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

                    // Display the randomly selected text variant
                   questItemHandler.helpText.text = textVariants[randomVariantIndex];

                    questItemHandler.OpenHelpPopUp();
                    return;
                }
            }
            else
            {
                PlayerPrefsConfiguration.SetBossBattleEnabled(false);
            }
            PlayerPrefsConfiguration.SetCurrentWorldName(SceneManager.GetActiveScene().name);
            PlayerPrefsConfiguration.SetCurrentBattleQuestItemID(questItemID);
            //SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE, 2.0f);
            if(PlayerPrefsConfiguration.GetCurrentWorldID() == 1 || PlayerPrefsConfiguration.GetCurrentWorldID() == 2)
            {
                if (isBossBattleItem)
                {
                    treasureChestSpawner.ShowBossDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE_TUTORIAL_1));
                }
                else
                {
                    treasureChestSpawner.ShowQuestDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE_TUTORIAL_1));
                }
            }
            else if (PlayerPrefsConfiguration.GetCurrentWorldID() == 3)
            {
                if (isBossBattleItem)
                {
                    treasureChestSpawner.ShowBossDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE_TUTORIAL_2));
                }
                else
                {
                    treasureChestSpawner.ShowQuestDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE_TUTORIAL_2));
                }
            }
            else
            {
                if (isBossBattleItem)
                {
                    treasureChestSpawner.ShowBossDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE));
                }
                else
                {
                    treasureChestSpawner.ShowQuestDescription(() => SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE));
                }
            }
        }
        else if (target.tag == "Animal" && questItemUnlock == true)
        {
            questItemHandler.StopPlayerControls();
            string[] textVariants = new string[]
            {
            "This quest item is cleared.\nHurry up and move to the next quest item.\nCheck out the map for its location.\nThe boss is waiting!",
            "Great job, you've cleared this quest item!\nNow, head to the next one on the map.\nThe boss eagerly awaits your arrival!",
            "Quest item cleared!\nQuickly proceed to the next location on the map.\nThe boss is prepared for your challenge!",
            "You've completed this quest item!\nRush to the next one indicated on the map.\nThe formidable boss is ready for your encounter!",
            };

            // Randomly select one variant from the array
            int randomVariantIndex = UnityEngine.Random.Range(0, textVariants.Length);

            // Display the randomly selected text variant
            questItemHandler.helpText.text = textVariants[randomVariantIndex];

            questItemHandler.OpenHelpPopUp();

        }
    }

    private bool HasAllQuestItemCleared()
    {
        var questItemCount = questItemHandler.questItems.Count;
        var itemClearedCount = 0;
        for (int i=0;i<questItemCount;i++)
        {
            if (questItemHandler.questItems[i].isBossBattleItem == false)
            {
              var questItemCleared = PlayerPrefsConfiguration.HasCurrentWorldQuestItemAccomplished(questItemHandler.questItems[i].questItemID);
                if(questItemCleared)
                {
                    itemClearedCount++;
                } 
            }
        }
        if(itemClearedCount==questItemCount-1)
        {
            return true;
        }
        return false;
    }

   
 
}
