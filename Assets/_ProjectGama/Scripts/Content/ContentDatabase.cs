using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets._ProjectGama.Scripts.Content.Skills;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Thrown when content files do not load; the message lists every bad file with the JSON path of the bad value.</summary>
    public class ContentException : Exception
    {
        public ContentException(string message) : base(message) { }
    }

    /// <summary>
    /// The game's content definitions, loaded from Content/ on first use (see docs/content.md).
    /// Reload() reads the files again; entities keep the definitions they already hold.
    /// </summary>
    public static partial class ContentDatabase
    {
        public const string PurchasablesFolder = "purchasables";
        public const string PurchasableSettingsFile = "purchasable-settings.json";

        private static Dictionary<string, PurchasableDef> purchasables;
        private static Dictionary<Common.PrefabIds, PrefabPurchasablesDef> purchasableSettings;

        public static event Action Reloaded;

        /// <summary>Content/ in the project root in the editor, StreamingAssets/Content in a player build.</summary>
        public static string Root =>
            RootOverride ??
            (Application.isEditor
                ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Content"))
                : Path.Combine(Application.streamingAssetsPath, "Content"));

        /// <summary>For tests only: load from this folder instead of <see cref="Root"/>'s default.</summary>
        internal static string RootOverride { get; set; }

        /// <summary>The files under <see cref="Root"/>, whether a folder or (on Android) StreamingAssets inside the APK.</summary>
        private static ContentFiles Files => ContentFiles.Open(Root);

        public static IReadOnlyDictionary<string, PurchasableDef> Purchasables
        {
            get
            {
                if (purchasables == null) Load();
                return purchasables;
            }
        }

        /// <summary>What each prefab offers to buy, by prefab; a prefab that offers nothing is absent.</summary>
        public static IReadOnlyDictionary<Common.PrefabIds, PrefabPurchasablesDef> PurchasableSettings
        {
            get
            {
                if (purchasableSettings == null) Load();
                return purchasableSettings;
            }
        }

        public static PurchasableDef GetPurchasable(string id) => Get<PurchasableDef>(id);

        public static T Get<T>(string id) where T : PurchasableDef
        {
            if (!Purchasables.TryGetValue(id, out var def))
                throw new KeyNotFoundException($"No purchasable \"{id}\" in {Path.Combine(Root, PurchasablesFolder)}.");
            if (!(def is T typed))
                throw new InvalidCastException($"Purchasable \"{id}\" is a {def.GetType().Name}, not a {typeof(T).Name}.");
            return typed;
        }

        /// <summary>Reads the files again. On a ContentException the content loaded before stays in use.</summary>
        public static void Reload()
        {
            Load();
            Reloaded?.Invoke();
        }

        /// <summary>Forgets the loaded content; the next access loads it again.</summary>
        internal static void Unload()
        {
            purchasables = null;
            purchasableSettings = null;
            skills = null;
            buildMenuText = null;
            pages = null;
            pricesText = null;
            damage = null;
            progress = null;
            texts = null;
        }

        private static void Load()
        {
            var errors = new List<string>();
            var loaded = LoadFolder<PurchasableDef>(PurchasablesFolder, errors, (d, id) => d.id = id);
            foreach (var def in loaded.Values)
            {
                foreach (var id in def.requiresPurchased.Concat(def.disabledPurchases))
                    if (!loaded.ContainsKey(id))
                        errors.Add($"{PurchasablesFolder}/{def.id}.json: refers to purchasable \"{id}\", which does not exist.");
            }
            var settings = LoadFile<List<PrefabPurchasablesDef>>(PurchasableSettingsFile, errors) ?? new List<PrefabPurchasablesDef>();
            foreach (var group in settings.GroupBy(s => s.prefabId).Where(g => g.Count() > 1))
                errors.Add($"{PurchasableSettingsFile}: prefab {group.Key} is listed {group.Count()} times.");
            foreach (var offer in settings.SelectMany(s => s.purchasables))
                if (!loaded.ContainsKey(offer.purchasable))
                    errors.Add($"{PurchasableSettingsFile}: refers to purchasable \"{offer.purchasable}\", which does not exist.");
            var loadedBuildMenu = LoadBuildMenu(errors);
            var loadedPages = LoadPages(errors);
            var loadedPrices = LoadPrices(errors);
            var loadedDamage = LoadFile<DamageDef>(DamageFile, errors);
            var loadedTexts = LoadTexts(errors);

            var loadedSkills = LoadSkills(loaded, errors);
            var loadedProgress = LoadProgress(loaded, loadedSkills, errors);
            CheckAllLevelWaves(errors);

            if (errors.Count > 0)
                throw new ContentException($"Content in {Root} has {errors.Count} error(s):\n" + string.Join("\n", errors));
            purchasables = loaded;
            purchasableSettings = settings.GroupBy(s => s.prefabId).ToDictionary(g => g.Key, g => g.First());
            buildMenuText = loadedBuildMenu;
            pages = loadedPages;
            pricesText = loadedPrices;
            damage = loadedDamage;
            skills = loadedSkills;
            progress = loadedProgress;
            texts = loadedTexts;
        }

        // ---- Skills: Content/skills/<id>.json ----

        public const string SkillsFolder = "skills";

        private static Dictionary<string, SkillDef> skills;

        public static IReadOnlyDictionary<string, SkillDef> Skills
        {
            get
            {
                if (skills == null) Load();
                return skills;
            }
        }

        public static SkillDef GetSkill(string id)
        {
            if (!Skills.TryGetValue(id ?? "", out var def))
                throw new KeyNotFoundException($"No skill \"{id}\" in {Path.Combine(Root, SkillsFolder)}.");
            return def;
        }

        /// <summary>Loads the skills and checks every skill id in them and in the purchasables.</summary>
        private static Dictionary<string, SkillDef> LoadSkills(Dictionary<string, PurchasableDef> purchasables, List<string> errors)
        {
            var loaded = LoadFolder<SkillDef>(SkillsFolder, errors, (d, id) => d.id = id);
            foreach (var def in loaded.Values)
                if (!string.IsNullOrEmpty(def.additionalSkillCalled) && !loaded.ContainsKey(def.additionalSkillCalled))
                    errors.Add($"{SkillsFolder}/{def.id}.json: additionalSkillCalled refers to skill \"{def.additionalSkillCalled}\", which does not exist.");
            foreach (var def in purchasables.Values)
            {
                var effects = def is UpgradeDef u ? u.upgradeEffects : def is EntityUpgradeDef e ? e.upgradeEffects : null;
                for (var i = 0; effects != null && i < effects.Count; i++)
                    if (effects[i] is Scriptable.Upgrade.AddSkillUpgradeEffect add && !loaded.ContainsKey(add.skill ?? ""))
                        errors.Add($"{PurchasablesFolder}/{def.id}.json: upgradeEffects[{i}].skill refers to skill \"{add.skill}\", which does not exist.");
            }
            return loaded;
        }

        private static T LoadFile<T>(string file, List<string> errors) where T : class
        {
            try
            {
                return ContentJson.Deserialize<T>(Files.ReadText(file)) ?? throw new ContentException("the file is empty.");
            }
            catch (Exception e)
            {
                errors.Add($"{file}: {e.Message}");
                return null;
            }
        }

        private static Dictionary<string, T> LoadFolder<T>(string folder, List<string> errors, Action<T, string> setId) where T : class
        {
            var result = new Dictionary<string, T>();
            var files = Files;
            if (!files.FolderExists(folder))
            {
                errors.Add($"Folder {Path.Combine(Root, folder)} does not exist.");
                return result;
            }
            foreach (var file in files.Files(folder, ".json"))
            {
                var id = Path.GetFileNameWithoutExtension(file);
                try
                {
                    var def = ContentJson.Deserialize<T>(files.ReadText(file));
                    if (def == null) throw new ContentException("the file is empty.");
                    setId(def, id);
                    result.Add(id, def);
                }
                catch (Exception e)
                {
                    errors.Add($"{folder}/{id}.json: {e.Message}");
                }
            }
            return result;
        }
    }
}
