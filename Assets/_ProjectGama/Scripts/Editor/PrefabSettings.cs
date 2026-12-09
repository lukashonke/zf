using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using ObjectFieldAlignment = Sirenix.Utilities.Editor.ObjectFieldAlignment;

namespace _ProjectGama.Scripts.Editor
{
    public class PrefabSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Prefab Settings...")]
        private static void ShowWindow()
        {
            var window = GetWindow<PrefabSettingsWindow>();
            window.titleContent = new GUIContent("Prefab Settings");
            window.Show();
        }
        
        protected override void OnImGUI()
        {
            SirenixEditorGUI.Title("Change main parameters of all important Prefabs.", null, TextAlignment.Center, true);

            base.OnImGUI();
        }

        protected override void DrawEditor(int index)
        {
            if (MenuTree.Selection.SelectedValue is Entity e)
            {
                EditorGUILayout.BeginHorizontal(GUIStyle.none);
                SirenixEditorFields.UnityPreviewObjectField(e.gameObject, typeof(GameObject), false, 60, ObjectFieldAlignment.Left);
                SirenixEditorFields.UnityObjectField(e.name, e.gameObject, typeof(GameObject), false);
                EditorGUILayout.EndHorizontal();
            }
            
            base.DrawEditor(index);
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            tree.Config.DrawSearchToolbar = true;
            tree.Selection.SupportsMultiSelect = true;
            
            var allAssets = AssetDatabase.GetAllAssetPaths()
                        .Where(x => x.StartsWith("Assets/_ProjectGama/Prefabs"))
                        .Where(x => x.EndsWith(".prefab"))
                        .OrderBy(x => x)
                        .ToList();

            foreach (string asset in allAssets)
            {
                if (asset.Contains("Obsolete")) continue;
                
                AddAssetAtPath(tree, asset.Substring("Assets/_ProjectGama/Prefabs".Length), asset, typeof(Entity));
            }
            
            tree.EnumerateTree().AddThumbnailIcons();
            
            return tree;
        }
        
        public static IEnumerable<OdinMenuItem> AddAssetAtPath(
            OdinMenuTree tree,
            string menuItemPath,
            string assetPath,
            System.Type type)
        {
            if (!assetPath.StartsWith("assets/", StringComparison.InvariantCultureIgnoreCase))
                assetPath = "Assets/" + assetPath;
            UnityEngine.Object @object = AssetDatabase.LoadAssetAtPath(assetPath, type);

            if (@object == null)
            {
                GameObject go = (GameObject) AssetDatabase.LoadAssetAtPath(assetPath, typeof(GameObject));
                @object = go.GetEntityIncludeParent();
            }

            if (@object != null)
            {
                string name;
                SplitMenuPath(menuItemPath, out menuItemPath, out name);
                return tree.AddMenuItemAtPath(menuItemPath, new OdinMenuItem(tree, name, (object) @object));
            }

            return null;
        }
        
        private static void SplitMenuPath(string menuPath, out string path, out string name)
        {
            menuPath = menuPath.Trim('/');
            int length = menuPath.LastIndexOf('/');
            if (length == -1)
            {
                path = "";
                name = menuPath;
            }
            else
            {
                path = menuPath.Substring(0, length);
                name = menuPath.Substring(length + 1);
            }
        }
    }
}