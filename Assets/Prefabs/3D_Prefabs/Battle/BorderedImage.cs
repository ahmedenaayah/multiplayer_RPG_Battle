using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BorderedImage : MonoBehaviour
{
    public Color borderColor = Color.black;
    public float borderWidth = 4.0f;

    private Image image;
    private GameObject borderObject;

    void Start()
    {
        image = GetComponent<Image>();
        AddBorder();
    }

    void AddBorder()
    {
        if (borderObject != null) return;

        // Create a new GameObject for the border
        borderObject = new GameObject("Border");
        borderObject.transform.SetParent(transform, false);
        borderObject.transform.SetAsFirstSibling(); // Put it behind the main image

        var borderImage = borderObject.AddComponent<Image>();
        borderImage.sprite = image.sprite;
        borderImage.type = Image.Type.Sliced;
        borderImage.color = borderColor;

        // Adjust the size to create a border effect
        RectTransform rect = borderObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(borderWidth, borderWidth);
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.offsetMin = new Vector2(-borderWidth, -borderWidth);
        rect.offsetMax = new Vector2(borderWidth, borderWidth);
    }
}
