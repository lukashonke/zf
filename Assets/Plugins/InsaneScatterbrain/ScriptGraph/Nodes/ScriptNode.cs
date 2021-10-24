using System;
using UnityEngine;

namespace InsaneScatterbrain.ScriptGraph
{
    /// <summary>
    /// Base class for script graph nodes.
    /// </summary>
    [Serializable]
    public abstract class ScriptNode : IScriptNode
    {
        [SerializeReference] private ScriptGraphGraph graph;
        
        /// <summary>
        /// Gets the graph this node is part of.
        /// </summary>
        protected ScriptGraphGraph Graph => graph;

        protected ScriptNode(ScriptGraphGraph graph)
        {
            this.graph = graph;
        }

#if UNITY_EDITOR
        [SerializeField] private Rect rect;

        /// <inheritdoc cref="IScriptNode.Position"/>
        public Rect Position
        {
            get => rect;
            set => rect = value;
        }
        
        [SerializeField] private string note;
        
        public string Note
        {
            get => note;
            set => note = value;
        }
#endif
    }
}