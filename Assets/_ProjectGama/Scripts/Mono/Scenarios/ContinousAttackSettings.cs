using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class ContinousAttackSettings
    {
        [InfoBox("Control how much enemies will spawn")]
        [TableList]
        public List<ContinousAttackSettingsType> settings = new List<ContinousAttackSettingsType>();

        [InfoBox("Control where they will spawn")]
        [SceneObjectsOnly]
        public List<Transform> spawns = new List<Transform>();

        [InfoBox("If true, each spawned enemy will spawn on all these spawns. If false, one spawn will be chosen randomly.")]
        public bool spawnOnAllSpawns;

        private Dictionary<ContinousAttacksEnemyClass, List<GameObject>> prefabs;

        public void OnStart()
        {
            prefabs = new Dictionary<ContinousAttacksEnemyClass, List<GameObject>>();
            
            prefabs.Add(ContinousAttacksEnemyClass.WeakZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombieWeakPrefab, 
                Gamesystem.Instance.references.zombieWeakFatPrefab,
                Gamesystem.Instance.references.zombieWeakSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.Zombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombiePrefab, 
                Gamesystem.Instance.references.zombieFatPrefab,
                Gamesystem.Instance.references.zombieSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.EnhancedZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombieEnhancedPrefab, 
                Gamesystem.Instance.references.zombieEnhancedFatPrefab,
                Gamesystem.Instance.references.zombieEnhancedSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.Werewolf, new List<GameObject>()
            {
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.lycanSpreader,
            });

            prefabs.Add(ContinousAttacksEnemyClass.Skeleton, new List<GameObject>()
            {
                Gamesystem.Instance.references.armoredSkeleton,
                Gamesystem.Instance.references.skeleton, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Wolf, new List<GameObject>()
            {
                Gamesystem.Instance.references.wolf, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.WoodDemons, new List<GameObject>()
            {
                Gamesystem.Instance.references.leshyPrefab, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Dryads, new List<GameObject>()
            {
                Gamesystem.Instance.references.dryad, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Vampires, new List<GameObject>()
            {
                Gamesystem.Instance.references.vampire, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.BloaterZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.bloaterZombie, 
            });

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

        public void OnUpdate()
        {
            if (spawns.Count == 0) return;

            bool updateCurves = false;
            if (Time.time > nextCurvesUpdate)
            {
                nextCurvesUpdate = Time.time + 1f;
                updateCurves = true;
            }

            foreach (var kp in settings)
            {
                if (updateCurves && kp.hasUpdateCurve && !kp.countPerMinuteFixed)
                {
                    kp.countPerMinute = kp.curve.Evaluate(Gamesystem.Instance.Status.activityPointsNoKilling);
                    kp.Recalculate();
                }
                
                if (kp.nextSpawnTime > 0 && kp.nextSpawnTime < Time.time)
                {
                    kp.lastSpawnTime = Time.time;
                    kp.nextSpawnTime = kp.lastSpawnTime + (60 / kp.countPerMinute);

                    if (spawnOnAllSpawns)
                    {
                        foreach (var spawn in spawns)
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
                        SpawnSingle(spawns[Random.Range(0, spawns.Count)], kp, 1);
                    }
                }
            }
        }

        private void SpawnSingle(Transform transform, ContinousAttackSettingsType spawnSettings, int count)
        {
            var available = prefabs[spawnSettings.monsterClass];
            for (int i = 0; i < count; i++)
            {
                var toSpawn = available[Random.Range(0, available.Count)];
                    
                var pos = Utils.GenerateRandomPositionAround(transform.transform.position, 1f, 0.1f);
                var go = Gamesystem.CreateObject(toSpawn, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);

                if (spawnSettings.ai != null && spawnSettings.ai.behaviour != AttackWaveGroupBehaviour.None)
                {
                    go.GetZombie().SetScriptedBehaviour(spawnSettings.ai);
                }

                go.GetZombie().wanderCloserToPlayerDistancePerSecond = spawnSettings.wanderTowardsPlayerTilesPerSecond;
                go.GetZombie().SetRandomWanderDistanceDecreasePerSecond(spawnSettings.wanderTowardsPlayerTilesPerSecond);
            }
        }
    }

    [Serializable]
    public class ContinousAttackSettingsType
    {
        [TableColumnWidth(200, resizable: false)]
        public ContinousAttacksEnemyClass monsterClass;

        [TableColumnWidth(200, resizable: false)]
        public float countPerMinute;

        public float wanderTowardsPlayerTilesPerSecond = 0.016f;

        [HideLabel]
        public AttackWaveGroupBehaviourStep ai;

        [HorizontalGroup("Update Curve")][HideLabel]
        public bool hasUpdateCurve = false;
        
        [HorizontalGroup("Update Curve")]
        [ShowIf("hasUpdateCurve")][HideLabel]
        public AnimationCurve curve;

        [HideInInspector][ReadOnly] public float nextSpawnTime;
        [HideInInspector] public bool countPerMinuteFixed = false;

        [HideInInspector][ReadOnly] public float lastSpawnTime = 0;

        public void Recalculate()
        {
            nextSpawnTime = lastSpawnTime + (60 / countPerMinute);
        }
    }

    public enum ContinousAttacksEnemyClass
    {
        WeakZombie,
        Zombie,
        EnhancedZombie,
        BloaterZombie,
        Werewolf,
        Wolf,
        Skeleton,
        Vampires,
        Dryads,
        WoodDemons
    }
}
