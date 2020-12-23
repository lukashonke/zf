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
        [JsonProperty][TabGroup("Attacks")] [Title("Prescriped waves of attacks.")] [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "generatedWaveName")]
        public List<AttackWave> attackWaves = new List<AttackWave>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined rooms when this mission starts.")]
        public List<PrebuiltRoom> rooms = new List<PrebuiltRoom>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined orders to spawned workers.")]
        public List<InitialWorkerOrder> workerOrders = new List<InitialWorkerOrder>();

        private List<AttackWave> attackWavesCopy;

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
                if (order.worker != null && order.worker.GetEntity() is Worker worker && (worker.focus == WorkerFocus.None || worker.focus == WorkerFocus.TransportResources))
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
        public string generatedWaveName => $"'{waveName}' at {timeSecondsSinceStart} sec {(waveType == WaveType.Repeated ? $"; repeat  {repeatCount}x each {repeatIntervalSecondsMin}-{repeatIntervalSecondsMax} sec" : "")}";

        [Required]
        public string waveName;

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

        [Button("Spawn wave")] [GUIColor(0, 1, 0)]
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

        [Button("Spawn Group")][GUIColor(0, 1, 0)]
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
        [PropertyTooltip("Will only attack player and nothing else.")]
        public bool attackOnlyPlayer;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [SceneObjectsOnly]
        public Entity targetToAttack;

        [ShowIf("behaviour", AttackWaveGroupBehaviour.AttackTarget)]
        [PropertyTooltip("Will only attack target and nothing else.")]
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
