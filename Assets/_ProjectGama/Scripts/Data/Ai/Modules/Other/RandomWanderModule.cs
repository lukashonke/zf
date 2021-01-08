using System;
using System.Security.AccessControl;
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
        private readonly float movePositionTowardsPlayerDistancePerSecond;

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

        public RandomWanderModule(float updateInterval, bool keepPositionAroundSpawn, float maxWanderDistance, bool slowlyMovePositionTowardsPlayer, float movePositionTowardsPlayerDistancePerSecond) : base(updateInterval)
        {
            this.keepPositionAroundSpawn = keepPositionAroundSpawn;
            this.maxWanderDistance = maxWanderDistance;
            this.slowlyMovePositionTowardsPlayer = slowlyMovePositionTowardsPlayer;
            this.movePositionTowardsPlayerDistancePerSecond = movePositionTowardsPlayerDistancePerSecond;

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
            if (character.attackTarget != null || (character is Zombie zombie && zombie.isRandomRageMoving))
            {
                character.SetWandering(false);
            }
            else if (!character.wandering)
            {
                if (nextWanderTime < Time.time && character.attackTarget == null && !character.HasMoveTarget())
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
        }

        private bool TrySetWanderAroundSpawn(Character character)
        {
            if (basePosition == null)
            {
                basePosition = character.GetPosition();
            }

            if (slowlyMovePositionTowardsPlayer && Time.time > nextMoveWanderTime)
            {
                var prev = basePosition;

                var fromPosition = character.GetPosition();
                var playerDestination = Utils.GetAttackPlayerDestination(fromPosition);

                if (Utils.Dist2(fromPosition, playerDestination) > 1)
                {
                    if (Time.time > nextRecalculatePathToPlayer)
                    {
                        nextRecalculatePathToPlayer = Time.time + recalculatePathToPlayerInterval;

                        Utils.FindPathAsync(character, prev.Value, playerDestination, path =>
                        {
                            if (path is ABPath abPath)
                            {
                                PathInterpolator pi = new PathInterpolator();
                                pi.SetPath(abPath.vectorPath);

                                this.pathInterpolator = pi;
                            }
                        });
                    }
                }

                if (this.pathInterpolator != null)
                {
                    this.pathInterpolator.distance += movePositionTowardsPlayerDistancePerSecond;

                    basePosition = this.pathInterpolator.position;

                    //Debug.DrawLine(prev.Value, basePosition.Value, Color.blue, 1f);
                }

                nextMoveWanderTime = Time.time + moveWanderInterval;
            }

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

            
            character.SetPath(pathFunc);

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
