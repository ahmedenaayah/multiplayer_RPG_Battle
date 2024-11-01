using UnityEngine;

/// <summary>
/// Manages audio sources based on ad status.
/// </summary>
/// <remarks>
/// This class enables or disables audio sources when an ad is opened or closed, depending on the music settings.
/// </remarks>
/// <author>Mohd Sufeyan</author>
/// <date>2024-07-26</date>
public class Ads_UI_Manager
{
    private AudioSource[] audioSources;
    public GameObject audiosHolder;
    /// <summary>
    /// Called when an ad is opened or closed.
    /// </summary>
    /// <param name="adStatus">True if an ad is opened, false if an ad is closed.</param>
    public void OnAdsOpenedClosed(bool adStatus)
    {
        // If music is turned off (represented by '2'), do nothing
        /*   if (PlayerPrefs.GetInt("music") == 2)
           {
               return;
           }
          */
        // If the ad is opened, get audio sources from the MusicPlayingScript instance
        if (adStatus)
        {
            if (audiosHolder != null)
            {
                audioSources = audiosHolder.GetComponents<AudioSource>();
            }
        }
      
        // Update audio sources status based on ad status
        AudioStatus(!adStatus);
    }

    /// <summary>
    /// Sets the enabled status of all audio sources.
    /// </summary>
    /// <param name="status">True to enable audio sources, false to disable.</param>
    private void AudioStatus(bool status)
    {
        if (audioSources != null)
        {
            foreach (var audio in audioSources)
            {
                if (audio != null)
                {
                    audio.enabled = status;
                }
            }
        }
    }
}
