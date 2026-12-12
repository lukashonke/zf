using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Newtonsoft.Json.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// Every entity prefab of the game: the prefabs under <see cref="Folder"/> with an Entity on the root or a child
    /// (GameObject.GetEntity). Gamesystem builds its prefab-by-id lookup from them, so a new prefab needs no code.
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

        [InitializeOnLoadMethod]
        private static void ForgetIdsWhenAssetsChange() => EditorApplication.projectChanged += () => prefabIds = null;
#endif

        /// <summary>
        /// The prefabs by id, all but those without one (projectiles). Of two prefabs with one id the first stays and the
        /// second is logged as an error; <see cref="Validate"/> names both.
        /// </summary>
        public static Dictionary<string, GameObject> ById(IEnumerable<GameObject> prefabs)
        {
            var byId = new Dictionary<string, GameObject>();
            foreach (var prefab in prefabs)
            {
                var id = prefab.GetEntity().prefabId;
                if (!string.IsNullOrEmpty(id) && !byId.TryAdd(id, prefab))
                    Debug.LogError($"{Describe(prefab)} has the prefabId {id} of {Describe(byId[id])}; only the latter is in the prefab lookup.");
            }
            return byId;
        }

        private static HashSet<string> prefabIds;

        /// <summary>
        /// Whether content may name this id: an entity in a prefab has it (nested ones too: the cctv of the Obelisk shows
        /// its own texts), or an item of the build menu does (floors and admin placeholders are only items).
        /// </summary>
        public static bool IsKnownId(string id)
        {
            if (prefabIds == null)
                prefabIds = new HashSet<string>(All.SelectMany(p => p.GetComponentsInChildren<Entity>(true)).Select(e => e.prefabId).Where(i => !string.IsNullOrEmpty(i)));
            return prefabIds.Contains(id) || BuildMenuItemIds().Contains(id);
        }

#if UNITY_EDITOR
        private static (string file, DateTime written, HashSet<string> ids) menuIds;

        /// <summary>The item ids in the build menu file, read again when it changes; a player has the ones it was built with.</summary>
        public static HashSet<string> BuildMenuItemIds()
        {
            var file = Path.Combine(ContentDatabase.Root, ContentDatabase.BuildMenuFile);
            var written = File.Exists(file) ? File.GetLastWriteTimeUtc(file) : default;
            if (menuIds.file == file && menuIds.written == written) return menuIds.ids;
            HashSet<string> ids;
            try
            {
                ids = new HashSet<string>(JToken.Parse(File.ReadAllText(file)).SelectTokens("$[*].items[*].id").Select(t => (string) t));
            }
            catch (Exception)
            {
                ids = new HashSet<string>(); // loading the menu file reports what is wrong with it
            }
            menuIds = (file, written, ids);
            return ids;
        }
#else
        private static HashSet<string> menuIds;

        public static HashSet<string> BuildMenuItemIds() => menuIds ??= new HashSet<string>(ContentAssetRegistry.BuildMenuItemIds);
