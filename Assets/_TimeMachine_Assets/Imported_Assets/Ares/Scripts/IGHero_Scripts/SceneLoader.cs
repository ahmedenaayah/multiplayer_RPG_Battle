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
        yield return new WaitForSeconds(0.2f);
        iTween.RotateBy(rotateIcon.gameObject, iTween.Hash(
      "z", -1, // Rotate by a smaller fraction of a full rotation (e.g., 0.1 means 36 degrees)
      "time", 4f, // Increase the time to make the rotation slower
      "easeType", iTween.EaseType.easeInQuad
  ));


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
