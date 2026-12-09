using System.IO;
using InsaneScatterbrain.ScriptGraph;
using UnityEditor;
using UnityEditor.ProjectWindowCallback;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph.Editor
{
    public static class MapGraphCreateMenu
    {
        private class CreateTilemapPrefabAction : AssetCreationEndAction
        {
            public override void Action(EntityId entityId, string path, string resourceFile)
            {
                var gameObject = new GameObject();
                gameObject.AddComponent<MapGraphTilemapPrefab>();
                PrefabUtility.SaveAsPrefabAsset(gameObject, path);
                DestroyImmediate(gameObject);
            }
        }
        
        private static string CurrentProjectPath()
        {
            if (Selection.activeObject == null) return "Assets";
            
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            
            return Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        }

        [MenuItem("Assets/Create/Map Graph/Map Graph", priority = 0)]
        private static void CreateMapGraph() => MapGraphAsset.Create<MapGraphGraph>("Map Graph");
        
        [MenuItem("Assets/Create/Map Graph/Named Color Set", priority = 0)]
        private static void CreateNamedColorSet() => MapGraphAsset.Create<NamedColorSet>("Named Color Set");
        
        [MenuItem("Assets/Create/Map Graph/Prefab Set", priority = 0)]
        private static void CreatePrefabSet() => MapGraphAsset.Create<PrefabSet>("Prefab Set");
        
        [MenuItem("Assets/Create/Map Graph/Tileset", priority = 0)]
        private static void CreateTileset() => MapGraphAsset.Create<Tileset>("Tileset");

        [MenuItem("Assets/Create/Map Graph/Tilemap Set", priority = 0)]
        private static void CreateTilemapSet() => MapGraphAsset.Create<TilemapSet>("Tilemap Set");
        
        [MenuItem("Assets/Create/Map Graph/Tilemap Prefab", priority = 0)]
        private static void CreateTilemapPrefabMenu()
        {
            var createAction = ScriptableObject.CreateInstance<CreateTilemapPrefabAction>();
            var path = Path.Combine(CurrentProjectPath(), "Tilemap Prefab.prefab");

            ProjectWindowUtil.StartNameEditingIfProjectWindowExists(EntityId.None, createAction, path, EditorGUIUtility.FindTexture("Prefab Icon"), null);
        }

        [MenuItem("GameObject/Map Graph/Graph Runner", priority = 49)]
        private static void CreateGraphRunner()
        {
            var gameObject = new GameObject($"Graph Runner");
            gameObject.AddComponent<ScriptGraphRunner>();
            Selection.activeGameObject = gameObject;
        }
    }
}