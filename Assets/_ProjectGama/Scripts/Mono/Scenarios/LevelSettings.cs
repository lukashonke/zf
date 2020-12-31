using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class LevelSettings : SerializedMonoBehaviour
    {
        public int currentTimeSeconds => (int) Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds();

        [JsonProperty][TabGroup("Attacks")] [Title("Prescriped waves of attacks.")] [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "generatedWaveName")]
        public List<AttackWave> attackWaves = new List<AttackWave>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined rooms when this mission starts.")]
        public List<PrebuiltRoom> rooms = new List<PrebuiltRoom>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined orders to spawned workers.")]
        public List<InitialWorkerOrder> workerOrders = new List<InitialWorkerOrder>();

        private List<AttackWave> attackWavesCopy;

        // ---- quick create wave

        [FoldoutGroup("QUICK WAVE")] [MultiLineProperty(5)]
        public string quickWaveDescription;

        public void SetQuickWaveDescription()
        {
            StringBuilder sb = new StringBuilder();

            var time = waveSpawnTimeSeconds;
            if (useCurrentGameTime)
            {
                time = (int) (Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds() / (double) DayNightManager.secondsPerSecond);
            }

            double minutes = (float) Math.Round(time / (double)60);


            sb.AppendLine($"Wave '{waveName}' has {quickWaveGroups.Count} groups that will spawn after {minutes} minutes.");

            switch (waveType)
            {
                case WaveType.Once:
                    sb.AppendLine($"Wave will spawn once.");
                    break;
                case WaveType.Repeated:
                    sb.AppendLine($"Wave will be repeated {waveRepeatCount} times after {waweRepeatIntervalSecondsMin}-{waweRepeatIntervalSecondsMax} seconds.");
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            int index = 0;
            foreach (var group in quickWaveGroups)
            {
                var behaviour = "";

                switch (group.behaviourType)
                {
                    case BehaviourType.Simple:
                        behaviour = group.behaviour.behaviour.ToString();
                        break;
                    case BehaviourType.Complex:
                        behaviour = "complex behaviour";
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                sb.AppendLine($"{++index}. group: {string.Join("; ", group.entitiesToSpawn.Select(e => $"{e.prefab.name} {e.minCount}-{e.maxCount}x"))} set as {behaviour}");
            }

            if (quickWaveGroups.Any())
            {
                sb.AppendLine("(Hit CREATE WAVE to confirm)");
            }

            quickWaveDescription = sb.ToString();
        }

        [FoldoutGroup("QUICK WAVE")][OnValueChanged("SetQuickWaveDescription")]
        public string waveName = "";

        [FoldoutGroup("QUICK WAVE")][MultiLineProperty(2)]
        public string waveDescription = "";

        [FoldoutGroup("QUICK WAVE")] [OnValueChanged("SetQuickWaveDescription")]
        public bool useCurrentGameTime = true;

        [FoldoutGroup("QUICK WAVE")] [OnValueChanged("SetQuickWaveDescription")][HideIf("useCurrentGameTime")]
        public int waveSpawnTimeSeconds;

        [FoldoutGroup("QUICK WAVE")]
        [OnValueChanged("SetQuickWaveDescription")]
        public WaveType waveType;

        [FoldoutGroup("QUICK WAVE")]
        [OnValueChanged("SetQuickWaveDescription")]
        [ShowIf("waveType", WaveType.Repeated)]
        public int waveRepeatCount = 0;

        [FoldoutGroup("QUICK WAVE")][HorizontalGroup("QUICK WAVE/Repeat Minmax")]
        [OnValueChanged("SetQuickWaveDescription")]
        [ShowIf("waveType", WaveType.Repeated)]
        public int waweRepeatIntervalSecondsMin;

        [FoldoutGroup("QUICK WAVE")][HorizontalGroup("QUICK WAVE/Repeat Minmax")]
        [OnValueChanged("SetQuickWaveDescription")]
        [ShowIf("waveType", WaveType.Repeated)]
        public int waweRepeatIntervalSecondsMax;

        [FoldoutGroup("QUICK WAVE")] [SceneObjectsOnly] [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [OnValueChanged("SetQuickWaveDescription")]
        public Transform waveGroupPosition;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [Tooltip("Simple = only one step, Complex = list of chained steps to do.")]
        [OnValueChanged("SetQuickWaveDescription")]
        public BehaviourType waveGroupBehaviourType;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ShowIf("waveGroupBehaviourType", BehaviourType.Simple)]
        [OnValueChanged("SetQuickWaveDescription")]
        public AttackWaveGroupBehaviourStep waveGroupBehaviour;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ShowIf("waveGroupBehaviourType", BehaviourType.Complex)]
        [OnValueChanged("SetQuickWaveDescription")]
        public List<AttackWaveGroupBehaviourStep> waveGroupBehaviourSteps;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [HorizontalGroup("QUICK WAVE/Quick Wave groups/Count")]
        public int waveGroupMinCount = 1;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [HorizontalGroup("QUICK WAVE/Quick Wave groups/Count")]
        public int waveGroupMaxCount = 1;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [HorizontalGroup("QUICK WAVE/Quick Wave groups/Radius")]
        public float waveGroupRadius = 1f;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [HorizontalGroup("QUICK WAVE/Quick Wave groups/Radius")]
        public SpecialType waveGroupSpecialType = SpecialType.Normal;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        public List<AttackWaveGroup> quickWaveGroups;

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [MultiLineProperty(5)]
        public string waveGroupDescription;

        public void SetQuickWaveGroupDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Creating group with {quickWaveGroupEntitiesToSpawn.Select(s => s.minCount).Sum()}-{quickWaveGroupEntitiesToSpawn.Select(s => s.maxCount).Sum()} enemies");
            foreach (var entity in quickWaveGroupEntitiesToSpawn)
            {
                sb.AppendLine($"{entity.prefab.name}: {entity.minCount}-{entity.maxCount}x (radius {entity.radius}; special type: {entity.specialType}");
            }

            if (quickWaveGroupEntitiesToSpawn.Any())
            {
                sb.AppendLine("(Hit Create wave group to confirm)");
            }

            waveGroupDescription = sb.ToString();
        }

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddWeakZombie() => AddQuickWaveGroupEnemies(Gamesystem.Instance.zombieWeakPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddZombie() => AddQuickWaveGroupEnemies(Gamesystem.Instance.zombiePrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddFatZombie() => AddQuickWaveGroupEnemies(Gamesystem.Instance.zombieFatPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddSkinnyZombie() => AddQuickWaveGroupEnemies(Gamesystem.Instance.zombieSkinnyPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddEnhancedZombie() => AddQuickWaveGroupEnemies(Gamesystem.Instance.zombieEnhancedPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddWerewolf() => AddQuickWaveGroupEnemies(Gamesystem.Instance.werewolfPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddSkeleton() => AddQuickWaveGroupEnemies(Gamesystem.Instance.skeletonPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        public void AddQuickWaveGroupEnemies(GameObject prefab, int minCount, int maxCount, float radius, SpecialType sType)
        {
            quickWaveGroupEntitiesToSpawn.Add(new AttackWaveGroupEntity()
            {
                prefab = prefab, minCount = minCount, maxCount = maxCount, radius = radius, specialType = sType
            });

            SetQuickWaveGroupDescription();
        }

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [OnValueChanged("SetQuickWaveGroupDescription")]
        public List<AttackWaveGroupEntity> quickWaveGroupEntitiesToSpawn = new List<AttackWaveGroupEntity>();


        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [Button("Create wave group", ButtonSizes.Medium)]
        [GUIColor(0, 1, 0)]
        public void QuickWaweGroupCreate()
        {
            quickWaveGroups.Add(new AttackWaveGroup()
            {
                behaviour = waveGroupBehaviour,
                behaviourSteps = waveGroupBehaviourSteps,
                behaviourType = waveGroupBehaviourType,
                entitiesToSpawn = quickWaveGroupEntitiesToSpawn.ToList(),
                spawnPosition = waveGroupPosition,
            });

            quickWaveGroupEntitiesToSpawn = new List<AttackWaveGroupEntity>();

            SetQuickWaveDescription();
            SetQuickWaveGroupDescription();
        }

        [FoldoutGroup("QUICK WAVE")]
        [HorizontalGroup("QUICK WAVE/Confirm")]
        [Button("CREATE WAVE", ButtonSizes.Large)]
        [GUIColor(1, 1, 0)]
        public void QuickWaweCreate()
        {
            if (quickWaveGroups.Any())
            {
                attackWaves.Add(new AttackWave
                {
                    timeSecondsSinceStart = useCurrentGameTime ? (int)Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds() : waveSpawnTimeSeconds,
                    repeatCount = waveRepeatCount,
                    repeatIntervalSecondsMax = waweRepeatIntervalSecondsMax,
                    repeatIntervalSecondsMin = waweRepeatIntervalSecondsMin,
                    waveName = waveName,
                    waveType = waveType,
                    spawnedGroups = quickWaveGroups.ToList()
                });

                quickWaveGroups = new List<AttackWaveGroup>();
            }

            SetQuickWaveDescription();
        }

        [FoldoutGroup("QUICK WAVE")]
        [HorizontalGroup("QUICK WAVE/Confirm")]
        [Button("Clear", ButtonSizes.Large)]
        public void Clear()
        {
            quickWaveGroups.Clear();
        }

        [FoldoutGroup("QUICK WAVE")]
        [HorizontalGroup("QUICK WAVE/Confirm")]
        [Button("REFRESH DESCRIPTION", ButtonSizes.Large)]
        public void UpdateDescription()
        {
            SetQuickWaveDescription();
            SetQuickWaveGroupDescription();
        }


        // ----

        /// <summary>
        /// Creates predefined rooms in this level
        /// </summary>
        public void ApplyOnStart()
        {
            foreach (var room in rooms)
            {
                Gamesystem.Instance.MapEditor.CreateNewRoom(room.roomType, room.tiles.ToArray());
            }

            foreach (var order in workerOrders)
            {
                if (order.worker != null && order.worker.GetEntity() is Worker worker && (worker.focus == WorkerFocus.None || worker.focus == WorkerFocus.TransportAndBuild))
                {
                    worker.SetWorkFocus(order.focus);

                    if (worker.focus == WorkerFocus.ReloadTraps)
                    {
                        foreach (GameObject o in order.trapsToReload)
                        {
                            if (o.GetEntity() != null && o.GetEntity() is Trap trap)
                            {
                                worker.ForceReloadTrap(trap);
                            }
                        }
                    }
                }
            }

            attackWavesCopy = attackWaves.OrderBy(t => t.timeSecondsSinceStart).ToList();
        }

        public void ApplyPostStart()
        {

        }

        public void OnTimeTick(int secondsSinceStart)
        {
            foreach (var attackWave in attackWavesCopy)
            {
                if (attackWave.timeSecondsSinceStart <= secondsSinceStart)
                {
                    attackWave.Spawn();

                    if (attackWave.waveType == WaveType.Once)
                    {
                        attackWavesCopy.Remove(attackWave);
                    }
                    else if (attackWave.waveType == WaveType.Repeated)
                    {
                        attackWave.repeatedCount++;

                        if (attackWave.repeatCount <= attackWave.repeatedCount)
                        {
                            attackWavesCopy.Remove(attackWave);
                        }
                        else
                        {
                            attackWave.timeSecondsSinceStart += Random.Range(attackWave.repeatIntervalSecondsMin, attackWave.repeatIntervalSecondsMax);
                        }
                        // TODO schedule
                    }
                    break;
                }

                break;
            }
        }

        public void OnNight()
        {

        }
    }

    [Serializable]
    public class PrebuiltRoom
    {
        public RoomType roomType;
        public List<Vector3Int> tiles = new List<Vector3Int>();
    }

    [Serializable]
    public class InitialWorkerOrder
    {
        public GameObject worker;

        public WorkerFocus focus;

        [ShowIf("focus", WorkerFocus.ReloadTraps)]
        public List<GameObject> trapsToReload = new List<GameObject>();
    }

    [Serializable]
    public class AttackWave
    {
        public string generatedWaveName => $"'{waveName}' at {timeSecondsSinceStart} sec ({timeSecondsSinceStart/(double)60} min) {(waveType == WaveType.Repeated ? $"; repeat  {repeatCount}x each {repeatIntervalSecondsMin}-{repeatIntervalSecondsMax} sec" : "")}";

        [Required]
        public string waveName;

        [MultiLineProperty(2)]
        public string description;

        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();

        public int timeSecondsSinceStart;

        public WaveType waveType;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalSecondsMin;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalSecondsMax;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatCount;

        [HideInEditorMode] public int repeatedCount = 0;

        [Button("Test - Spawn wave")] [GUIColor(0, 1, 0)]
        public void Spawn()
        {
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn();
            }
        }
    }

    [Serializable]
    public class AttackWaveGroup
    {
        [Required][SceneObjectsOnly]
        public Transform spawnPosition;

        public List<AttackWaveGroupEntity> entitiesToSpawn = new List<AttackWaveGroupEntity>();

        [Tooltip("Simple = only one step, Complex = list of chained steps to do.")]
        public BehaviourType behaviourType;

        [ShowIf("behaviourType", BehaviourType.Simple)]
        public AttackWaveGroupBehaviourStep behaviour;

        [ShowIf("behaviourType", BehaviourType.Complex)]
        public List<AttackWaveGroupBehaviourStep> behaviourSteps;

        [Button("Test - Spawn Group")][GUIColor(0, 1, 0)]
        public void Spawn()
        {
            foreach (AttackWaveGroupEntity entity in entitiesToSpawn)
            {
                entity.SpawnEntity(spawnPosition.position, this);
            }
        }
    }

    public enum BehaviourType
    {
        Simple,
        Complex
    }

    public enum WaveType
    {
        Once,
        Repeated
    }

    [Serializable]
    public class AttackWaveGroupBehaviourStep
    {
        public AttackWaveGroupBehaviour behaviour;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.MoveToPoint)]
        [SceneObjectsOnly]
        public Transform moveToPoint;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.WanderToPoint)]
        [SceneObjectsOnly]
        public Transform wanderToPoint;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.Guard)]
        [SceneObjectsOnly]
        public Transform guardTarget;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.Guard)]
        public float maxGuardDistance;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackPlayer)]
        [Tooltip("Will only attack player and nothing else.")]
        public bool attackOnlyPlayer;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [SceneObjectsOnly]
        public Entity targetToAttack;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [Tooltip("Will only attack target and nothing else.")]
        public bool attackOnlyTarget;
    }

    [Serializable]
    public class AttackWaveGroupEntity
    {
        [BoxGroup("Entity to spawn")][Required] [Tooltip("Prefab to spawn")][AssetsOnly]
        public GameObject prefab;

        [BoxGroup("Entity to spawn")][Tooltip("Minimum count of prefabs to spawn")]
        public int minCount;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Maximum count of prefabs to spawn")]
        public int maxCount;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Radius distance around spawn point where enemy can be spawned. Higher value = higher spread.")]
        public float radius = 1f;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Whether this spawned entity will have some special settings")]
        public SpecialType specialType = SpecialType.Normal;

        public void SpawnEntity(Vector3 targetPosition, AttackWaveGroup group)
        {
            var count = Random.Range(minCount, maxCount);
            for (int i = 0; i < count; i++)
            {
                var pos = Utils.GenerateRandomPositionAround(targetPosition, 1f, 0.1f);
                var go = Gamesystem.CreateObject(Gamesystem.Instance.zombiePrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);

                if (specialType == SpecialType.Leader)
                {
                    go.GetZombie().isZombieLeader = true;
                }

                go.GetZombie().scriptedWaveGroup = group;
            }
        }
    }

    public enum AttackWaveGroupBehaviour
    {
        None,
        MoveToPlayer,
        WanderToPlayer,
        AttackPlayer,
        AttackTarget,
        MoveToPoint,
        WanderToPoint,
        RandomWander,

        Guard
    }

    public enum SpecialType
    {
        Normal,
        Leader
    }
}
