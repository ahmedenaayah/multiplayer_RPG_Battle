using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameStart : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    private void Awake()
    {
        startGameButton.onClick.AddListener(()=> StartGame(startGameButton.gameObject));
    }
    public void StartGame(GameObject buttonObject)
    {
        buttonObject.SetActive(false);
        SceneManager.LoadScene(1);
    }
}
