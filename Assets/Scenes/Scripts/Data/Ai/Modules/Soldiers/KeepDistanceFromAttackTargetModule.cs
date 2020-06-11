using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    [Obsolete]
    public class KeepDistanceFromAttackTargetModule : AiModule
    {
        public float fleedDistance = 4;
        public float lookAheadDistance = 5;

        public KeepDistanceFromAttackTargetModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (character.attackTarget != null)
            {
                if (Utils.DistSqr(character.GetPosition(), character.attackTarget.GetPosition()) > fleedDistance)
                {
                    return;
                }

                character.SetMoveTarget(() => Target(character, character.attackTarget));
            }
        }

        private Vector3 Target(Character character, Entity toEvade)
        {
            return character.GetPosition() + (character.GetPosition() - toEvade.GetPosition()).normalized * lookAheadDistance;
        }
    }
}
