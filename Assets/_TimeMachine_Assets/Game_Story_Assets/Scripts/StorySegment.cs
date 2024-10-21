using UnityEngine;

[System.Serializable]
public class StorySegment
{
   public Texture image; // Image to display
    public AudioClip audioClip; // Voice-over audio
    [TextArea(2, 1)] public string text; // Story text
    public bool shake = false;
    public float delay = 0.6f; // Delay before the segment starts (in seconds)
}