using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// Guard a certain position if such position is specified
    /// </summary>
    public class GuardPositionModule : AiModule
    {
        /// <summary>
        /// if distance between soldier and his guard target is bigger than this, soldier will return to the guard position
        /// </summary>
        public float maxDistToReturn = 1f;

        public GuardPositionModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState();
        }

        public override void OnUpdate(Character character)
        {
            var soldier = (Soldier) character;
            
            if (soldier.soldierGuardingFocus == SoldierFocus.GuardSpecificPosition && soldier.hasGuardTarget && soldier.attackTarget == null && !soldier.isCurrentlyMeleeAttacking && !soldier.HasCombatActivity())
            {
                if (Utils.Dist2(soldier.GetPosition(), soldier.guardTarget) > maxDistToReturn)
                {
                    Func<Vector3> pos = () => soldier.guardTarget;

                    character.SetMoveTarget(pos, false, Random.Range(0, 1f));
                }
            }
        }
    }
}
