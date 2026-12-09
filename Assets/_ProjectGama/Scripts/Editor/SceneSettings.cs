using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    public class SceneSettingsWindow : OdinMenuEditorWindow
    {
        [MenuItem("Gama/Scene Settings...")]
        private static void ShowWindow()
        {
            var window = GetWindow<SceneSettingsWindow>();
            window.titleContent = new GUIContent("Scene Settings");
            window.Show();
        }
        
        protected override void OnImGUI()
        {
            SirenixEditorGUI.Title("Change scene-specific parameters.", null, TextAlignment.Center, true);

            base.OnImGUI();
        }
        
        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree();
            tree.Config.DrawSearchToolbar = true;
            
            tree.Add("Scenario Settings", Gamesystem.Instance.scenarioSettings);
            tree.Add("Start Settings", Gamesystem.Instance.StartSettings);
            tree.Add("Attack Settings [OBSOLETE]", Gamesystem.Instance.AttackSettings);
            tree.Add("Scene MapGen Settings", Gamesystem.Instance.MapGenSceneSettings);
            tree.Add("Constants", Gamesystem.Instance.upgradableConstants);
            
            return tree;
        }
    }
}