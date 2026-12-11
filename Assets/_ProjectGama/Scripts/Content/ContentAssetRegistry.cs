using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// The assets that content files name by path, for a player build, where there is no AssetDatabase.
    /// ContentBuildStep (editor) writes it into a Resources folder before each player build and deletes it after;
    /// it never exists in the project otherwise.
    /// </summary>
    public class ContentAssetRegistry : ScriptableObject
    {
        public const string ResourceName = "ContentAssetRegistry";

        [Serializable]
        public class Entry
        {
            /// <summary>The path as written in content ("_ProjectGama/Sprites/x.png#x_3").</summary>
            public string path;

            /// <summary>The candidates in the order the editor's lookup tries them; the first of the asked type wins.</summary>
            public UnityEngine.Object[] assets;
        }

        public List<Entry> entries = new List<Entry>();

        private static Dictionary<string, UnityEngine.Object[]> byPath;

        public static UnityEngine.Object Find(string path, Type type)
        {
            if (byPath == null)
            {
                var registry = Resources.Load<ContentAssetRegistry>(ResourceName);
                if (registry == null)
                    throw new InvalidOperationException($"No {ResourceName} in Resources: this player was built without ContentBuildStep.");
                byPath = registry.entries.ToDictionary(e => e.path, e => e.assets);
            }
            return byPath.TryGetValue(path, out var assets) ? assets.FirstOrDefault(type.IsInstanceOfType) : null;
        }
    }
}
