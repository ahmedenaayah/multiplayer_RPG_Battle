using System.Collections.Generic;
using Ares;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HeroesData))]
public class HeroesDataEditor : Editor
{
    SerializedProperty boyFighterDataProp;
    SerializedProperty characterDataProp;
    SerializedProperty itemsDataProp;
    SerializedProperty consumableItemsProp;
    SerializedProperty afflictionsDictionaryProp; // Renamed from afflictionsDictionaryArrayProp

    void OnEnable()
    {
        // Bind the serialized properties
        boyFighterDataProp = serializedObject.FindProperty("boyFighter");
        characterDataProp = serializedObject.FindProperty("characterData");
        itemsDataProp = serializedObject.FindProperty("itemsData");
        consumableItemsProp = serializedObject.FindProperty("consumable_Items");
        afflictionsDictionaryProp = serializedObject.FindProperty("afflictionsDictionary");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update(); // Load the current values from the serialized object into the editor

        EditorGUILayout.PropertyField(boyFighterDataProp, true);
        EditorGUILayout.PropertyField(characterDataProp, true);
        EditorGUILayout.PropertyField(itemsDataProp, true);
        EditorGUILayout.PropertyField(consumableItemsProp, true);

        // Managing the dictionary
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Afflictions Dictionary", EditorStyles.boldLabel);

        SerializedProperty keysProp = afflictionsDictionaryProp.FindPropertyRelative("keys");
        SerializedProperty valuesProp = afflictionsDictionaryProp.FindPropertyRelative("values");

        for (int j = 0; j < keysProp.arraySize; j++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(keysProp.GetArrayElementAtIndex(j), new GUIContent("Key"));
            EditorGUILayout.PropertyField(valuesProp.GetArrayElementAtIndex(j), new GUIContent("Value"));
            if (GUILayout.Button("Remove Affliction"))
            {
                keysProp.DeleteArrayElementAtIndex(j);
                valuesProp.DeleteArrayElementAtIndex(j);
                return; // Exit the method to prevent further editing this frame
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Add New Affliction"))
        {
            keysProp.InsertArrayElementAtIndex(keysProp.arraySize);
            valuesProp.InsertArrayElementAtIndex(valuesProp.arraySize);
            keysProp.GetArrayElementAtIndex(keysProp.arraySize - 1).enumValueIndex = (int)AfflictionData.AfflictionType.None; // Default type
        }

        serializedObject.ApplyModifiedProperties(); // Apply any changes made during the GUI to the actual target object
    }
}

