using System;
using Assets._ProjectGama.Scripts.Extensions;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;

namespace _ProjectGama.Scripts.Timeline.GameEvents
{
    [Serializable]
    public class GameEventsBehaviour : PlayableBehaviour
    {
        [OdinSerialize]
        public GameEvent settings;
        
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

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            base.OnBehaviourPause(playable, info);
            
            if (Application.isPlaying)
            {
                if (playable.IsFinished(info) && wasTriggered)
                {
                    settings.TriggerEnd();
                }
            }
        }
    }
}