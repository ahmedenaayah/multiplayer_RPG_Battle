using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip mainBGMusic;
    [SerializeField] private AudioClip battleBGMusic;
    [SerializeField] private AudioClip winMusic;

    private AudioSource audioSource;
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

    }

    private void Start()
    {
        if (GoogleAdsManager.Instance)
        {
            GoogleAdsManager.Instance.SetAudiosHolder(gameObject);
        }
    }

    // Use a method to play audio, avoiding redundancy in setting clip and playing
    private void PlayMusic(AudioClip clip)
    {
        if (audioSource.clip == clip) return; // Avoid replaying the same clip
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void PlayMainBgMusic()
    {
        PlayMusic(mainBGMusic);
    }

    public void PlayBattleBgMusic()
    {
        PlayMusic(battleBGMusic);
    }

    public void PlayWinMusic()
    {
        PlayMusic(winMusic);
    }

    public void StopMusic()
    {
        audioSource.Stop();
        audioSource.clip = null; // Clear clip to release resources
    }
}
