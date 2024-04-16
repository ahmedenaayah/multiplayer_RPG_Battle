using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(StoryController))]
public class StoryControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector
        DrawDefaultInspector();

        StoryController script = (StoryController)target;

        // Check if the list is initialized
        if (script.storyLines == null)
            script.storyLines = new List<string>();

        // Larger text area for each story line
        EditorGUI.BeginChangeCheck();
        for (int i = 0; i < script.storyLines.Count; i++)
        {
            EditorGUILayout.LabelField("Story Line " + (i + 1));
            script.storyLines[i] = EditorGUILayout.TextArea(script.storyLines[i], GUILayout.Height(100));
        }
        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(script);
        }

        // Optionally add controls to add/remove story lines
        if (GUILayout.Button("Add New Line"))
        {
            script.storyLines.Add("");
        }
    }
}