#endif

        /// <summary>
        /// The category each entity class must have; an entity of a subclass must have its nearest listed base's.
        /// Other classes may have any: structures are Building or Unknown case by case (the cctv of the Small Obelisk is a
        /// Building, the Obelisk's is not), and natural objects, resources, projectiles and spawners are Unknown.
        /// </summary>
        private static readonly (Type type, EntityCategory category)[] CategoryOfClass =
        {
            (typeof(Soldier), EntityCategory.Soldier),
            (typeof(Worker), EntityCategory.Worker),
            (typeof(Zombie), EntityCategory.Monster),
            (typeof(Trap), EntityCategory.Trap),
            (typeof(StationaryTrap), EntityCategory.Trap),
            (typeof(ZombieBait), EntityCategory.Bait),
            (typeof(PathBait), EntityCategory.Bait),
            (typeof(PathBaitTileTrap), EntityCategory.Bait),
            (typeof(Wall), EntityCategory.Wall),
            (typeof(Door), EntityCategory.Wall),
        };

        /// <summary>
        /// Problems that break the prefab lookup or the UI, one line each naming the prefab: an empty prefabId on anything
        /// but a projectile (projectiles are pooled, never looked up by id), two prefabs with one prefabId, a prefab the
        /// lookup does not return for its id, an entity whose category does not fit its class (<see cref="CategoryOfClass"/>),
        /// a prefab of a category the player builds, recruits or fights without a texts.json entry, and such a prefab or a build
        /// menu item named "TODO" there.
        /// Content naming an unknown id fails when it loads (ContentJson's PrefabIdConverter).
        /// </summary>
        public static List<string> Validate(IReadOnlyList<GameObject> prefabs, Func<string, GameObject> lookup)
        {
            var errors = new List<string>();
            var registered = new List<GameObject>();
            foreach (var prefab in prefabs)
            {
                var entity = prefab.GetEntity();
                if (!string.IsNullOrEmpty(entity.prefabId)) registered.Add(prefab);
                else if (!(entity is Projectile)) errors.Add($"{Describe(prefab)}: prefabId is empty; only projectiles may leave it unset.");
            }

            foreach (var group in registered.GroupBy(p => p.GetEntity().prefabId).Where(g => g.Count() > 1))
                errors.Add($"prefabId {group.Key} is on {group.Count()} prefabs: {string.Join(", ", group.Select(Describe))}; give each its own id.");

            foreach (var prefab in registered.GroupBy(p => p.GetEntity().prefabId).Where(g => g.Count() == 1).Select(g => g.First()))
                if (lookup(prefab.GetEntity().prefabId) != prefab)
                    errors.Add($"{Describe(prefab)}: Gamesystem.GetPrefabById({prefab.GetEntity().prefabId}) does not return it.");

            foreach (var prefab in prefabs)
            foreach (var entity in prefab.GetComponentsInChildren<Entity>(true))
            {
                var rule = CategoryOfClass.Where(r => r.type.IsInstanceOfType(entity)).OrderByDescending(r => Depth(r.type)).FirstOrDefault();
                if (rule.type != null && entity.category != rule.category)
                    errors.Add($"{Describe(prefab)}: {entity.name} is a {entity.GetType().Name}, so its category must be {rule.category}, not {entity.category}.");
            }

            foreach (var prefab in registered)
            {
                var entity = prefab.GetEntity();
                if (entity.category != EntityCategory.Unknown && ContentDatabase.GetText(entity.prefabId) == null)
                    errors.Add($"{Describe(prefab)}: {entity.prefabId} is a {entity.category} without an entry in texts.json, so the UI shows no name for it.");
            }

            // The player sees the name of what the build menu offers and of every kind with a category.
            var shown = new HashSet<string>(registered.Select(p => p.GetEntity()).Where(e => e.category != EntityCategory.Unknown).Select(e => e.prefabId));
            shown.UnionWith(BuildMenuItemIds());
            foreach (var id in shown.OrderBy(i => i, StringComparer.Ordinal))
                if (ContentDatabase.GetText(id)?.name == PlaceholderName)
                    errors.Add($"texts.json: {id} is named \"{PlaceholderName}\", which the player sees as its title; give it a real name.");
            return errors;
        }

        /// <summary>
        /// Entities a level holds in its scene that carry another id than the prefab they copy, one line each, so a save
        /// would load them back as another prefab. A copy is a prefab instance or an object named like an entity prefab,
        /// apart from "(Clone)" and " (2)" suffixes: map generation instantiates prefabs, and a level can keep what it generated.
        /// </summary>
        public static List<string> ValidateSceneEntities(string scene, IEnumerable<GameObject> roots, IReadOnlyList<GameObject> prefabs)
        {
            // A name two prefabs with different ids share says nothing.
            var idByName = prefabs.GroupBy(p => p.name)
                .Where(g => g.Select(p => p.GetEntity().prefabId).Distinct().Count() == 1)
                .ToDictionary(g => g.Key, g => g.First());
            var errors = new List<string>();
            foreach (var go in roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject))
            {
                GameObject source = null;
#if UNITY_EDITOR
                if (PrefabUtility.IsAnyPrefabInstanceRoot(go)) source = PrefabUtility.GetCorrespondingObjectFromSource(go);
#endif
                if (source == null) idByName.TryGetValue(CopiedName(go.name), out source);
                var entity = source != null ? go.GetEntity() : null;
                if (entity == null || source.GetEntity() == null || string.IsNullOrEmpty(source.GetEntity().prefabId)) continue;
                if (entity.prefabId != source.GetEntity().prefabId)
                    errors.Add($"{scene}: {HierarchyPath(go)} copies {Describe(source)} but carries the prefabId {entity.prefabId}, not {source.GetEntity().prefabId}; a save would load it back as another prefab.");
            }
            return errors;
        }

        private static readonly System.Text.RegularExpressions.Regex CopySuffix = new System.Text.RegularExpressions.Regex(@"(\(Clone\)| \(\d+\))+$");

        private static string CopiedName(string name) => CopySuffix.Replace(name, "");

        private static string HierarchyPath(GameObject go) => go.transform.parent == null ? go.name : HierarchyPath(go.transform.parent.gameObject) + "/" + go.name;

        private const string PlaceholderName = "TODO";

        private static int Depth(Type type)
        {
            var depth = 0;
            for (var t = type; t != null; t = t.BaseType) depth++;
            return depth;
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
