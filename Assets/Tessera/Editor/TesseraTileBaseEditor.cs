using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Tessera
{
    [CustomEditor(typeof(TesseraTileBase), true)]
    [CanEditMultipleObjects]
    public class TesseraTileBaseEditor : Editor
    {
        void OnEnable()
        {
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var tileBase = (TesseraTileBase)target;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("palette"));
            //EditorGUILayout.PropertyField(serializedObject.FindProperty("faceDetails"));
            //EditorGUILayout.PropertyField(serializedObject.FindProperty("offsets"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("center"));
            if (tileBase.CellType is HexPrismCellType)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tileSize").FindPropertyRelative("x"), new GUIContent("Hex Tile Size"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tileSize").FindPropertyRelative("y"), new GUIContent("Tile Height"));
            }
            else if (tileBase.CellType is TrianglePrismCellType)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tileSize").FindPropertyRelative("x"), new GUIContent("Triangle Tile Size"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tileSize").FindPropertyRelative("y"), new GUIContent("Tile Height"));
            }
            else
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tileSize"));
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty("rotatable"));
            if (serializedObject.targetObjects.Cast<TesseraTileBase>().Any(t => t.rotatable) && tileBase.CellType is CubeCellType)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("rotationGroupType"));
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty("reflectable"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("instantiateChildrenOnly"));

            var meshFilter = tileBase.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
            {
                if (meshFilter.sharedMesh.hideFlags == HideFlags.HideAndDontSave)
                {
                    if (TesseraGeneratorEditor.HelpBoxWithButton("Mesh is flagged as HideAndDontSave", "Save it", MessageType.Info))
                    {
                        foreach(var t in targets)
                        {
                            foreach (var mf in ((TesseraTileBase)t).GetComponents<MeshFilter>())
                            {
                                meshFilter.sharedMesh.hideFlags = HideFlags.None;
                            }
                        }
                    }
                }
            }


            serializedObject.ApplyModifiedProperties();

            GUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel("Paint");
            EditorGUILayout.EditorToolbar(TesseraTileEditorToolBase.tile3dEditorTools);
            GUILayout.EndHorizontal();
        }
    }
}