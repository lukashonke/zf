using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class AttackWave
    {
        public string generatedWaveName => $"'{waveName}' at {activityPointsSinceStart} a. points {(waveType == WaveType.Repeated ? $"; repeat  {repeatCount}x each {repeatIntervalPointsMin}-{repeatIntervalPointsMax} sec" : "")}";

        [Required]
        public string waveName;

        [MultiLineProperty(2)]
        public string description;

        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();

        public int activityPointsSinceStart;

        public WaveType waveType;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalPointsMin;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalPointsMax;

        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatCount;

        [HideInEditorMode] public int repeatedCount = 0;

        [Button("Test - Spawn wave")] [GUIColor(0, 1, 0)]
        public void Spawn()
        {
            foreach (AttackWaveGroup @group in spawnedGroups)
            {
                @group.Spawn();
            }
        }
    }
}