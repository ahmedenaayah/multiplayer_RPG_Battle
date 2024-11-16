using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Transform rotateIcon;

    private static bool isLoading = false;
    public static bool IsLoading => isLoading;
    public static SceneLoader Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        loadingScreen.SetActive(false);
    }

   
    public void LoadScene(string sceneName)
    {
        if (IsLoading) return;
        StopAllCoroutines();
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        var sceneLoading = SceneManager.LoadSceneAsync(sceneName);

        isLoading = true;
        loadingScreen.SetActive(true); 

        while (!sceneLoading.isDone)
        {
            yield return null;
        } 
        isLoading = false;
        loadingScreen.SetActive(false); 
    }
}
