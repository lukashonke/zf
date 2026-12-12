using System;
using System.Collections.Generic;
using UnityEngine;

// The seam between the game (Assembly-CSharp, which no asmdef can reference) and the play mode tests.
// This assembly has no game references: the game implements IGameDriver and registers it in GameBridge
// at startup; tests reference this assembly and drive the game only through the interface.
// Ids such as prefab and resource names are the game's prefab ids (Entity.prefabId) and GameResource enum value names;
// the driver throws on an unknown name, so a renamed value fails loudly instead of silently.
namespace Zf.TestBridge
{
    public enum Side
    {
        Player,
        Enemy,
    }

    /// <summary>A snapshot of one entity, taken when <see cref="IGameDriver.Get"/> was called.</summary>
    public readonly struct EntityState
    {
        public readonly long Id;
        /// <summary>False once the GameObject is destroyed (a dead body that disappeared, or a removed entity).</summary>
        public readonly bool Exists;
        /// <summary>True while the entity is listed in the game's registries (GameobjectHolder).</summary>
        public readonly bool IsRegistered;
        public readonly string PrefabId;
        /// <summary>The name of the prefab asset the entity was instantiated from; null for an entity placed in the scene.</summary>
        public readonly string Prefab;
        public readonly Side Side;
        public readonly int Hp;
        public readonly int MaxHp;
        public readonly int Armor;
        public readonly bool IsAlive;
        public readonly Vector3 Position;

        public EntityState(long id, bool exists, bool isRegistered, string prefabId, string prefab, Side side, int hp, int maxHp, int armor, bool isAlive, Vector3 position)
        {
            Id = id;
            Exists = exists;
            IsRegistered = isRegistered;
            PrefabId = prefabId;
            Prefab = prefab;
            Side = side;
            Hp = hp;
            MaxHp = maxHp;
            Armor = armor;
            IsAlive = isAlive;
            Position = position;
        }

        public static EntityState Missing(long id) => new EntityState(id, false, false, null, null, Side.Player, 0, 0, 0, false, Vector3.zero);

        public override string ToString() => Exists
            ? $"#{Id} {PrefabId} ({Prefab}, {Side}) hp {Hp}/{MaxHp} armor {Armor} {(IsAlive ? "alive" : "dead")} at {Position}{(IsRegistered ? "" : " unregistered")}"
            : $"#{Id} (destroyed)";
    }

    /// <summary>What a test may do to and observe in a running level. Implemented by the game.</summary>
    public interface IGameDriver
    {
        /// <summary>True once a level scene is loaded and its Gamesystem, Gamestatus and pathfinding have started.</summary>
        bool IsLevelReady { get; }

        /// <summary>
        /// Turns the running level into a quiet test arena: stops the scenario timeline, attack waves, continuous
        /// attacks and enemy spawners, and removes every character and trap, so only what the test spawns acts.
        /// Buildings may still produce workers later; tests should follow the ids they spawned.
        /// </summary>
        void PrepareArena();

        /// <summary>An open walkable point between the player's base and the enemy spawn points, for tests to spawn around.</summary>
        Vector3 ArenaCenter { get; }

        /// <summary>
        /// Lifts the player's fog of war over the whole map (the game's "fow" console command). Without it, player
        /// units and traps only see enemies near player units that reveal the fog.
        /// </summary>
        void RevealMap();

        /// <summary>The closest walkable pathfinding node to a position.</summary>
        Vector3 NearestWalkable(Vector3 position);

        /// <summary>Spawns a prefab through the game's own Gamesystem.CreateObject and returns its entity id.</summary>
        long Spawn(string prefabId, Vector3 position);

        EntityState Get(long id);

        /// <summary>Applies raw damage through Entity.ReceiveDamage (armor applies, damage modifiers do not).</summary>
        void Damage(long targetId, int amount, long dealerId = 0);

        /// <summary>
        /// Deals damage of an attack type (an AttackType name) the way attacks do, through Entity.ReceiveCalculateDamage:
        /// the target's damage modifiers, the attack type against its armor type (Content/damage.json) and its armor strength apply.
        /// </summary>
        void DamageAs(long targetId, int amount, string attackType);

        /// <summary>Removes an entity the way the game does (Entity.DeleteMe).</summary>
        void Remove(long id);

        /// <summary>Orders a character to attack a target (Character.SetAttackTarget).</summary>
        void OrderAttack(long attackerId, long targetId);

