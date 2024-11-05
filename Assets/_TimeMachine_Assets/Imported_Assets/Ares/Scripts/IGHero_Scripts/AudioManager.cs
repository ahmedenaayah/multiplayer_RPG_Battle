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
        // Implement Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // Return immediately if instance already exists
        }

        // Initialize AudioSource in Awake to avoid multiple AddComponent calls
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 1.0f;
        volume = audioSource.volume;

        mapMusic = mapMusics[Random.Range(0, mapMusics.Length)];
    }
     
    // Use a method to play audio, avoiding redundancy in setting clip and playing
    private void PlayMusic(AudioClip clip)
    {
        if (clip == null || audioSource.clip == clip) return; // Avoid replaying the same clip
      
        StopAllCoroutines();
        StartCoroutine(SmoothTransition(clip, false)); 
    }

    public void PlayMapMusic()
    {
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
