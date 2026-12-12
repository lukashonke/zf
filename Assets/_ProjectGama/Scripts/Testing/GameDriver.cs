using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Mono.UI;
using Assets._ProjectGama.Scripts.Util;
using PathologicalGames;
using Pathfinding;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using Zf.TestBridge;
using Side = Zf.TestBridge.Side;

namespace Assets._ProjectGama.Scripts.Testing
{
    /// <summary>
    /// The game side of the test seam (see Assets/_ProjectGama/TestBridge): implements IGameDriver on top of the
    /// running level's singletons. Tests never see game types; everything crosses the seam as plain values.
    /// Only tests call into this class; the game itself never does.
    /// </summary>
    public class GameDriver : IGameDriver
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            GameBridge.Driver = new GameDriver();
        }

        public string DescribeLevel()
        {
            var holder = GameobjectHolder.Instance;
            var sb = new StringBuilder();
            sb.AppendLine($"time {Time.time:F1}s, timeScale {Time.timeScale}, game time {GameTimeSeconds:F0}, environment {Gamestatus.Instance.environmentState}");
            sb.AppendLine($"soldiers {holder.soldiers.Count}, workers {holder.workers.Count}, zombies {holder.zombies.Count}, traps {holder.traps.Count}, entities {holder.entities.Count}");
            var units = holder.soldiers.Cast<Character>().Concat(holder.workers).Concat(holder.zombies).Concat(holder.traps)
                .Where(e => e != null).ToList();
            if (units.Count <= 10)
            {
                foreach (var unit in units)
                {
                    var target = unit.attackTarget != null ? $"#{unit.attackTarget.GetEntityId()} {unit.attackTarget.prefabId}" : "none";
                    sb.AppendLine($"  #{unit.GetEntityId()} {unit.prefabId} hp {unit.hp}/{unit.maxHp} at {unit.GetPosition():F1}, " +
                                  $"attack target {target}, enemies seen {unit.enemiesSeenCount}, visible in fog {unit.IsVisibleInFogOfWar()}");
                }
            }
            else
            {
                foreach (var group in units.GroupBy(e => e.prefabId))
                {
                    sb.AppendLine($"  {group.Key}: {group.Count()} at {string.Join(", ", group.Take(5).Select(e => e.GetPosition().ToString("F1")))}");
                }
            }

            var spawns = Gamesystem.Instance.scenarioSettings.monsterSpawnPoints;
            if (spawns != null)
            {
                sb.AppendLine("monster spawns: " + string.Join(", ", spawns.Select(s => $"{s.name} {(s.spawn != null ? s.spawn.position.ToString("F1") : "null")}")));
            }

            var bases = holder.structures.SelectMany(s => s.Value).Where(s => s is BaseCenter).ToList();
            sb.AppendLine("base centers: " + string.Join(", ", bases.Select(b => b.GetPosition().ToString("F1"))));
            sb.AppendLine("camera holder: " + (Gamesystem.Instance.CameraHolder != null ? Gamesystem.Instance.CameraHolder.transform.position.ToString("F1") : "null"));
            return sb.ToString();
        }

        public string ReloadContent(string folder = null)
        {
            ContentDatabase.RootOverride = folder;
            try
            {
                ContentDatabase.Reload();
                return null;
            }
            catch (ContentException e)
            {
                return e.Message;
            }
            finally
            {
                if (folder != null)
                {
                    ContentDatabase.RootOverride = null;
                    ContentDatabase.Unload();
                }
            }
        }

        public bool IsLevelReady =>
            Gamesystem.Instance != null
            && Gamestatus.Instance != null
            && GameobjectHolder.Instance != null
            && Gamestatus.Instance.resources.Count > 0
            && Gamesystem.Instance.timeManager != null
            && Gamesystem.Instance.timeManager.GetTimeInGameSeconds() > 0
            && AstarPath.active != null
            && !AstarPath.active.isScanning;

        public void PrepareArena()
        {
            var gamesystem = Gamesystem.Instance;
            var holder = GameobjectHolder.Instance;

            // Scripted scenario (timeline): messages, environment changes, game events. Frozen, and continuous attacks paused.
            gamesystem.scenarioSettings.SetContinuousAttacksPaused(true);
            var director = gamesystem.scenarioSettings.director;
            if (director != null && director.playableGraph.IsValid())
            {
                for (var i = 0; i < director.playableGraph.GetRootPlayableCount(); i++)
                {
                    director.playableGraph.GetRootPlayable(i).SetSpeed(0);
                }
            }

            // The level's attack waves (waves.json): none, on a clock of their own.
            gamesystem.AttackSettings.SetWaves(new LevelWavesDef(), null);
            gamesystem.AttackSettings.ApplyOnStart();

            // Enemy spawners: unregistered, so TimeManager no longer ticks them, but kept in the scene because their
            // transforms are the level's monster spawn points.
            if (holder.genericObjects.TryGetValue(typeof(ZombieHole), out var holes))
            {
                foreach (var hole in holes.OfType<ZombieHole>().ToList())
                {
                    hole.UnregisterObject();
                }
            }

            // Every acting unit.
            var toRemove = new List<Entity>();
            toRemove.AddRange(holder.zombies);
            toRemove.AddRange(holder.soldiers);
            toRemove.AddRange(holder.workers);
            toRemove.AddRange(holder.traps);

            foreach (var entity in toRemove.Where(e => e != null).Distinct().ToList())
            {
                entity.DeleteMe();
            }

            PoolManager.Pools[Pools.Projectiles].DespawnAll();

            arenaCenter = FindArenaCenter();
        }

        private Vector3? arenaCenter;

        public Vector3 ArenaCenter => arenaCenter ?? throw new InvalidOperationException("Call PrepareArena first.");

        private Vector3 FindArenaCenter()
        {
            var baseCenter = GameobjectHolder.Instance.structures.Values.SelectMany(s => s).OfType<BaseCenter>().FirstOrDefault();
            var spawn = Gamesystem.Instance.scenarioSettings.monsterSpawnPoints?.Select(s => s.spawn).FirstOrDefault(t => t != null);
            if (baseCenter == null || spawn == null)
            {
                throw new InvalidOperationException("The level needs a BaseCenter and a monster spawn point to place the test arena.");
            }

            return NearestWalkable(Vector3.Lerp(baseCenter.GetPosition(), spawn.position, 0.5f));
        }

        public void RevealMap()
        {
            Gamesystem.Instance.FogOfWar.SetFullyRevealed(true);
        }

        public Vector3 NearestWalkable(Vector3 position)
        {
            var nearest = AstarPath.active.GetNearest(position, NNConstraint.Default);
            if (nearest.node == null)
            {
                throw new InvalidOperationException($"No walkable pathfinding node near {position}");
            }

            var result = nearest.position;
            result.z = position.z;
            return result;
        }

        public long Spawn(string prefabId, Vector3 position)
        {
            var prefab = Gamesystem.Instance.GetPrefabById(prefabId);
            if (prefab == null)
            {
                throw new ArgumentException($"Prefab {prefabId} has no prefab: no entity prefab under Assets/_ProjectGama/Prefabs carries it.");
            }

            var go = Gamesystem.CreateObject(prefab, position, true);
            var entity = go.GetEntity();
            if (entity == null)
            {
                throw new InvalidOperationException($"Prefab {prefabId} has no Entity component.");
            }

            return entity.GetEntityId();
        }

        public EntityState Get(long id)
        {
            var entity = Find(id);
            if (entity == null)
            {
                return EntityState.Missing(id);
            }

            return new EntityState(
                id,
                true,
                IsRegistered(entity),
                entity.prefabId,
                PrefabName(entity),
                entity.team == Team.Player ? Side.Player : Side.Enemy,
                entity.hp,
                entity.maxHp,
                entity.armor,
                entity.isAlive,
                entity.GetPosition());
        }

        // Instantiate names the copy of a prefab "<prefab>(Clone)"; the entity may sit on a child of it.
        private static string PrefabName(Entity entity)
        {
            for (var t = entity.transform; t != null; t = t.parent)
                if (t.name.EndsWith("(Clone)")) return t.name.Substring(0, t.name.Length - "(Clone)".Length);
            return null;
        }

        public void Damage(long targetId, int amount, long dealerId = 0)
        {
            var target = Require(targetId);
            var dealer = dealerId != 0 ? Require(dealerId) : null;
            target.ReceiveDamage(amount, dealer, false, target.GetPosition(), AttackType.Default);
        }

        public void DamageAs(long targetId, int amount, string attackType)
        {
            var target = Require(targetId);
            target.ReceiveCalculateDamage(amount, null, false, target.GetPosition(), ParseEnum<AttackType>(attackType));
        }

        public void Remove(long id)
        {
            Require(id).DeleteMe();
        }

        public void OrderAttack(long attackerId, long targetId)
        {
            if (!(Require(attackerId) is Character attacker))
            {
                throw new ArgumentException($"Entity {attackerId} is not a Character and cannot attack.");
            }

            // The AI re-picks its target from its aggression list every tick, so make this target the most hated one.
            var target = Require(targetId);
            attacker.Ai.AddAggression(target, OrderedAggression, OrderedAggression);
            attacker.SetAttackTarget(target, true);
        }

        private const int OrderedAggression = 100000;

        public IReadOnlyCollection<long> DamagedBy(long enemyId)
        {
            if (Require(enemyId) is Zombie zombie && zombie.wasAttackedBy != null)
            {
                return zombie.wasAttackedBy.Where(e => e != null).Select(e => e.GetEntityId()).ToList();
            }

            return Array.Empty<long>();
        }

        public IReadOnlyList<long> AliveIds(Side side)
        {
            var team = side == Side.Player ? Team.Player : Team.Zombies;
            var holder = GameobjectHolder.Instance;
            return holder.soldiers.Cast<Character>()
                .Concat(holder.workers)
                .Concat(holder.zombies)
                .Concat(holder.traps)
                .Where(c => c != null && c.isAlive && c.team == team)
                .Select(c => c.GetEntityId())
                .Distinct()
                .ToList();
        }

        public int GetResource(string resource)
        {
            return Gamestatus.Instance.resources[ParseEnum<GameResource>(resource)];
        }

        public void AddResource(string resource, int amount)
        {
            Gamestatus.Instance.AddResource(amount, ParseEnum<GameResource>(resource));
        }

        public int GetResourceCapacity(string resource)
        {
            return Gamestatus.Instance.GetResourceCapacityLimit(ParseEnum<GameResource>(resource));
        }

        public bool Pay(string resource, int amount)
        {
            return Gamestatus.Instance.Pay(amount, false, ParseEnum<GameResource>(resource));
        }

        public double GameTimeSeconds => Gamesystem.Instance.timeManager.GetTimeInGameSeconds();

        public double SecondsSinceLevelStart => Gamesystem.Instance.timeManager.GetSecondsSinceStart();

        public double ScenarioSeconds => Gamesystem.Instance.AttackSettings.ScenarioSeconds;

        public string LoadLevelWaves(string json)
        {
            var settings = Gamesystem.Instance.AttackSettings;
            var file = ContentDatabase.WavesFilePath(settings.gameObject.scene.name);
            var spawnNames = Gamesystem.Instance.scenarioSettings.monsterSpawnPoints.Select(s => s.name).ToList();
            try
            {
                settings.SetWaves(ContentDatabase.ParseLevelWaves(file, json, spawnNames), null);
            }
            catch (ContentException e)
            {
                return e.Message;
            }
            settings.continousAttacks.OnStart();
            settings.ApplyOnStart();
            return null;
        }

        public IReadOnlyDictionary<string, Vector3> MonsterSpawnPoints =>
            Gamesystem.Instance.scenarioSettings.monsterSpawnPoints.ToDictionary(s => s.name, s => s.spawn.position);

        public int ActiveProjectiles => PoolManager.Pools[Pools.Projectiles].Count;

        public bool BuyUpgrade(long entityId, string purchasableId)
        {
            var entity = Require(entityId);
            var offer = entity.GetAvailableUpgrades()?.FirstOrDefault(o => o.purchasable == purchasableId);
            return offer != null && entity.BuyAndApplyUpgrade(offer, payCost: false);
        }

        public IReadOnlyList<string> AvailableUpgrades(long entityId)
        {
            var entity = Require(entityId);
            return Assets._ProjectGama.Scripts.Util.CharUtils.GetAvailableUpgrades(entity, entity.GetAvailableUpgrades())
                ?.Select(o => o.purchasable).ToList() ?? new List<string>();
        }

        public string ReadField(long entityId, string fieldName)
        {
            var entity = Require(entityId);
            var field = entity.GetType().GetField(fieldName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                        ?? throw new ArgumentException($"{entity.GetType().Name} has no public field {fieldName}.");
            var value = field.GetValue(entity);
            if (value is System.Collections.IEnumerable items && !(value is string))
                return string.Join(", ", items.Cast<object>().Select(i => Convert.ToString(i, System.Globalization.CultureInfo.InvariantCulture)));
            return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
        }

        public string SaveEntityJson(long entityId) => Gamesystem.Instance.Gamesaver.ToJson(Require(entityId));

        public void LoadEntityJson(long entityId, string json) => Gamesystem.Instance.Gamesaver.FromJson(json, Require(entityId));

        public long SaveAndLoadEntity(long entityId)
        {
            var entity = Require(entityId);
            var saver = Gamesystem.Instance.Gamesaver;
            var (prefabId, position, rotation, json) = (entity.prefabId, entity.transform.position, entity.transform.rotation, saver.ToJson(entity));
            entity.DeleteMe();
            // A new id: the removed entity unregisters its own only when Unity destroys it at the end of the frame.
            return saver.LoadObject<Entity>(Gamesystem.GetNextEntityId(), prefabId, position, rotation, json).GetEntity().GetEntityId();
        }

        public IReadOnlyList<string> ValidatePrefabs() => EntityPrefabs.Validate(EntityPrefabs.All, Gamesystem.Instance.GetPrefabById);

        public bool UseSkill(long entityId, string skillId)
        {
            if (!(Require(entityId) is Player player))
                throw new ArgumentException($"Entity {entityId} is not a player unit; only player units have skills.");
            var skill = player.GetEntitySkill(Assets._ProjectGama.Scripts.Content.ContentDatabase.GetSkill(skillId));
            if (skill == null)
            {
                skill = Gamesystem.Instance.SkillSystem.CreateEntitySkill(player, skillId, null, default(Hotkeys));
                player.AddSkill(skill);
            }
            var trigger = new Assets._ProjectGama.Scripts.Data.SkillTriggerData();
            if (!skill.CanUse(player, trigger)) return false;
            skill.OnTrigger(player, Assets._ProjectGama.Scripts.Data.TriggerType.ClickOnSkill, trigger);
            return true;
        }

        public void AddExperience(long entityId, int xp)
        {
            if (!(Require(entityId) is Character character))
                throw new ArgumentException($"Entity {entityId} is not a character; only characters gain experience.");
            character.AddXp(xp);
        }

        public IReadOnlyList<string> SkillIds(long entityId) =>
            Require(entityId) is Player player
                ? player.skillData.Keys.ToList()
                : throw new ArgumentException($"Entity {entityId} is not a player unit; only player units have skills.");

        public IReadOnlyList<string> ActiveEffects(long entityId) =>
            Require(entityId).GetEffects()?.effects?.Select(e => e.effect.GetType().Name).ToList() ?? new List<string>();

        public long BuildFromMenu(string category, string label, Vector3 position)
        {
            var item = FindMenuItem(category, label);
            if (!(item.entity is SpawnBuildEntity spawn))
            {
                throw new ArgumentException($"Build menu item \"{label}\" builds a {item.entity?.GetType().Name ?? "nothing"}, not a spawned entity.");
            }

            var go = Gamesystem.Instance.MapEditor.SpawnObject(position, spawn.prefab, Quaternion.identity, spawn.OnSpawned, item);
            return go.GetEntity().GetEntityId();
        }

        public bool PayForMenuItem(string category, string label)
        {
            var item = FindMenuItem(category, label);
            var mapEditor = Gamesystem.Instance.MapEditor;
            if (!mapEditor.CanBuy(item)) return false;
            mapEditor.Buy(item);
            return true;
        }

        private static BuildMenuItem FindMenuItem(string category, string label)
        {
            var menu = Gamesystem.Instance.buildingSettings.Items;
            return menu.FirstOrDefault(c => c.label == category)?.items.FirstOrDefault(i => i.label == label)
                   ?? throw new ArgumentException($"No build menu item \"{label}\" in category \"{category}\". Categories: " +
                                                  string.Join("; ", menu.Select(c => $"{c.label}: {string.Join(", ", c.items.Select(i => i.label))}")));
        }

        public IReadOnlyList<long> SelectedIds
        {
            get
            {
                var selector = Gamesystem.Instance.GameobjectSelector;
                var selected = selector.GetSelectedEntities().Where(e => e != null).ToList();
                var single = selector.GetSingleSelectedEntity();
                if (single != null && !selected.Contains(single)) selected.Add(single);
                return selected.Select(e => e.GetEntityId()).ToList();
            }
        }

        public long ContextMenuEntityId => Gamesystem.Instance.ContextMenuManager.OpenEntity is Entity entity && entity != null ? entity.GetEntityId() : 0;

        public Vector2 BuildMenuButtonScreenPosition(string category, string label = null)
        {
            var menu = Gamesystem.Instance.MapEditor.buildMenus.FirstOrDefault(c => c.label == category)
                       ?? throw new ArgumentException($"No build menu category \"{category}\".");
            var button = label == null
                ? menu.mainButton
                : (menu.items.FirstOrDefault(i => i.label == label) ?? throw new ArgumentException($"No item \"{label}\" in build menu category \"{category}\".")).GetGameObject();
            if (button == null)
            {
                throw new InvalidOperationException($"Build menu {category}/{label} has no button in this level's UI.");
            }

            var rect = (RectTransform) button.transform;
            var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            return RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center));
        }

        public IReadOnlyList<string> ShowPopupPage(string pageId)
        {
            var mapEditor = Gamesystem.Instance.MapEditor;
            mapEditor.OpenPopupPage(ContentDatabase.GetPage(pageId));
            try
            {
                var header = mapEditor.popupPage.GetChildByNameRecursively("PopupPageHeadlineText").GetComponent<TextMeshProUGUI>().text;
                var content = mapEditor.popupPage.GetChildByNameRecursively("PopupPageContentPanel");
                return new[] { header }.Concat(content.GetComponentsInChildren<TextMeshProUGUI>(false).Select(t => t.text)).ToList();
            }
            finally
            {
                mapEditor.ClosePopupPage();
            }
        }

        public IReadOnlyList<string> ShowContextMenuInfo(long entityId)
        {
            var entity = Find(entityId) ?? throw new ArgumentException($"No entity #{entityId}.");
            var menu = Gamesystem.Instance.ContextMenuManager;
            menu.OpenContextMenu(entity, false);
            try
            {
                var info = Gamesystem.Instance.MapEditor.entityClickInfoCache;
                return new[] { info.itemTitle, info.itemBriefDescription, info.itemAdditionalDescription }
                    .Select(go => go.GetComponent<TextMeshProUGUI>().text).ToList();
            }
            finally
            {
                menu.CloseOpenObjectContextMenu();
            }
        }

        public long HoveredEntityId
        {
            get
            {
                var hovered = Gamesystem.Instance.HoverSelectorManager.currentlyHoverSelectedEntity;
                return hovered != null ? hovered.GetEntityId() : 0;
            }
        }

        public bool IsAiming(long entityId) => Require(entityId).IsAiming;

        public Vector3 BaseCenterPosition =>
            (GameobjectHolder.Instance.structures.Values.SelectMany(s => s).OfType<BaseCenter>().FirstOrDefault()
             ?? throw new InvalidOperationException("The level has no BaseCenter.")).GetPosition();

        public bool CanBuildMenuItemAt(string category, string label, Vector3 position)
        {
            var editor = Gamesystem.Instance.MapEditor;
            var menu = editor.buildMenus.FirstOrDefault(c => c.label == category)
                       ?? throw new ArgumentException($"No build menu category \"{category}\".");
            var item = menu.items.FirstOrDefault(i => i.label == label)
                       ?? throw new ArgumentException($"No item \"{label}\" in build menu category \"{category}\".");
            var tile = TilemapUtils.TileCenter(Gamesystem.Instance.StructuresTilemap.WorldToCell(position), Gamesystem.Instance.StructuresTilemap);
            return editor.CanBuildOn(item, tile) && editor.CanBuildAtPosition(item, tile, false);
        }

        public void SetUiProfile(bool? phone, float dpi = 0, Rect? safeArea = null)
        {
            UiProfile.Force(phone, dpi > 0 ? dpi : (float?) null, safeArea);
        }

        private static Entity Find(long id)
        {
            var holder = GameobjectHolder.Instance;
            if (holder == null || !holder.references.TryGetValue(id, out var entity) || entity == null)
            {
                return null;
            }

            return entity;
        }

        private static Entity Require(long id)
        {
            var entity = Find(id);
            if (entity == null)
            {
                throw new ArgumentException($"No live entity with id {id}.");
            }

            return entity;
        }

        private static bool IsRegistered(Entity entity)
        {
            var holder = GameobjectHolder.Instance;
            if (!holder.entities.Contains(entity))
            {
                return false;
            }

            switch (entity)
            {
                case Zombie zombie: return holder.zombies.Contains(zombie);
                case Soldier soldier: return holder.soldiers.Contains(soldier);
                case Worker worker: return holder.workers.Contains(worker);
                case Trap trap: return holder.traps.Contains(trap);
                case Structure structure: return holder.structures.Values.Any(list => list.Contains(structure));
                default: return holder.genericObjects.Values.Any(list => list.Contains(entity));
            }
        }

        public long LoadEntityFromLegacySave(long entityId, int legacyPrefabNumber)
        {
            var entity = Require(entityId);
            var saver = Gamesystem.Instance.Gamesaver;
            var json = saver.ToJson(entity);
            var idInJson = $"\"prefabId\":\"{entity.prefabId}\"";
            if (!json.Contains(idInJson)) throw new InvalidOperationException($"The saved JSON has no {idInJson}: {json}");
            json = json.Replace(idInJson, $"\"prefabId\":{legacyPrefabNumber}");
            var (position, rotation) = (entity.transform.position, entity.transform.rotation);
            var settings = new ES3Settings(System.IO.Path.Combine(Application.temporaryCachePath, "legacy-prefab-id-test.es3"));
            try
            {
                ES3.Save("1-prefabId", legacyPrefabNumber, settings);
                entity.DeleteMe();
                return saver.LoadObject<Entity>(Gamesystem.GetNextEntityId(), Gamesaver.LoadPrefabId("1-prefabId", settings), position, rotation, json).GetEntity().GetEntityId();
            }
            finally
            {
                ES3.DeleteFile(settings);
            }
        }

        public IReadOnlyList<string> ValidateSceneEntities()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            return EntityPrefabs.ValidateSceneEntities(scene.name, scene.GetRootGameObjects(), EntityPrefabs.All);
        }

        private static T ParseEnum<T>(string name) where T : struct, Enum
        {
            if (Enum.TryParse<T>(name, false, out var value) && Enum.IsDefined(typeof(T), value))
            {
                return value;
            }

            throw new ArgumentException($"'{name}' is not a {typeof(T).Name}. Valid values: {string.Join(", ", Enum.GetNames(typeof(T)))}");
        }
    }
}
