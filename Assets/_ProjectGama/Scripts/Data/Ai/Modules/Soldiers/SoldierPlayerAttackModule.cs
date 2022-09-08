using _ProjectGama.Scripts.Mono.Entities.Characters;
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
            var player = (Player) character;

            bool canMoveToAttackTarget = player.HasFixedAttackTargetByPlayer() ||
                                         (player is Soldier s && s.soldierGuardingFocus == SoldierFocus.None);

            if (canMoveToAttackTarget && player.attackTarget != null)
            {
                var dist2 = Utils.Dist2(player.GetPosition(), player.attackTarget.GetBoundsPosition(player.GetPosition()));

                if (!player.HasFixedAttackTargetByPlayer()) // attack target not fixed by player so it was automatic, check distance
                {
                    if (dist2 > player.maxDistanceToAutoAttackEnemy * player.maxDistanceToAutoAttackEnemy)
                    {
                        return;
                    }
                }
                
                if (player.combat.IsWithinAttackRange(dist2, true))
                {
                    if (player.GetCurrentPathType() == MovementPathType.AutoMoveCloser)
                    {
                        player.StopMovement();
                    }
                    
                    // no need to move closer, attack target is already within attack distance
                    return;
                }
                
                var minDist = player.GetMinDistanceToMoveCloserToAttack() * player.GetMinDistanceToMoveCloserToAttack(); 

                if (dist2 < minDist)
                {
                    if (player.GetCurrentPathType() == MovementPathType.AutoMoveCloser)
                    {
                        player.StopMovement();
                    }
                }
                else
                {
                    Debug.DrawLine(player.GetPosition(), player.attackTarget.GetPosition(), Color.yellow, 0.1f);
                    
                    player.SetMoveTarget(() => player.attackTarget != null
                        ? player.attackTarget.GetPosition()
                        : player.GetPosition(), pathType: MovementPathType.AutoMoveCloser);
                }
            }
        }
    }
}
