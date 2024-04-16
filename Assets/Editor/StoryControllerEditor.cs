using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System;

[CustomEditor(typeof(StoryController))]
public class StoryControllerEditor : Editor
{
    

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        StoryController script = (StoryController)target;

        EditorGUI.BeginChangeCheck();

        if (GUILayout.Button("Add New Tab"))
        {
            script.tabs.Add(new TabContent());
        }


        // Check if the list is initialized
        foreach (TabContent tab in script.tabs)
        {

            if (script.tabs != null)
            {
                EditorGUILayout.LabelField("Story Line: "+tab.tabName);
                for (int i = 0; i < tab.texts.Count; i++)
                {
                    tab.texts[i] = EditorGUILayout.TextArea(tab.texts[i], GUILayout.Height(200));

                }



            }


            // Larger text area for each story line

        
        }

        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(script);
        }
        DrawDefaultInspector();

        //// Optionally add controls to add/remove story lines
        //if (GUILayout.Button("Add New Line"))
        //{
        //    script.storyLines.Add("");
        //}
    }

}

