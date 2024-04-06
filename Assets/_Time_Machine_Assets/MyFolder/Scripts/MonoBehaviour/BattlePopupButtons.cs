using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattlePopupButtons : MonoBehaviour
{
    public GameObject BattleLoadingPopUp;
    public GameObject BossBattleLoadingPopUp;

    public Slider FiveBattlesSlider;
    public Slider SixBattlesSliders;

    [Space]

    [SerializeField] private GameObject PausePanel;

    private GameObject player;

    private void Start()
    {
        player = Camera.main.GetComponent<CameraFollow>().target.parent.gameObject;
    }

    private void Slider()
    {
        var managerScript = GameObject.FindGameObjectWithTag("ItemsSpawningManager").GetComponent<TreasureChestSpawner>();
        var numberOfBattles = managerScript.Currentworld.Battles.Count;

        var FinishedBattles = managerScript.Currentworld.Battles.Where(b => b.isBattleCompleted == true).ToList();
        int FinishedBattlesCount = FinishedBattles.Count;

        if (numberOfBattles == 4)
        {
            var parent = FiveBattlesSlider.transform.parent.gameObject;
            var levelText = parent.GetComponentInChildren<TMP_Text>();

            parent.SetActive(true);
            levelText.text = "LEVEL - " + managerScript.Currentworld.level.ToString();

            var value = 0.2f * FinishedBattlesCount;

            if (managerScript.Currentworld.BossBattle.isBattleCompleted == true)
            {
                value += 0.2f;
            }
            FiveBattlesSlider.value = value;
        }
        else if (numberOfBattles == 5)
        {
            var parent = SixBattlesSliders.transform.parent.gameObject;
            var levelText = parent.GetComponentInChildren<TMP_Text>();

            parent.SetActive(true);
            levelText.text = "LEVEL - " + managerScript.Currentworld.level.ToString();

            var value = 0.1666667f * FinishedBattlesCount;

            if (managerScript.Currentworld.BossBattle.isBattleCompleted == true)
            {
                value += 0.1666667f;
            }
            SixBattlesSliders.value = value;
        }
    }

    public void OnButtonClickPause()
    {
        PausePanel.SetActive(true);
    }

    public void OnButtonClickContinue()
    {
        PausePanel.SetActive(false);
    }

    public void GotoMainMenu()
    {
        SceneManager.LoadScene(Strings.MAIN_SCENE);
        //PlayerPrefsConfiguration.SetPlayerPosition(player.transform.position);
    }

    public void OnButtonClickRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
