using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

/// <summary>
/// Manages the iOS App Tracking Transparency (ATT) process for requesting user consent.
/// <para>Developer: Mohd Sufeyan</para>
/// <para>Created on: July 26, 2024</para>
/// </summary>
public class IOS_ATT_Manager : MonoBehaviour
{
    /// <summary>
    /// Unity event triggered when the ATT process is complete.
    /// </summary>
    public static UnityEngine.Events.UnityEvent onComplete;

    private void Start()
    {
        ATT_Invoke();
    }

    /// <summary>
    /// Initiates the ATT process for iOS devices. Requests user consent for app tracking if not already determined.
    /// </summary>
    private void ATT_Invoke()
    {
#if UNITY_IOS
        // Check with iOS to see if the user has accepted or declined tracking
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            Debug.Log("Unity iOS Support: Requesting iOS App Tracking Transparency native dialog.");

            ATTrackingStatusBinding.RequestAuthorizationTracking();
        }

#else
        Debug.Log("Unity iOS Support: App Tracking Transparency status not checked, because the platform is not iOS.");
#endif
        StartCoroutine(LoadNextScene());
    }

    /// <summary>
    /// Coroutine that waits until the ATT status is determined before loading the next scene.
    /// </summary>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    private IEnumerator LoadNextScene()
    {
#if UNITY_IOS && !UNITY_EDITOR
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        while (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
            yield return null;
        }
#endif
        if (onComplete != null)
        {
            onComplete.Invoke();
        }
        yield return null;
    }
}
