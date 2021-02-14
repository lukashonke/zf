using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWave
    {
        public string generatedWaveName => $"'{waveName}' at {durationSinceStart} {(durationIsTimeSeconds ? "seconds" : "activity points")} {(waveType == WaveType.Repeated ? $"; repeat  {repeatCount}x each {repeatIntervalMin}-{repeatIntervalMax} sec" : "")}";

        [Required]
        public string waveName;

        [MultiLineProperty(2)]
        public string description;

        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();

        public int durationSinceStart;

        public bool durationIsTimeSeconds;

        [Tooltip("Wawe can be spawned by player from Attacks panel")]
        public bool isWaweTemplate;

        public WaveType waveType;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalMin;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalMax;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatCount;

        [HideInEditorMode] private int repeatedCount = 0;

        [Button("Test - Spawn wave")] [GUIColor(0, 1, 0)]
        public void Spawn()
        {
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn(repeatedCount);
            }
        }

        public void IncreaseRepeatedCount() => repeatedCount++;

        public int GetRepeatedCount() => repeatedCount;
    }
}