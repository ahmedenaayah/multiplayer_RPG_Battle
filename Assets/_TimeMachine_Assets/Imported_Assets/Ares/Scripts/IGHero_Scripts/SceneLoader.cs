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

        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        isLoading = true;
        loadingScreen.SetActive(true);
        rotateIcon.localEulerAngles = Vector3.zero;
        iTween.RotateBy(rotateIcon.gameObject, iTween.Hash(
          "z", -2f,
          "time", 1f,
          "loopType", iTween.LoopType.loop,
          "easeType", iTween.EaseType.linear
      ));
        // Asynchronously load the scene
        AsyncOperation sceneLoading = SceneManager.LoadSceneAsync(sceneName);
        while (!sceneLoading.isDone)
        {
            yield return null;
        } 
        
        // Mark loading as complete
        isLoading = false;
        loadingScreen.SetActive(false);
        iTween.Stop(rotateIcon.gameObject);
    }
}
