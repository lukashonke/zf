using System;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.ContinuousAttacks
{
    [Serializable]
    public class ContinuousAttacksBehaviour : PlayableBehaviour
    {
        [OdinSerialize]
        public ScenarioContinuousAttacks settings;
        
        [NonSerialized]public TimelineClip clip;
        
        [NonSerialized] private bool wasTriggered = false;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            if (Application.isPlaying && !wasTriggered)
            {
                wasTriggered = true;
                settings.OnStart();
                foreach (var setting in settings.settings)
                {
                    setting.startAtTime = Time.time;
                    setting.endAtTime = (float) (Time.time + clip.duration);
                }
            }
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);

            if (Application.isPlaying)
            {
                settings.OnUpdate(Gamesystem.Instance.scenarioSettings.continuousAttacksPaused);            
            }
        }
    }
}