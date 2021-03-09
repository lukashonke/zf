using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackSpawnGroup
    {
        public List<AttackWaveGroupEntity> entitiesToSpawn = new List<AttackWaveGroupEntity>();

        [Tooltip("If true, group will spawn everytime HP is decreased by 'spawnAtHpPercent'%. If false, group is spawned once when HP goes below 'spawnAtHpPercent'%.")]
        public bool spawnAtHpPercentIsRepeated;
        
        public float spawnAtHpPercent;

        [HideInInspector] public float nextSpawnHpPercentAt;
    }
}