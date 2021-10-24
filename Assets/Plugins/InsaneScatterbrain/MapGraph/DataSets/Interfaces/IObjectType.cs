using System.Collections.Generic;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Represents objects that consists of entries that represent a certain Object type.
    /// </summary>
    /// <typeparam name="TEntry">The entry type.</typeparam>
    /// <typeparam name="TObject">The object type.</typeparam>
    public interface IObjectType<TEntry, TObject> : IDataSetItem 
        where TEntry : IObjectTypeEntry<TObject> 
        where TObject : Object
    {
        /// <summary>
        /// Gets entries of this type.
        /// </summary>
        IReadOnlyList<TEntry> Entries { get; }
        
        /// <summary>
        /// Creates and adds a new entry this object type.
        /// </summary>
        void AddNewEntry();
        
        /// <summary>
        /// Removes an entry from the object type.
        /// </summary>
        /// <param name="index">The index of entry.</param>
        void RemoveEntry(int index);

        /// <summary>
        /// Moves the entry's position within the list.
        /// </summary>
        /// <param name="oldIndex">The old index.</param>
        /// <param name="newIndex">The new index.</param>
        void MoveEntry(int oldIndex, int newIndex);
    }
}