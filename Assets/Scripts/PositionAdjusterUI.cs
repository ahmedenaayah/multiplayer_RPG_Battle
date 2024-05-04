using UnityEngine;
using UnityEngine.UI;

public class PositionAdjusterUI : MonoBehaviour
{
    public Camera mainCamera;
    public Transform modelTransform; // Your 3D model's transform
    public Transform referenceTransform; // Your 2D background Image component

    void Update()
    {
        // Convert the model's world position to screen position
        Vector3 reference = mainCamera.WorldToScreenPoint(referenceTransform.position);

        //// Get the RectTransform of the background image
        //RectTransform backgroundRect = backgroundImage.rectTransform;

        //// Calculate the position of the background image's center in screen space
        //Vector3 backgroundCenter = new Vector3(
        //    backgroundRect.position.x + backgroundRect.rect.width / 2,
        //    backgroundRect.position.y + backgroundRect.rect.height / 2,
        //    0f
        //);

        //// Adjust the model's position based on the background's size and position
        //Vector3 adjustedPosition = new Vector3(
        //    (modelScreenPosition.x - backgroundCenter.x) / backgroundRect.rect.width,
        //    (modelScreenPosition.y - backgroundCenter.y) / backgroundRect.rect.height,
        //    modelTransform.position.z // Keep the original z position
        //);

        // Apply the adjusted position to the model
        modelTransform.position = mainCamera.ScreenToWorldPoint(reference);
    }
}
