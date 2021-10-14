using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;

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

            if (soldier.HasFixedAttackTargetByPlayer() && soldier.attackTarget != null)
            {
                var dist2 = Utils.Dist2(soldier.GetPosition(), soldier.attackTarget.GetPosition());
                var minDist = soldier.GetMinDistanceToAttack() * soldier.GetMinDistanceToAttack(); 

                if (dist2 < minDist)
                {
                    if (soldier.GetCurrentPathType() == MovementPathType.AutoMoveCloser)
                    {
                        soldier.StopMovement();
                    }
                }
                else
                {
                    soldier.SetMoveTarget(() => soldier.attackTarget != null
                        ? soldier.attackTarget.GetPosition()
                        : soldier.GetPosition(), pathType: MovementPathType.AutoMoveCloser);
                }
            }
        }
    }
}
