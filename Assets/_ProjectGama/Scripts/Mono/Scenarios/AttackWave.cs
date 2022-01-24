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

        [VerticalGroup("Name")]
        [LabelText("Name")]
        [TableColumnWidth(200, false)]
        [Required]
        public string waveName;

        [VerticalGroup("Name")]
        [MultiLineProperty(2)]
        public string description;

        [TableList()]
        [LabelText("Spawned")]
        public List<AttackWaveGroup> spawnedGroups = new List<AttackWaveGroup>();
        
        [VerticalGroup("Trigger")]
        [TableColumnWidth(200, false)]
        public bool doTrigger;

        [ShowIf("doTrigger")]
        [VerticalGroup("Trigger")]
        [LabelWidth(140)]
        [TableColumnWidth(200, false)]
        public int durationSinceStart;

        [ShowIf("doTrigger")]
        [VerticalGroup("Trigger")]
        [LabelWidth(140)]
        public bool durationIsTimeSeconds;

        [VerticalGroup("Wawe")]
        [TableColumnWidth(220, false)]
        [LabelWidth(140)]
        [Tooltip("Wawe can be spawned by player from Attacks panel")]
        public bool isWaweTemplate;

        [VerticalGroup("Wawe")]
        [LabelWidth(140)]
        public WaveType waveType;

        [VerticalGroup("Wawe")]
        [LabelWidth(140)]
        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalMin;

        [VerticalGroup("Wawe")]
        [LabelWidth(140)]
        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatIntervalMax;

        [VerticalGroup("Wawe")]
        [LabelWidth(140)]
        [ShowIf("waveType", WaveType.Repeated)]
        public int repeatCount;

        [HideInEditorMode] private int repeatedCount = 0;

        [HorizontalGroup("Actions")]
        [TableColumnWidth(80, false)]
        [Button("Spawn")] [GUIColor(0, 1, 0)]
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