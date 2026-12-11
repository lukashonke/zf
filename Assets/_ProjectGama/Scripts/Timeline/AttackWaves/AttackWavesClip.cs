using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.AttackWaves
{
    [Serializable]
    public class AttackWavesClip : PlayableAsset, ITimelineClipAsset
    {
        public AttackWavesBehaviour template;
        
        [NonSerialized]public TimelineClip clipPassthrough = null;
            
        public override UnityEngine.Playables.Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            template.clip = clipPassthrough;
            return ScriptPlayable<AttackWavesBehaviour>.Create(graph, template);
        }

        public ClipCaps clipCaps => ClipCaps.None;
    }
}