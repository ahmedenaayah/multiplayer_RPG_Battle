using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private LoadCsvData loadCsvData;
    [SerializeField] private TMPro.TextMeshProUGUI debugText;
    public GameObject loadingScreen;

    public LoadCsvData LoadCsvData { get => loadCsvData; set => loadCsvData = value; }
    public static bool unlockAllItems;
    public static bool accomplishAllWorlds;
    public static bool enableBattleButtons;

    private void Awake()
    {
        enableBattleButtons = false;
        debugText.text = "Battles Buttons Disabled";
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
