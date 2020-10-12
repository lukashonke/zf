using System.IO;
using Assets.Scenes.Scripts.Gamesettings;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
#if UNITY_EDITOR

using UnityEditor;

#endif
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// load configurable data
    /// </summary>
    public class Gamesettings: MonoBehaviour
    {
        public static Gamesettings Instance;

        public Settings settings;

        void OnEnable()
        {
            Instance = this;
            Load();
        }

        void Awake()
        {
        }

        public void Load()
        {
            var path = Path.Combine(Application.persistentDataPath, "settings.json");

            if (!File.Exists(path))
            {
                var defaultSettings = new Settings
                {
                    pathfinding = new PathfindingSettings(),
                    possessed = new PossessedSettings(),
                    soldier = new SoldierSettings(),
                    zombie = new ZombieSettings()
                };

                var json = JsonUtility.ToJson(defaultSettings);

                File.WriteAllText(path, json);
            }

            var t = File.ReadAllText(path);

            this.settings = (Settings) JsonUtility.FromJson(t, typeof(Settings));

            //-- do not apply settings this way anymore..
            //ApplySettings(this.settings);
        }

        private void ApplySettings(Settings s)
        {
#if UNITY_EDITOR

            GameObject go;
            string path;

            // zombie
            path = "Assets/Scenes/Resources/Prefabs/Enemies/Zombie/Zombie.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var zombie = go.GetComponent<Zombie>();

            zombie.hp = s.zombie.hp;
            zombie.maxHp = s.zombie.hp;
            zombie.moveSpeed = s.zombie.moveSpeed;
            zombie.deadBodySlowOthersMul = s.zombie.deadBodySlowOthersMul;
            zombie.primaryAttackDistance = s.zombie.primaryAttackDistance;
            zombie.meleeDistance = s.zombie.meleeDistance;
            zombie.meleeDamage = s.zombie.meleeDamage;
            zombie.meleeDamageRandomAdd = s.zombie.meleeDamageRandomAdd;
            zombie.minSeekPathPeriod = s.zombie.minSeekPathPeriod;
            zombie.maxSeekPathPeriod = s.zombie.maxSeekPathPeriod;
            zombie.rotationSpeed = s.zombie.rotationSpeed;
            zombie.primaryCriticalHitChance = s.zombie.primaryCriticalHitChance;
            zombie.primaryCriticalDamageMultiplier = s.zombie.primaryCriticalDamageMultiplier;
            zombie.meleeCriticalHitChance = s.zombie.meleeCriticalHitChance;
            zombie.meleeCriticalDamageMultiplier = s.zombie.meleeCriticalDamageMultiplier;
            zombie.projectileCollideWithDeadBodyAndStopChance = s.zombie.projectileCollideWithDeadBodyAndStopChance;
            zombie.projectileColliderWithDeadBodyAndAlterDamageChance = s.zombie.projectileColliderWithDeadBodyAndAlterDamageChance;
            zombie.projectileCollideWithDeadBodyAlterMul = s.zombie.projectileCollideWithDeadBodyAlterMul;

            zombie.meleeAttackInterval = s.zombie.meleeAttackInterval;
            zombie.aiUpdateInterval = s.zombie.aiUpdateInterval;
            zombie.rampageUpdateInterval = s.zombie.rampageUpdateInterval;
            zombie.visibilityRange = s.zombie.visibilityRange;
            zombie.aggressionReduceInterval = s.zombie.aggressionReduceInterval;
            zombie.howMuchCloserPerTickToNotRampage = s.zombie.howMuchCloserPerTickToNotRampage;
            zombie.rampageCircleRadius = s.zombie.rampageCircleRadius;
            zombie.minRampageAggroToAdd = s.zombie.minRampageAggroToAdd;
            zombie.rampageThresholdSeconds = s.zombie.rampageThresholdSeconds;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // possessed
            path = "Assets/Scenes/Resources/Prefabs/Enemies/Possessed/Possessed.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            zombie = go.GetComponent<Zombie>();

            zombie.hp = s.possessed.hp;
            zombie.maxHp = s.possessed.hp;
            zombie.moveSpeed = s.possessed.moveSpeed;
            zombie.deadBodySlowOthersMul = s.possessed.deadBodySlowOthersMul;
            zombie.primaryAttackDistance = s.possessed.primaryAttackDistance;
            zombie.meleeDistance = s.possessed.meleeDistance;
            zombie.meleeDamage = s.possessed.meleeDamage;
            zombie.meleeDamageRandomAdd = s.possessed.meleeDamageRandomAdd;
            zombie.minSeekPathPeriod = s.possessed.minSeekPathPeriod;
            zombie.maxSeekPathPeriod = s.possessed.maxSeekPathPeriod;
            zombie.rotationSpeed = s.possessed.rotationSpeed;
            zombie.primaryCriticalHitChance = s.possessed.primaryCriticalHitChance;
            zombie.primaryCriticalDamageMultiplier = s.possessed.primaryCriticalDamageMultiplier;
            zombie.meleeCriticalHitChance = s.possessed.meleeCriticalHitChance;
            zombie.meleeCriticalDamageMultiplier = s.possessed.meleeCriticalDamageMultiplier;
            zombie.projectileCollideWithDeadBodyAndStopChance = s.possessed.projectileCollideWithDeadBodyAndStopChance;
            zombie.projectileColliderWithDeadBodyAndAlterDamageChance = s.possessed.projectileColliderWithDeadBodyAndAlterDamageChance;
            zombie.projectileCollideWithDeadBodyAlterMul = s.possessed.projectileCollideWithDeadBodyAlterMul;

            zombie.meleeAttackInterval = s.possessed.meleeAttackInterval;
            zombie.aiUpdateInterval = s.possessed.aiUpdateInterval;
            zombie.rampageUpdateInterval = s.possessed.rampageUpdateInterval;
            zombie.visibilityRange = s.possessed.visibilityRange;
            zombie.aggressionReduceInterval = s.possessed.aggressionReduceInterval;
            zombie.howMuchCloserPerTickToNotRampage = s.possessed.howMuchCloserPerTickToNotRampage;
            zombie.rampageCircleRadius = s.possessed.rampageCircleRadius;
            zombie.minRampageAggroToAdd = s.possessed.minRampageAggroToAdd;
            zombie.rampageThresholdSeconds = s.possessed.rampageThresholdSeconds;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // soldier
            path = "Assets/Scenes/Resources/Prefabs/Soldiers/Soldier/Soldier.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var soldier = go.GetComponent<Soldier>();

            soldier.hp = s.soldier.hp;
            soldier.maxHp = s.soldier.hp;
            soldier.moveSpeed = s.soldier.moveSpeed;
            soldier.deadBodySlowOthersMul = s.soldier.deadBodySlowOthersMul;
            soldier.primaryAttackDistance = s.soldier.primaryAttackDistance;
            soldier.meleeDistance = s.soldier.meleeDistance;
            soldier.meleeDamage = s.soldier.meleeDamage;
            soldier.meleeDamageRandomAdd = s.soldier.meleeDamageRandomAdd;
            soldier.minSeekPathPeriod = s.soldier.minSeekPathPeriod;
            soldier.maxSeekPathPeriod = s.soldier.maxSeekPathPeriod;
            soldier.rotationSpeed = s.soldier.rotationSpeed;
            soldier.primaryCriticalHitChance = s.soldier.primaryCriticalHitChance;
            soldier.primaryCriticalDamageMultiplier = s.soldier.primaryCriticalDamageMultiplier;
            soldier.meleeCriticalHitChance = s.soldier.meleeCriticalHitChance;
            soldier.meleeCriticalDamageMultiplier = s.soldier.meleeCriticalDamageMultiplier;
            soldier.projectileCollideWithDeadBodyAndStopChance = s.soldier.projectileCollideWithDeadBodyAndStopChance;
            soldier.projectileColliderWithDeadBodyAndAlterDamageChance = s.soldier.projectileColliderWithDeadBodyAndAlterDamageChance;
            soldier.projectileCollideWithDeadBodyAlterMul = s.soldier.projectileCollideWithDeadBodyAlterMul;

            soldier.panicChancePerSingleZombie = s.soldier.panicChancePerSingleZombie;
            soldier.fastRetreatChance = s.soldier.fastRetreatChance;

            soldier.shootInterval = s.soldier.shootInterval;
            soldier.reloadDuration = s.soldier.reloadDuration;
            soldier.aiUpdateInterval = s.soldier.aiUpdateInterval;
            soldier.visibilityRange = s.soldier.visibilityRange;
            soldier.rotateBeforeFiring = s.soldier.rotateBeforeFiring;
            soldier.aggressionReduceInterval = s.soldier.aggressionReduceInterval;
            soldier.meleeAttackInterval = s.soldier.meleeAttackInterval;
            soldier.magazineCapacity = s.soldier.magazineCapacity;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // worker
            path = "Assets/Scenes/Resources/Prefabs/Soldiers/Worker/Worker.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var worker = go.GetComponent<Worker>();

            worker.hp = s.worker.hp;
            worker.maxHp = s.worker.hp;
            worker.moveSpeed = s.worker.moveSpeed;
            worker.deadBodySlowOthersMul = s.worker.deadBodySlowOthersMul;
            worker.primaryAttackDistance = s.worker.primaryAttackDistance;
            worker.meleeDistance = s.worker.meleeDistance;
            worker.meleeDamage = s.worker.meleeDamage;
            worker.meleeDamageRandomAdd = s.worker.meleeDamageRandomAdd;
            worker.minSeekPathPeriod = s.worker.minSeekPathPeriod;
            worker.maxSeekPathPeriod = s.worker.maxSeekPathPeriod;
            worker.rotationSpeed = s.worker.rotationSpeed;
            worker.primaryCriticalHitChance = s.worker.primaryCriticalHitChance;
            worker.primaryCriticalDamageMultiplier = s.worker.primaryCriticalDamageMultiplier;
            worker.meleeCriticalHitChance = s.worker.meleeCriticalHitChance;
            worker.meleeCriticalDamageMultiplier = s.worker.meleeCriticalDamageMultiplier;
            worker.projectileCollideWithDeadBodyAndStopChance = s.worker.projectileCollideWithDeadBodyAndStopChance;
            worker.projectileColliderWithDeadBodyAndAlterDamageChance = s.worker.projectileColliderWithDeadBodyAndAlterDamageChance;
            worker.projectileCollideWithDeadBodyAlterMul = s.worker.projectileCollideWithDeadBodyAlterMul;

            worker.panicChancePerSingleZombie = s.worker.panicChancePerSingleZombie;
            worker.fastRetreatChance = s.worker.fastRetreatChance;

            worker.aiUpdateInterval = s.worker.aiUpdateInterval;
            worker.aiUpdateInterval = s.worker.aiUpdateInterval;
            worker.visibilityRange = s.worker.visibilityRange;
            worker.aggressionReduceInterval = s.worker.aggressionReduceInterval;
            worker.meleeAttackInterval = s.worker.meleeAttackInterval;
            worker.workDistance = s.worker.workDistance;
            worker.reloadTrapSpeedMul = s.worker.reloadTrapSpeed;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // worker
            path = "Assets/Scenes/Resources/Prefabs/Tiles/Structures/WoodenWall.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var wall = go.GetComponent<WoodenWall>();

            wall.hp = s.woodenWall.hp;
            wall.maxHp = s.woodenWall.hp;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // zombie bait
            path = "Assets/Scenes/Resources/Prefabs/ZombieBait/ZombieBait.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var bait = go.GetComponent<ZombieBait>();

            bait.hp = s.zombieBait.hp;
            bait.maxHp = s.zombieBait.hp;
            bait.baitSendInterval = s.zombieBait.baitSendInterval;
            bait.baitSendIntervalRandom = s.zombieBait.baitSendIntervalRandom;
            bait.aggroGenerated = s.zombieBait.aggroGenerated;
            bait.range = s.zombieBait.range;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            // zobmbie hole
            path = "Assets/Scenes/Resources/Prefabs/Enemies/ZombieHole/ZombieHole.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var hole = go.GetComponent<ZombieHole>();

            hole.zombieSpawnInterval = s.zombieHole.zombieSpawnInterval;
            hole.zombieSpawnIntervalRandomAdd = s.zombieHole.zombieSpawnIntervalRandomAdd;
            hole.zombieChance = s.zombieHole.zombieChance;
            hole.numberToSpawn = s.zombieHole.numberToSpawn;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

#endif
        }
    }
}
