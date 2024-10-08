using UnityEngine;

/// <summary>Represents a draggable line in 2D space.</summary>
public class DragLine : MonoBehaviour
{
    public GesturesHandler gesturesHandler;
    public SpriteRenderer colliderSprite;

    /// <summary>Handles the mouse down event.</summary>
    /// <remarks>Initializes the gesture handler with the collider sprite.</remarks>
    private void OnMouseDown()
    {
        gesturesHandler.InitializeGesture(colliderSprite);
    }

    /// <summary>Handles the mouse up event.</summary>
    /// <remarks>
    /// This method is called when the user releases the mouse button.
    /// It checks if any buttons should be enabled based on the current state of the application.
    /// </remarks>
    private void OnMouseUp()
    {
        gesturesHandler.CheckForEnablingButtons();
    }
}
