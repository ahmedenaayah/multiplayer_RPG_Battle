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
    public static bool isRecordModeEnabled;

    private void Awake()
    {
        canAccomplishNumberOfWorlds = false;
        accomplishNumberOfWorlds = 0;
        enableBattleButtons = false;
        isRecordModeEnabled = false;
        debugText.text = "Status Update:\n" +
                   "- Battle Buttons Disabled\n" +
                   "- Record Mode Disabled";

        inputField.onEndEdit.AddListener(OnAccomplishWorldNumbers); 
    } 
   
    public void OnAccomplishWorldNumbers(string num)
    {
        canAccomplishNumberOfWorlds = true;
        accomplishNumberOfWorlds = int.Parse(num);

        debugText.text = "Progress: " + accomplishNumberOfWorlds + " Worlds Accomplished\n" +
                         "Keep going to unlock even more!";

    }

    public void LoadData()
    {
        unlockAllItems = false;
        accomplishAllWorlds = false;

        loadingScreen.SetActive(true);
        LoadCsvData.InitCSVData(debugText);
        loadingScreen.SetActive(false);
        debugText.text = "Data Load Complete: Data successfully loaded from CSV file.";
    }
    public void BattleHiddenButtons(bool status)
    {
        enableBattleButtons = status;
        debugText.text = "Debug: Battle Victory and Defeat Buttons Enabled\n" +
                         "Both Victory and Defeat buttons are now accessible for testing battle outcomes.";
    }
    public void UnlockAllItems()
    {
        unlockAllItems = true;
        debugText.text = "Debug: All Items Unlocked\n" +
                         "All in-game items are now accessible for testing purposes.";
    }
    public void EnableRecordMode()
    {
        isRecordModeEnabled = true;

        debugText.text =
     "== RECORD MODE ENABLED ==\n\n" +
     "On Main Screen:\n" +
     "  B - Start Battle\n" +
     "  M - View Maps\n" +
     "  W - Auto Scroll All Worlds\n" +
     "  H - Auto Scroll All Heroes\n" +
     "  C - Auto Scroll All Consumables\n" +
     "  S - Auto Scroll All Stat Enhancers\n" +
     "  T - Terminate Auto Scroll\n\n" +
     "On Map Screen:\n" +
     "  N - Next Map\n" +
     "  P - Previous Map\n\n" +
     "In Battle Mode:\n" +
     "  N - New Battle (Random Background)\n" +
     "  E - Exit Battle (Return to Main Screen)\n" +
     "  R - Enable Recording (if disabled by default)\n\n" +
     "NOTE:\n" +
     "  To disable this testing feature, go back to the main screen and disable the hidden button.\n" +
     "  Make sure to remove this feature before pushing the game live.\n";  

    }
    public void UnlockAllHeroes()
    {
        unlockAllHeroes = true;
        debugText.text = "Notice: All Heroes Unlocked! \n" +
                   "You now have access to all heroes for testing purposes.";

    }
    public void AccomplishAllWorlds()
    {
        accomplishAllWorlds = true;
        debugText.text = "Debug: All Worlds Accomplished!\n" +
                         "All worlds are marked as completed for testing purposes.";
    }
    public void resetPrefs()
    {
        unlockAllItems = false;
        accomplishAllWorlds = false;
        
        PlayerPrefs.DeleteAll();
        LoadCsvData.ResetHeroesData();

        debugText.text = "Success: Game Reset Complete\n" +
                         "All progress and settings have been restored to default values.";
    }
}
