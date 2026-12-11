using Assets._ProjectGama.Scripts.Mono.Scenarios;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    [CustomEditor(typeof(MapgenSceneSettings))]
    public class MapgenSceneSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var settings = (MapgenSceneSettings) target;

            EditorGUILayout.Space();
            if (settings.mapGenGraphRunner != null && GUILayout.Button("Generate MapGen Tilemap", GUILayout.Height(32))) settings.GenerateMapGenTilemap();
            if (GUILayout.Button("Process MapGen Tilemap", GUILayout.Height(32))) settings.ProcessMapGenTilemap();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Toggle MapGen Tilemap")) settings.ToggleMapGenTilemap();
                if (GUILayout.Button("Clear Generated Objects")) settings.ClearGeneratedGameobjects();
                if (GUILayout.Button("Clear MapGen Tilemap")) settings.ClearMapGenTilemap();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Toggle Monsters")) settings.ToggleMonsters();
                if (GUILayout.Button("Random Rotate Objects")) settings.RandomRotateObjects();
            }
        }
    }
}
