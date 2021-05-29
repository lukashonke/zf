using System;
using System.Text;
using System.Threading.Tasks;
using Tessera;
using UnityEditor;
using UnityEngine;

namespace Tessera
{
    [CustomEditor(typeof(MirrorConstraint))]
    public class MirrorConstraintEditor : Editor
    {
        TileListUtil tileListX;
        TileListUtil tileListY;
        TileListUtil tileListZ;

        public void OnEnable()
        {
            tileListX = new TileListUtil(((TesseraConstraint)target).GetComponent<TesseraGenerator>(), "X-Symmetric Tiles", serializedObject.FindProperty("symmetricTilesX"), allowSingleTile: false, allowList: false);
            tileListY = new TileListUtil(((TesseraConstraint)target).GetComponent<TesseraGenerator>(), "Y-Symmetric Tiles", serializedObject.FindProperty("symmetricTilesY"), allowSingleTile: false, allowList: false);
            tileListZ = new TileListUtil(((TesseraConstraint)target).GetComponent<TesseraGenerator>(), "Z-Symmetric Tiles", serializedObject.FindProperty("symmetricTilesZ"), allowSingleTile: false, allowList: false);
        }

        public override void OnInspectorGUI()
        {
            var generator = ((TesseraConstraint)target).GetComponent<TesseraGenerator>();
            var cellType = generator.CellType;
            serializedObject.Update();
            var hasSymmetricTilesProperty = serializedObject.FindProperty("hasSymmetricTiles");
            var axisProperty = serializedObject.FindProperty("axis");
            if (cellType is CubeCellType)
            {
                EditorGUI.BeginChangeCheck();
                axisProperty.enumValueIndex = EditorGUILayout.IntPopup(axisProperty.enumValueIndex, new[] { "X", "Y", "Z" }, new[] { (int)MirrorConstraint.Axis.X, (int)MirrorConstraint.Axis.Y, (int)MirrorConstraint.Axis.Z });
                EditorGUILayout.PropertyField(hasSymmetricTilesProperty, new GUIContent("Override Symmetric Tiles"));
                if (EditorGUI.EndChangeCheck())
                {
                    serializedObject.ApplyModifiedProperties();
                    ((MirrorConstraint)target).SetSymmetricTiles();
                    serializedObject.Update();
                }
                if (hasSymmetricTilesProperty.boolValue)
                {
                    tileListX.Draw();
                    tileListY.Draw();
                    tileListZ.Draw();
                }
                else
                {
                    EditorGUILayout.HelpBox("Symmetric tiles autodetected.", MessageType.Info);
                }
            }
            else if (cellType is HexPrismCellType)
            {
                axisProperty.enumValueIndex = EditorGUILayout.IntPopup(axisProperty.enumValueIndex, new[] { "X", "Z - x", "Z + x" }, new[] { (int)MirrorConstraint.Axis.X, (int)MirrorConstraint.Axis.Z, (int)MirrorConstraint.Axis.W });
                EditorGUILayout.HelpBox("Symmetric tiles autodetected.", MessageType.Info);
            }
            else if (cellType is TrianglePrismCellType)
            {
                axisProperty.enumValueIndex = EditorGUILayout.IntPopup(axisProperty.enumValueIndex, new[] { "X" }, new[] { (int)MirrorConstraint.Axis.X });
                EditorGUILayout.HelpBox("Symmetric tiles autodetected.", MessageType.Info);
            }
            else
            {
                throw new Exception();
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
