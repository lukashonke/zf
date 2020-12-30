using System;
using System.Security.AccessControl;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Pathfinding;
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

        public RandomWanderModule(float updateInterval, bool keepPositionAroundSpawn, float maxWanderDistance) : base(updateInterval)
        {
            this.keepPositionAroundSpawn = keepPositionAroundSpawn;
            this.maxWanderDistance = maxWanderDistance;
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
