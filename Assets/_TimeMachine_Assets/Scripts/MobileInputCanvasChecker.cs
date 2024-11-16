using UnityEngine;

public class MobileInputCanvasChecker : MonoBehaviour
{
    private void OnEnable()
    {
#if UNITY_ANDROID || UNITY_IOS
        // Only execute this block for mobile platforms (Android and iOS)
        Debug.Log("Running on mobile device.");
#else
        // Disable the Canvas if it's not running on mobile
        Debug.Log("Not running on mobile. Disabling canvas.");
        // Ensure that the canvas game object is not being referenced elsewhere before disabling
        if(gameObject != null)
        {
            gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Canvas GameObject is null. Unable to disable.");
        }
#endif
    }
}
