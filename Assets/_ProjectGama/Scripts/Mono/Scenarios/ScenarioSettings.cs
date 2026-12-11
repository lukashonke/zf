using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using EZCameraShake;
using Newtonsoft.Json;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class ScenarioSettings : MonoBehaviour
    {
        public PlayableDirector director;
        public bool continuousAttacksPaused;
        
        [Tooltip("Podle vzdalenosti k attack targetu pri random crawlovani, sance ze zombik se rozbehne zautocit se vynasobi timto cislem. Vzdalenost je v druhe mocnine.")]
        public AnimationCurve chanceReducePerDistanceToAttackRightAway;
        
        [Tooltip("Named points where attack wave groups and continuous attacks spawn monsters.")]
        public List<MonsterSpawn> monsterSpawnPoints = new List<MonsterSpawn>();

        public bool enableResearch = true;

        public List<VictoryCondition> victoryConditions;
        
        public List<LoseCondition> loseConditions;

        
        public void Awake()
        {
            director = GetComponent<PlayableDirector>();
        }
        
        public void Start()
        {
        }

        public void Update()
        {
        }

        public void SetContinuousAttacksPaused(bool val)
        {
            Debug.Log("continuos attacks paused val " + val);
            continuousAttacksPaused = val;
        }

        [NonSerialized] private Dictionary<string, Transform> monsterSpawnsByName;

        /// <summary>The transform of the monster spawn point with this name; throws when the level has no such point.</summary>
        public Transform GetMonsterSpawn(string spawnName)
        {
            if (monsterSpawnsByName == null)
            {
                var byName = new Dictionary<string, Transform>();
                foreach (var spawn in monsterSpawnPoints)
                {
                    if (byName.ContainsKey(spawn.name))
                        throw new InvalidOperationException($"{name}: monster spawn \"{spawn.name}\" is listed twice in ScenarioSettings.monsterSpawnPoints.");
                    byName.Add(spawn.name, spawn.spawn);
                }
                monsterSpawnsByName = byName;
            }

            if (!monsterSpawnsByName.TryGetValue(spawnName ?? "", out var transform) || transform == null)
                throw new KeyNotFoundException($"{name}: no monster spawn \"{spawnName}\" in ScenarioSettings.monsterSpawnPoints ({string.Join(", ", monsterSpawnsByName.Keys)}).");
            return transform;
        }
    }

    /// <summary>A named scene point where monsters spawn; attack waves refer to it by name.</summary>
    [Serializable]
    public class MonsterSpawn
    {
        public string name;
        public Transform spawn;
    }

    [Serializable]
    public class LoseCondition
    {
        public LoseConditionType conditionType;
        
        public Message notificationMessage;

        public bool CanTrigger()
        {
            switch (conditionType)
            {
                case LoseConditionType.LostBaseCenter:
                    return true;
            }

            return false;
        }
        
        public void Trigger()
        {
            if (notificationMessage != null)
            {
                notificationMessage.Trigger();
            }
        }
    }
    
    public enum LoseConditionType
    {
        LostBaseCenter
    }

    [Serializable]
    public class VictoryCondition
    {
        public VictoryConditionType conditionType;
        
        public Message notificationMessage;

        public bool CanTrigger()
        {
            switch (conditionType)
            {
                case VictoryConditionType.Time:
                    return true;
            }

            return false;
        }
        
        public void Trigger()
        {
            if (notificationMessage != null)
            {
                notificationMessage.Trigger();
            }
        }
    }

    public enum VictoryConditionType
    {
        Time
    }
    
    [Serializable]
    public class Message
    {
        public string title;
        
        [Multiline(3)]
        public string text;
        
        public float showDuration;

        public MessageType type;
        
        public Color titleColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        public Color textColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        public Color bgColor = new Color(0.1415094f, 0.1415094f, 0.1415094f, 1f);

        public float notificationHeight = 64f;

        public Sprite icon;

        /// <summary>Id of the page in Content/pages shown by a PopupPage message.</summary>
        public string popupPageId;

        public bool closable;

        [HideInInspector][NonSerialized] public Guid guid;

        public void Trigger()
        {
            
            guid = Guid.NewGuid();

            switch (type)
            {
                case MessageType.ScreenMessage:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    
                    Gamesystem.Instance.GamespaceCanvas.AddSingleScreenMessage(Vector3.zero, text,
                        showDuration, false, 0f, textColor);
                    break;
                case MessageType.Notification:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    Gamesystem.Instance.NotificationSystem.AddNotification(
                        NotificationSystem.MessageType.Generic, guid.ToString().GetHashCode(),
                        title, text, showDuration, icon, false, null,
                        notificationHeight, titleColor, textColor, bgColor,
                        closable);
                    break;
                case MessageType.BottomNotification:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    Gamesystem.Instance.NotificationSystem.AddNotification(
                        NotificationSystem.MessageType.BottomGeneric, guid.ToString().GetHashCode(),
                        title, text, showDuration, icon, false, null,
                        notificationHeight, titleColor, textColor, bgColor,
                        closable);
                    break;
                case MessageType.PopupPage:
                    Gamesystem.Instance.MapEditor.OpenPopupPage(ContentDatabase.GetPage(popupPageId));
                    break;
                case MessageType.NotificationBuild:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build,
                        guid.ToString().GetHashCode(), title, text,
                        showDuration, icon);
                    break;
                case MessageType.NotificationInfo:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info,
                        guid.ToString().GetHashCode(), title, text,
                        showDuration, icon);
                    break;
                case MessageType.NotificationWarning:
                    if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
                    Gamesystem.Instance.NotificationSystem.AddNotification(
                        NotificationSystem.MessageType.Warning, guid.ToString().GetHashCode(),
                        title, text, showDuration, icon);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public enum MessageType
    {
        ScreenMessage,
        Notification,
        NotificationBuild,
        NotificationWarning,
        NotificationInfo,
        BottomNotification,
        PopupPage
    }
    
    [Serializable]
    public class ScenarioAttackWave
    {
        public bool sendNotificationMessage;

        //public bool completeWhenAttackWaweKilled = true;

        public int autoCompleteAfterSeconds = 0;
        
        public Message message;

        public bool notifyAboutAttackInAdvance;
        
        public Message messageInAdvance;

        public int preAttackNotifySeconds = 60;
        
        // TODO rewrite to ScenarioSettings reference
        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();

        public void Initialize()
        {
            wasSpawned = false;
        }

        /*public void Initialize()
        {
            
        }

        private IEnumerator Schedule()
        {
            yield return new WaitForSeconds(Time.time + preAttackNotifySeconds);
            
            messageInAdvance.Trigger();
        }*/

        public bool Spawn()
        {
            if (wasSpawned) return false;
            
            isFinished = false;
            wasSpawned = true;

            MasterAudio.PlaySound("honk");
            
            if (sendNotificationMessage && message != null)
            {
                message.Trigger();
            }
            
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn(this);
            }

            Gamesystem.Instance.StartCoroutine(CheckFinishedCoroutine());
            return true;
        }

        private IEnumerator CheckFinishedCoroutine()
        {
            var startAt = Time.time;
            var waiter = new WaitForSeconds(1f);
            while (true)
            {
                yield return waiter;

                if (autoCompleteAfterSeconds > 0 && Time.time - startAt > autoCompleteAfterSeconds)
                {
                    isFinished = true;
                    break;
                }
                
                foreach (var waveGroup in spawnedGroups)
                {
                    waveGroup.CheckIsFinished();
                }

                CheckIsFinished();

                if (isFinished)
                {
                    break;
                }
            }
        }

        [NonSerialized]private bool isFinished;
        [NonSerialized] private bool wasSpawned = false;

        public bool IsFinished => isFinished;

        public void CheckIsFinished()
        {
            bool allFinished = spawnedGroups.All(g => g.IsFinished);

            if (allFinished)
            {
                isFinished = true;
                finishCallback?.Invoke();
            }
        }

        [NonSerialized] private Action finishCallback;
        public void SetFinishCallback(Action action)
        {
            finishCallback = action;
        }
    }

    [Serializable]
    public class EnvironmentStateDescriptors
    {
        public string name;

        public Sprite icon;

        public MonsterClass simulatedMonsterClass;
    }
    
    [Serializable]
    public class AttackPathVisualisers
    {
        public string description;

        public GameObject prefab;

        public Vector3 spawnPosition;

        [NonSerialized] public GameObject spawnedInstance;
    }
    
    [Serializable]
    public class EnvironmentStateSettings
    {
        public EnvironmentState newState;

        public string displayName;
        [HideInInspector]public int displayCountdownSeconds;
        public Color displayNameColor = Color.white;
        public Sprite displayIcon;

        public string displayScreenMessage;
        public Color displayScreenMessageColor = Color.white;

        public bool specialEffects = false;

        public List<EnvironmentStateDescriptors> descriptors;
        
        public List<AttackPathVisualisers> pathVisualisers;
        
        public Color lightingColorBlink;

        public float lightingColorBlinkDuration = 3f;

        public bool shakeScreen = false;

        public float shakeScreenDuration = 3f;

        public void Trigger()
        {
            if (specialEffects)
            {
                Gamestatus.Instance.SetEnvironmentState(newState, displayName, displayCountdownSeconds, displayNameColor, displayIcon, lightingColorBlink, lightingColorBlinkDuration, descriptors, pathVisualisers);

                if (shakeScreen)
                {
                    CameraShaker.Instance.ShakeOnce(4f, 4f, .5f, shakeScreenDuration);
                }
            }
            else
            {
                Gamestatus.Instance.SetEnvironmentState(newState, displayName, displayCountdownSeconds, displayNameColor, displayIcon, null, 0, descriptors, pathVisualisers);
            }

            if (!string.IsNullOrEmpty(displayScreenMessage))
            {
                Gamesystem.Instance.GamespaceCanvas.AddSingleScreenMessage(Vector3.zero, displayScreenMessage, 6f, false, 0f, displayScreenMessageColor);
            }
        }
    }

    [Serializable]
    public class ScenarioContinuousAttacks
    {
        [Tooltip("Control how much enemies will spawn")]
        public List<ScenarioContinousAttackSettingsType> settings = new List<ScenarioContinousAttackSettingsType>();

        [FormerlySerializedAs("spawns")]
        [Tooltip("Control where they will spawn")]
        public List<string> defaultSpawns = new List<string>();

        [Tooltip("If true, each spawned enemy will spawn on all these spawns. If false, one spawn will be chosen randomly.")]
        public bool spawnOnAllSpawns;
        
        [NonSerialized] private List<Transform> defaultSpawnsInScene;
        public List<Transform> DefaultSpawnsInScene
        {
            get
            {
                if (defaultSpawnsInScene == null)
                {
                    defaultSpawnsInScene = defaultSpawns.Select(Gamesystem.Instance.scenarioSettings.GetMonsterSpawn).ToList();
                }

                return defaultSpawnsInScene;
            }
        }

        public void OnStart()
        {
            ContinousAttacksPrefabSettings.Initialize();    

            foreach (var settings in settings)
            {
                if (settings.countPerMinute > 0)
                {
                    settings.nextSpawnTime = Time.time + (60 / settings.countPerMinute);
                }
                else
                {
                    settings.nextSpawnTime = -1;
                }
            }
        }

        [NonSerialized] private float nextCurvesUpdate = 0;

        public void OnUpdate(bool isPaused)
        {
            bool updateCurves = false;
            if (Time.time > nextCurvesUpdate)
            {
                nextCurvesUpdate = Time.time + 1f;
                updateCurves = true;
            }

            foreach (var kp in settings)
            {
                if (updateCurves)
                {
                    if (kp.hasUpdateCurve)
                    {
                        kp.countPerMinute = kp.curve.Evaluate(Time.time-kp.startAtTime);
                    }
                    else if (kp.useFromToCount)
                    {
                        var duration = kp.endAtTime - kp.startAtTime;
                        var passed = Time.time - kp.startAtTime;
                        
                        kp.countPerMinute = Mathf.Lerp(kp.countPerMinuteFrom, kp.countPerMinuteTo, Mathf.Clamp01(passed / duration));
                    }
                    kp.Recalculate(Time.time-kp.startAtTime);
                }
                
                if (kp.nextSpawnTime > 0 && kp.nextSpawnTime < Time.time)
                {
                    kp.lastSpawnTime = Time.time;
                    kp.nextSpawnTime = kp.lastSpawnTime + (60 / kp.GetCountPerMinute(Time.time-kp.startAtTime));

                    List<Transform> spawnPositions;
                    bool doSpawnOnAllSpawns = false;

                    if (kp.SpawnsInScene != null && kp.SpawnsInScene.Any())
                    {
                        spawnPositions = kp.SpawnsInScene;
                        doSpawnOnAllSpawns = kp.spawnOnAllSpawns;
                    }
                    else
                    {
                        spawnPositions = DefaultSpawnsInScene;
                        doSpawnOnAllSpawns = spawnOnAllSpawns;
                    }

                    if (Gamesystem.Instance.Status.CanSpawnNewMonsters() && !isPaused)
                    {
                        if (doSpawnOnAllSpawns)
                        {
                            foreach (var spawn in spawnPositions)
                            {
                                if (spawn.gameObject.GetEntity() is ZombieHole hole)
                                {
                                    if (hole.enabled)
                                    {
                                        SpawnSingle(spawn, kp, 1);
                                    }
                                }
                            }
                        }
                        else
                        {
                            SpawnSingle(spawnPositions[Random.Range(0, spawnPositions.Count)], kp, 1);
                        }
                    }
                }
            }
        }

        private void SpawnSingle(Transform transform, ScenarioContinousAttackSettingsType spawnSettings, int count)
        {
            var available = ContinousAttacksPrefabSettings.prefabs[spawnSettings.monsterClass];
            for (int i = 0; i < count; i++)
            {
                var toSpawn = available[Random.Range(0, available.Count)];
                    
                var pos = Utils.GenerateRandomPositionAround(transform.transform.position, 1f, 0.1f);
                var go = Gamesystem.CreateObject(toSpawn, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);

                var zombie = go.GetZombie();

                if (spawnSettings.ai != null && spawnSettings.ai.behaviour != AttackWaveGroupBehaviour.Idle)
                {
                    zombie.SetScriptedBehaviour(spawnSettings.ai);
                }

                if (spawnSettings.wanderTowardsPlayerTilesPerSecond > 0)
                {
                    zombie.slowlyWanderCloserToPlayer = true;
                    zombie.wanderCloserToPlayerDistancePerSecond = spawnSettings.wanderTowardsPlayerTilesPerSecond;
                    zombie.SetRandomWanderDistanceDecreasePerSecond(spawnSettings.wanderTowardsPlayerTilesPerSecond);
                }
            }
        }
    }

    [Serializable]
    public class ScenarioContinousAttackSettingsType
    {
        public ContinousAttacksEnemyClass monsterClass;

        //[HideIf("useFromToCount")]
        public float countPerMinute;
        
        public float countPerMinuteFrom;
        
        public float countPerMinuteTo;

        public bool hasUpdateCurve = false;
        
        public bool useFromToCount;
        
        public bool randomizeCount = false;

        public float randomizeMul = 0.5f;

        public float randomizePeriod = 10f;

        public float randomizeAdd = 0;
        
        public float randomizeShift = 0;
        
        public float randomizeIncreasePerSecond = 0;
        
        public bool randomizeAbs = false;
        
        public AnimationCurve curve;

        public float wanderTowardsPlayerTilesPerSecond = 0.016f;

        public AttackWaveGroupBehaviourStep ai;

        public List<string> spawns = new List<string>();

        [NonSerialized] private List<Transform> spawnsInScene;
        public List<Transform> SpawnsInScene
        {
            get
            {
                if (spawnsInScene == null)
                {
                    spawnsInScene = spawns.Select(Gamesystem.Instance.scenarioSettings.GetMonsterSpawn).ToList();
                }

                return spawnsInScene;
            }
        }

        public bool spawnOnAllSpawns;
        
        [HideInInspector][NonSerialized] public float nextSpawnTime;

        [HideInInspector][NonSerialized] public float lastSpawnTime = 0;
        
        [HideInInspector][NonSerialized] public float startAtTime = 0;
        
        [HideInInspector][NonSerialized] public float endAtTime = 0;

        public void Recalculate(float time)
        {
            nextSpawnTime = lastSpawnTime + (60 / GetCountPerMinute(time));
            //Debug.Log(GetCountPerMinute(time));
        }

        public float CalcRandomMul(float time)
        {
            var val = Mathf.Sin((time) * Mathf.PI / (randomizePeriod / 2f) +
                                (randomizeShift * Mathf.PI / 2)) * randomizeMul + randomizeAdd;

            if (randomizeAbs)
            {
                val = Mathf.Abs(val);
            }
            
            return Math.Max(0.00001f, val);
        }

        public float GetCountPerMinute(float time)
        {
            if(randomizeCount) return countPerMinute * CalcRandomMul(time) + (time) * randomizeIncreasePerSecond;

            return countPerMinute;
        }

        public void PreviewRandomizeGraph(int frames=300)
        {
            List<Keyframe> points = new List<Keyframe>();
            for (int i = 0; i < frames; i++)
            {
                if (i % ((int)(frames / 300)) == 0)
                {
                    points.Add(new Keyframe(i, countPerMinute * CalcRandomMul(i) + (i * randomizeIncreasePerSecond)));
                }
                
            }
            randomizePreview = new AnimationCurve(points.ToArray());
        }

        public void ClearPreview()
        {
            randomizePreview = new AnimationCurve();
        }

        public AnimationCurve randomizePreview;
    }

    [Serializable]
    public class ScenarioAddResources
    {
        public List<ScenarioAddResourcesItem> resources = new List<ScenarioAddResourcesItem>();

        public void Trigger()
        {
            foreach (var income in resources)
            {
                Gamestatus.Instance.AddResource(income.amount, income.resource, false, true);
            }
            Gamestatus.Instance.UpdateCurrentResources(false);
        }
    }
    
    [Serializable]
    public class ScenarioAddResourcesItem
    {
        public GameResource resource;
        public int amount;
    }
}
