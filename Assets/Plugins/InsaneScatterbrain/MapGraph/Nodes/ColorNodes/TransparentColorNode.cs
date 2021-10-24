using System;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Provides a transparent color.
    /// </summary>
    [ScriptNode("Transparent Color", "Colors", false), Serializable]
    public class TransparentColorNode : ProviderNode
    {
        [OutPort("", typeof(Color32)), SerializeReference]
        private OutPort colorOut = null;

        /// <inheritdoc cref="ProviderNode.OnLoadOutputPorts"/>
        public override void OnLoadOutputPorts()
        { 
            base.OnLoadOutputPorts();
            colorOut.Set(() => new Color32(0,0,0,0));
        }
        
        public TransparentColorNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}