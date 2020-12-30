using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// follow most hated enemy
    /// </summary>
    public class FollowMostHatedModule : AiModule
    {
        /// <summary>
        /// if true, the most hated will also be set as attack target
        /// </summary>
        public bool setAsAttackTarget = true;

        public FollowMostHatedModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            var hated = character.Ai.GetMostHatedEntity().Key;
            if (hated != null)
            {
                Func<Vector3> pos = () => hated != null ? hated.GetBoundsPosition(character.GetPosition(), true) : character.GetPosition();
                character.SetMoveTarget(pos, false, Random.Range(0, 1f));

                if (setAsAttackTarget)
                {
                    character.SetAttackTarget(hated);
                }
            }
            else // reset - nothing to hate
            {
                if (!character.wandering && !character.followingNoise && !character.isRandomRageMoving)
                {
                    character.SetMoveTarget(null);
                }

                if (setAsAttackTarget)
                {
                    character.SetAttackTarget(null);
                }
            }
        }
    }
}
