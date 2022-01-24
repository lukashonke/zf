using _ProjectGama.Scripts.Timeline.Messages;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.ContinuousAttacks
{
    [TrackClipType(typeof(ContinuousAttacksClip))]
    public class ContinuousAttacksTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            foreach (var clip in GetClips())
            {
                var myAsset = clip.asset as ContinuousAttacksClip;
                myAsset.clipPassthrough = clip;
            }
     
            return base.CreateTrackMixer(graph, go, inputCount);
        }
    }
}