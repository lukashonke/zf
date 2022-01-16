using System;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.ContinuousAttacks
{
    [Serializable]
    public class ContinuousAttacksClip : PlayableAsset, ITimelineClipAsset
    {
        [OdinSerialize]
        public ContinuousAttacksBehaviour template;
        
        [NonSerialized]public TimelineClip clipPassthrough = null;
            
        public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            template.clip = clipPassthrough;

            return ScriptPlayable<ContinuousAttacksBehaviour>.Create(graph, template);
        }

        public ClipCaps clipCaps => ClipCaps.None;
        
        
    }
}