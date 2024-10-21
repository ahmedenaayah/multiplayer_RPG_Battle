using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class GoogleSheetFetcher : MonoBehaviour
{
    private List<TabInfo> tabInfos = new List<TabInfo>
    {
        new TabInfo("Hero", "https://docs.google.com/spreadsheets/d/e/2PACX-1vRYxMBvg4Ba9zWSoy5IMxIQjvcnmkbGzudzziQ2F8GHjMhksqFb994z-8arxUh2QNbU8guu2j6cW6uH/pub?output=csv"), // Replace with actual tab URLs
        new TabInfo("HeroAbilityAction", "https://docs.google.com/spreadsheets/d/e/2PACX-1vQQ23zBWrYnR88GG3zpe2-mwZzNegS9V6jZc9pSEc6StgQlWX9JEbVjtCQKocPW5TEDbF7kvPydVWbl/pub?output=csv"),
       new TabInfo("Villain", "https://docs.google.com/spreadsheets/d/e/2PACX-1vTWU1_YtcOAuiUkRR6BFaTy5ad9YkKmt4Od4n3fxTbKrec_xGRXHoJrCym5OFh94_-lDwIEs3a2wIDA/pub?gid=691469833&single=true&output=csv"),
        new TabInfo("VillainAbilityAction", "https://docs.google.com/spreadsheets/d/e/2PACX-1vR23wgx3UuY8BBHbrSPnl5J-ZYUCNq_5tVSnU3QZeiahXcHRTm13bf3nSEAGbwUahsBymJKXSgcN-wT/pub?gid=846004222&single=true&output=csv"),
        new TabInfo("ConsumableItem", "https://docs.google.com/spreadsheets/d/e/2PACX-1vSwp7Hn_RYrT18QOfW9w7zBdchLowuhZKdjTIoUQR7M5h-4cqYXaf7ZOj5tLoWC5x-CXrEYqAHWEx2C/pub?gid=1025879894&single=true&output=csv"),
        new TabInfo("Consumable_Item_Abililty_Actions", "https://docs.google.com/spreadsheets/d/e/2PACX-1vRtxSgNjcbrnT8Is4albF2oCqiUphYnc75yY7QYBVMu3w9bnYbzvbSh-x0nWWAjNeAuIEFJ-wh65MOc/pub?gid=63285862&single=true&output=csv"),
        new TabInfo("StatEnhancerItems", "https://docs.google.com/spreadsheets/d/e/2PACX-1vTAk7pO8vBmXV04QfC9QGlDMNUKWuxNM1fAQX_7ciQkDGwTc-wWd56C-EmbGUia1Vysx7FWhqaviYNG/pub?gid=1066015394&single=true&output=csv"),
    };
    private string saveDirectory;
    public GameObject loadingScreen;
    public TMPro.TextMeshProUGUI debugText;
    void Start()
    {
        // Specify the path where you want to save the new CSV files
        saveDirectory = Path.Combine(Application.dataPath, "_TimeMachine_Assets", "CSVs");

        loadingScreen.SetActive(false);
    }
    public void GoBack()
    {
        loadingScreen.SetActive(true);
        SceneManager.LoadScene(1);
    }
    public void FetchDataFromOnline()
    {
        StartCoroutine(DownloadAllTabs());
    }

    private IEnumerator DownloadAllTabs()
    {
        loadingScreen.SetActive(true);
        debugText.text = "Fetching Data..";
        foreach (TabInfo tabInfo in tabInfos)
        {
            yield return StartCoroutine(DownloadCSV(tabInfo.Url, tabInfo.Name));
        }
        loadingScreen.SetActive(false);
    }

    private IEnumerator DownloadCSV(string url, string tabName)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error fetching CSV for {tabName}: {webRequest.error}");
                debugText.text = $"Error fetching CSV for {tabName}: {webRequest.error}";
            }
            else
            {
                string csvData = webRequest.downloadHandler.text;
                SaveCSV(csvData, tabName);
            }
        }
    }

    private void SaveCSV(string csvData, string tabName)
    {
        // Create the directory if it doesn't exist
        if (!Directory.Exists(saveDirectory))
        {
            Directory.CreateDirectory(saveDirectory);
        }

        // Define the file path with the tab name
        string fileName = $"{tabName}.csv";
        string filePath = Path.Combine(saveDirectory, fileName);

        // Write the CSV data to the file
        File.WriteAllText(filePath, csvData);
        Debug.Log($"CSV saved to: {filePath}");
        debugText.text = $"CSV saved to: {filePath}" + "\n";
    }
}

[System.Serializable]
public class TabInfo
{
    public string Name;
    public string Url;

    public TabInfo(string name, string url)
    {
        Name = name;
        Url = url;
    }
}
