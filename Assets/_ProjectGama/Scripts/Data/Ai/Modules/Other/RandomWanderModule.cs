using System;
using System.Security.AccessControl;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Pathfinding.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// Walk around if nothing better to do. Computes a random path using A*'s RandomPath
    /// </summary>
    public class RandomWanderModule : AiModule
    {
        private readonly bool keepPositionAroundSpawn;
        private readonly float maxWanderDistance;
        private readonly bool slowlyMovePositionTowardsPlayer;

        /// <summary>
        /// min duration to wait after random path ended, before selecting a new random path
        /// </summary>
        public float minPauseDuration = 0;

        /// <summary>
        /// max duration to wait after random path ended, before selecting a new random path
        /// </summary>
        public float maxPauseDuration = 0;

        /// <summary>
        /// time when next random path can be selected
        /// </summary>
        private float nextWanderTime = 0;

        private Vector3? basePosition;

        private float nextMoveWanderTime = 0;
        private const float moveWanderInterval = 0.9f;

        private float recalculatePathToPlayerInterval = 15f;
        private float nextRecalculatePathToPlayer;

        private PathInterpolator pathInterpolator;

        public RandomWanderModule(float updateInterval, bool keepPositionAroundSpawn, float maxWanderDistance, bool slowlyMovePositionTowardsPlayer) : base(updateInterval)
        {
            this.keepPositionAroundSpawn = keepPositionAroundSpawn;
            this.maxWanderDistance = maxWanderDistance;
            this.slowlyMovePositionTowardsPlayer = slowlyMovePositionTowardsPlayer;

            nextRecalculatePathToPlayer = Time.time + UnityEngine.Random.Range(0, recalculatePathToPlayerInterval);
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            if (character.wandering)
            {
                character.SetWandering(false);
            }
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackTarget != null || character.followingNoise || (character is Zombie zombie && (zombie.isRandomRageMoving || zombie.HasPathOfType(MovementPathType.ScriptedAiPath))))
            {
                character.SetWandering(false);
                return;
            }

            if (nextWanderTime < Time.time && character.attackTarget == null)
            {
                nextWanderTime = Time.time + Random.Range(minPauseDuration, maxPauseDuration);

                if (keepPositionAroundSpawn)
                {
                    TrySetWanderAroundSpawn(character);
                }
                else
                {
                    TrySetRandomWanderTarget(character);
                }
            }
        }

        private bool hadRandomWanderTarget;

        private bool TrySetWanderAroundSpawn(Character character)
        {
            if (basePosition == null)
            {
                basePosition = character.GetPosition();
            }

            if ((slowlyMovePositionTowardsPlayer || character.randomWanderTarget.HasValue) && Time.time > nextMoveWanderTime)
            {
                var fromPosition = character.GetPosition();
                var playerDestination = character.randomWanderTarget ?? Utils.GetAttackPlayerDestination(fromPosition);

                if (hadRandomWanderTarget != character.randomWanderTarget.HasValue)
                {
                    nextRecalculatePathToPlayer = 0;
                }

                hadRandomWanderTarget = character.randomWanderTarget.HasValue;

                if (Utils.Dist2(fromPosition, playerDestination) > 1)
                {
                    if (Time.time > nextRecalculatePathToPlayer)
                    {
                        nextRecalculatePathToPlayer = Time.time + recalculatePathToPlayerInterval;

                        Utils.FindPathAsync(character, basePosition.Value, playerDestination, path =>
                        {
                            character.PathFindFinishedCallback(path);

                            if (path is ABPath abPath)
                            {
                                if (path.vectorPath.Count > 1)
                                {
                                    var position = character.GetPosition();

                                    PathInterpolator pi = new PathInterpolator();
                                    pi.SetPath(abPath.vectorPath);

                                    pi.MoveToLocallyClosestPoint((position + abPath.originalStartPoint) * 0.5f);
                                    pi.MoveToLocallyClosestPoint(position);

                                    this.pathInterpolator = pi;
                                }
                                else
                                {
                                    this.pathInterpolator = null;
                                }
                            }
                        }, true);
                    }
                }

                if (this.pathInterpolator != null)
                {
                    this.pathInterpolator.distance += character.GetRandomWanderDistanceDecreasePerSecond();

                    basePosition = this.pathInterpolator.position;
                }

                nextMoveWanderTime = Time.time + moveWanderInterval;
            }

            Func<Vector3> pathTarget = () =>
            {
                if (basePosition == null)
                {
                    return character.GetPosition();
                }

                return basePosition.Value;
            };

            //TODO better random movement
            character.SetMoveTarget(pathTarget);

            Func<Path> pathFunc = () =>
            {
                if (basePosition == null)
                {
                    return null;
                }


                var range = Random.Range(1000, (int)(maxWanderDistance * 1000));
                RandomPath rp = RandomPath.Construct(basePosition.Value, range);

                rp.spread = 1000;

                character.SetWandering(true);
                rp.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                return rp;
            };

            
            //character.SetPath(pathFunc);

            return true;
        }

        private bool TrySetRandomWanderTarget(Character character)
        {
            Func<Path> pathFunc = () =>
            {
                var range = Random.Range(1000, 4000);
                RandomPath rp = RandomPath.Construct(character.GetPosition(), range);
                
                if(character is Zombie zombie && zombie.GetRandomPathAim().HasValue)
                {
                    rp.aim = zombie.GetRandomPathAim().Value;
                    rp.aimStrength = 1f;
                    //rp.spread = Random.Range(1000, 4000);
                }
                else
                {
                    rp.spread = 1000;
                }
                rp.traversalProvider = Gamesystem.Instance.ZombieTraversalProvider;
                character.SetWandering(true);
                return rp;
            };

            character.SetPath(pathFunc);
            return true;
        }
    }
}
