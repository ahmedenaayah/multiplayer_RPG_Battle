using UnityEngine;
using UnityEngine.UI;
using TMPro;
/// <summary>
/// Manages the display of alert messages in the game, including alerts for internet connectivity,
/// purchase failures, and purchase successes. Provides animations for showing and hiding the alert box.
/// </summary>
/// <remarks>
/// Developed by Mohd Sufeyan. This class uses iTween for animations and manages UI elements to provide feedback
/// to the user based on various events. The alert messages include icons and descriptions, and the alert box can be
/// displayed from the top or bottom of the screen based on configuration settings.
/// </remarks>
public sealed class AlertManager : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private bool alertBoxOpenFromTop; // Determines if the alert box opens from the top or bottom of the screen.
    [SerializeField] private iTween.EaseType openEaseType = iTween.EaseType.easeOutBack; // Ease type for the alert box opening animation.
    [SerializeField] private iTween.EaseType closeEaseType = iTween.EaseType.easeOutBack; // Ease type for the alert box closing animation.
    [SerializeField] private GameObject alertBox; // The alert box GameObject to be animated and shown.
    [SerializeField] private GameObject inAppLoadingScreen; // The loading screen to be shown during in-app operations.

    [SerializeField] private TextMeshProUGUI alertDescription; // Text component for the alert description.
    [SerializeField] private RawImage alertIconRawImage; // RawImage component for the alert icon.
    [SerializeField] private RawImage alertCheckMarkRawImage; // RawImage component for the check mark or failure icon.

    [SerializeField] private Texture noInternetIcon; // Icon to be displayed when there is no internet connection.
    [SerializeField] private Texture purchaseIcon; // Icon to be displayed for purchase alerts.
    [SerializeField] private Texture failedIcon; // Icon to be displayed for failed alerts.
    [SerializeField] private Texture successfullIcon; // Icon to be displayed for successful alerts.

    [SerializeField] private AudioSource alertBoxAudio; // AudioSource to play alert sounds.

    private RectTransform originalAlertTransform; // Stores the original transform of the alert box.

    public static AlertManager Instance; // Singleton instance of AlertManager.

    /// <summary>
    /// Enum representing different types of alerts that can be displayed.
    /// </summary>
    public enum Alert
    {
        NoInternet, // Alert for no internet connection.
        PurchaseFailed, // Alert for failed purchase attempts.
        PurchaseSuccessful // Alert for successful purchases.
    }

    /// <summary>
    /// Initializes the singleton instance and UI components. Ensures that only one instance of AlertManager exists.
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
            originalAlertTransform = SaveSlideObjectByRef(alertBox);
            InitUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Shows or hides the in-app loading screen.
    /// </summary>
    /// <param name="status">True to show the loading screen, false to hide it.</param>
    public void InAppLoadingStatus(bool status)
    {
        inAppLoadingScreen.SetActive(status);
    }

    /// <summary>
    /// Displays the alert box with the specified alert type and optional description.
    /// </summary>
    /// <param name="alert">The type of alert to display.</param>
    /// <param name="description">Optional description text to display in the alert box.</param>
    public void InvokeAlertBox(Alert alert, string description = null)
    {
        SetAlert(alert, description);
        alertBox.transform.position = originalAlertTransform.position;
        Rect UIRect = alertBox.GetComponent<RectTransform>().rect;
        alertBox.SetActive(true);
        alertBoxAudio.Play();

        // Animation for showing the alert box.
        if (alertBoxOpenFromTop)
        {
            iTween.MoveFrom(alertBox, iTween.Hash(
                "position", new Vector3(alertBox.transform.position.x, Screen.height + UIRect.height, 0), // Start from the top edge
                "time", 0.5f,
                "ignoretimescale", true,
                "easetype", openEaseType
            ));
        }
        else
        {
            iTween.MoveFrom(alertBox, iTween.Hash(
                "position", new Vector3(alertBox.transform.position.x, -Screen.height, 0), // Start from the bottom edge
                "time", 0.5f,
                "ignoretimescale", true,
                "easetype", openEaseType
            ));
        }

        Invoke(nameof(DisableAlertBox), 3f);
    }

    /// <summary>
    /// Disables the alert box and hides the loading screen.
    /// </summary>
    private void DisableAlertBox()
    {
        Rect UIRect = alertBox.GetComponent<RectTransform>().rect;
        // Animation for hiding the alert box.
        if (alertBoxOpenFromTop)
        {
            iTween.MoveTo(alertBox, iTween.Hash(
                "position", new Vector3(alertBox.transform.position.x, Screen.height + UIRect.height, 0), // Move to the top edge
                "time", 0.5f,
                "ignoretimescale", true,
                "easetype", closeEaseType,
                "oncomplete", "DisableObject",
                "oncompletetarget", gameObject
            ));
        }
        else
        {
            iTween.MoveTo(alertBox, iTween.Hash(
                "position", new Vector3(alertBox.transform.position.x, -Screen.height, 0), // Move to the bottom edge
                "time", 0.5f,
                "ignoretimescale", true,
                "easetype", closeEaseType,
                "oncomplete", "DisableObject",
                "oncompletetarget", gameObject
            ));
        }
    }

    /// <summary>
    /// Hides the alert box and stops the loading screen.
    /// </summary>
    private void DisableObject()
    {
        alertBox.SetActive(false);
        InAppLoadingStatus(false);
    }

    /// <summary>
    /// Initializes the UI components, setting the alert box and loading screen to inactive.
    /// </summary>
    private void InitUI()
    {
        alertBox.SetActive(false);
        InAppLoadingStatus(false);
        inAppLoadingScreen.SetActive(false);

        closeButton.onClick.AddListener(CloseAll);
    }

    private void CloseAll()
    {
        DisableObject();
    }
    /// <summary>
    /// Sets the alert type and updates the alert box UI with the appropriate icon and description.
    /// </summary>
    /// <param name="alert">The type of alert to display.</param>
    /// <param name="description">Optional description text to display in the alert box.</param>
    private void SetAlert(Alert alert, string description = null)
    {
        if (alert == Alert.NoInternet)
        {
            alertIconRawImage.texture = noInternetIcon;
            alertCheckMarkRawImage.texture = failedIcon;
            alertDescription.text = "Check Your Internet Connection";
        }
        else if (alert == Alert.PurchaseFailed)
        {
            alertIconRawImage.texture = purchaseIcon;
            alertCheckMarkRawImage.texture = failedIcon;
            alertDescription.text = description ?? "Purchase Failed\nTry Again";
        }
        else if (alert == Alert.PurchaseSuccessful)
        {
            alertIconRawImage.texture = purchaseIcon;
            alertCheckMarkRawImage.texture = successfullIcon;
            alertDescription.text = description;
        }
    }

    /// <summary>
    /// Creates a copy of the source object's RectTransform for UI effect purposes.
    /// </summary>
    /// <param name="sourceObject">The GameObject whose RectTransform is to be copied.</param>
    /// <returns>The RectTransform of the newly created GameObject.</returns>
    private RectTransform SaveSlideObjectByRef(GameObject sourceObject)
    {
        if (sourceObject == null)
        {
            Debug.LogError("Source object is null.");
            return null;
        }

        RectTransform sourceRectTransform = sourceObject.GetComponent<RectTransform>();
        if (sourceRectTransform == null)
        {
            Debug.LogError("The source object does not have a RectTransform component.");
            return null;
        }

        // Create a new GameObject with a RectTransform
        GameObject newObject = new GameObject(sourceObject.name + "_CopyForUIEffect");
        RectTransform newRectTransform = newObject.AddComponent<RectTransform>();

        // Set the parent of the new RectTransform to match the source object's parent
        newRectTransform.SetParent(sourceRectTransform.parent);

        // Copy RectTransform properties
        newRectTransform.localPosition = sourceRectTransform.localPosition;
        newRectTransform.localRotation = sourceRectTransform.localRotation;
        newRectTransform.localScale = sourceRectTransform.localScale;
        newRectTransform.anchoredPosition = sourceRectTransform.anchoredPosition;
        newRectTransform.sizeDelta = sourceRectTransform.sizeDelta;
        newRectTransform.anchorMin = sourceRectTransform.anchorMin;
        newRectTransform.anchorMax = sourceRectTransform.anchorMax;
        newRectTransform.pivot = sourceRectTransform.pivot;

        // Optional: Copy additional properties like offsets, if needed
        newRectTransform.offsetMin = sourceRectTransform.offsetMin;
        newRectTransform.offsetMax = sourceRectTransform.offsetMax;

        return newRectTransform;
    }
}
