using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_InputField inputField;

    [SerializeField] private LoadCsvData loadCsvData;
    [SerializeField] private TMPro.TextMeshProUGUI debugText;
    public GameObject loadingScreen;

    public LoadCsvData LoadCsvData { get => loadCsvData; set => loadCsvData = value; }
    public static bool unlockAllItems;
    public static bool unlockAllHeroes;
    public static bool accomplishAllWorlds;
    public static bool enableBattleButtons;
    public static bool canAccomplishNumberOfWorlds;
    public static int accomplishNumberOfWorlds;
    private void Awake()
    {
        canAccomplishNumberOfWorlds = false;
        accomplishNumberOfWorlds = 0;
        enableBattleButtons = false;
        debugText.text = "Battles Buttons Disabled";
        inputField.onEndEdit.AddListener(OnAccomplishWorldNumbers);

    } 
   
    public void OnAccomplishWorldNumbers(string num)
    {
        canAccomplishNumberOfWorlds = true;
        accomplishNumberOfWorlds = int.Parse(num);

        debugText.text = accomplishNumberOfWorlds+ " Worlds Accomplished";

    }

    public void LoadData()
    {
        unlockAllItems = false;
        accomplishAllWorlds = false;

        loadingScreen.SetActive(true);
        LoadCsvData.InitCSVData(debugText);
        loadingScreen.SetActive(false);
        debugText.text = "Data Loaded"; 
    }
    public void BattleHiddenButtons(bool status)
    {
        enableBattleButtons = status;
        debugText.text = "Battles Buttons Enabled";
    }
    public void UnlockAllItems()
    {
        unlockAllItems = true;
        debugText.text = "All Items Unlocked";
    }
    public void UnlockAllHeroes()
    {
        unlockAllHeroes = true;
        debugText.text = "All Heroes Unlocked";
    }
    public void AccomplishAllWorlds()
    {
        accomplishAllWorlds = true;
        debugText.text = "All Worlds Accomplished";
    }
    public void resetPrefs()
    {
        unlockAllItems = false;
        accomplishAllWorlds = false;
        
        PlayerPrefs.DeleteAll();
        LoadCsvData.ResetHeroesData();

        debugText.text = "Game Reset Successfully"; 
    }
}
