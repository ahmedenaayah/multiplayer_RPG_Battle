using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuHandler : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject pauseScreen;

    private void Awake()
    {
        pauseScreen.SetActive(false);
        pauseButton.onClick.AddListener(() => PauseButtonListner(true));
        mainMenuButton.onClick.AddListener(GotoMainMenu);
        continueButton.onClick.AddListener(() => PauseButtonListner(false));
    }

    private void PauseButtonListner(bool status)
    {
        pauseScreen.SetActive(status);
    }

    public void GotoMainMenu()
    {
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
        //PlayerPrefsConfiguration.SetPlayerPosition(player.transform.position);
    }

    public void OnButtonClickRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
