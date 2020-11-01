#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Scriptable;
using UnityEditor;
using UnityEngine;

namespace Assets.CustomEditor
{
    
    [UnityEditor.CustomEditor(typeof(ExampleSettings),true)] // 1
    public class ExampleSettingsEditor : Editor
    {
        public override void OnInspectorGUI() 
        {
            base.OnInspectorGUI();
            EditorGUI.BeginDisabledGroup(serializedObject.isEditingMultipleObjects);
            if (GUILayout.Button("Test Method")) // 5
            {
                ((ExampleSettings) target).TestMethod();
            }
            EditorGUI.EndDisabledGroup();
        }
    }
    
}
#endif
