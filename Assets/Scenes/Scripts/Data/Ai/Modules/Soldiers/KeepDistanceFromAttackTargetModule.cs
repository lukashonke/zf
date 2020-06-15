using System;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    [Obsolete]
    public class KeepDistanceFromAttackTargetModule : AiModule
    {
        public float fleedDistance = 4;
        public float lookAheadDistance = 5;

        public KeepDistanceFromAttackTargetModule(float updateInterval) : base(updateInterval)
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
