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
using Sirenix.OdinInspector;
using Sirenix.Serialization;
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
        [Sirenix.OdinInspector.ReadOnly] public PlayableDirector director;
        [Sirenix.OdinInspector.ReadOnly] public bool continuousAttacksPaused;
        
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
    
    /*[Serializable]
    public class Event
    {
        [VerticalGroup("Main")]
        [TableColumnWidth(175, false)][HideLabel]
        public EventType type;
        
        [VerticalGroup("Main")]
        [TableColumnWidth(175, false)][HideLabel][SuffixLabel("Note")]
        [Multiline(2)]
        public string description;
        
        [VerticalGroup("Trigger")]
        [TableColumnWidth(150, false)][HideLabel]
        public TriggerType triggerType;
        
        [VerticalGroup("Trigger")]
        //[HideIf("triggerType", TriggerType.Time)]
        [TableColumnWidth(150, false)][SuffixLabel("@showAfterMinutes")][HideLabel]
        public float showAfterSec;
        
        [VerticalGroup("Trigger")]
        [Sirenix.OdinInspector.ShowIf("triggerType", TriggerType.TimeRepeated)]
        [TableColumnWidth(150, false)][Title("Repeat interval:")][LabelText("From:")][SuffixLabel("@intervalMinMinutes")]
        public float repeatIntervalSecMin;

        [VerticalGroup("Trigger")]
        [Sirenix.OdinInspector.ShowIf("triggerType", TriggerType.TimeRepeated)]
        [TableColumnWidth(150, false)][LabelText("To:")][SuffixLabel("@intervalMaxMinutes")]
        public float repeatIntervalSecMax;

        [VerticalGroup("Trigger")]
        [Sirenix.OdinInspector.ShowIf("triggerType", TriggerType.TimeRepeated)]
        [TableColumnWidth(150, false)][SuffixLabel("times")]
        public int repeatCount;
        [HideInEditorMode] private int repeatedCount = 0;

        [VerticalGroup("Trigger")] [TableColumnWidth(150, false)][InlineButton("Trigger")][FoldoutGroup("Trigger/Settings")]
        public bool enabled = true;

        [VerticalGroup("Event")]
        [Sirenix.OdinInspector.ShowIf("type", EventType.Message)]
        public Message message;
        
        [VerticalGroup("Event")]
        [Sirenix.OdinInspector.ShowIf("type", EventType.AttackWave)]
        public ScenarioAttackWave attackWave;
        
        [VerticalGroup("Event")]
        [Sirenix.OdinInspector.ShowIf("type", EventType.EnvironmentState)]
        public EnvironmentStateSettings environmentState;
        
        [VerticalGroup("Event")]
        [Sirenix.OdinInspector.ShowIf("type", EventType.SetContinuousAttacks)]
        public ScenarioContinuousAttacks continuousAttacks;
        
        [VerticalGroup("Event")]
        [Sirenix.OdinInspector.ShowIf("type", EventType.AddResources)]
        public ScenarioAddResources resources;
        
        public string showAfterMinutes => string.Format("{0:F1}", showAfterSec / 60f) + "min";
        public string intervalMinMinutes => string.Format("{0:F1}", repeatIntervalSecMin / 60f) + "min";
        public string intervalMaxMinutes => string.Format("{0:F1}", repeatIntervalSecMax / 60f) + "min";

        // trigger once
        public void Trigger()
        {
            if (!Application.isPlaying) return;
            
            switch (type)
            {
                case EventType.Message:
                {
                    if (message == null) return;
                    message.Trigger();
                    break;
                }
                case EventType.AttackWave:
                {
                    if (attackWave != null)
                    {
                        attackWave.Spawn();
                    }
                    break;
                }
                case EventType.EnvironmentState:
                    environmentState.Trigger();
                    break;
                case EventType.SetContinuousAttacks:
                    //Gamesystem.Instance.scenarioSettings.SetContinuousSettings(continuousAttacks);
                    break;
                case EventType.StopContinuousAttacks:
                    //Gamesystem.Instance.scenarioSettings.SetContinuousSettings(null);
                    break;
                case EventType.PauseContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousAttacksPaused(true);
                    break;
                case EventType.UnpauseContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousAttacksPaused(false);
                    break;
                case EventType.AddResources:
                    resources.Trigger();
                    break;
            }
        }

        public void Start()
        {
            Trigger();

            if (triggerType == TriggerType.TimeRepeated)
            {
                Gamesystem.Instance.StartCoroutine(RepeatCoroutine());
            }
        }
        
        private IEnumerator RepeatCoroutine()
        {
            while (repeatedCount < repeatCount)
            {
                yield return new WaitForSeconds(Random.Range(repeatIntervalSecMin, repeatIntervalSecMax));

                repeatedCount++;

                Trigger();
            }
        }

        [VerticalGroup("Trigger")]
        [FoldoutGroup("Trigger/Settings")]
        [TableColumnWidth(150, false)]
        [Button("Delay")]
        public void PostponeNext(int sec)
        {
            var events = Gamesystem.Instance.scenarioSettings.events;
            var thisIndex = events.IndexOf(this);

            if (thisIndex == -1) return;

            for (int i = thisIndex; i < events.Count; i++)
            {
                var ev = events[i];
                if (ev.triggerType == TriggerType.Time || ev.triggerType == TriggerType.TimeRepeated)
                {
                    ev.showAfterSec += sec;
                }
            }
        }
    }

    public enum EventType
    {
        Message,
        AttackWave,
        SetContinuousAttacks,
        EnvironmentState,
        StopContinuousAttacks,
        AddResources,
        PauseContinuousAttacks,
        UnpauseContinuousAttacks
    }
    
    public enum TriggerType
    {
        Time,
        TimeRepeated
    }*/

    [Serializable]
    public class Message
    {
        [Sirenix.OdinInspector.ShowIf("@type != MessageType.ScreenMessage && type != MessageType.PopupPage")]
        public string title;
        
        [Multiline(3)]
        [HideIf("type", MessageType.PopupPage)]
        public string text;
        
        [Sirenix.OdinInspector.MinValue(0)]
        [HideIf("type", MessageType.PopupPage)]
        public float showDuration;

        public MessageType type;
        
        [Sirenix.OdinInspector.ShowIf("@type == MessageType.Notification || type == MessageType.BottomNotification")]
        public Color titleColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        [HideIf("type", MessageType.PopupPage)]
        public Color textColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        [Sirenix.OdinInspector.ShowIf("@type == MessageType.Notification || type == MessageType.BottomNotification")]
        public Color bgColor = new Color(0.1415094f, 0.1415094f, 0.1415094f, 1f);

        [Sirenix.OdinInspector.ShowIf("@type == MessageType.Notification || type == MessageType.BottomNotification")]
        public float notificationHeight = 64f;

        [Sirenix.OdinInspector.ShowIf("@type != MessageType.ScreenMessage && type != MessageType.PopupPage")]
        public Sprite icon;

        /// <summary>Id of the page in Content/pages shown by a PopupPage message.</summary>
        [ShowIf("type", MessageType.PopupPage)]
        public string popupPageId;

        [Sirenix.OdinInspector.ShowIf("@type == MessageType.Notification || type == MessageType.BottomNotification")]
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
        
        [Sirenix.OdinInspector.ShowIf("sendNotificationMessage")]
        [LabelText("Notification on spawn")]
        public Message message;

        [LabelText("Notification in advance")]
        public bool notifyAboutAttackInAdvance;
        
        [Sirenix.OdinInspector.ShowIf("notifyAboutAttackInAdvance")]
        public Message messageInAdvance;

        [Sirenix.OdinInspector.ShowIf("notifyAboutAttackInAdvance")]
        public int preAttackNotifySeconds = 60;
        
        [TableList()] // TODO rewrite to ScenarioSettings reference
        [LabelText("Spawned monsters")]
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
        
        [Sirenix.OdinInspector.ShowIf("specialEffects")]
        public Color lightingColorBlink;

        [Sirenix.OdinInspector.ShowIf("specialEffects")]
        public float lightingColorBlinkDuration = 3f;

        [Sirenix.OdinInspector.ShowIf("specialEffects")]
        public bool shakeScreen = false;

        [Sirenix.OdinInspector.ShowIf("specialEffects")]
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
        [TableList]
        public List<ScenarioContinousAttackSettingsType> settings = new List<ScenarioContinousAttackSettingsType>();

        [FormerlySerializedAs("spawns")]
        [Tooltip("Control where they will spawn")]
        [SceneObjectsOnly]
        [Title("Default spawns")]
        public List<string> defaultSpawns = new List<string>();

        [Tooltip("If true, each spawned enemy will spawn on all these spawns. If false, one spawn will be chosen randomly.")]
        [Sirenix.OdinInspector.ShowIf("@defaultSpawns.Count > 0")]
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
        [TableColumnWidth(175, resizable: false)]
        public ContinousAttacksEnemyClass monsterClass;

        [TableColumnWidth(200, resizable: false)]
        [HideLabel]
        //[HideIf("useFromToCount")]
        [VerticalGroup("Count per minute")]
        public float countPerMinute;
        
        [VerticalGroup("Count per minute")][HorizontalGroup("Count per minute/useFromToCount")]
        [Sirenix.OdinInspector.ShowIf("useFromToCount")][HideLabel][TableColumnWidth(200, resizable: false)]
        public float countPerMinuteFrom;
        
        [VerticalGroup("Count per minute")][HorizontalGroup("Count per minute/useFromToCount")]
        [Sirenix.OdinInspector.ShowIf("useFromToCount")][HideLabel][TableColumnWidth(200, resizable: false)]
        public float countPerMinuteTo;

        [VerticalGroup("Count per minute")][LabelText("Update over time")][LabelWidth(150)][TableColumnWidth(200, resizable: false)]
        public bool hasUpdateCurve = false;
        
        [VerticalGroup("Count per minute")][LabelText("Use From-To")][LabelWidth(150)][TableColumnWidth(200, resizable: false)]
        public bool useFromToCount;
        
        [VerticalGroup("Count per minute")][LabelText("Randomize over time")][LabelWidth(150)][TableColumnWidth(200, resizable: false)]
        public bool randomizeCount = false;

        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("Mul")]
        [Title("Formula: COUNT/minute *= SIN(PI * TIME) / (Period / 2)) * Mul + Add")]
        public float randomizeMul = 0.5f;

        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("Period")]
        public float randomizePeriod = 10f;

        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("Add")]
        public float randomizeAdd = 0;
        
        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("Shift")]
        public float randomizeShift = 0;
        
        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("AddPerSecond")]
        public float randomizeIncreasePerSecond = 0;
        
        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        [LabelText("Use ABS")]
        public bool randomizeAbs = false;
        
        [VerticalGroup("Count per minute")]
        [Sirenix.OdinInspector.ShowIf("hasUpdateCurve")][HideLabel][TableColumnWidth(200, resizable: false)]
        [InfoBox("Define curve of countPerMinute (axis y) and time in seconds (axis x).")]
        public AnimationCurve curve;

        [VerticalGroup("AI")]
        [TableColumnWidth(300, resizable: false)]
        [LabelWidth(230)]
        public float wanderTowardsPlayerTilesPerSecond = 0.016f;

        [VerticalGroup("AI")]
        [HideLabel]
        [TableColumnWidth(300, resizable: false)]
        public AttackWaveGroupBehaviourStep ai;

        [VerticalGroup("Spawns")]
        [SceneObjectsOnly]
        [TableColumnWidth(250, resizable: false)]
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

        [VerticalGroup("Spawns")]
        [Sirenix.OdinInspector.ShowIf("@spawns.Count > 0")]
        [LabelWidth(200)]
        [TableColumnWidth(250, resizable: false)]
        public bool spawnOnAllSpawns;
        
        [HideInInspector][Sirenix.OdinInspector.ReadOnly][NonSerialized] public float nextSpawnTime;

        [HideInInspector][Sirenix.OdinInspector.ReadOnly][NonSerialized] public float lastSpawnTime = 0;
        
        [HideInInspector][Sirenix.OdinInspector.ReadOnly][NonSerialized] public float startAtTime = 0;
        
        [HideInInspector][Sirenix.OdinInspector.ReadOnly][NonSerialized] public float endAtTime = 0;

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

        [Button("Preview")]
        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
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

        [Button]
        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
        public void ClearPreview()
        {
            randomizePreview = new AnimationCurve();
        }

        [Sirenix.OdinInspector.ShowIf("randomizeCount")]
        [VerticalGroup("Count per minute")]
        [FoldoutGroup("Count per minute/Randomize")]
        [TableColumnWidth(200, resizable: false)]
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
        [HorizontalGroup("resource")]
        public GameResource resource;
        [HorizontalGroup("resource")]
        public int amount;
    }
}
