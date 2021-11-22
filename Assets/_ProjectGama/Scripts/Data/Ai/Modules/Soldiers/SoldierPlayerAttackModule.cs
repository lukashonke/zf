using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if attack target exists, set him the main 'autoshoot' target.
    /// Autoshooting is handled in Entity's Update() method, that's neccessary to handle high rate of fire (AI Modules do not run Update() method fast enought)
    /// </summary>
    public class SoldierPlayerAttackModule : AiModule
    {
        public SoldierPlayerAttackModule(float updateInterval) : base(updateInterval)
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

            bool canMoveToAttackTarget = soldier.HasFixedAttackTargetByPlayer() ||
                                         soldier.soldierGuardingFocus == SoldierFocus.None;

            if (canMoveToAttackTarget && soldier.attackTarget != null)
            {
                var dist2 = Utils.Dist2(soldier.GetPosition(), soldier.attackTarget.GetBoundsPosition(soldier.GetPosition()));

                if (!soldier.HasFixedAttackTargetByPlayer()) // attack target not fixed by player so it was automatic, check distance
                {
                    if (dist2 > soldier.maxDistanceToAutoAttackEnemy * soldier.maxDistanceToAutoAttackEnemy)
                    {
                        return;
                    }
                }
                
                if (soldier.combat.IsWithinAttackRange(dist2, true))
                {
                    if (soldier.GetCurrentPathType() == MovementPathType.AutoMoveCloser)
                    {
                        soldier.StopMovement();
                    }
                    
                    // no need to move closer, attack target is already within attack distance
                    return;
                }
                
                var minDist = soldier.GetMinDistanceToMoveCloserToAttack() * soldier.GetMinDistanceToMoveCloserToAttack(); 

                if (dist2 < minDist)
                {
                    if (soldier.GetCurrentPathType() == MovementPathType.AutoMoveCloser)
                    {
                        soldier.StopMovement();
                    }
                }
                else
                {
                    Debug.DrawLine(soldier.GetPosition(), soldier.attackTarget.GetPosition(), Color.yellow, 0.1f);
                    
                    soldier.SetMoveTarget(() => soldier.attackTarget != null
                        ? soldier.attackTarget.GetPosition()
                        : soldier.GetPosition(), pathType: MovementPathType.AutoMoveCloser);
                }
            }
        }
    }
}
