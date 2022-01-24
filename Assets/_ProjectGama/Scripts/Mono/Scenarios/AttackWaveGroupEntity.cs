using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroupEntity
    {
        [BoxGroup("Entity to spawn")][Required] [Tooltip("Prefab to spawn")][AssetsOnly]
        public GameObject prefab;

        [BoxGroup("Entity to spawn")][Tooltip("Minimum count of prefabs to spawn")]
        [HorizontalGroup("Entity to spawn/GroupCounts")]
        public int minCount;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Maximum count of prefabs to spawn")]
        [HorizontalGroup("Entity to spawn/GroupCounts")]
        public int maxCount;

        [BoxGroup("Entity to spawn")]
        [Tooltip("How many more spawned when wawe is repeated.")]
        [HideInInspector]
        public int increaseWithRepetition;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Radius distance around spawn point where enemy can be spawned. Higher value = higher spread.")]
        public float radius = 1f;

        [BoxGroup("Entity to spawn")]
        [Tooltip("Whether this spawned entity will have some special settings")]
        [HideInInspector]
        public SpecialType specialType = SpecialType.Normal;

        public List<Zombie> SpawnEntity(Vector3 targetPosition, AttackWaveGroup group, int waweRepeatCount, Action<Zombie> onSpawnAction=null)
        {
            var count = Random.Range(minCount, maxCount) + waweRepeatCount * increaseWithRepetition;

            var retValue = new List<Zombie>();

            //Debug.Log($"Spawning {count} of {prefab.name} - repeated {waweRepeatCount}");
            for (int i = 0; i < count; i++)
            {
                var pos = Utils.GenerateRandomPositionAround(targetPosition, radius, 0.1f);
                var go = Gamesystem.CreateObject(prefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);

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