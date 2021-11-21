using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// if attack target exists, follow him
    /// </summary>
    public class FollowAttackTargetModule : AiModule
    {
        private readonly bool predictTargetMovement;

        public FollowAttackTargetModule(float updateInterval, bool predictTargetMovement) : base(updateInterval)
        {
            this.predictTargetMovement = predictTargetMovement;
        }

        public override void OnStart(Character character)
        {
        }

        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnUpdate(Character character)
        {
            var target = character.attackTarget;
            if (target != null)
            {
                Func<Vector3> pos;
                if (target is Player player)
                {
                    if (predictTargetMovement)
                    {
                        pos = () =>
                        {
                            if (player == null) return character.GetPosition();
                            
                            var targetPos = player.GetPosition() + (Utils.GetDirectionVector(player.GetPosition(), player.PathTarget()).normalized * player.moveSpeed);
                            
                            var angleToTarget = Math.Abs(Utils.AngleToTarget(character.transform.rotation, character.GetPosition(), player.GetPosition()));
                            var angleToTargetWithVelocity = Math.Abs(Utils.AngleToTarget(character.transform.rotation, character.GetPosition(), targetPos));
                            
                            Debug.Log("---");
                            Debug.Log("angleToTarget: " + angleToTarget);
                            Debug.Log("angleToTargetWithVelocity: " + angleToTargetWithVelocity);

                            Debug.DrawLine(character.GetPosition(), targetPos, Color.red, 0.5f);
                            Debug.DrawLine(player.GetPosition(), targetPos, Color.magenta, 0.5f);

                            return targetPos;
                        };
                    }
                    else
                    {
                        pos = () =>
                        {
                            if (player == null) return character.GetPosition();
                            return player.GetPosition();
                        };
                    }
                }
                else
                {
                    pos = () =>
                    {
                        if (target == null) return character.GetPosition();
                        return target.GetBoundsPosition(character.GetPosition(), true);
                    };
                }

                //Debug.DrawLine(character.GetPosition(), pos, Color.magenta, 1f);
                //Debug.DrawLine(character.GetPosition(), target.GetPosition(), Color.red, 1f);

                /*bool updatePathSmoothing = false;
                if (character is Zombie zombie)
                {
                    updatePathSmoothing = Utils.Dist2(character.GetPosition(), target.GetPosition()) < zombie.visibilityRange * zombie.visibilityRange;
                }*/

                character.SetMoveTarget(pos, false, Random.Range(0, 1f), updatePathSmoothing: true);
            }
            else // reset - nothing to hate
            {
                if (!character.wandering && !character.followingNoise && !character.isRandomRageMoving)
                {
                    if (character is Zombie zombie && (zombie.GetScriptedGroup() != null || zombie.GetScriptedBehaviour() != null ))
                    {
                        return;
                    }
                    character.SetMoveTarget(null);
                }
            }
        }
    }
}
