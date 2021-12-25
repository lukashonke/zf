using System;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.EnvironmentState
{
    [Serializable]
    public class EnvironmentStateClip : PlayableAsset, ITimelineClipAsset
    {
        [OdinSerialize]
        public EnvironmentStateBehaviour behaviour;
            
        public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return ScriptPlayable<EnvironmentStateBehaviour>.Create(graph, behaviour);
        }

        public ClipCaps clipCaps => ClipCaps.None;
        
        
    }
}