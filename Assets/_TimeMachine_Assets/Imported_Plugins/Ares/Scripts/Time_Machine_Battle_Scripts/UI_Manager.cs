using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
public class UI_Manager : MonoBehaviour
{
    [SerializeField] private Ares.Examples.BattleManager2D battleManager2D;
    [SerializeField] private Button mapButtonWon;
    [SerializeField] private Button mapButtonLoose;

    [Header("Battle Lose UI")]
    [SerializeField] private GameObject battleLoseUI;
    [SerializeField] private Button replayButtonBattleLoseUI;
    [SerializeField] private Button mainMenuButtonBattleLoseUI;

    [Header("Battle Won UI")]
    [SerializeField] private GameObject battleWonUI;
    [SerializeField] private Button continueButtonBattleWonUI;
    [SerializeField] private TextMeshProUGUI questItemNumberText;
 
    public static UI_Manager Instance;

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
        mapButtonLoose.onClick.RemoveAllListeners();
        mapButtonWon.onClick.RemoveAllListeners();

        replayButtonBattleLoseUI.onClick.RemoveAllListeners();
        mainMenuButtonBattleLoseUI.onClick.RemoveAllListeners();

        continueButtonBattleWonUI.onClick.RemoveAllListeners();
     
        mapButtonWon.onClick.AddListener(()=> {
            
            if(PlayerPrefsConfiguration.isBossBattleEnabled())
            {
                PlayerPrefsConfiguration.NewMapUnlockStatus(true);
            }
            PlayerPrefsConfiguration.SetBattleWonStatus(true);

            ContinueToMap();
            RemoveButtonListeners();

        });

        mapButtonLoose.onClick.AddListener(() => {
            PlayerPrefsConfiguration.SetBattleWonStatus(false);
            ContinueToMap();
            RemoveButtonListeners();


        });

        replayButtonBattleLoseUI.onClick.AddListener(() => {
             ReplayBattle();
            RemoveButtonListeners();

        });

        mainMenuButtonBattleLoseUI.onClick.AddListener(() => {
            SwitchToMainMenu();
            RemoveButtonListeners();

        });

        continueButtonBattleWonUI.onClick.AddListener(() => {
            ContinueToMap();
            RemoveButtonListeners();

        });            

        battleWonUI.SetActive(false);
        battleLoseUI.SetActive(false);
    }

    public void InvokeBattleWonUI()
    {
        questItemNumberText.text = PlayerPrefsConfiguration.GetCurrentBattleQuestItemID().ToString();
        battleWonUI.SetActive(true);
    }

    public void InvokeBattleLoseUI()
    {
        battleLoseUI.SetActive(true);
    }

    private void ContinueToMap()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Distinct_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack();

        //PlayerPrefsConfiguration.SetBattleWonStatus(true);
        PlayerPrefsConfiguration.SetIsTransitionFromMap(true);
        SceneLoader.Instance.LoadScene(PlayerPrefsConfiguration.GetCurrentWorldName(), 2.0f);  
    }


    private void SwitchToMainMenu()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.BUTTON_Distinct_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack();
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE, 2.0f);
    }

    private void ReplayBattle()
    {
        //AudioManager.Instance.PlaySfx(AudioClipId.SCRAPE_Metal_on_Metal_Cling_Short_mono_OneShot, 0f);
        battleManager2D.battle.CleanUpBattleOnGoingBack(); 
        SceneLoader.Instance.LoadScene(Strings.BATTLE_SCENE, 2.0f);
    }

    private void RemoveButtonListeners()
    {
        mapButtonLoose.onClick.RemoveAllListeners();
        mapButtonWon.onClick.RemoveAllListeners();

        replayButtonBattleLoseUI.onClick.RemoveAllListeners();
        mainMenuButtonBattleLoseUI.onClick.RemoveAllListeners();

        continueButtonBattleWonUI.onClick.RemoveAllListeners();    
    }
}
