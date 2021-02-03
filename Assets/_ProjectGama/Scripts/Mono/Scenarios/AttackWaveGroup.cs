using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroup
    {
        [Required]
        public Transform spawnPosition;

        public List<AttackWaveGroupEntity> entitiesToSpawn = new List<AttackWaveGroupEntity>();

        [Tooltip("Simple = only one step, Complex = list of chained steps to do.")]
        public BehaviourType behaviourType;

        [ShowIf("behaviourType", BehaviourType.Simple)]
        public AttackWaveGroupBehaviourStep behaviour;

        [ShowIf("behaviourType", BehaviourType.Complex)]
        public List<AttackWaveGroupBehaviourStep> behaviourSteps;

        [Button("Test - Spawn Group")][GUIColor(0, 1, 0)]
        public void Spawn(int waweRepeatCount=0)
        {
            foreach (AttackWaveGroupEntity entity in entitiesToSpawn)
            {
                entity.SpawnEntity(spawnPosition.position, this, waweRepeatCount);
            }
        }
    }
}