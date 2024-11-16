using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip mainBGMusic;
    [SerializeField] private AudioClip battleBGMusic;
    [SerializeField] private AudioClip winMusic;
    [SerializeField] private AudioClip[] mapMusics;
    private AudioClip mapMusic;
    private AudioSource audioSource;
    private float volume;
    public static AudioManager Instance { get; private set; }  // Property for singleton instance

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("AudioManager initialized.");
        }
        else
        {
            Debug.LogWarning("Duplicate AudioManager instance detected. Destroying this instance.");
            Destroy(gameObject);
            return;
        }

        // Initialize AudioSource in Awake to avoid multiple AddComponent calls
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 1.0f;
        volume = audioSource.volume;

        mapMusic = mapMusics != null && mapMusics.Length > 0 ? mapMusics[Random.Range(0, mapMusics.Length)] : null;
        if(mapMusic == null)
        {
            Debug.LogError("No map music available in the AudioManager.");
        }
    }

    // Use a method to play audio, avoiding redundancy in setting clip and playing
    private void PlayMusic(AudioClip clip)
    {
        if(clip == null)
        {
            Debug.LogWarning("Attempted to play a null audio clip.");
            return;
        }

        if(audioSource.clip == clip)
        {
            Debug.Log("Audio clip is already playing.");
            return;
        }

        Debug.Log($"Playing clip: {clip.name}");
        StopAllCoroutines();
        StartCoroutine(SmoothTransition(clip, false));
    }


    public void PlayMapMusic()
    {
        if(mapMusic == null)
        {
            Debug.LogError("Map music is not set. Cannot play map music.");
            return;
        }

        Debug.Log("Playing map music.");
        volume = 0.5f;
        PlayMusic(mapMusic);
    }

    public void PlayMainBgMusic()
    {
        volume = 1;

        PlayMusic(mainBGMusic);
    }

    public void PlayBattleBgMusic()
    {
        volume = 1;

        PlayMusic(battleBGMusic);
    }

    public void PlayWinMusic()
    {
        volume = 1;

        PlayMusic(winMusic);
    }

    public void StopMusic()
    {
        StopAllCoroutines();
        StartCoroutine(SmoothTransition(null,true));
    }

    private IEnumerator SmoothTransition(AudioClip newClip,bool stop)
    {
        var transitionDuration = 0.4f;
        float initialVolume = audioSource.volume;

        if (initialVolume!=0 && audioSource.clip!=null)
        {
            for (float t = 0; t < transitionDuration; t += Time.deltaTime)
            {
                audioSource.volume = Mathf.Lerp(initialVolume, 0, t / transitionDuration);
                yield return null;
            }
        }

        // Ensure volume is fully zeroed
        audioSource.volume = 0;
        audioSource.Stop();
        audioSource.clip = null;

        if (!stop)
        {
            // Switch to the new clip and play it
            audioSource.clip = newClip;
            audioSource.Play();

            // Fade in to the initial volume
            for (float t = 0; t < transitionDuration; t += Time.deltaTime)
            {
                audioSource.volume = Mathf.Lerp(0, volume, t / transitionDuration);
                yield return null;
            }

            // Ensure volume is fully restored
            audioSource.volume = volume;
        }
    }
}
