using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private LoadCsvData loadCsvData;
    [SerializeField] private TMPro.TextMeshProUGUI debugText;
    public GameObject loadingScreen;

    public LoadCsvData LoadCsvData { get => loadCsvData; set => loadCsvData = value; }

    public void LoadData()
    {
        loadingScreen.SetActive(true);
        LoadCsvData.InitCSVData(debugText);
        loadingScreen.SetActive(false);
        debugText.text = "Data Loaded";
    }

    public void resetPrefs()
    {
        PlayerPrefs.DeleteAll();
        LoadCsvData.ResetHeroesData();

        debugText.text = "Game Reset Successfully";

    }
}
