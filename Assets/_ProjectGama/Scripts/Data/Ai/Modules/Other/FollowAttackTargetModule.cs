using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// if attack target exists, follow him
    /// </summary>
    public class FollowAttackTargetModule : AiModule
    {
        public FollowAttackTargetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var target = character.attackTarget;
            if (target != null)
            {
                Func<Vector3> pos = () => target.GetBoundsPosition(character.GetPosition(), true);

                //Debug.DrawLine(character.GetPosition(), pos, Color.magenta, 1f);
                //Debug.DrawLine(character.GetPosition(), target.GetPosition(), Color.red, 1f);

                character.SetMoveTarget(pos, false, Random.Range(0, 1f));
            }
            else // reset - nothing to hate
            {
                if (!character.wandering && !character.followingNoise && !character.isRandomRageMoving)
                {
                    character.SetMoveTarget(null);
                }
            }
        }
    }
}
