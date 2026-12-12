using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Newtonsoft.Json.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// Every entity prefab of the game: the prefabs under <see cref="Folder"/> with an Entity on the root or a child
    /// (GameObject.GetEntity). Gamesystem builds its prefab-by-PrefabIds lookup from them, so a new prefab needs no code.
    /// The editor finds them through the AssetDatabase; a player reads the list ContentBuildStep stores in the ContentAssetRegistry.
    /// </summary>
    public static class EntityPrefabs
    {
        public const string Folder = "Assets/_ProjectGama/Prefabs";

        public static IReadOnlyList<GameObject> All =>
#if UNITY_EDITOR
            Scan();
#else
            ContentAssetRegistry.EntityPrefabs;
#endif

#if UNITY_EDITOR
        /// <summary>The entity prefabs under <see cref="Folder"/>, ordered by path.</summary>
        public static List<GameObject> Scan() => AssetDatabase.FindAssets("t:Prefab", new[] { Folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(p => p, StringComparer.Ordinal)
            .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
            .Where(p => p != null && p.GetEntity() != null)
            .ToList();
#endif

        /// <summary>
        /// The prefabs by PrefabIds value, all but those left at Unknown (projectiles). Of two prefabs with one id the first
        /// stays and the second is logged as an error; <see cref="Validate"/> names both.
        /// </summary>
        public static Dictionary<int, GameObject> ById(IEnumerable<GameObject> prefabs)
        {
            var byId = new Dictionary<int, GameObject>();
            foreach (var prefab in prefabs)
            {
                var id = (int) prefab.GetEntity().prefabId;
                if (id != 0 && !byId.TryAdd(id, prefab))
                    Debug.LogError($"{Describe(prefab)} has the prefabId {(PrefabIds) id} of {Describe(byId[id])}; only the latter is in the prefab lookup.");
            }
            return byId;
        }

        /// <summary>
        /// Problems that break the prefab lookup or content that names prefabs, one line each naming the prefab or the file:
        /// a prefabId 0 on anything but a projectile (projectiles are pooled, never looked up by id), two prefabs with one
        /// prefabId, a prefab the lookup does not return for its id, a PrefabIds value in content that belongs to no entity
        /// in a prefab and no build menu item (floors and admin placeholders are only items), and a prefab of a kind the player
        /// builds, recruits or fights (PrefabIdsUtils.GetPrefabIdType) without a texts.json entry.
        /// </summary>
        public static List<string> Validate(IReadOnlyList<GameObject> prefabs, Func<int, GameObject> lookup)
        {
            var errors = new List<string>();
            var registered = new List<GameObject>();
            foreach (var prefab in prefabs)
            {
                var entity = prefab.GetEntity();
                if (entity.prefabId != PrefabIds.Unknown) registered.Add(prefab);
                else if (!(entity is Projectile)) errors.Add($"{Describe(prefab)}: prefabId is Unknown (0); only projectiles may leave it unset.");
            }

            foreach (var group in registered.GroupBy(p => p.GetEntity().prefabId).Where(g => g.Count() > 1))
                errors.Add($"prefabId {group.Key} ({(int) group.Key}) is on {group.Count()} prefabs: {string.Join(", ", group.Select(Describe))}; give each its own PrefabIds value.");

            foreach (var prefab in registered.GroupBy(p => p.GetEntity().prefabId).Where(g => g.Count() == 1).Select(g => g.First()))
                if (lookup((int) prefab.GetEntity().prefabId) != prefab)
                    errors.Add($"{Describe(prefab)}: Gamesystem.GetPrefabById({prefab.GetEntity().prefabId}) does not return it.");

            // Entities inside a prefab (the cctv of the Obelisk) show their own texts.
            var known = new HashSet<PrefabIds>(prefabs.SelectMany(p => p.GetComponentsInChildren<Entity>(true)).Select(e => e.prefabId));
            known.UnionWith(ContentIds("build-menu.json", "$[*].items[*].id").Select(t => t.id));
            var sources = new[]
            {
                ("prices.json", "$[*].prefabId"),
                ("texts.json", "$[*].prefabId"),
                ("purchasable-settings.json", "$[*].prefabId"),
                ("progress.json", "$.progressInfo[*].prefabId"),
                ("purchasables/*.json", "$.prefab"),
                ("levels/*/waves.json", "$..enemy"),
            };
            foreach (var (files, path) in sources)
            foreach (var (id, where) in ContentIds(files, path))
                if (!known.Contains(id))
                    errors.Add($"{where}: {id} belongs to no entity in a prefab under {Folder} and no build menu item.");

            foreach (var prefab in registered)
            {
                var id = prefab.GetEntity().prefabId;
                if (id.GetPrefabIdType() != PrefabIdType.Unknown && ContentDatabase.GetText(id) == null)
                    errors.Add($"{Describe(prefab)}: {id} is a {id.GetPrefabIdType()} without an entry in texts.json, so the UI shows no name for it.");
            }
            return errors;
        }

        /// <summary>The PrefabIds values at a JSON path in the content files a glob (relative to Content/) matches, each with "file: JSON path".</summary>
        private static IEnumerable<(PrefabIds id, string where)> ContentIds(string glob, string jsonPath)
        {
            var root = ContentDatabase.Root;
            var match = new Regex("^" + Regex.Escape(glob).Replace(@"\*", "[^/]*") + "$");
            var files = Directory.GetFiles(root, "*.json", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
                .Where(f => match.IsMatch(f))
                .OrderBy(f => f, StringComparer.Ordinal);
            foreach (var file in files)
            foreach (var token in JToken.Parse(File.ReadAllText(Path.Combine(root, file))).SelectTokens(jsonPath))
                if (Enum.TryParse<PrefabIds>((string) token, out var id)) // content loading reports unknown names
                    yield return (id, $"{file}: {token.Path}");
        }

        private static string Describe(GameObject prefab)
        {
#if UNITY_EDITOR
            return AssetDatabase.GetAssetPath(prefab);
#else
            return prefab.name;
#endif
        }
    }
}
