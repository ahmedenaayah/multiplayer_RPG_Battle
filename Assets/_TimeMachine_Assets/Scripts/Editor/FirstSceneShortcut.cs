using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public class FirstSceneShortcut : Editor
{
    // Example: Set up a shortcut for FirstScene with Ctrl + Shift + F
    [MenuItem("FirstScene/LoadEssentials %#q")] // % is Ctrl, # is Shift, and f is the key
    private static void OpenFirstScene()
    {
        // pass your game's first scene location below
        OpenScene("Assets/_Manager_Assets/Scene/LoadEssentials.unity");
    }

    private static void OpenScene(string scenePath)
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            EditorSceneManager.OpenScene(scenePath);
        }
        else
        {
            Debug.Log("Scene change canceled");
        }
    }
}
