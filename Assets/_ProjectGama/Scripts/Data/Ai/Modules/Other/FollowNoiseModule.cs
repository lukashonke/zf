using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// if noise was heard and nothing better to do, follow the noise position
    /// </summary>
    public class FollowNoiseModule : AiModule
    {
        public FollowNoiseModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            if (character.followingNoise)
            {
                character.SetFollowingNoise(false);
            }
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackTarget != null)
            {
                character.SetFollowingNoise(false);
            }
            else if (!character.followingNoise && character.lastHeardSound.HasValue)
            {
                character.SetFollowingNoise(true);
                character.SetMoveTarget(() => character.lastHeardSound != null ? character.lastHeardSound.Value : character.GetPosition());
            }
        }
    }
}
