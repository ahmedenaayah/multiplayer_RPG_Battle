using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StoryManager : MonoBehaviour
{
    [SerializeField] private GameObject travelToWorldTextObject;
    [SerializeField] private GameObject travelToWorldIcon;
    [SerializeField] private Button travelToWorldButton;

    [SerializeField] private GameObject skipTextObject;
    [SerializeField] private Button skipButton;

    [SerializeField] private RawImage sequenceRawImage;
    [SerializeField] private GameObject storyTextParent;
    [SerializeField] private TextMeshProUGUI storyTextComponent;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource bgAudioSource;
    [SerializeField] private AudioClip finalSequenceBgMusic;

    [SerializeField] private StoryData storyData; 
    [SerializeField] private bool enableVoice = true;

    private int currentSegment = 0;

    void Start()
    {
        skipButton.onClick.RemoveAllListeners();
        skipButton.onClick.AddListener(SkipSequence);

        travelToWorldButton.onClick.RemoveAllListeners();
        travelToWorldButton.onClick.AddListener(OnTravelToWorldButtonClick);

        sequenceRawImage.gameObject.SetActive(false);
        travelToWorldTextObject.gameObject.SetActive(false);
        travelToWorldIcon.gameObject.SetActive(false);
        travelToWorldButton.gameObject.SetActive(false);

        StartCoroutine(PlayStorySequence());
    }
    private void SkipSequence()
    {
        StopAllCoroutines();
        storyTextParent.SetActive(false);
        audioSource.clip = null;
        audioSource.Stop();

        StartCoroutine(PlayStorySequence(true));

    }
    private IEnumerator PlayStorySequence(bool isSkipped = false)
    {
        while (currentSegment < storyData.segments.Length)
        {

            var currSegment = currentSegment;
            currentSegment++;          

            StorySegment segment = storyData.segments[currSegment];

            yield return new WaitForSeconds(isSkipped?0: segment.delay);

            sequenceRawImage.gameObject.SetActive(true);
            sequenceRawImage.texture = segment.image;

            if(currSegment == storyData.segments.Length - 2)
            {
                bgAudioSource.clip = finalSequenceBgMusic;
                bgAudioSource.Play();
            }

            if (currSegment < storyData.segments.Length - 1)
            {
                sequenceRawImage.color = new Color(1, 1, 1, 0); // Make sure image is initially invisible
                iTween.ValueTo(gameObject, iTween.Hash(
                    "from", 0f,
                    "to", 1f,
                    "time", 0.5f,
                    "onupdate", "UpdateImageAlpha"
                ));
            }
         
            // Apply special effects for specific segments (e.g., shake for "City in Chaos")
            if (segment.shake) // Example effect for the City in Chaos segment
            {
                iTween.ShakePosition(sequenceRawImage.gameObject, iTween.Hash(
                    "amount", new Vector3(20f, 20f, 0),
                    "time", 1.5f
                ));

                yield return new WaitForSeconds(0.5f);
            }

            if (segment.text.Length>0)
            {
                storyTextParent.SetActive(true);
                StartCoroutine(TypeText(segment.text));
            }
            else
            {
                storyTextParent.SetActive(false);
            }
            // Play audio if enabled
            if (enableVoice && segment.audioClip != null)
            {
                audioSource.clip = segment.audioClip;
                audioSource.Play();

                yield return new WaitForSeconds(audioSource.clip.length);
            }


            if (currSegment < storyData.segments.Length-2)
            {

                // Fade out image before switching to the next
                iTween.ValueTo(gameObject, iTween.Hash(
                    "from", 1f,
                    "to", 0f,
                    "time", 0.5f,
                    "onupdate", "UpdateImageAlpha"
                ));
            }
            yield return new WaitForSeconds(0.3f);

        }
        skipTextObject.gameObject.SetActive(false);
        skipButton.gameObject.SetActive(false);

        storyTextParent.SetActive(false);
        audioSource.clip = null;
        audioSource.Stop();

        yield return new WaitForSeconds(0.2f);
        travelToWorldTextObject.gameObject.SetActive(true);
        iTween.ScaleFrom(travelToWorldTextObject, iTween.Hash(
            "scale", Vector3.zero, // Start scaling from zero (or any desired scale)
            "time", 0.2f,          // Duration of the scaling animation
            "easetype", iTween.EaseType.easeOutBounce // Optional: easing type for a bounce effect
        ));
        yield return new WaitForSeconds(0.2f);
        StartPulse();

        travelToWorldIcon.gameObject.SetActive(true);
        iTween.ScaleFrom(travelToWorldIcon, iTween.Hash(
          "scale", Vector3.zero, // Start scaling from zero (or any desired scale)
          "time", 0.2f,          // Duration of the scaling animation
          "easetype", iTween.EaseType.easeOutBounce // Optional: easing type for a bounce effect
      ));
        yield return new WaitForSeconds(0.2f);
        travelToWorldIcon.gameObject.SetActive(false);
        travelToWorldIcon.gameObject.SetActive(true);

        travelToWorldButton.gameObject.SetActive(true);

    }

    private IEnumerator TypeText(string text)
    {
        storyTextComponent.text = "";
        for (int i = 0; i < text.Length; i++)
        {
            storyTextComponent.text = text.Substring(0, i + 1); 
            yield return new WaitForSeconds(0.065f); // Adjust typing speed here
        } 
    }

    // Update the alpha of the image using iTween
    private void UpdateImageAlpha(float newAlpha)
    {
        Color color = sequenceRawImage.color;
        color.a = newAlpha;
        sequenceRawImage.color = color;
    }

    private void StartPulse()
    {
        iTween.Stop(travelToWorldTextObject);
        iTween.ScaleTo(travelToWorldTextObject, iTween.Hash(
            "scale", Vector3.one * 1.1f, // Target scale
            "time", 0.5f,                 // Time to scale up
            "easetype", iTween.EaseType.easeInOutSine, // Easing type
            "looptype", iTween.LoopType.pingPong // Loop back and forth
        ));
    }

    private void OnTravelToWorldButtonClick()
    {
        if(LevelManager.isFirstHeroUnlocked)
        {
            SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
        }
        else
        {
            PlayerPrefsConfiguration.SetCurrentWorldID(LevelManager.firstWorldData.level);
            PlayerPrefsConfiguration.SetIsTransitionFromMap(false);
            SceneLoader.Instance.LoadScene(LevelManager.firstWorldData.scene.ToString());
        }
    } 
}