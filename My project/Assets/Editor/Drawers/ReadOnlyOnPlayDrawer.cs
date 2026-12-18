using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ReadOnlyOnPlayAttribute))]
public class ReadOnlyOnPlayDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (!Application.isPlaying)
        { 
            EditorGUI.PropertyField(position, property, label, true);
            return;
        }
        
        GUI.enabled = false;
        EditorGUI.PropertyField(position, property, label, true);
        GUI.enabled = true;
    }
}