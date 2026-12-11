using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>
    /// A key-value list that Unity serializes natively, read through a dictionary built on first lookup.
    /// The entry list is the stored data, so entries with a null or duplicate key stay in the asset (the first one wins in lookups).
    /// </summary>
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver, IEnumerable<KeyValuePair<TKey, TValue>>
    {
        [Serializable]
        public struct Entry
        {
            public TKey key;
            public TValue value;
        }

        public List<Entry> entries = new List<Entry>();

        [NonSerialized] private Dictionary<TKey, TValue> lookup;

        private Dictionary<TKey, TValue> Lookup
        {
            get
            {
                if (lookup == null)
                {
                    lookup = new Dictionary<TKey, TValue>();
                    foreach (var entry in entries)
                    {
                        if (entry.key != null && !lookup.ContainsKey(entry.key))
                            lookup.Add(entry.key, entry.value);
                    }
                }
                return lookup;
            }
        }

        public TValue this[TKey key] => Lookup[key];

        public bool ContainsKey(TKey key) => Lookup.ContainsKey(key);

        public bool TryGetValue(TKey key, out TValue value) => Lookup.TryGetValue(key, out value);

        public int Count => entries.Count;

        public void Add(TKey key, TValue value)
        {
            entries.Add(new Entry { key = key, value = value });
            lookup = null;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => Lookup.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void OnBeforeSerialize() { }

        public void OnAfterDeserialize() => lookup = null;
    }
}
