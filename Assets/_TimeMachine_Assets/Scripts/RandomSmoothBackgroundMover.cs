using UnityEngine;

public class SmoothRandomBackgroundMover : MonoBehaviour

{
    public float panSpeed = 0.5f;  // Speed of panning
    public float zoomSpeed = 0.05f; // Speed of zooming
    public float zoomFactor = 0.02f; // Amount of zoom per cycle
    private Vector3 originalScale; // Original scale of the image
    [SerializeField] public Vector2 movementRange = new Vector2(5f, 17f); // Range of movement in x and y

    void Start()
    {
        originalScale = transform.localScale; // Store the original scale of the image
    }

    void Update()
    {
        PanAndZoom();
    }

    private void PanAndZoom()
    {
        // Calculate new position
        float newX = Mathf.Sin(Time.time * panSpeed) * movementRange.x;
        float newY = Mathf.Cos(Time.time * panSpeed) * movementRange.y;

        // Apply new position
     //   transform.position = new Vector3(newX, newY, transform.position.z);

        // Calculate new scale for zoom effect
        float scaleChange = Mathf.Sin(Time.time * zoomSpeed) * zoomFactor;
        transform.localScale = originalScale + new Vector3(scaleChange, scaleChange, 0);
    }
}