        /// <summary>Ids of the entities that have damaged an enemy (Zombie.wasAttackedBy). Empty for other entities.</summary>
        IReadOnlyCollection<long> DamagedBy(long enemyId);

        /// <summary>Ids of the registered, living characters and traps of a side.</summary>
        IReadOnlyList<long> AliveIds(Side side);

        int GetResource(string resource);
        void AddResource(string resource, int amount);

        /// <summary>The most of a resource the player can hold (storage capacity); 0 means unlimited.</summary>
        int GetResourceCapacity(string resource);

        /// <summary>Gamestatus.Pay: spends the amount if the player has it and returns whether it did.</summary>
        bool Pay(string resource, int amount);

        /// <summary>Game clock in game seconds (TimeManager, 144 game seconds per simulated second).</summary>
        double GameTimeSeconds { get; }

        /// <summary>Simulated seconds since the level started, as the timed waves (waves.json timedWaves) count them.</summary>
        double SecondsSinceLevelStart { get; }

        /// <summary>Seconds on the level's scenario clock, the time base of waves and continuous attacks in waves.json.</summary>
        double ScenarioSeconds { get; }

        /// <summary>
        /// Replaces the level's attack waves with this waves.json text, checked like the level's own file, and restarts
        /// the scenario clock at 0 (on its own: the arena's Timeline stays frozen). Returns the error text, or null.
        /// </summary>
        string LoadLevelWaves(string json);

        /// <summary>The level's named monster spawn points (ScenarioSettings.monsterSpawnPoints) and their positions.</summary>
        IReadOnlyDictionary<string, Vector3> MonsterSpawnPoints { get; }

        /// <summary>Number of projectiles currently spawned from the projectile pool.</summary>
        int ActiveProjectiles { get; }

        /// <summary>
        /// Loads every content file again through ContentDatabase.Reload and returns null on success or the error text.
        /// With a folder, loads that folder instead of Content/ and leaves the content unloaded afterwards, so the next use
        /// reads Content/ again. Needs no level.
        /// </summary>
        string ReloadContent(string folder = null);

        /// <summary>A human-readable summary of the level (units per prefab, spawn points), for failure messages.</summary>
        string DescribeLevel();

        /// <summary>
        /// Buys a purchasable (an id from Content/purchasables) that the entity offers, without paying, through
        /// Entity.BuyAndApplyUpgrade. Returns false when the entity does not offer it or refuses it.
        /// </summary>
        bool BuyUpgrade(long entityId, string purchasableId);

        /// <summary>Ids of the purchasables the entity can buy right now (CharUtils.GetAvailableUpgrades).</summary>
        IReadOnlyList<string> AvailableUpgrades(long entityId);

        /// <summary>
        /// A public field of the entity, formatted with the invariant culture, to assert on stats. A collection is
        /// written as its elements joined by ", ".
        /// </summary>
        string ReadField(long entityId, string fieldName);

        /// <summary>The JSON Gamesaver.Save writes for the entity (Gamesaver.ToJson). Writes no file.</summary>
        string SaveEntityJson(long entityId);

        /// <summary>Fills the entity from JSON of <see cref="SaveEntityJson"/> the way Gamesaver.Load does (Gamesaver.FromJson).</summary>
        void LoadEntityJson(long entityId, string json);

        /// <summary>
        /// Saves the entity the way Gamesaver.Save does (its prefabId, position and JSON), removes it and creates it again
        /// the way Gamesaver.Load does (prefab looked up by that prefabId), under a new id, which it returns.
        /// </summary>
        long SaveAndLoadEntity(long entityId);

        /// <summary>
        /// Problems in the entity prefabs and in the content that names them (EntityPrefabs.Validate against Gamesystem's
        /// prefab lookup), one line each naming the prefab or the file; empty when there are none.
        /// </summary>
        IReadOnlyList<string> ValidatePrefabs();

        /// <summary>
        /// Gives a player unit the skill (an id from Content/skills) if it lacks it, then triggers it the way its
        /// skill button does. Returns false when the skill cannot be used now (cooldown, already casting).
        /// </summary>
        bool UseSkill(long entityId, string skillId);

        /// <summary>
        /// Gives a player unit experience through Character.AddXp, which levels it up by Content/progress.json and
        /// hands out the skills and upgrades listed for its new levels. Units that cannot level up ignore it.
        /// </summary>
        void AddExperience(long entityId, int xp);

