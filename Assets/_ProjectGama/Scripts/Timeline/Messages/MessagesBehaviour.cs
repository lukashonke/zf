using System;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;

namespace _ProjectGama.Scripts.Timeline.Messages
{
    [Serializable]
    public class MessagesBehaviour : PlayableBehaviour
    {
        [OdinSerialize]
        public Message settings;
        
        [NonSerialized] private bool wasTriggered = false;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            if (Application.isPlaying && !wasTriggered)
            {
                wasTriggered = true;
                settings.Trigger();
            }
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);
        }
    }
}