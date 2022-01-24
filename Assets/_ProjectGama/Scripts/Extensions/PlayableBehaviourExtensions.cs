using UnityEngine;
using UnityEngine.Playables;

namespace Assets._ProjectGama.Scripts.Extensions
{
    public static class PlayableBehaviourExtensions
    {
        public static bool IsFinished(this Playable playable, FrameData info)
        {
            var duration = playable.GetDuration();
            var count = playable.GetTime() + info.deltaTime;
     
            if ((info.effectivePlayState == PlayState.Paused && count > duration) || playable.GetGraph().GetRootPlayable(0).IsDone())
            {
                return true;
            }

            return false;
        }
    }
}