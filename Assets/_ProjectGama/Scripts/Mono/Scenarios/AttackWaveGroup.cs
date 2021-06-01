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
        [VerticalGroup("Group")]
        [LabelText("Pos")]
        [LabelWidth(40)]
        [TableColumnWidth(260, false)]
        public Transform spawnPosition;

        [VerticalGroup("Monsters")]
        public List<AttackWaveGroupEntity> entitiesToSpawn = new List<AttackWaveGroupEntity>();

        [VerticalGroup("Group")]
        [LabelText("Behaviour")]
        [LabelWidth(100)]
        [Tooltip("Simple = only one step, Complex = list of chained steps to do.")]
        public BehaviourType behaviourType;

        [VerticalGroup("Group")]
        [ShowIf("behaviourType", BehaviourType.Simple)]
        public AttackWaveGroupBehaviourStep behaviour;

        [VerticalGroup("Group")]
        [ShowIf("behaviourType", BehaviourType.Complex)]
        public List<AttackWaveGroupBehaviourStep> behaviourSteps;

        //[Button("Test - Spawn Group")][GUIColor(0, 1, 0)]
        public void Spawn(int waweRepeatCount=0)
        {
            foreach (AttackWaveGroupEntity entity in entitiesToSpawn)
            {
                entity.SpawnEntity(spawnPosition.position, this, waweRepeatCount);
            }
        }
    }
}