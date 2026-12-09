using System;
using InsaneScatterbrain.ScriptGraph;
using InsaneScatterbrain.ScriptGraph.Editor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph.Editor
{
    /// <summary>
    /// Custom inspector for the map graph assets.
    /// </summary>
    [CustomEditor(typeof(MapGraphGraph), true)]
    public class MapGraphEditor : UnityEditor.Editor
    {
        private string newInParameterName;
        private int newInTypeIndex;
        
        private string newOutParameterName;
        private int newOutTypeIndex;
        
        private MapGraphGraph graph;
        private Type[] inputTypes;
        private Type[] outputTypes;

        private bool changed;

        private InputParametersList inputParametersList;
        private OutputParametersList outputParametersList;

        private void OnEnable()
        {
            graph = (MapGraphGraph) target;

            inputParametersList = new InputParametersList(graph.InputParameters, graph);
            outputParametersList = new OutputParametersList(graph.OutputParameters, graph);
        }

        private void OnDisable()
        {
            inputParametersList.Dispose();
            outputParametersList.Dispose();
        }

        public override void OnInspectorGUI()
        {
            changed = false;

            EditorGUI.BeginChangeCheck();

            graph.NamedColorSet = (NamedColorSet) EditorGUILayout.ObjectField("Named Color Set", graph.NamedColorSet,
                typeof(NamedColorSet), false);
            
            GUILayout.Space(20);

            graph.CanBeAddedAsNode = EditorGUILayout.Toggle(
                new GUIContent(
                    "Show in node menu",
                    "Enabling this will add this graph to the node creation menu, so it can be used as a sub graph."),
                graph.CanBeAddedAsNode);

            if (graph.CanBeAddedAsNode)
            {
                graph.NodePath = EditorGUILayout.TextField(new GUIContent("Menu Path",
                    "The path at which it is placed in the node creation menu"), graph.NodePath).Trim(' ', '/');
            }
            
            if (EditorGUI.EndChangeCheck())
            {
                changed = true;
            }

            GUILayout.Space(20);

            inputParametersList.DoLayoutList();
            
            GUILayout.Space(20);
            
            outputParametersList.DoLayoutList();

            GUILayout.Space(20);
            
            var bigButtonStyle = new GUIStyle(EditorStyles.miniButton)
            {
                fixedHeight = 40, 
                fontSize = 14
            };

            if (GUILayout.Button("Open in graph editor", bigButtonStyle))
            {
                var window = ScriptGraphViewWindow.CreateGraphViewWindow(graph);
                window.Load(graph);
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button(new GUIContent(
                "Add to scene", 
                "Adds a new game object with a Graph Runner component to the current scene and assigns this graph to it.")))
            {
                var gameObject = new GameObject($"{graph.name} Runner");
                var runner = gameObject.AddComponent<ScriptGraphRunner>();
                runner.GraphProcessor.Graph = graph;
            }
            
            if (changed && ScriptGraphViewWindow.Contains(graph))
            {
                // If anything changed to the graph, and it's opened in the editor, reload the editor.
                ScriptGraphViewWindow.Get(graph).Reload();
            }
        }

        [OnOpenAsset(0)]
        public static bool OnOpenMapGraph(EntityId instanceId, int line)
        {
            var obj = EditorUtility.EntityIdToObject(instanceId);
            var type = EditorUtility.EntityIdToObject(instanceId).GetType();

            if (type != typeof(MapGraphGraph)) return false;
            
            // If a Map Graph is double clicked in the project browser, open it in the map graph editor window.
            
            var graph = (MapGraphGraph) obj;
            var window = ScriptGraphViewWindow.CreateGraphViewWindow(graph);
            window.Load(graph);
            
            return true;
        }
    }
}