using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private LoadCsvData loadCsvData;

    public LoadCsvData LoadCsvData { get => loadCsvData; set => loadCsvData = value; }

    public void LoadData()
    {
        LoadCsvData.InitCSVData();
    }

    public void resetPrefs()
    {
        PlayerPrefs.DeleteAll();
        LoadCsvData.ResetHeroesData();
    }
}
