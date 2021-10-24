using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;
using UnityEngine.Serialization;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Provides a color from the graph's named color set, by the given name.
    /// </summary>
    [ScriptNode("Named Color", "Colors"), Serializable]
    public class NamedColorNode : ProviderNode
    {
        [FormerlySerializedAs("colorName")] 
        [SerializeField] private string namedColorId;
        
        [OutPort("", typeof(Color32)), SerializeReference] 
        private OutPort colorOut = null;
        
        [SerializeReference] private MapGraphGraph mapGraph;
        
        public NamedColorNode(MapGraphGraph graph) : base(graph)
        {
            mapGraph = graph;
            if (graph.NamedColorSet != null && graph.NamedColorSet.OrderedIds != null && graph.NamedColorSet.OrderedIds.Count > 0)
            {
                // If no named color has been picked yet, pick the first one in the set by default.
                namedColorId = graph.NamedColorSet.OrderedIds[0];
            }
        }
        
        public string NamedColorId
        {
            get => namedColorId;
            set => namedColorId = value; 
        }

        /// <inheritdoc cref="ProviderNode.OnLoadOutputPorts"/>
        public override void OnLoadOutputPorts()
        {
            base.OnLoadOutputPorts();
            colorOut.Set(() =>
            {
                if (string.IsNullOrEmpty(namedColorId))
                {
                    Debug.LogWarning($"No value assigned to named color node.");
                    return new Color32(0, 0, 0, 0);
                }
                
                if (!mapGraph.NamedColorSet.OrderedIds.Contains(namedColorId))
                {
                    Debug.LogError($"Cannot find named color with ID {namedColorId} in named color set: {mapGraph.NamedColorSet.name}.");
                }
                
                return mapGraph.NamedColorSet.GetColorById(namedColorId);
            });
        }
    }
}