using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    public class GuardPositionModule : AiModule
    {
        public float maxDistToReturn = 1f;

        public GuardPositionModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var soldier = (Mono.Entities.Characters.Soldier) character;

            if (soldier.focus == SoldierFocus.Guard && soldier.hasGuardTarget && soldier.attackTarget == null && !soldier.isCurrentlyAttacking)
            {
                if (Utils.Dist(soldier.GetPosition(), soldier.guardTarget) > maxDistToReturn)
                {
                    Func<Vector3> pos = () => soldier.guardTarget;

                    character.SetMoveTarget(pos, false, Random.Range(0, 1f));
                }
            }
        }
    }
}
