using System;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if damaged by something unknown, run randomly
    /// </summary>
    public class RageWhenDamagedModule : AiModule
    {
        private float nextRageTime;
        private float nextRageTimeInterval = 2f;

        public RageWhenDamagedModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            nextRageTime = 0;
            character.isRandomRageMoving = false;
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var zombie = (Mono.Entities.Characters.Zombie)character;

            if (zombie.damagedByUnknownTarget && Time.time > nextRageTime)
            {
                nextRageTime = Time.time + nextRageTimeInterval;

                zombie.damagedByUnknownTarget = false;
                zombie.isRandomRageMoving = true;

                TrySetRandomWanderTarget(zombie);
            }
        }

        private bool TrySetRandomWanderTarget(Mono.Entities.Characters.Zombie zombie)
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
            return true;
        }
    }
}
