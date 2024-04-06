using UnityEngine;
using Ares.Examples;

public class CSV_DATA_LOADER : MonoBehaviour
{
    [SerializeField] private LoadCsvData LoadCsvData;

    

    public void LoadData()
    {
        LoadCsvData.InitCSVData();
    } 
}
