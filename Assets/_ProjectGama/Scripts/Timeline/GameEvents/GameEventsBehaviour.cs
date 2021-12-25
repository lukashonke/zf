using System;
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

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            if (Application.isPlaying)
            {
                settings.Trigger();
            }
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);
        }
    }
}