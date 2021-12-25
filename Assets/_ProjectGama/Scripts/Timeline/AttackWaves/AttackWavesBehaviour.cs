using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;

namespace _ProjectGama.Scripts.Timeline.AttackWaves
{
    [Serializable]
    public class AttackWavesBehaviour : PlayableBehaviour
    {
        [OdinSerialize]
        public ScenarioAttackWave settings;
        
        [NonSerialized] private bool wasTriggered = false;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);
            
            if (Application.isPlaying)
            {
                if (!playable.IsFinished(info))
                {
                    if (settings.Spawn())
                    {
                        Pause();

                        /*if (settings.completeWhenAttackWaweKilled)
                        {
                            settings.SetFinishCallback(() => SkipAndPlay(playable));
                        }
                        else
                        {*/
                            settings.SetFinishCallback(Continue);
                        //}
                    }
                }
            }
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            base.OnBehaviourPause(playable, info);
            
            if (!Application.isPlaying) return;

            if (playable.IsFinished(info))
            {
                if (!settings.IsFinished)
                {
                    
                }
            }
        }

        public void Pause()
        {
            Gamesystem.Instance.scenarioSettings.director.Pause();
            Debug.Log("pause");
        }

        public void Continue()
        {
            Gamesystem.Instance.scenarioSettings.director.Resume();
            Debug.Log("play");
        }

        public void SkipAndPlay(Playable playable)
        {
            Gamesystem.Instance.scenarioSettings.director.time = Gamesystem.Instance.scenarioSettings.director.time + playable.GetDuration() - 1f;
            Gamesystem.Instance.scenarioSettings.director.Resume();
            Debug.Log("skip");
        }
    }
}