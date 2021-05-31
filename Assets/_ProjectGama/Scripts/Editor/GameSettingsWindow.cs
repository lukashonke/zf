using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    public class GameSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Game Settings")]
        private static void ShowWindow()
        {
            var window = GetWindow<GameSettingsWindow>();
            window.titleContent = new GUIContent("Game Settings");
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

            //tree.Add("Settings", GeneralDrawerConfig.Instance);
            tree.AddAllAssetsAtPath("Settings", "Assets/_ProjectGama/Settings/", typeof(ScriptableObject), true, true);
            
            return tree;
        }
    }
}