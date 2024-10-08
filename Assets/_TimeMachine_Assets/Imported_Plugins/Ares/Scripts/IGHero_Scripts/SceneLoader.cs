using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneLoader : MonoBehaviour
{
    public LoadingAnimation outerImage;
    public LoadingAnimation innerImage;
    public GameObject transitionEffectObject;
    private Animator transitionAnimator;
    private const string endSceneAnim = "EndScene";
    private const string startSceneAnim = "StartScene";
    private const string endTransition = "EndTransition";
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
    }

    private void Start()
    {
        //if (transitionAnimator == null)
        //{
        //    transitionAnimator = transitionEffectObject.GetComponent<Animator>();
        //}
        transitionEffectObject.SetActive(false);
    }

    public void LoadScene(string sceneName, float delay)
    {
        if (IsLoading)
        {
            return;
        }
        StartCoroutine(Load(sceneName, delay));
    }

    public IEnumerator Load(string sceneName, float delay)
    {
        transitionEffectObject.SetActive(true);

        isLoading = true;
        StartCoroutine(outerImage.ZoomInEffect());
        StartCoroutine(innerImage.ZoomInEffect());
        //transitionAnimator.SetTrigger(endSceneAnim);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(sceneName);
       StartCoroutine( outerImage.ZoomOutEffect());
        StartCoroutine(innerImage.ZoomOutEffect());
        //transitionAnimator.SetTrigger(startSceneAnim);
        yield return new WaitForSeconds(2f);
        //transitionAnimator.SetTrigger(endTransition);
        isLoading = false;
        transitionEffectObject.SetActive(false);

    }
}
