using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if damaged by something unknown, run randomly.
    /// Triggers only if entity has no attack target and was recently damaged by something.
    /// </summary>
    public class RandomRageMovementWhenDamagedModule : AiModule
    {
        /// <summary>
        /// when next random rage movement can happen
        /// </summary>
        private float nextRandomRageMovementTime;

        /// <summary>
        /// how often can trigger random rage movement
        /// </summary>
        private float randomRageMovementTimeInterval = 2f;

        public RandomRageMovementWhenDamagedModule(float updateInterval) : base(updateInterval)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            nextRandomRageMovementTime = 0;
            character.isRandomRageMoving = false;
        }

        public override void OnUpdate(Character character)
        {
            var zombie = (Zombie)character;

            if (zombie.rootedBy || zombie.IsStunned() || zombie.HasPathOfType(MovementPathType.ScriptedAiPath)) return;

            if (zombie.HasAnyAggressionPoints()) return;
            
            if (zombie.damagedByUnknownTarget && Time.time > nextRandomRageMovementTime)
            {
                nextRandomRageMovementTime = Time.time + randomRageMovementTimeInterval;

                zombie.damagedByUnknownTarget = false;
                zombie.isRandomRageMoving = true;

                TrySetRandomWanderTarget(zombie);
            }
        }

        private bool TrySetRandomWanderTarget(Zombie zombie)
        {
            if (zombie.damagedByUnknownTargetEntity != null && zombie.damagedByUnknownTargetEntity.isAlive && zombie.damagedByUnknownTargetEntity.CanRandomRageMoveToThisEntity())
            {
                var pos = zombie.damagedByUnknownTargetEntity.GetPosition();
                zombie.SetMoveTarget(() => pos);
            }
            else
            {
                Func<Path> pathFunc = () =>
                {
                    var range = Random.Range(8000, 25000);
                    RandomPath rp = RandomPath.Construct(zombie.GetPosition(), range);

                    /*if (zombie.damagedByUnknownTargetPos.HasValue)
                    {
                        rp.aim = zombie.damagedByUnknownTargetPos.Value;
                        rp.aimStrength = 1000f;
                    }*/

                    rp.spread = 1000;

                    rp.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                    return rp;
                };

                zombie.SetPath(pathFunc);
            }
            
            return true;
        }
    }
}
