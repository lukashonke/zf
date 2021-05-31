using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    public class SceneSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Scene Settings")]
        private static void ShowWindow()
        {
            var window = GetWindow<SceneSettingsWindow>();
            window.titleContent = new GUIContent("Scene Settings");
            window.Show();
        }
        
        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            
            tree.Add("Level Settings", Gamesystem.Instance.currentLevelSettings);
            
            return tree;
        }
    }
}