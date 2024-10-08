using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class RelativeTextSize : MonoBehaviour
{
    [SerializeField, Range(.01f, .2f)] private float size;

#if UNITY_EDITOR
    [SerializeField] private bool updateInEditor;
#endif

    private void Awake()
    {
        GetComponent<Text>().fontSize = (int)(Camera.main.pixelHeight * size);
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (updateInEditor && !Application.isPlaying)
        {
            GetComponent<Text>().fontSize = (int)(Camera.main.pixelHeight * size);
        }
    }
#endif
}
