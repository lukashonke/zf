using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWaveGroup
    {
        public string spawnPosition;

        public List<AttackWaveGroupEntity> entitiesToSpawn = new List<AttackWaveGroupEntity>();

        [Range(0, 100)]
        public int percentKilledToMarkAsKilled = 95;

        [Tooltip("Simple = only one step, Complex = list of chained steps to do.")]
        public BehaviourType behaviourType;

        public AttackWaveGroupBehaviourStep behaviour = new AttackWaveGroupBehaviourStep();

        public List<AttackWaveGroupBehaviourStep> behaviourSteps;

        [NonSerialized]private ScenarioAttackWave attackWave;
        [NonSerialized]private bool isFinished;
        [NonSerialized]private int spawnedMonstersOriginalCount;
        [NonSerialized]private List<Zombie> spawnedMonsters;

        //[Button("Test - Spawn Group")][GUIColor(0, 1, 0)]
        public void Spawn(ScenarioAttackWave scenarioAttackWave, int waweRepeatCount = 0)
        {
            this.attackWave = scenarioAttackWave;
            
            spawnedMonsters = new List<Zombie>();
            spawnedMonstersOriginalCount = 0;
            isFinished = false;
            
            foreach (AttackWaveGroupEntity entity in entitiesToSpawn)
            {
                var spawned = entity.SpawnEntity(Gamesystem.Instance.scenarioSettings.GetMonsterSpawn(spawnPosition).position, this, waweRepeatCount);
                spawnedMonsters.AddRange(spawned);
                spawnedMonstersOriginalCount += spawned.Count;
            }
        }

        private void UpdateIsFinished()
        {
            var remainingPercent = spawnedMonsters.Count / (float) spawnedMonstersOriginalCount * 100;
            
            Debug.Log(remainingPercent);
            
            if (remainingPercent <= 100-percentKilledToMarkAsKilled)
            {
                isFinished = true;
            }
        }

        public bool IsFinished => isFinished;

        public void CheckIsFinished()
        {
            if (isFinished) return;
            
            spawnedMonsters.RemoveAll(z => z == null || !z.isAlive);
            
            UpdateIsFinished();
        }
    }
}