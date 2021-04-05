using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class LevelSettings : SerializedMonoBehaviour
    {
        public int currentTimeSeconds => (int) Gamesystem.Instance.DayNightManager.GetTimeInGameSeconds();

        [JsonProperty][TabGroup("Attacks")] [Title("Contnous attack.")]
        public ContinousAttackSettings continousAttacks;

        [JsonProperty][TabGroup("Attacks")] [Title("Prescriped waves of attacks.")] [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "generatedWaveName")]
        public List<AttackWave> attackWaves = new List<AttackWave>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined rooms when this mission starts.")]
        public List<PrebuiltRoom> rooms = new List<PrebuiltRoom>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined upgrades")]
        public List<PrebuiltUpgrades> prebuiltTrapUpgrades = new List<PrebuiltUpgrades>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined orders to spawned workers.")]
        public List<InitialWorkerOrder> workerOrders = new List<InitialWorkerOrder>();

        private List<AttackWave> attackWavesCopy;

        // ---- quick create wave

        [FoldoutGroup("QUICK WAVE")] [MultiLineProperty(5)]
        public string quickWaveDescription;

        public void Start()
        {
            if (continousAttacks != null)
            {
                continousAttacks.OnStart();
            }
        }

        public void Update()
        {
            if (continousAttacks != null)
            {
                continousAttacks.OnUpdate();
            }
        }

        public void SetQuickWaveDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Wave '{waveName}' has {quickWaveGroups.Count} groups that will spawn after {waweSpawnTimeActivityPoints} points.");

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
        public int waweSpawnTimeActivityPoints;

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
        public void AddWeakZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieWeakPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombiePrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddFatZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieFatPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddSkinnyZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieSkinnyPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddEnhancedZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieEnhancedPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddWerewolf() => AddQuickWaveGroupEnemies(Gamesystem.References.werewolfPrefab, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

        [FoldoutGroup("QUICK WAVE")]
        [BoxGroup("QUICK WAVE/Quick Wave groups")]
        [ResponsiveButtonGroup("QUICK WAVE/Quick Wave groups/Quick Wave Group Buttons")]
        public void AddSkeleton() => AddQuickWaveGroupEnemies(Gamesystem.References.armoredSkeleton, waveGroupMinCount, waveGroupMaxCount, waveGroupRadius, waveGroupSpecialType);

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
                    durationSinceStart = waweSpawnTimeActivityPoints,
                    repeatCount = waveRepeatCount,
                    repeatIntervalMax = waweRepeatIntervalSecondsMax,
                    repeatIntervalMin = waweRepeatIntervalSecondsMin,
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
                                worker.ForceReloadTrap(trap, false, true);
                            }
                        }
                    }
                }
            }

            foreach (PrebuiltUpgrades prebuiltTrapUpgrade in prebuiltTrapUpgrades)
            {
                var allUpgrades = prebuiltTrapUpgrade.trap.GetAvailableUpgrades();

                foreach (string s in prebuiltTrapUpgrade.upgrades)
                {
                    var buyUpgrade = allUpgrades.FirstOrDefault(u => u.GetName() == s);

                    if (buyUpgrade != null)
                    {
                        prebuiltTrapUpgrade.trap.BuyAndApplyUpgrade(buyUpgrade, payCost: false);
                    }
                }
            }

            attackWavesCopy = attackWaves.OrderBy(t => t.durationSinceStart).ToList();
        }

        public void ApplyPostStart()
        {

        }

        public void OnTimeTick(int secondsSinceStart, int activityPoints)
        {
            if (attackWavesCopy == null) return;
            foreach (var attackWave in attackWavesCopy)
            {
                if (attackWave.isWaweTemplate) continue;

                var compareTo = attackWave.durationIsTimeSeconds ? secondsSinceStart : activityPoints;

                if (attackWave.durationSinceStart <= compareTo)
                {
                    attackWave.Spawn();

                    if (attackWave.waveType == WaveType.Once)
                    {
                        attackWavesCopy.Remove(attackWave);
                    }
                    else if (attackWave.waveType == WaveType.Repeated)
                    {
                        attackWave.IncreaseRepeatedCount();

                        if (attackWave.repeatCount <= attackWave.GetRepeatedCount())
                        {
                            attackWavesCopy.Remove(attackWave);
                        }
                        else
                        {
                            attackWave.durationSinceStart += Random.Range(attackWave.repeatIntervalMin, attackWave.repeatIntervalMax);
                        }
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
}
