using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Responsive Camera Scaler
/// </summary>
public class CameraAspectRatioScaler : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;

    /// <summary>
    /// Reference Resolution like 1920x1080
    /// </summary>
    private Vector2 ReferenceResolution;

    /// <summary>
    /// Zoom factor to fit different aspect ratios
    /// </summary>
    [HideInInspector] public Vector3 ZoomFactor = Vector3.one;

    /// <summary>
    /// Design time position
    /// </summary>
    [HideInInspector]
    public Vector3 OriginPosition;
    private Transform camerTransform;
    [SerializeField] private CanvasScaler canvasScaler;

    /// <summary>
    /// Start
    /// </summary>
    private void Start()
    {
        ReferenceResolution = canvasScaler.referenceResolution;
        camerTransform = mainCamera.transform;
        OriginPosition = camerTransform.position;

        var identifier = SystemInfo.deviceModel;
        if (identifier.StartsWith("iPhone"))
        {
            // iPhone logic
            //UpdateScale(23, 45);
        }
        else if (identifier.StartsWith("iPad"))
        {
            // iPad logic
            //UpdateScale(23, 45);

        }
        else
        {
            // Mac logic?
        }
    }

    /// <summary>
    /// Update per Frame
    /// </summary>
    private void Update()
    {

        if (ReferenceResolution.y == 0 || ReferenceResolution.x == 0)
        {
            return;
        }

        var refRatio = ReferenceResolution.x / ReferenceResolution.y;
        var ratio = (float)Screen.width / (float)Screen.height;

        camerTransform.position = OriginPosition + camerTransform.forward * (1f - refRatio / ratio) * ZoomFactor.z
                                            + camerTransform.right * (1f - refRatio / ratio) * ZoomFactor.x
                                            + camerTransform.up * (1f - refRatio / ratio) * ZoomFactor.y;
    }

    public void UpdateScale(float xScale, float yScale)
    {
        OriginPosition = new Vector3(xScale, yScale, OriginPosition.z);
    }
}
