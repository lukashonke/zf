using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroupEntity
    {
        [Tooltip("Prefab to spawn (Unity data, such as a monster house); content names the enemy in 'enemy' instead.")]
        public GameObject prefab;

        [Tooltip("The enemy to spawn by its prefab id, when 'prefab' is empty (waves.json).")]
        [PrefabId] public string enemy;

        [Tooltip("Minimum count of prefabs to spawn")]
        public int minCount;

        [Tooltip("Maximum count of prefabs to spawn")]
        public int maxCount;

        [Tooltip("How many more spawned when wawe is repeated.")]
        [HideInInspector]
        public int increaseWithRepetition;

        [Tooltip("Radius distance around spawn point where enemy can be spawned. Higher value = higher spread.")]
        public float radius = 1f;

        [Tooltip("Whether this spawned entity will have some special settings")]
        [HideInInspector]
        public SpecialType specialType = SpecialType.Normal;

        public List<Zombie> SpawnEntity(Vector3 targetPosition, AttackWaveGroup group, int waweRepeatCount, Action<Zombie> onSpawnAction=null)
        {
            var toSpawn = prefab != null ? prefab : Gamesystem.Instance.GetPrefabById(enemy);
            if (toSpawn == null)
            {
                Debug.LogError($"Attack wave enemy {enemy} is not in Gamesystem's prefab list; nothing spawned.");
                return new List<Zombie>();
            }

            var count = Random.Range(minCount, maxCount) + waweRepeatCount * increaseWithRepetition;

            var retValue = new List<Zombie>();

            //Debug.Log($"Spawning {count} of {prefab.name} - repeated {waweRepeatCount}");
            for (int i = 0; i < count; i++)
            {
                var pos = Utils.GenerateRandomPositionAround(targetPosition, radius, 0.1f);
                var go = Gamesystem.CreateObject(toSpawn, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);

                Zombie zombie = go.GetZombie();
                
                retValue.Add(zombie);

                if (specialType == SpecialType.Leader)
                {
                    zombie.isZombieLeader = true;
                }

                if (group != null)
                {
                    zombie.SetScriptedGroup(group);
                }

                if (onSpawnAction != null)
                {
                    onSpawnAction(zombie);
                }
            }

            return retValue;
        }
    }
}