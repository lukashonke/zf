using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace _ProjectGama.Scripts.Timeline.AttackWaves
{
    [TrackClipType(typeof(AttackWavesClip))]
    public class AttackWavesTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            foreach (var clip in GetClips())
            {
                var myAsset = clip.asset as AttackWavesClip;
                myAsset.clipPassthrough = clip;
            }
     
            return base.CreateTrackMixer(graph, go, inputCount);
        }

    }
}