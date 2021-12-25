using System;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;

namespace _ProjectGama.Scripts.Timeline.EnvironmentState
{
    [Serializable]
    public class EnvironmentStateBehaviour : PlayableBehaviour
    {
        [OdinSerialize]
        public EnvironmentStateSettings settings;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            if (Application.isPlaying)
            {
                Debug.Log("triggered");
                settings.Trigger();
            }
        }
    }
}