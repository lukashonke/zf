using System;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities;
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

        private static Func<Character, Entity, Vector3> targetSelector = (source, target) =>
        {
            if (target == null) return source.GetPosition();
            return target.GetBoundsPosition(source.GetPosition());
        };

        public override void OnUpdate(Character character)
        {
            var target = character.attackTarget;
            if (target != null)
            {
                Func<Vector3> pos;
                
                var dist = Utils.Dist2(target.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                const float minDistToMoveCloser = 0.2f;
                if (dist < minDistToMoveCloser)
                {
                    character.SetMoveTarget(null);
                    return;
                }

                if (target is Player player)
                {
                    if (predictTargetMovement)
                    {
                        pos = () =>
                        {
                            if (player == null) return character.GetPosition();

                            const float maxDistForTargetPrediction = 10f * 10f;

                            if (dist < maxDistForTargetPrediction)
                            {
                                float distanceEstimation;
                                
                                var targetToMonsterAngle = Math.Abs(Utils.AngleToTarget(player.transform.rotation, player.GetPosition(), character.GetPosition()));
                                
                                const float minAngleForMax = 45f; // vic jak tohle -> 1 (monster nadbíha hracovi)
                                const float angleToIgnoreEstimation = 30f; // min jak tohle, 0 (monster jde primo na hrace); vic -> 0-1 (monster trochu nadbiha)

                                distanceEstimation = Math.Min(1, targetToMonsterAngle / (minAngleForMax - angleToIgnoreEstimation));
                                if (targetToMonsterAngle < angleToIgnoreEstimation)
                                {
                                    return targetSelector(character, player);
                                }

                                var targetPos = player.GetPosition() + player.Velocity().normalized * distanceEstimation;
                                return targetPos;
                            }

                            return targetSelector(character, player);
                            /*if (player == null) return character.GetPosition();
                            return player.GetPosition();*/
                        };
                    }
                    else
                    {
                        pos = () =>
                        {
                            return targetSelector(character, player);
                            /*if (player == null) return character.GetPosition();
                            return player.GetPosition();*/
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
