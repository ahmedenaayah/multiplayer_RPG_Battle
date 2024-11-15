using UnityEngine;

public class MobileInputCanvasChecker : MonoBehaviour
{
    private void OnEnable()
    {
        // Check if the platform is mobile (iOS or Android)
        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            // Do nothing; keep the canvas enabled for mobile platforms
            Debug.Log("Running on mobile device.");
        }
        else
        {
            // Disable the Canvas if it's not running on mobile
            gameObject.SetActive(false);
            Debug.Log("Not running on mobile. Disabling canvas.");
        }
    }
}
