using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private LoadCsvData loadCsvData;
    [SerializeField] private TMPro.TextMeshProUGUI debugText;
    public GameObject loadingScreen;

    public LoadCsvData LoadCsvData { get => loadCsvData; set => loadCsvData = value; }
    public static bool unlockAll;

    public void LoadData()
    {
        unlockAll = false;

        loadingScreen.SetActive(true);
        LoadCsvData.InitCSVData(debugText);
        loadingScreen.SetActive(false);
        debugText.text = "Data Loaded"; 
    }

    public void UnlockAll()
    {
        unlockAll = true;
        debugText.text = "Worlds Unlocked\nHeroes Unlocked";
    }
    public void resetPrefs()
    {
        unlockAll = false; 
        PlayerPrefs.DeleteAll();
        LoadCsvData.ResetHeroesData();

        debugText.text = "Game Reset Successfully"; 
    }
}
