using System;
using System.Security.AccessControl;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Pathfinding.Util;
using Unity.Mathematics;
using UnityEngine;
using Guid = System.Guid;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// Walk around if nothing better to do. Computes a random path using A*'s RandomPath
    /// </summary>
    public class RandomWanderModule : AiModule
    {
        private readonly bool keepPositionAroundSpawn;

        private Vector3? basePosition;

        private float recalculatePathToPlayerInterval = 15f;
        private float firstRecalculatePathToPlayerInterval = 3f;

        private float nextRecalculatePathToPlayer;

        private float nextScanForStructuresTime;

        private const float scanForStructuresInterval = 30f;
        private const float scanForStructuresIntervalRnd = 10f;

        private PathInterpolator pathInterpolator;

        public RandomWanderModule(float updateInterval, bool keepPositionAroundSpawn) : base(updateInterval)
        {
            this.keepPositionAroundSpawn = keepPositionAroundSpawn;

            nextRecalculatePathToPlayer = Time.time + UnityEngine.Random.Range(0, firstRecalculatePathToPlayerInterval);

            nextScanForStructuresTime = Time.time + scanForStructuresInterval + Random.Range(-scanForStructuresIntervalRnd, scanForStructuresIntervalRnd);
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

            if (character.attackTarget == null)
            {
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

            if (character is Zombie zombie)
            {
                if (zombie.slowlyWanderToAnyBuildings && zombie.slowlyWanderToAnyStructureRadius > 0)
                {
                    if (Time.time > nextScanForStructuresTime)
                    {
                        nextScanForStructuresTime = Time.time + scanForStructuresInterval + Random.Range(-scanForStructuresIntervalRnd, scanForStructuresIntervalRnd);
                        var structure = GetNearbyPlayerBuilding(character, zombie.slowlyWanderToAnyStructureRadius);
                        
                        //ShapesDrawer.Draw(() => Shapes.Draw.Ring(zombie.GetPosition(), quaternion.identity, zombie.slowlyWanderToAnyStructureRadius), 2f, zombie.gameObject, false, Guid.NewGuid().ToString());

                        if (structure != null)
                        {
                            character.randomWanderTarget = structure.GetPosition();
                        }
                    }
                }
                
                if ((zombie.slowlyWanderCloserToPlayer || character.randomWanderTarget.HasValue))
                {
                    var fromPosition = character.GetPosition();
                    var playerDestination = character.randomWanderTarget ?? Utils.GetAttackPlayerDestination(fromPosition, zombie.prefabId, zombie.zombieClass);

                    if (hadRandomWanderTarget != character.randomWanderTarget.HasValue)
                    {
                        nextRecalculatePathToPlayer = 0;
                    }

                    hadRandomWanderTarget = character.randomWanderTarget.HasValue;

                    var dist = Utils.Dist2(fromPosition, playerDestination);

                    if (dist > 1)
                    {
                        if (zombie.randomAggressivity != null && Gamestatus.Instance.environmentState != EnvironmentState.Day)
                        {
                            if (zombie.randomAggressivity.chancePerSecondToAttackInsteadOfCrawl > 0)
                            {
                                var chance = (int) (zombie.randomAggressivity.chancePerSecondToAttackInsteadOfCrawl *
                                                    Gamesystem.Instance.scenarioSettings
                                                        .chanceReducePerDistanceToAttackRightAway.Evaluate(dist));
                                
                                if (Utils.ChanceCheck(chance, 1000))
                                {
                                    character.SetWandering(false);
                                    zombie.SetMoveTarget(() => playerDestination, pathType: MovementPathType.ScriptedAiPath);
                                    return true;
                                }
                            }
                        }
                        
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
                }
            }

            Func<Vector3> pathTarget = () =>
            {
                if (basePosition == null)
                {
                    return character.GetPosition();
                }

                return basePosition.Value;
            };

            character.SetMoveTarget(pathTarget);

            return true;
        }

        private static Collider2D[] nearbyPlayerStructureBuffer = new Collider2D[4096];
        private Structure GetNearbyPlayerBuilding(Character source, float radius)
        {
            var fromPosition = source.GetPosition();
            var count = Utils.GetObjectsAtPosition(fromPosition, nearbyPlayerStructureBuffer, radius, 1 << Utils.BUILDINGS_LAYER);

            float lowestDist = float.MaxValue;
            Structure retValue = null;
            
            for (int i = 0; i < count; i++)
            {
                var coll = nearbyPlayerStructureBuffer[i];
                if (coll != null && coll.GetEntity() is Structure structure && structure.isAlive && !source.IsFriendly(structure))
                {
                    var dist = Utils.Dist2(fromPosition, structure.GetPosition());
                    if (dist < lowestDist)
                    {
                        retValue = structure;
                        lowestDist = dist;
                    }
                }
            }

            return retValue;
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
