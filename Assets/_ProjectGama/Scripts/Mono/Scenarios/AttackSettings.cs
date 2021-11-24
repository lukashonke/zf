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
    public class AttackSettings : SerializedMonoBehaviour
    {
        public int currentTimeSeconds => (int) Gamesystem.Instance.timeManager.GetTimeInGameSeconds();

        [JsonProperty][TabGroup("Attacks")] [Title("Continous attack.")]
        public ContinousAttackSettings continousAttacks;

        [JsonProperty][TabGroup("Attacks")] [Title("Prescriped waves of attacks.")] 
        [TableList()]
        //[ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "generatedWaveName")]
        public List<AttackWave> attackWaves = new List<AttackWave>();

        private List<AttackWave> attackWavesCopy;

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

        private void AddQuickWaveGroupEnemies(GameObject obj)
        {
            attackWaves.Add(new AttackWave()
            {
                waveName = "X " + obj.name,
                spawnedGroups = new List<AttackWaveGroup>()
                {
                    new AttackWaveGroup()
                    {
                        entitiesToSpawn = new List<AttackWaveGroupEntity>()
                        {
                            new AttackWaveGroupEntity()
                            {
                                prefab = obj,
                            }
                        }
                    }
                }
            });
        }

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddWeakZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieWeakPrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombiePrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddFatZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieFatPrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddSkinnyZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieSkinnyPrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddEnhancedZombie() => AddQuickWaveGroupEnemies(Gamesystem.References.zombieEnhancedPrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddWerewolf() => AddQuickWaveGroupEnemies(Gamesystem.References.werewolfPrefab);

        [BoxGroup("Create quick wawe")]
        [ResponsiveButtonGroup("Create quick wawe/Quick Wave Group Buttons")]
        public void AddSkeleton() => AddQuickWaveGroupEnemies(Gamesystem.References.armoredSkeleton);
        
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
