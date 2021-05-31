using System.Linq;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;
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
        
        protected override void OnGUI()
        {
            SirenixEditorGUI.Title("Change main parameters of all important Prefabs.", null, TextAlignment.Center, true);

            base.OnGUI();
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
                        .OrderBy(x => x)
                        .ToList();
            
            //TODO kategorie

            //tree.Add("Settings", GeneralDrawerConfig.Instance);
            
            tree.AddAllAssetsAtPath("Enemies", "Assets/_ProjectGama/Prefabs/Enemies", typeof(Zombie), true, false);
            tree.AddAllAssetsAtPath("Soldiers", "Assets/_ProjectGama/Prefabs/Soldiers", typeof(Soldier), true, false);
            tree.AddAllAssetsAtPath("Structures", "Assets/_ProjectGama/Prefabs/Structures", typeof(SerializedMonoBehaviour), true, false);
            tree.AddAllAssetsAtPath("Traps", "Assets/_ProjectGama/Prefabs/Traps", typeof(Trap), true, false);
            tree.AddAllAssetsAtPath("Resources", "Assets/_ProjectGama/Prefabs/Environment/Resources", typeof(SerializedMonoBehaviour), true, false);
            tree.AddAllAssetsAtPath("Projectiles", "Assets/_ProjectGama/Prefabs/Projectiles", typeof(SerializedMonoBehaviour), true, false);
            
            tree.EnumerateTree().AddThumbnailIcons();
            
            return tree;
        }
    }
}