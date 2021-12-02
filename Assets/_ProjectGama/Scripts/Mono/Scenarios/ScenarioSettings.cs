using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using ParadoxNotion.Design;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class ScenarioSettings : SerializedMonoBehaviour
    {
        [Title("@time")]
        [TableList]
        public List<Event> events = new List<Event>();

        private bool continuousAttacksPaused;
        private ScenarioContinuousAttacks currentContinuousAttacks;
        private List<Event> eventsCopy;
        private int index = 0;
        
        public string time => Application.isPlaying ? "Seconds passed: " + Time.time : ""; 
        
        public void Start()
        {
            var tempEvents = events
                .Where(e => e.triggerType == TriggerType.Time || e.triggerType == TriggerType.TimeRepeated).ToList();

            foreach (Event ev in tempEvents.ToArray())
            {
                if (ev.attackWave != null && ev.attackWave.pauseContinuousAttacks)
                {
                    tempEvents.Add(new Event()
                    {
                        type = EventType.PauseContinuousAttacks,
                        enabled = true,
                        showAfterSec = ev.showAfterSec - ev.attackWave.pauseBeforeSeconds,
                        triggerType = TriggerType.Time,
                    });
                    
                    tempEvents.Add(new Event()
                    {
                        type = EventType.UnpauseContinuousAttacks,
                        enabled = true,
                        showAfterSec = ev.showAfterSec + ev.attackWave.unpauseAfterSeconds,
                        triggerType = TriggerType.Time,
                    });
                }
            }

            eventsCopy = tempEvents.OrderBy(m => m.showAfterSec).ToList();
        }

        public void Update()
        {
            UpdateEvents();
            
            UpdateContinuousAttacks();
        }

        private void UpdateEvents()
        {
            if (index >= eventsCopy.Count) return;
            
            if (eventsCopy[index].showAfterSec <= Time.time)
            {
                var ev = eventsCopy[index];
                if (ev.enabled)
                {
                    ev.Start();
                }
                index++;
            }
        }
        
        private void UpdateContinuousAttacks()
        {
            if (currentContinuousAttacks == null) return;
            
            currentContinuousAttacks.OnUpdate(continuousAttacksPaused);
        }

        public void SetContinuousSettings(ScenarioContinuousAttacks settings)
        {
            if (settings != null)
            {
                settings.OnStart();
                foreach (var setting in settings.settings)
                {
                    setting.startAtTime = Time.time;
                }
            }

            this.currentContinuousAttacks = settings;
        }

        public void SetContinuousAttacksPaused(bool val)
        {
            continuousAttacksPaused = val;
        }

        [FoldoutGroup("Actions")]
        [Button]
        public void Reorder()
        {
            events = events.OrderBy(t => t.showAfterSec).ToList();
        }
    }

    [Serializable]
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
                        attackWave.Spawn(repeatedCount);
                    }
                    break;
                }
                case EventType.EnvironmentState:
                    environmentState.Trigger();
                    break;
                case EventType.SetContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousSettings(continuousAttacks);
                    break;
                case EventType.StopContinuousAttacks:
                    Gamesystem.Instance.scenarioSettings.SetContinuousSettings(null);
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
    }

    [Serializable]
    public class Message
    {
        [HideIf("type", MessageType.ScreenMessage)]
        public string title;
        
        [Multiline(3)]
        public string text;
        
        [Sirenix.OdinInspector.MinValue(0)]
        public float showDuration;

        public MessageType type;
        
        [Sirenix.OdinInspector.ShowIf("type", MessageType.Notification)]
        public Color titleColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        public Color textColor = new Color(0.8392157f, 0.8392157f, 0.8392157f, 1f);

        [Sirenix.OdinInspector.ShowIf("type", MessageType.Notification)]
        public Color bgColor = new Color(0.1415094f, 0.1415094f, 0.1415094f, 1f);

        [Sirenix.OdinInspector.ShowIf("type", MessageType.Notification)]
        public float notificationHeight = 64f;

        [HideIf("type", MessageType.ScreenMessage)]
        public Sprite icon;

        [Sirenix.OdinInspector.ShowIf("type", MessageType.Notification)]
        public bool closable;

        [HideInInspector] public Guid guid;

        public void Trigger()
        {
            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(text)) return;
            
            guid = Guid.NewGuid();

            switch (type)
            {
                case MessageType.ScreenMessage:
                    Gamesystem.Instance.GamespaceCanvas.AddSingleScreenMessage(Vector3.zero, text,
                        showDuration, false, 0f, textColor);
                    break;
                case MessageType.Notification:
                    Gamesystem.Instance.NotificationSystem.AddNotification(
                        NotificationSystem.MessageType.Generic, guid.ToString().GetHashCode(),
                        title, text, showDuration, icon, false, null,
                        notificationHeight, titleColor, textColor, bgColor,
                        closable);
                    break;
                case MessageType.NotificationBuild:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build,
                        guid.ToString().GetHashCode(), title, text,
                        showDuration, icon);
                    break;
                case MessageType.NotificationInfo:
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info,
                        guid.ToString().GetHashCode(), title, text,
                        showDuration, icon);
                    break;
                case MessageType.NotificationWarning:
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
    }
    
    [Serializable]
    public class ScenarioAttackWave
    {
        [LabelText("Notification message")]
        public Message message;
        
        [TableList()]
        [LabelText("Spawned monsters")]
        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();

        [Title("Before the wave, stops continuous attacks so that the player can focus on the attack wave only.")]
        public bool pauseContinuousAttacks = false;

        [Sirenix.OdinInspector.ShowIf("pauseContinuousAttacks")]
        public int pauseBeforeSeconds = 60;
        
        [Sirenix.OdinInspector.ShowIf("pauseContinuousAttacks")]
        public int unpauseAfterSeconds = 120;
        
        public void Spawn(int repeatedCount = 0)
        {
            if (message != null)
            {
                message.Trigger();
            }
            
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn(repeatedCount);
            }
        }
    }
    
    [Serializable]
    public class EnvironmentStateSettings
    {
        public EnvironmentState newState;

        public string displayName;
        public int displayCountdownSeconds;
        public Color displayNameColor = Color.white;
        public Sprite displayIcon;

        public string displayScreenMessage;
        public Color displayScreenMessageColor = Color.white;

        public bool resetBackAfterTime;

        [Sirenix.OdinInspector.ShowIf("resetBackAfterTime")] [SuffixLabel("@resetBackAfterMinutes")]
        public float resetBackAfterSeconds;
        
        public string resetBackAfterMinutes => string.Format("{0:F1}", resetBackAfterSeconds / 60f) + "min";

        public void Trigger()
        {
            var current = Gamestatus.Instance.environmentState;
            var currentName = Gamestatus.Instance.displayEnvironmentStateName;
            var prevColor = Gamestatus.Instance.displayEnvironmentStateColor;
            var prevIcon = Gamestatus.Instance.displayEnvironmentStateIcon;
            
            Gamestatus.Instance.SetEnvironmentState(newState, displayName, displayCountdownSeconds, displayNameColor, displayIcon);

            if (resetBackAfterTime)
            {
                Gamesystem.Instance.StartCoroutine(ResetCoroutine(current, currentName, 0, prevColor, prevIcon));
            }

            if (!string.IsNullOrEmpty(displayScreenMessage))
            {
                Gamesystem.Instance.GamespaceCanvas.AddSingleScreenMessage(Vector3.zero, displayScreenMessage, 6f, false, 0f, displayScreenMessageColor);
            }
        }

        private IEnumerator ResetCoroutine(EnvironmentState value, string displayName, int countdown, Color color, Sprite sprite)
        {
            yield return new WaitForSeconds(resetBackAfterSeconds);
            
            Gamestatus.Instance.SetEnvironmentState(value, displayName, countdown, color, sprite);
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
        public List<Transform> defaultSpawns = new List<Transform>();

        [Tooltip("If true, each spawned enemy will spawn on all these spawns. If false, one spawn will be chosen randomly.")]
        [Sirenix.OdinInspector.ShowIf("@defaultSpawns.Count > 0")]
        public bool spawnOnAllSpawns;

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

        private float nextCurvesUpdate;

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
                        kp.countPerMinute = kp.curve.Evaluate(Time.time);
                    }
                    kp.Recalculate(Time.time);
                }
                
                if (kp.nextSpawnTime > 0 && kp.nextSpawnTime < Time.time)
                {
                    kp.lastSpawnTime = Time.time;
                    kp.nextSpawnTime = kp.lastSpawnTime + (60 / kp.GetCountPerMinute(Time.time));

                    List<Transform> spawnPositions;
                    bool doSpawnOnAllSpawns;

                    if (kp.spawns != null && kp.spawns.Any())
                    {
                        spawnPositions = kp.spawns;
                        doSpawnOnAllSpawns = kp.spawnOnAllSpawns;
                    }
                    else
                    {
                        spawnPositions = defaultSpawns;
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

                if (spawnSettings.ai != null && spawnSettings.ai.behaviour != AttackWaveGroupBehaviour.Idle)
                {
                    go.GetZombie().SetScriptedBehaviour(spawnSettings.ai);
                }

                go.GetZombie().wanderCloserToPlayerDistancePerSecond = spawnSettings.wanderTowardsPlayerTilesPerSecond;
                go.GetZombie().SetRandomWanderDistanceDecreasePerSecond(spawnSettings.wanderTowardsPlayerTilesPerSecond);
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
        [VerticalGroup("Count per minute")]
        public float countPerMinute;

        [VerticalGroup("Count per minute")][LabelText("Update over time")][LabelWidth(150)][TableColumnWidth(200, resizable: false)]
        public bool hasUpdateCurve = false;
        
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
        public List<Transform> spawns = new List<Transform>();
        
        [VerticalGroup("Spawns")]
        [Sirenix.OdinInspector.ShowIf("@spawns.Count > 0")]
        [LabelWidth(200)]
        [TableColumnWidth(250, resizable: false)]
        public bool spawnOnAllSpawns;
        
        [HideInInspector][ReadOnly] public float nextSpawnTime;

        [HideInInspector][ReadOnly] public float lastSpawnTime = 0;
        
        [HideInInspector][ReadOnly] public float startAtTime = 0;

        public void Recalculate(float time)
        {
            nextSpawnTime = lastSpawnTime + (60 / GetCountPerMinute(time));
            //Debug.Log(GetCountPerMinute(time));
        }

        public float CalcRandomMul(float time)
        {
            var val = Mathf.Sin((time - startAtTime) * Mathf.PI / (randomizePeriod / 2f) +
                                (randomizeShift * Mathf.PI / 2)) * randomizeMul + randomizeAdd;

            if (randomizeAbs)
            {
                val = Mathf.Abs(val);
            }
            
            return Math.Max(0.00001f, val);
        }

        public float GetCountPerMinute(float time)
        {
            if(randomizeCount) return countPerMinute * CalcRandomMul(time) + (time-startAtTime) * randomizeIncreasePerSecond;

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
