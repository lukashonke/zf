using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Performance Settings", menuName = "Gama/Configuration/Performance Settings")]
    [Title("Performance Settings [developer only]", "Specifies various settings related to performance")]
    public class PerformanceSettings : SerializedScriptableObject
    {
        public List<QueueSettings> queueSettings = new List<QueueSettings>();

        public const bool useQueuesForAi = false;

        public const bool throttleAi = false;

        public const bool throttleMovement = false;

        public const float throttleMovementInterval = 0.05f;
    }

    [Serializable]
    public class QueueSettings
    {
        public Queues queue;

        public int jobsPerFrame = 30;
    }
}