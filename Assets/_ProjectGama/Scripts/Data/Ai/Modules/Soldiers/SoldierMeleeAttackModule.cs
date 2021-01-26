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
        /// <summary>
        /// how often can backup melee attack be activated
        /// </summary>
        public float meleeAttackInterval;

        public SoldierMeleeAttackModule(float updateInterval, float attackInterval) : base(updateInterval)
        {
            this.meleeAttackInterval = attackInterval;
        }

        public override void OnStart(Character character)
        {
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

                    var dist = Utils.Dist1(player.attackTarget.GetBoundsPosition(player.GetPosition()), player.GetPosition());

                    if (dist <= player.meleeDistance && player.CanBeginMeleeAttack(player.attackTarget.gameObject))
                    {
                        if (player.nextMeleeAttackTime < Time.time)
                        {
                            player.nextMeleeAttackTime = Time.time + meleeAttackInterval;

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
