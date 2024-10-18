using UnityEngine;

public class CheckAndLoadEssentials : MonoBehaviour
{
    private void Awake()
    {
        if (GoogleAdsManager.Instance == null)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);            
        }
    }
    
}
