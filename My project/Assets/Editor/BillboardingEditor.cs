using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Billboarding))]
public class BillboardingEditor : Editor
{
    private Billboarding _script;
    
    private void OnEnable()
    {
        _script = (Billboarding)target;
    }

    public override void OnInspectorGUI()
    {
        if (Application.isPlaying && GUILayout.Button("Reset Bill Boarding Rotation"))
        {
            _script.UpdateBillboarding();
        }
    }
}