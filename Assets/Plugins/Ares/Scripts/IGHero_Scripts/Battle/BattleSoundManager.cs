using UnityEngine;

public class BattleSoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip battleBackgroundMusicClip;
    [SerializeField] private AudioClip battleButtonClickSfxClip;

    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;

    public static BattleSoundManager Instance { get; private set; }

    private void Awake()
    {
        InitReferences();
    }
    private void InitReferences()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        musicAudioSource.clip = battleBackgroundMusicClip;
        musicAudioSource.loop = true;
        sfxAudioSource.clip = battleButtonClickSfxClip;

        musicAudioSource.playOnAwake = false;
        sfxAudioSource.playOnAwake = false;

        SetVolumes();
    }
    public void SetVolumes()
    {
        musicAudioSource.volume = PlayerPrefsConfiguration.GetMusicVolume(PlayerPrefsConfiguration.currentPlayerId);
        sfxAudioSource.volume = PlayerPrefsConfiguration.GetSfxVolume(PlayerPrefsConfiguration.currentPlayerId);
    }
    public void PlayBattleBackgroundMusic()
    {
        musicAudioSource.Play();
    }
    public void StopBattleBackgroundMusic()
    {
        musicAudioSource.Stop();
    }
    public void PlayOneShotBattleButtonClick()
    {
        sfxAudioSource.PlayOneShot(battleButtonClickSfxClip);
    }
}
