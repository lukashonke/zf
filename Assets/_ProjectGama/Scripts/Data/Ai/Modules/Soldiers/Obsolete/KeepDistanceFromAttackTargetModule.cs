using System;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers.Obsolete
{
    [Obsolete]
    public class KeepDistanceFromAttackTargetModule : AiModule
    {
        public float fleedDistance = 4;
        public float lookAheadDistance = 5;

        public KeepDistanceFromAttackTargetModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackTarget != null)
            {
                if (Utils.Dist1(character.GetPosition(), character.attackTarget.GetPosition()) > fleedDistance)
                {
                    return;
                }

                character.SetMoveTarget(() => Target(character, character.attackTarget));
            }
        }

        private Vector3 Target(Character character, Entity toEvade)
        {
            if (toEvade != null)
            {
                return character.GetPosition() + (character.GetPosition() - toEvade.GetPosition()).normalized * lookAheadDistance;
            }
            
            return character.GetPosition();
        }
    }
}
