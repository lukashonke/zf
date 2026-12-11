using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWave
    {
        public string generatedWaveName => $"'{waveName}' at {durationSinceStart} {(durationIsTimeSeconds ? "seconds" : "activity points")} {(waveType == WaveType.Repeated ? $"; repeat  {repeatCount}x each {repeatIntervalMin}-{repeatIntervalMax} sec" : "")}";

        public string waveName;

        public string description;

        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();
        
        public bool doTrigger;

        public int durationSinceStart;

        public bool durationIsTimeSeconds;

        [Tooltip("Wawe can be spawned by player from Attacks panel")]
        public bool isWaweTemplate;

        public WaveType waveType;

        public int repeatIntervalMin;

        public int repeatIntervalMax;

        public int repeatCount;

        private int repeatedCount = 0;

        public void Spawn()
        {
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn(null, repeatedCount);
            }
        }

        public void IncreaseRepeatedCount() => repeatedCount++;

        public int GetRepeatedCount() => repeatedCount;
    }
}