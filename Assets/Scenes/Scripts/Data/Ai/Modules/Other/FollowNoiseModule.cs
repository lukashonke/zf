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
    /// if noise was heard and nothing better to do, follow the noise position
    /// </summary>
    public class FollowNoiseModule : AiModule
    {
        public FollowNoiseModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnDestinationReached(Character character)
        {
            if (character.followingNoise)
            {
                character.SetFollowingNoise(false);
            }
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null)
            {
                character.SetFollowingNoise(false);
            }
            else if (!character.followingNoise && character.lastHeardSound.HasValue)
            {
                character.SetFollowingNoise(true);
                character.SetMoveTarget(() => character.lastHeardSound.Value);
            }
        }
    }
}
