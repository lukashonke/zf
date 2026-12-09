using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    public class GameSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Game Settings...")]
        private static void ShowWindow()
        {
            var window = GetWindow<GameSettingsWindow>();
            window.titleContent = new GUIContent("Game Settings");
            window.Show();
        }
        
        protected override void OnImGUI()
        {
            SirenixEditorGUI.Title("Change game-wide parameters (not specific to current scene).", null, TextAlignment.Center, true);

            base.OnImGUI();
        }
        
        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            tree.Config.DrawSearchToolbar = true;
            tree.Selection.SupportsMultiSelect = false;
            
            tree.AddAllAssetsAtPath(null, "Assets/_ProjectGama/Settings/", typeof(ScriptableObject), true, false);
            
            return tree;
        }
    }
}