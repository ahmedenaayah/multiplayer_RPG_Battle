using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StoryManager : MonoBehaviour
{
    [SerializeField] private AudioSource buttonClickAudioSource;

    [SerializeField] private AudioClip introRoar;
    [SerializeField] private AudioClip fromWindowRoar;
    [SerializeField] private AudioClip warRoar;
    [SerializeField] private AudioClip beatRoar;

    [SerializeField] private RawImage battleFadeRawImage;

    [SerializeField] private Button attackButton;

    [SerializeField] private GameObject[] shakeObjects;

    [SerializeField] private Texture damagedCityTexture;

    [SerializeField] private RawImage finalBattleSequenceRawImage;
    [SerializeField] private Animator playerAnimator;

    [SerializeField] private Animator bossAnimator;
    [SerializeField] private GameObject playerBossParent;

    [SerializeField] private GameObject finalBattleViewParent;
    [SerializeField] private GameObject finalBattleStoryTextParent;
    [SerializeField] private TextMeshProUGUI finalBattleStoryTextComponent;

    [SerializeField] private GameObject travelToWorldTextObject;
    [SerializeField] private GameObject travelToWorldIcon;
    [SerializeField] private GameObject continueObject;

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

    private Coroutine typingCoroutine;


    private AudioClip dialogBgClip;

    private int currentSegment = 0;

    private AudioSource roarAudioSource;

    void Start()
    {
        roarAudioSource = gameObject.AddComponent<AudioSource>();
        roarAudioSource.loop = false;
        roarAudioSource.playOnAwake = false;
     if (AudioManager.Instance)   AudioManager.Instance.StopMusic();

        skipButton.onClick.RemoveAllListeners();
        skipButton.onClick.AddListener(SkipSequence);

        travelToWorldButton.onClick.RemoveAllListeners();
        travelToWorldButton.onClick.AddListener(OnTravelToWorldButtonClick);

        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(()=>StartCoroutine( ContinueToStory()));

        attackButton.gameObject.SetActive(false);

        battleFadeRawImage.gameObject.SetActive(false);
       


        sequenceRawImage.gameObject.SetActive(false);
        travelToWorldTextObject.gameObject.SetActive(false);
        travelToWorldIcon.gameObject.SetActive(false);
        travelToWorldButton.gameObject.SetActive(false);
        finalBattleViewParent.SetActive(false);
        playerBossParent.SetActive(false);
        finalBattleStoryTextParent.SetActive(false);
        dialogBgClip = audioSource.clip;

        StartCoroutine(PlayStorySequence());
    }

    private void SkipSequence()
    {
        buttonClickAudioSource.Play();
        StopAllCoroutines();
     

        audioSource.clip = null;
        audioSource.Stop();

        finalBattleViewParent.SetActive(false);
        playerBossParent.SetActive(false);
        battleFadeRawImage.gameObject.SetActive(false);

           storyTextParent.SetActive(false);
     

        StartCoroutine(PlayStorySequence(true));
    }
    private IEnumerator PlayStorySequence(bool isSkipped = false)
    {
        if (currentSegment < storyData.segments.Length)
        {
            iTween.Stop(skipTextObject);
            skipTextObject.gameObject.SetActive(true);

            var currSegment = currentSegment;
            currentSegment++;

            StorySegment segment = storyData.segments[currSegment];

            if (segment.battleSequence)
            {
                storyTextComponent.text = "";
                storyTextComponent.gameObject.SetActive(false);
                storyTextComponent.gameObject.SetActive(true);
                StartCoroutine(PlayBattleSequence(segment));
                yield break;
            }
            yield return new WaitForSeconds(isSkipped ? 0 : segment.delay);

            sequenceRawImage.gameObject.SetActive(true);
            sequenceRawImage.texture = segment.image;

            /*   if (currSegment == storyData.segments.Length - 2)
               {
                   bgAudioSource.clip = finalSequenceBgMusic;
                   bgAudioSource.Play();
               }
            */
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
            if (segment.shake)
            {
                iTween.ShakePosition(sequenceRawImage.gameObject, iTween.Hash(
                  "amount", new Vector3(1.2f, 1.2f, 0),
                  "time", 0.9f
              ));
                iTween.ShakePosition(sequenceRawImage.gameObject, iTween.Hash(
                    "amount", new Vector3(3.5f, 3.5f, 0),
                    "time", 6f,
                    "delay", 0.9f
                ));
                iTween.ShakePosition(sequenceRawImage.gameObject, iTween.Hash(
                  "amount", new Vector3(1f, 1f, 0),
                  "time", 10f,
                  "delay", 6f
              ));
            }
            if (currentSegment == 2)
            {
                roarAudioSource.clip = introRoar;
                roarAudioSource.Play();
                yield return new WaitForSeconds(roarAudioSource.clip.length);


            }
            else if (currentSegment == 3)
            {
                roarAudioSource.Stop();
                roarAudioSource.clip = fromWindowRoar;
                roarAudioSource.Play();
            }


            if (segment.text.Length > 0)
            {
                if (typingCoroutine != null)
                {
                    StopCoroutine(typingCoroutine);
                }
                storyTextComponent.text = "";
                storyTextParent.SetActive(true);
                storyTextComponent.gameObject.SetActive(false);
                storyTextComponent.gameObject.SetActive(true);
               
                typingCoroutine = StartCoroutine(TypeText(segment.text, storyTextComponent));
            }
            else
            {
                if (typingCoroutine != null)
                {
                    StopCoroutine(typingCoroutine);
                }
                storyTextComponent.text = "";
                storyTextComponent.gameObject.SetActive(false);
                storyTextComponent.gameObject.SetActive(true);
                // storyTextParent.SetActive(false);
            }
            // Play audio if enabled
            if (enableVoice && segment.audioClip != null)
            {
                audioSource.clip = segment.audioClip;
                audioSource.Play();

                yield return new WaitForSeconds(audioSource.clip.length);
            }


            if (currSegment < storyData.segments.Length - 2)
            {

                // Fade out image before switching to the next
                /* iTween.ValueTo(gameObject, iTween.Hash(
                     "from", 1f,
                     "to", 0f,
                     "time", 0.5f,
                     "onupdate", "UpdateImageAlpha"
                 ));*/
            }

           // if (currentSegment < storyData.segments.Length)
            {
                yield return new WaitForSeconds(0.5f);

                skipTextObject.transform.localScale = Vector3.one;
                iTween.Stop(skipTextObject);
                iTween.ScaleTo(skipTextObject.gameObject, iTween.Hash(
    "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
    "time", 0.5f,
    "easeType", iTween.EaseType.easeInOutSine,
    "loopType", iTween.LoopType.pingPong
    ));

            }
           // else
            {
      }
        }
        else
        {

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
            /*  iTween.ScaleFrom(travelToWorldIcon, iTween.Hash(
                "scale", Vector3.zero, // Start scaling from zero (or any desired scale)
                "time", 0.2f,          // Duration of the scaling animation
                "easetype", iTween.EaseType.easeOutBounce // Optional: easing type for a bounce effect
            ));*/
            yield return new WaitForSeconds(0.2f);
            travelToWorldIcon.gameObject.SetActive(false);
            travelToWorldIcon.gameObject.SetActive(true);

            travelToWorldButton.gameObject.SetActive(true);


            iTween.ScaleTo(continueObject.gameObject, iTween.Hash(
"scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
"time", 0.3f,
"easeType", iTween.EaseType.easeInOutSine,
"loopType", iTween.LoopType.pingPong
));

        }
    }

   

    private IEnumerator TypeText(string text, TMPro.TextMeshProUGUI textComp)
    {
        textComp.text = "";
        for (int i = 0; i < text.Length; i++)
        {
            textComp.text = text.Substring(0, i + 1);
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
        LevelManager.isStoryPlayed = true;
         SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE); 
    }

    private IEnumerator PlayBattleSequence(StorySegment currentStorySegment)
    {
        skipTextObject.gameObject.SetActive(false);
        BattleFadeEffect(true,0.5f);
        yield return new WaitForSeconds(0.54f);
        finalBattleViewParent.SetActive(true);
        playerBossParent.SetActive(true);

        BattleFadeEffect(false, 0.7f); 
        yield return new WaitForSeconds(0.3f);

        StartCoroutine(BossRoar());
        yield return new WaitForSeconds(0.2f);
        battleFadeRawImage.gameObject.SetActive(false);

        yield return new WaitForSeconds(5.5f);

        if (currentStorySegment.text.Length > 0)
        {
            finalBattleStoryTextComponent.text = "";
            finalBattleStoryTextParent.SetActive(true);
            StartCoroutine(TypeText(currentStorySegment.text, finalBattleStoryTextComponent));
        }
        else
        {
            finalBattleStoryTextParent.SetActive(false);
        }
        if (enableVoice && currentStorySegment.audioClip != null)
        {
            audioSource.clip = currentStorySegment.audioClip;
            audioSource.Play();

            yield return new WaitForSeconds(audioSource.clip.length);
        }

        StartCoroutine(SmoothTransition(finalSequenceBgMusic));
        yield return new WaitForSeconds(1.2f);

       // finalBattleStoryTextParent.SetActive(false);
        attackButton.gameObject.SetActive(true);

        iTween.ScaleTo(attackButton.gameObject, iTween.Hash(
    "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
    "time", 0.5f,
    "easeType", iTween.EaseType.easeInOutSine,
    "loopType", iTween.LoopType.pingPong
));
    }
    private IEnumerator BossRoar()
    {
        roarAudioSource.Stop();
        yield return new WaitForSeconds(0.5f);
      
        bossAnimator.SetTrigger("LevelUpgrade");
        yield return new WaitForSeconds(0.23f);
        
        roarAudioSource.clip = warRoar;
        roarAudioSource.Play();
        yield return new WaitForSeconds(1.2f);
        // Shake each object
        foreach (var s in shakeObjects)
        {
            iTween.ShakePosition(s, iTween.Hash(
                "amount", new Vector3(shakeAmount, shakeAmount, 0),
                "time", shakeDuration,
                "easetype", iTween.EaseType.easeOutQuad
            ));
        }
        
     //   yield return new WaitForSeconds(0.2f);

        // Start the background fade effect
       // StartCoroutine(FadeToDamagedBackground());
    }
      public float shakeAmount = 0.9f; // Intensity of shake
       public float shakeDuration = 3f; // Duration of shake
       public float fadeDuration = 1f; // Duration of the fade to damaged background

    // Coroutine to fade in the damaged background texture
    private IEnumerator FadeToDamagedBackground()
    {
        Texture originalTexture = finalBattleSequenceRawImage.texture;
        finalBattleSequenceRawImage.texture = damagedCityTexture;

        Color color = finalBattleSequenceRawImage.color;
        color.a = 0f;
        finalBattleSequenceRawImage.color = color;

        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            color.a = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            finalBattleSequenceRawImage.color = color;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final alpha is fully visible
        color.a = 1f;
        finalBattleSequenceRawImage.color = color;
    }
     
    private IEnumerator ContinueToStory()
    {
        buttonClickAudioSource.Play();
        roarAudioSource.Stop();
        roarAudioSource.clip = beatRoar;
        roarAudioSource.Play();

        finalBattleStoryTextParent.SetActive(false);
        attackButton.gameObject.SetActive(false);
      //  bossAnimator.SetFloat("AttackSpeed",0.05f);
      //  bossAnimator.SetTrigger("Attack");

        playerAnimator.SetTrigger("run");
        foreach (var s in shakeObjects)
        {
            iTween.ShakePosition(s, iTween.Hash(
                "amount", new Vector3(shakeAmount, shakeAmount, 0),
                "time", shakeDuration,
                "easetype", iTween.EaseType.easeOutQuad
            ));
        }
     
     
        
        foreach (var s in shakeObjects)
        {
            iTween.ShakePosition(s, iTween.Hash(
                       "amount", new Vector3(0.5f, 0.5f, 0),
                       "time", 3f
                   ));
        }

        BattleFadeEffect(true, 1f);
        yield return new WaitForSeconds(0.4f);
        StartCoroutine(PlayStorySequence(true));
      
        yield return new WaitForSeconds(1.2f);
         finalBattleViewParent.SetActive(false);
         playerBossParent.SetActive(false);

        BattleFadeEffect(false, 1f);

        yield return new WaitForSeconds(1);
        battleFadeRawImage.gameObject.SetActive(false);
    }

    private void BattleFadeEffect(bool enable,float duration)
    {
        battleFadeRawImage.gameObject.SetActive(true);
        if (enable)
        {
            iTween.ValueTo(gameObject, iTween.Hash(
           "from", 0f,
           "to", 1f,
           "time", duration,
           "onupdate", "UpdateAlpha",
           "easetype", iTween.EaseType.linear
       ));

        }
        else
        {
            iTween.ValueTo(gameObject, iTween.Hash(
           "from", 1f,
           "to", 0f,
           "time", duration,
           "onupdate", "UpdateAlpha",
           "oncomplete", "FadeIn",
           "easetype", iTween.EaseType.linear
       ));
        }

    }
    void UpdateAlpha(float alpha)
    {
        Color color = battleFadeRawImage.color;
        color.a = alpha;
        battleFadeRawImage.color = color;
    }

    private IEnumerator SmoothTransition(AudioClip newClip)
    {
        var transitionDuration = 0.8f;
        // Fade out the current audio
        float initialVolume = bgAudioSource.volume;
        for (float t = 0; t < transitionDuration; t += Time.deltaTime)
        {
            bgAudioSource.volume = Mathf.Lerp(initialVolume, 0, t / transitionDuration);
            yield return null;
        }

        // Ensure volume is fully zeroed
        bgAudioSource.volume = 0;

        // Switch to the new clip and play it
        bgAudioSource.clip = newClip;
        bgAudioSource.Play();

        // Fade in to the initial volume
        for (float t = 0; t < transitionDuration; t += Time.deltaTime)
        {
            bgAudioSource.volume = Mathf.Lerp(0, initialVolume, t / transitionDuration);
            yield return null;
        }

        // Ensure volume is fully restored
        bgAudioSource.volume = initialVolume;
    }
}