using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MyComponent))]
public class MyComponentEditor : Editor
{
    private string[] options = new string[] { "Option 1", "Option 2", "Option 3" };
    private int selectedIndex = 0;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // Cast the target object to MyComponent
        MyComponent myComponent = (MyComponent)target;

        // Display the dropdown menu in the Inspector panel
        selectedIndex = EditorGUILayout.Popup("Select an Option", selectedIndex, options);

        // Update the selected index in the MyComponent script
        myComponent.selectedIndex = selectedIndex;
    }
}



public class MyComponent : MonoBehaviour
{
    // Define an array of string options
    private string[] options = new string[] { "Option 1", "Option 2", "Option 3" };

    // Variable to store the selected index
    public int selectedIndex = 0;

    void OnGUI()
    {
        // Display the dropdown menu in the inspector panel
        selectedIndex = EditorGUILayout.Popup("Select an Option", selectedIndex, options);
    }
}
