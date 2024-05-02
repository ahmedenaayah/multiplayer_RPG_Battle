using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// holds speed bar information
/// </summary>
public class Speed : MonoBehaviour
{
    public int actorId;
    public int speed;
    public Image actorIcon;
    public Image actorImage;
    public Button button;
    //public GameObject highlightObject;
    public BlinkingImage blinkingImage;
    public bool actorExit;
    public bool actorTurn;
    public Ares.Actor actor;
}
