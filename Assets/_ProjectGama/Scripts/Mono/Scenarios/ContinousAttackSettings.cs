using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class ContinousAttackSettings
    {
        public List<ContinousAttackSettingsType> settings = new List<ContinousAttackSettingsType>();

        public List<Transform> spawns = new List<Transform>();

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
                    kp.countPerMinute = kp.curve.Evaluate(Time.time);
                    kp.Recalculate();
                }
                
                if (kp.nextSpawnTime > 0 && kp.nextSpawnTime < Time.time)
                {
                    kp.lastSpawnTime = Time.time;
                    kp.nextSpawnTime = kp.lastSpawnTime + (60 / kp.countPerMinute);

                    if (Gamesystem.Instance.Status.CanSpawnNewMonsters())
                    {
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
        }

        private void SpawnSingle(Transform transform, ContinousAttackSettingsType spawnSettings, int count)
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
    public class ContinousAttackSettingsType
    {
        public ContinousAttacksEnemyClass monsterClass;

        public float countPerMinute;

        public float wanderTowardsPlayerTilesPerSecond = 0.016f;

        public AttackWaveGroupBehaviourStep ai;

        public bool hasUpdateCurve = false;
        
        public AnimationCurve curve;

        [HideInInspector][NonSerialized] public float nextSpawnTime;
        [HideInInspector][NonSerialized] public bool countPerMinuteFixed = false;
        [HideInInspector][NonSerialized] public float lastSpawnTime = 0;

        public void Recalculate()
        {
            nextSpawnTime = lastSpawnTime + (60 / countPerMinute);
        }
    }
}
