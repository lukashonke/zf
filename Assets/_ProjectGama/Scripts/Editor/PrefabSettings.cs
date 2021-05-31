using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    public class PrefabSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Prefab Settings")]
        private static void ShowWindow()
        {
            var window = GetWindow<PrefabSettingsWindow>();
            window.titleContent = new GUIContent("Prefab Settings");
            window.Show();
        }
        
        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            tree.Selection.SupportsMultiSelect = false;
            
            var allAssets = AssetDatabase.GetAllAssetPaths()
                        .Where(x => x.StartsWith("Assets/"))
                        .OrderBy(x => x)
                        .ToList();
            
            //TODO kategorie

            //tree.Add("Settings", GeneralDrawerConfig.Instance);
            
            tree.AddAllAssetsAtPath("Prefabs", "Assets/_ProjectGama/Prefabs/", typeof(MonoBehaviour), true, true);
            
            return tree;
        }
    }
}