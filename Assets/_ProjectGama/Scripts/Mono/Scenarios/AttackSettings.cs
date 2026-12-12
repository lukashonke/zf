using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Content;
using UnityEngine;
using UnityEngine.Playables;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    /// <summary>
    /// Runs the level's attack waves from Content/levels/&lt;scene&gt;/waves.json (see docs/content.md): scripted waves and
    /// continuous attack windows on the scenario clock, level-long background attacks and timed waves on the game clock.
    /// The scenario clock is the time of the level's Timeline (messages, environment states, game events); a scripted
    /// wave pauses the Timeline from its spawn until it is finished, so everything after it waits for the player.
    /// </summary>
    public class AttackSettings : MonoBehaviour
    {
        public int currentTimeSeconds => (int) Gamesystem.Instance.timeManager.GetTimeInGameSeconds();

        /// <summary>Level-long attacks (backgroundAttacks); the attacks panel changes their rates.</summary>
        [NonSerialized] public ContinousAttackSettings continousAttacks = new ContinousAttackSettings();

        /// <summary>Waves on the game clock (timedWaves), ticked by TimeManager; the attacks panel lists the templates.</summary>
        [NonSerialized] public List<AttackWave> attackWaves = new List<AttackWave>();

        private List<AttackWave> attackWavesCopy;

        [NonSerialized] private List<ScenarioAttackWave> waves = new List<ScenarioAttackWave>();
        [NonSerialized] private List<ScenarioContinuousAttacks> continuousAttacks = new List<ScenarioContinuousAttacks>();
        private readonly HashSet<ScenarioAttackWave> notifiedWaves = new HashSet<ScenarioAttackWave>();
        private readonly HashSet<ScenarioAttackWave> spawnedWaves = new HashSet<ScenarioAttackWave>();
        private readonly HashSet<ScenarioContinuousAttacks> startedAttacks = new HashSet<ScenarioContinuousAttacks>();
        private ScenarioAttackWave aliveWave;
        private PlayableDirector timeline;
        private float ownClock;

        /// <summary>Seconds on the scenario clock: the Timeline's time, or the level's own clock when it has no Timeline.</summary>
        public float ScenarioSeconds => timeline != null ? (float) timeline.time : ownClock;

        public void Awake()
        {
            var level = gameObject.scene.name;
            var director = GetComponent<PlayableDirector>();
            LevelWavesDef loaded = null;
            try
            {
                var spawnNames = GetComponent<ScenarioSettings>().monsterSpawnPoints.Select(s => s.name).ToList();
                loaded = ContentDatabase.LoadLevelWaves(level, spawnNames);
                if (loaded == null) Debug.LogWarning($"{level} has no {ContentDatabase.WavesFilePath(level)}: no attack waves.");
            }
            catch (ContentException e)
            {
                Debug.LogException(e);
            }
            SetWaves(loaded ?? new LevelWavesDef(), director != null && director.playableAsset != null ? director : null);
        }

        /// <summary>
        /// Replaces the level's attack waves. The scenario clock follows <paramref name="scenarioTimeline"/>, or with
        /// null runs on its own from 0. Background attacks start in Start; a later caller starts them itself.
        /// </summary>
        public void SetWaves(LevelWavesDef def, PlayableDirector scenarioTimeline)
        {
            continousAttacks = def.backgroundAttacks;
            attackWaves = def.timedWaves;
            waves = def.waves.OrderBy(w => w.at).ToList();
            continuousAttacks = def.continuousAttacks;
            timeline = scenarioTimeline;
            ownClock = 0;
            aliveWave = null;
            notifiedWaves.Clear();
            spawnedWaves.Clear();
            startedAttacks.Clear();
        }

        public void Start()
        {
            continousAttacks.OnStart();
        }

        public void Update()
        {
            continousAttacks.OnUpdate();
            RunScenario();
        }

        private void RunScenario()
        {
            if (aliveWave != null)
            {
                // The scenario clock stands while a scripted wave is alive.
                if (!aliveWave.IsFinished) return;
                aliveWave = null;
                if (timeline != null) timeline.Resume();
            }

            if (timeline == null) ownClock += Time.deltaTime;
            var now = ScenarioSeconds;

            foreach (var wave in waves)
            {
                if (wave.notifyAboutAttackInAdvance && now >= wave.at - wave.preAttackNotifySeconds && notifiedWaves.Add(wave))
                    wave.messageInAdvance.Trigger();
            }

            foreach (var attacks in continuousAttacks)
            {
                if (now < attacks.start || now >= attacks.start + attacks.duration) continue;
                if (startedAttacks.Add(attacks))
                {
                    attacks.OnStart();
                    foreach (var setting in attacks.settings)
                    {
                        setting.startAtTime = Time.time;
                        setting.endAtTime = Time.time + attacks.duration;
                    }
                }
                attacks.OnUpdate(Gamesystem.Instance.scenarioSettings.continuousAttacksPaused);
            }

            var due = waves.FirstOrDefault(w => w.at <= now && !spawnedWaves.Contains(w));
            if (due != null && spawnedWaves.Add(due) && due.Spawn())
            {
                aliveWave = due;
                if (timeline != null) timeline.Pause();
            }
        }

        /// <summary>
        /// Creates predefined rooms in this level
        /// </summary>
        public void ApplyOnStart()
        {
            attackWavesCopy = attackWaves
                .Where(a => a.doTrigger)
                .OrderBy(t => t.durationSinceStart).ToList();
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
    }
}
