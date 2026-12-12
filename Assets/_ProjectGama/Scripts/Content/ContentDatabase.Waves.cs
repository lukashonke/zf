using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Scenarios;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Attack waves: Content/levels/&lt;scene&gt;/waves.json, one file per level.</summary>
    public static partial class ContentDatabase
    {
        public const string LevelsFolder = "levels";
        public const string WavesFile = "waves.json";

        public static string WavesFilePath(string level) => $"{LevelsFolder}/{level}/{WavesFile}";

        /// <summary>
        /// Reads the level's waves from disk, so an edit shows at the next level start, and checks them against the
        /// scene's spawn point names. Null when the level has no waves file. Throws a ContentException listing every problem.
        /// </summary>
        public static LevelWavesDef LoadLevelWaves(string level, ICollection<string> spawnNames)
        {
            var file = WavesFilePath(level);
            var path = Path.Combine(Root, file);
            return File.Exists(path) ? ParseLevelWaves(file, File.ReadAllText(path), spawnNames) : null;
        }

        /// <summary>Parses and checks one level's waves; <paramref name="file"/> names them in errors.</summary>
        public static LevelWavesDef ParseLevelWaves(string file, string json, ICollection<string> spawnNames)
        {
            var errors = new List<string>();
            var waves = CheckLevelWaves(file, json, spawnNames, errors);
            if (errors.Count > 0)
                throw new ContentException($"{file} has {errors.Count} error(s):\n" + string.Join("\n", errors));
            return waves;
        }

        /// <summary>Checks every level's waves file without its scene: everything but the spawn point names.</summary>
        private static void CheckAllLevelWaves(List<string> errors)
        {
            var dir = Path.Combine(Root, LevelsFolder);
            if (!Directory.Exists(dir)) return;
            foreach (var levelDir in Directory.GetDirectories(dir).OrderBy(d => d, StringComparer.Ordinal))
            {
                var file = WavesFilePath(Path.GetFileName(levelDir));
                var path = Path.Combine(Root, file);
                if (File.Exists(path)) CheckLevelWaves(file, File.ReadAllText(path), null, errors);
            }
        }

        private static LevelWavesDef CheckLevelWaves(string file, string json, ICollection<string> spawnNames, List<string> errors)
        {
            LevelWavesDef waves;
            try
            {
                waves = ContentJson.Deserialize<LevelWavesDef>(json) ?? throw new ContentException("the file is empty.");
            }
            catch (Exception e)
            {
                errors.Add($"{file}: {e.Message}");
                return null;
            }

            void Error(string path, string message) => errors.Add($"{file}: {path}: {message}");

            void Spawn(string path, string name)
            {
                if (string.IsNullOrEmpty(name)) Error(path, "names no monster spawn point.");
                else if (spawnNames != null && !spawnNames.Contains(name))
                    Error(path, $"no monster spawn point \"{name}\" in the level ({string.Join(", ", spawnNames)}).");
            }

            void Groups(string path, List<AttackWaveGroup> groups)
            {
                for (var g = 0; g < groups.Count; g++)
                {
                    var group = groups[g];
                    var gp = $"{path}[{g}]";
                    Spawn($"{gp}.spawnPosition", group.spawnPosition);
                    if (group.entitiesToSpawn.Count == 0) Error($"{gp}.entitiesToSpawn", "the group spawns nothing.");
                    for (var e = 0; e < group.entitiesToSpawn.Count; e++)
                    {
                        var entity = group.entitiesToSpawn[e];
                        var ep = $"{gp}.entitiesToSpawn[{e}]";
                        if (entity.prefab != null) Error($"{ep}.prefab", "name the enemy by its PrefabIds name in \"enemy\" instead.");
                        if (entity.enemy == PrefabIds.Unknown) Error($"{ep}.enemy", "names no enemy.");
                        if (entity.minCount < 0 || entity.maxCount < entity.minCount)
                            Error(ep, $"minCount {entity.minCount} and maxCount {entity.maxCount} must satisfy 0 <= minCount <= maxCount.");
                    }
                }
            }

            void Curve(string path, bool used, UnityEngine.AnimationCurve curve)
            {
                if (used && (curve == null || curve.length == 0)) Error(path, "hasUpdateCurve is true but the curve has no keys.");
            }

            var ids = new HashSet<string>();
            void Id(string path, string id)
            {
                if (string.IsNullOrEmpty(id)) Error(path, "every wave and continuous attack needs an id.");
                else if (!ids.Add(id)) Error(path, $"id \"{id}\" is used twice in the file.");
            }

            for (var i = 0; i < waves.waves.Count; i++)
            {
                var wave = waves.waves[i];
                var p = $"waves[{i}]";
                Id($"{p}.id", wave.id);
                if (wave.at < 0) Error($"{p}.at", $"{wave.at} is before the level starts.");
                if (wave.preAttackNotifySeconds < 0) Error($"{p}.preAttackNotifySeconds", "must not be negative.");
                if (wave.spawnedGroups.Count == 0) Error($"{p}.spawnedGroups", "the wave spawns nothing.");
                Groups($"{p}.spawnedGroups", wave.spawnedGroups);
            }

            for (var i = 0; i < waves.continuousAttacks.Count; i++)
            {
                var attacks = waves.continuousAttacks[i];
                var p = $"continuousAttacks[{i}]";
                Id($"{p}.id", attacks.id);
                if (attacks.start < 0) Error($"{p}.start", $"{attacks.start} is before the level starts.");
                if (attacks.duration <= 0) Error($"{p}.duration", "must be more than 0.");
                for (var s = 0; s < attacks.defaultSpawns.Count; s++) Spawn($"{p}.defaultSpawns[{s}]", attacks.defaultSpawns[s]);
                for (var j = 0; j < attacks.settings.Count; j++)
                {
                    var setting = attacks.settings[j];
                    var sp = $"{p}.settings[{j}]";
                    for (var s = 0; s < setting.spawns.Count; s++) Spawn($"{sp}.spawns[{s}]", setting.spawns[s]);
                    if (setting.spawns.Count == 0 && attacks.defaultSpawns.Count == 0) Error($"{sp}.spawns", "neither the setting nor its continuous attack names a spawn point.");
                    Curve($"{sp}.curve", setting.hasUpdateCurve, setting.curve);
                }
            }

            var background = waves.backgroundAttacks;
            for (var s = 0; s < background.spawns.Count; s++) Spawn($"backgroundAttacks.spawns[{s}]", background.spawns[s]);
            for (var j = 0; j < background.settings.Count; j++)
                Curve($"backgroundAttacks.settings[{j}].curve", background.settings[j].hasUpdateCurve, background.settings[j].curve);

            for (var i = 0; i < waves.timedWaves.Count; i++)
            {
                var wave = waves.timedWaves[i];
                var p = $"timedWaves[{i}]";
                if (wave.durationSinceStart < 0) Error($"{p}.durationSinceStart", $"{wave.durationSinceStart} is before the level starts.");
                if (wave.repeatIntervalMax < wave.repeatIntervalMin) Error($"{p}.repeatIntervalMax", "is less than repeatIntervalMin.");
                Groups($"{p}.spawnedGroups", wave.spawnedGroups);
            }

            return waves;
        }
    }
}
