using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Performance Settings", menuName = "Gama/Configuration/Performance Settings")]
    public class PerformanceSettings : ScriptableObject
    {
        public List<QueueSettings> queueSettings = new List<QueueSettings>();

        public const bool throttleAi = true;

        public int statusbarUpdatePerFrame = 30;
    }

    [Serializable]
    public class QueueSettings
    {
        public Queues queue;

        public int jobsPerFrame = 30;
    }
}