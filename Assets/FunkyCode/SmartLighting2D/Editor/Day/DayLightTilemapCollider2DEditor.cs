using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using LightingTilemapCollider;

#if UNITY_2017_4_OR_NEWER

[CustomEditor(typeof(DayLightTilemapCollider2D))]
public class DayLightTilemapCollider2DEditor : Editor {
    

    override public void OnInspectorGUI() {
        DayLightTilemapCollider2D script = target as DayLightTilemapCollider2D;

		script.tilemapType = (MapType)EditorGUILayout.EnumPopup("Tilemap Type", script.tilemapType);

        EditorGUILayout.Space();

        switch(script.tilemapType) {
			case MapType.UnityRectangle:
				script.rectangle.shadowType = (LightingTilemapCollider.Rectangle.ShadowType)EditorGUILayout.EnumPopup("Shadow Type", script.rectangle.shadowType);
				
				EditorGUI.BeginDisabledGroup(script.rectangle.shadowType == LightingTilemapCollider.Rectangle.ShadowType.None);

				script.shadowLayer = EditorGUILayout.Popup("Shadow Layer (Day)", script.shadowLayer, Lighting2D.Profile.layers.lightLayers.GetNames());
				
				switch(script.rectangle.shadowType) {
					case LightingTilemapCollider.Rectangle.ShadowType.Grid:
					case LightingTilemapCollider.Rectangle.ShadowType.SpriteCustomPhysicsShape:
						script.shadowTileType = (ShadowTileType)EditorGUILayout.EnumPopup("Shadow Tile Type", script.shadowTileType);
					break;
				}

				EditorGUI.EndDisabledGroup();

				EditorGUILayout.Space();

				script.rectangle.maskType = (LightingTilemapCollider.Rectangle.MaskType)EditorGUILayout.EnumPopup("Mask Type", script.rectangle.maskType);
				
				EditorGUI.BeginDisabledGroup(script.rectangle.maskType == LightingTilemapCollider.Rectangle.MaskType.None);

				//if (script.rectangle.maskType == LightingTilemapCollider.Rectangle.MaskType.BumpedSprite) {
				//	GUIBumpMapMode.Draw(script.bumpMapMode);
				//}

				EditorGUI.EndDisabledGroup();

			break;

			case MapType.UnityIsometric:
			break;


			case MapType.UnityHexagon:
			break;

			case MapType.SuperTilemapEditor:
				script.superTilemapEditor.shadowType = (SuperTilemapEditorSupport.TilemapCollider2D.ShadowType)EditorGUILayout.EnumPopup("Shadow Type", script.superTilemapEditor.shadowType);
			
				script.shadowLayer = EditorGUILayout.Popup("Shadow Layer (Day)", script.shadowLayer, Lighting2D.Profile.layers.lightLayers.GetNames());
				
				EditorGUILayout.Space();

				script.superTilemapEditor.maskType = (SuperTilemapEditorSupport.TilemapCollider2D.MaskType)EditorGUILayout.EnumPopup("Mask Type", script.superTilemapEditor.maskType);
				
				EditorGUI.BeginDisabledGroup(script.superTilemapEditor.maskType == SuperTilemapEditorSupport.TilemapCollider2D.MaskType.None);
				
				script.maskLayer = EditorGUILayout.Popup("Mask Layer (Day)", script.maskLayer, Lighting2D.Profile.layers.lightLayers.GetNames());
				
				if (script.superTilemapEditor.maskType == SuperTilemapEditorSupport.TilemapCollider2D.MaskType.BumpedSprite) {
					GUIBumpMapMode.Draw(serializedObject, script);
				}

				
				EditorGUI.EndDisabledGroup();
			break;
		}

		EditorGUILayout.Space();

        UpdateCollisions(script);

		if (GUI.changed) {
			script.Initialize();
			
            if (EditorApplication.isPlaying == false) {
				
				
				EditorUtility.SetDirty(target);
            	EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
			}
		}
    }

    static void UpdateCollisions(DayLightTilemapCollider2D script) {
		if (GUILayout.Button("Update")) {
			// CustomPhysicsShapeManager.Clear();
			
			script.Initialize();

			//LightingSource2D.ForceUpdateAll();
			LightingManager2D.ForceUpdate();
		}
	}
}

#endif