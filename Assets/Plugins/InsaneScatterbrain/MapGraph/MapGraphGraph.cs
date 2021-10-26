using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <inheritdoc cref="ScriptGraphGraph"/>
    public class MapGraphGraph : ScriptGraphGraph
    {
        [SerializeField, HideInInspector] private NamedColorSet namedColorSet = default;

        /// <summary>
        /// Gets the named color set for this map graph.
        /// </summary>
        public NamedColorSet NamedColorSet
        {
            get => namedColorSet;
            set
            {
                namedColorSet = value;
            } 
        }
    }
}