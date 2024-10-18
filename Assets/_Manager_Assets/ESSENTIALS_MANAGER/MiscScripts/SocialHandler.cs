using UnityEngine;
#if UNITY_IOS
using UnityEngine.iOS;
#endif

/// <summary>
/// Handles social interactions for buttons, including sharing content, rating the app, opening URLs for more apps,
/// and restoring in-app purchases. Provides visual feedback and sound effects for button clicks.
/// </summary>
/// <remarks>
/// Developed by Mohd Sufeyan. This script integrates various social features and provides a way to handle
/// button actions for sharing content, rating the app, and more. It also manages audio feedback and visual effects
/// for button interactions.
/// </remarks>
public class SocialHandler : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;  // Sound effect played when the button is clicked.
    [SerializeField] private ButtonType buttonType;  // Type of button and its associated action.
    [SerializeField] private string link;  // URL used for sharing content or opening more apps.

    private NativeShare nativeShare;  // Instance of NativeShare for sharing content.
    private AudioSource audioSource;  // Component used to play the click sound.
    private bool isButtonPressed;  // Flag to prevent multiple clicks on the button.
    private UnityEngine.Events.UnityEvent onClick;  // Event triggered when the button is clicked.

    /// <summary>
    /// Enum defining the different button types and their associated actions.
    /// </summary>
    private enum ButtonType
    {
        Share,  // Action for sharing content.
        RateUs,  // Action for rating the app.
        More_Apps,  // Action for opening a URL to show more apps.
        Restore,  // Action for restoring in-app purchases.
        None,  // No action associated.
    }

    private void Start()
    {
        isButtonPressed = false;
        onClick = new UnityEngine.Events.UnityEvent();

        var button = GetComponent<UnityEngine.UI.Button>();
        if (button == null)
            button = gameObject.AddComponent<UnityEngine.UI.Button>();

        SetupAudio();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(ButtonClickEffect);

        SetupButtonTypeActions();
    }

    /// <summary>
    /// Sets up the audio component for playing the click sound.
    /// </summary>
    private void SetupAudio()
    {
        if (clickSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.clip = clickSound;
        }
    }

    /// <summary>
    /// Configures actions for the button based on its ButtonType.
    /// </summary>
    private void SetupButtonTypeActions()
    {
        switch (buttonType)
        {
            case ButtonType.Share:
                nativeShare = new NativeShare();
                nativeShare.SetUrl(link);
                onClick.AddListener(Share);
                break;
            case ButtonType.More_Apps:
                onClick.AddListener(MoreApps);
                break;
            case ButtonType.RateUs:
                onClick.AddListener(RateUs);
                break;
            case ButtonType.Restore:
                onClick.AddListener(RestoreInApps);
                break;
            case ButtonType.None:
                break;
        }
    }

    /// <summary>
    /// Handles button click events with visual feedback and triggers the associated action.
    /// </summary>
    private void ButtonClickEffect()
    {
        if (!isButtonPressed)
        {
            PlayClickSound();
            isButtonPressed = true;
            iTween.Stop(gameObject);
            iTween.ScaleFrom(gameObject, iTween.Hash(
                "scale", new Vector3(0.65f, 0.65f, 1),
                "time", 0.2f,
                "easetype", iTween.EaseType.easeOutQuad,
                "oncomplete", "OnComplete",
                "oncompletetarget", gameObject
            ));
        }
    }

    /// <summary>
    /// Plays the click sound effect if available.
    /// </summary>
    private void PlayClickSound()
    {
        if (audioSource != null)
            audioSource.Play();
    }

    /// <summary>
    /// Called when the button click animation completes. Invokes the onClick event.
    /// </summary>
    private void OnComplete()
    {
        isButtonPressed = false;
        onClick.Invoke();
    }

    /// <summary>
    /// Restores in-app purchases for the user.
    /// </summary>
    private void RestoreInApps()
    {
        PurchaseManager.instance.RestorePurchases();
    }

    /// <summary>
    /// Opens the URL to show more apps if there is an internet connection.
    /// </summary>
    private void MoreApps()
    {
        if (CheckInternet.isInternetConnected())
        {
            Application.OpenURL(link);
        }
    }

    /// <summary>
    /// Requests a review from the user if there is an internet connection.
    /// </summary>
    private void RateUs()
    {
        if (CheckInternet.isInternetConnected())
        {
#if UNITY_IOS
            Device.RequestStoreReview();/*

#elif UNITY_IPHONE
            Application.OpenURL(link);*/
#endif
        }
    }

    /// <summary>
    /// Static method to show the rate popup if there is an internet connection.
    /// </summary>
    public static void ShowRatePopUp()
    {
        if (CheckInternet.isInternetConnected())
        {
#if UNITY_IOS
            Device.RequestStoreReview();/*
#elif UNITY_IPHONE
            Application.OpenURL(link);*/
#endif
        }
    }

    /// <summary>
    /// Shares content using the NativeShare instance.
    /// </summary>
    private void Share()
    {
        nativeShare.Share();
    }
}
