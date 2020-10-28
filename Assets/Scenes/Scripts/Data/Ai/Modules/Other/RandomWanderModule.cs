using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// Walk around if nothing better to do. Computes random path using A*
    /// </summary>
    public class RandomWanderModule : AiModule
    {
        [Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
        public float minWanderDistance = 1;
        [Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
        public float maxWanderDistance = 4;
        [Tooltip("The amount that the agent rotates direction")]
        public float wanderRate = 2;
        [Tooltip("The minimum length of time that the agent should pause at each destination")]
        public float minPauseDuration = 0;
        [Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
        public float maxPauseDuration = 0;
        [Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
        public int targetRetries = 1;

        private float pauseTime;
        private float destinationReachTime;

        private float nextWanderTime = 0;

        private Vector3? wanderTarget;

        public RandomWanderModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            if (character.wandering)
            {
                character.SetWandering(false);
            }
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null || (character is Mono.Entities.Characters.Zombie zombie && zombie.isRandomRageMoving))
            {
                character.SetWandering(false);
            }
            else if (!character.wandering)
            {
                if (nextWanderTime < Time.time && character.attackTarget == null && !character.HasMoveTarget())
                {
                    nextWanderTime = Time.time + Random.Range(minPauseDuration, maxPauseDuration);

                    TrySetRandomWanderTarget(character);
                }
            }
        }

        private bool TrySetRandomWanderTarget(Character character)
        {
            Func<Path> pathFunc = () =>
            {
                var range = Random.Range(1000, 4000);
                RandomPath rp = RandomPath.Construct(character.GetPosition(), range);
                
                if(character is Mono.Entities.Characters.Zombie zombie && zombie.GetRandomPathAim().HasValue)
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
