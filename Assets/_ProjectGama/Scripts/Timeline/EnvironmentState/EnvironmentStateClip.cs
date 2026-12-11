using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.EnvironmentState
{
    [Serializable]
    public class EnvironmentStateClip : PlayableAsset, ITimelineClipAsset
    {
        public EnvironmentStateBehaviour template;
            
        public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return ScriptPlayable<EnvironmentStateBehaviour>.Create(graph, template);
        }

        public ClipCaps clipCaps => ClipCaps.None;
        
        
    }
}