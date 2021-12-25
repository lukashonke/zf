using System;
using Assets._ProjectGama.Scripts.Extensions;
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

        [NonSerialized] private bool wasTriggered = false;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            if (Application.isPlaying  && !wasTriggered)
            {
                wasTriggered = true;
                settings.displayCountdownSeconds = (int) playable.GetDuration();
                settings.Trigger();
            }
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            base.OnBehaviourPause(playable, info);

            /*if (playable.IsFinished(info))
            {
                Debug.Log("marked as finished");
            }*/
        }
    }
}