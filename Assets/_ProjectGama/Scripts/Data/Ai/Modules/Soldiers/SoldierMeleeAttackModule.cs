using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if enemy gets too close, melee attack him.
    /// </summary>
    public class SoldierMeleeAttackModule : AiModule
    {
        public SoldierMeleeAttackModule(float updateInterval) : base(updateInterval)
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

            if (character.attackingDisabled) return;

            if (player.isCurrentlyMeleeAttacking || player.mentalStatus == SoldierMentalStatus.Panic)
            {
                return;
            }

            if (player.attackTarget != null)
            {
                if (Utils.CanSee(player.GetPosition(), player.attackTarget.GetPosition()))
                {
                    //Debug.Log("CAN see");

                    var dist = Utils.Dist2(player.attackTarget.GetBoundsPosition(player.GetPosition()), player.GetPosition());

                    if (player.combat.IsWithinAttackRange(dist, true) && player.CanBeginMeleeAttack(player.attackTarget.gameObject))
                    {
                        if (player.nextMeleeAttackTime < Time.time)
                        {
                            if (player.meleeBar != null)
                            {
                                player.meleeBarShown = true;
                            }

                            //character.SetMovementAutorotation(false);
                            //character.SetRotationTarget(characterAi.AttackTarget.GetPosition());

                            player.BeginMeleeAttack(player.attackTarget.gameObject);
                        }
                    }
                }
                else
                {
                    Debug.Log("cannot see");
                }
            }
        }
    }
}
