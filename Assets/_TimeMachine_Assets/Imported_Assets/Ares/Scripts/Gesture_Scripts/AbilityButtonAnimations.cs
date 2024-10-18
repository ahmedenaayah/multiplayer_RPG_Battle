using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Class responsible for handling the animations and functionality of ability buttons
public class AbilityButtonAnimations : MonoBehaviour
{
    [SerializeField] private GameObject buttonsBackground;
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Image fadeImage;
    [SerializeField] private RectTransform abilityButtonsParent;
    [SerializeField] private GesturesHandler gesturesHandler;

    private bool tutorialBattle;

    private void Awake()
    {
        // Check if tutorial is enabled
        tutorialBattle = PlayerPrefsConfiguration.isTutorialEnabled();

        // Deactivate fade image and ability buttons parent on awake
        fadeImage.gameObject.SetActive(false);
        abilityButtonsParent.gameObject.SetActive(false);
    }

    public void EnableAbilityButtons(GameObject actorPosition)
    {
        // Activate buttons background
        buttonsBackground.SetActive(true);

        // Set buttons positions based on actor position
        SetButtonsPositions(actorPosition);

        // Start tweening the image fill from start to end values
        StartCoroutine(CRTweenImageFill(true, 1, 0, 0.6f));
    }

    public void DisableAbilityButtons()
    {
        // Deactivate buttons background
        buttonsBackground.SetActive(false);

        // Start tweening the image fill from start to end values
        StartCoroutine(CRTweenImageFill(false, 0, 1, 0.6f));

        // Check if tutorial is in progress and invoke the combat button close event
        if (TutorialManager.tutorialInProgress)
        {
            TutorialManager.CombatButtonCloseEvent();
        }
    }

    private IEnumerator CRTweenImageFill(bool enable, float start, float end, float time)
    {
        yield return null;

        // Activate the fade image and deactivate the ability buttons parent based on enable value
        fadeImage.gameObject.SetActive(true);
        abilityButtonsParent.gameObject.SetActive(!enable);

        // Activate or deactivate the ability buttons parent based on enable value
        abilityButtonsParent.gameObject.SetActive(enable);

        // If disabling ability buttons, cancel the ability through the gestures handler
        if (!enable)
        {
            gesturesHandler.CancelAbility();
        }
    }

    private void SetButtonsPositions(GameObject worldObject)
    {
        // Convert world position to viewport position
        Vector2 viewportPosition = mainCamera.WorldToViewportPoint(worldObject.transform.position);

        // Convert viewport position to screen position
        Vector2 worldObjectScreenPosition = new Vector2(
            ((viewportPosition.x * canvasRect.sizeDelta.x) - (canvasRect.sizeDelta.x * 0.5f)),
        ((viewportPosition.y * canvasRect.sizeDelta.y) - (canvasRect.sizeDelta.y * 0.5f))
        );

        // Set the position of the ability buttons parent and fade image
        abilityButtonsParent.anchoredPosition = worldObjectScreenPosition;
        fadeImage.rectTransform.anchoredPosition = worldObjectScreenPosition;
    }
}