        /// <summary>Ids (from Content/skills) of the skills a player unit has.</summary>
        IReadOnlyList<string> SkillIds(long entityId);

        /// <summary>Class names of the effects (buffs, debuffs) active on the entity, such as "FearEffect".</summary>
        IReadOnlyList<string> ActiveEffects(long entityId);

        /// <summary>
        /// Places an item of the level's build menu (Content/build-menu.json), found by category and item label, the way
        /// the map editor does (MapEditor.SpawnObject with the item's spawn action). Only items that spawn an entity;
        /// returns the spawned entity's id.
        /// </summary>
        long BuildFromMenu(string category, string label, Vector3 position);

        /// <summary>
        /// Pays for an item of the level's build menu the way the map editor does when the player places it
        /// (MapEditor.CanBuy, then MapEditor.Buy). Returns false, and pays nothing, when the player cannot afford it.
        /// </summary>
        bool PayForMenuItem(string category, string label);

        /// <summary>Ids of the entities the player has selected (GameobjectSelector): the selected units, or the one selected building or trap.</summary>
        IReadOnlyList<long> SelectedIds { get; }

        /// <summary>Id of the entity whose context menu (ContextMenuManager) is open, or 0 when none is.</summary>
        long ContextMenuEntityId { get; }

        /// <summary>
        /// Screen position (pixels) of the centre of a build menu button: the button of the category when label is null,
        /// otherwise the item's button in the category's panel. Throws when the category has no button in the level's UI.
        /// </summary>
        Vector2 BuildMenuButtonScreenPosition(string category, string label = null);

        /// <summary>Opens a page of Content/pages as a popup (MapEditor.OpenPopupPage), closes it again and returns its visible texts, header first.</summary>
        IReadOnlyList<string> ShowPopupPage(string pageId);

        /// <summary>
        /// Opens the entity's context menu the way a click on it does (ContextMenuManager.OpenContextMenu), closes it
        /// again and returns its info panel texts: title, short description, additional description.
        /// </summary>
        IReadOnlyList<string> ShowContextMenuInfo(long entityId);

        /// <summary>Id of the entity under the hover pointer (HoverSelectorManager: the mouse, or a touch long press), or 0.</summary>
        long HoveredEntityId { get; }

        /// <summary>The player is aiming one of the entity's skills (it waits for a click or tap on the target).</summary>
        bool IsAiming(long entityId);

        /// <summary>Position of the player's BaseCenter (the building the level is lost with).</summary>
        Vector3 BaseCenterPosition { get; }

        /// <summary>The map editor would build the build menu item at the point now (MapEditor.CanBuildOn and CanBuildAtPosition): free, buildable ground in the base's building area.</summary>
        bool CanBuildMenuItemAt(string category, string label, Vector3 position);

        /// <summary>Forces the UI profile (UiProfile.Force): phone true / false, null for what the platform says; a screen density (0: the screen's) and a safe area in pixels (null: the screen's).</summary>
        void SetUiProfile(bool? phone, float dpi = 0, Rect? safeArea = null);

        /// <summary>
        /// Saves the entity the way Gamesaver did before prefab ids were strings, with its prefab as the old PrefabIds
        /// number <paramref name="legacyPrefabNumber"/> in a temporary Easy Save file and in its JSON, removes it and
        /// creates it again through Gamesaver (LoadPrefabId, LoadObject) under a new id, which it returns.
        /// </summary>
        long LoadEntityFromLegacySave(long entityId, int legacyPrefabNumber);

        /// <summary>
        /// Entities in the loaded level's scene that copy a prefab but carry another prefabId (EntityPrefabs.ValidateSceneEntities),
        /// one line each; empty when there are none.
        /// </summary>
        IReadOnlyList<string> ValidateSceneEntities();
    }

    // The driver is registered again on every play mode entry, so it must not be wiped by statics cleanup.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GameBridge
    {
        /// <summary>Set by the game at startup.</summary>
        public static IGameDriver Driver { get; set; }

        public static IGameDriver RequireDriver()
        {
            if (Driver == null)
            {
                throw new InvalidOperationException(
                    "No IGameDriver registered. The game registers it in a [RuntimeInitializeOnLoadMethod]; check that Assembly-CSharp compiled.");
            }

            return Driver;
        }
    }
}
