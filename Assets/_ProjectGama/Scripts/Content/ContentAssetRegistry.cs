using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// The assets that content files name by path, every entity prefab and the build menu item ids (EntityPrefabs), for a player build, where there is no AssetDatabase.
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

        /// <summary>EntityPrefabs.Scan at build time.</summary>
        public List<GameObject> entityPrefabs = new List<GameObject>();

        /// <summary>EntityPrefabs.BuildMenuItemIds at build time: ids content may name besides the prefabs'.</summary>
        public List<string> buildMenuItemIds = new List<string>();

        private static ContentAssetRegistry loaded;
        private static Dictionary<string, UnityEngine.Object[]> byPath;

        private static ContentAssetRegistry Loaded
        {
            get
            {
                if (loaded != null) return loaded;
                loaded = Resources.Load<ContentAssetRegistry>(ResourceName);
                if (loaded == null)
                    throw new InvalidOperationException($"No {ResourceName} in Resources: this player was built without ContentBuildStep.");
                Debug.Log($"{ResourceName}: {loaded.entries.Count} content asset path(s), {loaded.entityPrefabs.Count} entity prefab(s).");
                return loaded;
            }
        }

        public static IReadOnlyList<GameObject> EntityPrefabs => Loaded.entityPrefabs;

        public static IReadOnlyList<string> BuildMenuItemIds => Loaded.buildMenuItemIds;

        public static UnityEngine.Object Find(string path, Type type)
        {
            byPath ??= Loaded.entries.ToDictionary(e => e.path, e => e.assets);
            return byPath.TryGetValue(path, out var assets) ? assets.FirstOrDefault(type.IsInstanceOfType) : null;
        }
    }
}
