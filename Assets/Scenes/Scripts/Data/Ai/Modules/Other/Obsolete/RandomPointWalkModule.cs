using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    [Obsolete("replaced with RandomWanderModule")]
    public class RandomPointWalkModule : AiModule
    {
        [Tooltip("Minimum distance ahead of the current position to look ahead for a destination")]
        public float minWanderDistance = 1;
        [Tooltip("Maximum distance ahead of the current position to look ahead for a destination")]
        public float maxWanderDistance = 4;
        [Tooltip("The amount that the agent rotates direction")]
        public float wanderRate = 2;
        [Tooltip("The minimum length of time that the agent should pause at each destination")]
        public float minPauseDuration = 5;
        [Tooltip("The maximum length of time that the agent should pause at each destination (zero to disable)")]
        public float maxPauseDuration = 10;
        [Tooltip("The maximum number of retries per tick (set higher if using a slow tick time)")]
        public int targetRetries = 1;

        private float pauseTime;
        private float destinationReachTime;

        private Vector3? target;

        public RandomPointWalkModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget == null)
            {
                if (target != null) 
                {
                    if (HasArrived(character, target.Value))
                    {
                        // The agent should pause at the destination only if the max pause duration is greater than 0
                        if (maxPauseDuration > 0) 
                        {
                            if (destinationReachTime == -1) {
                                destinationReachTime = Time.time;
                                pauseTime = Random.Range(minPauseDuration, maxPauseDuration);
                            }

                            if (destinationReachTime + pauseTime <= Time.time) 
                            {
                                // Only reset the time if a destination has been set.
                                if (TrySetTarget(character)) 
                                {
                                    destinationReachTime = -1;
                                }
                            }
                        } 
                        else 
                        {
                            TrySetTarget(character);
                        }
                    }
                }
                else
                {
                    TrySetTarget(character);
                }
            }
            else
            {
                target = null;
            }
        }

        private bool HasArrived(Character character, Vector3 target)
        {
            target.z = 0;

            return Utils.Dist2(character.GetPosition(), target) < 1;
        }

        private bool TrySetTarget(Character character)
        {
            var direction = character.transform.forward;
            var validDestination = false;
            var attempts = targetRetries;
            var destination = character.GetPosition();
            while (!validDestination && attempts > 0) 
            {
                direction = direction + Random.insideUnitSphere * wanderRate;
                destination = character.GetPosition() + direction.normalized * Random.Range(minWanderDistance, maxWanderDistance);
                validDestination = SamplePosition(destination);
                attempts--;
            }
            if (validDestination)
            {
                target = destination;
                character.SetMoveTarget(() => destination);
            }
            return validDestination;
        }

        protected bool SamplePosition(Vector3 position)
        {
            return AstarPath.active.GetNearest(position).node.Walkable;
        }
    }
}
