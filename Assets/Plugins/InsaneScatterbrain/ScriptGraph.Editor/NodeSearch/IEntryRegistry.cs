using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

namespace InsaneScatterbrain.ScriptGraph.Editor.NodeSearch
{
    public interface IEntryRegistry
    {
        /// <summary>
        /// Gets all the registry's entries.
        /// </summary>
        IReadOnlyList<SearchTreeEntry> Entries { get; }
        
        IReadOnlyList<string> Paths { get; }
        
        /// <summary>
        /// Builds (or rebuilds) the registry's entry list.
        /// </summary>
        void Build();
    }
}