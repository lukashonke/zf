using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if enemy gets too close, melee attack him.
    /// Backup melee attack = melee attack which is not a primary attack of the entity (eg shooting soldier who also has a backup melee weapon)
    /// </summary>
    public class BackupMeleeAttackModule : AiModule
    {
        /// <summary>
        /// how often can backup melee attack be activated
        /// </summary>
        public float meleeAttackInterval;

        public BackupMeleeAttackModule(float updateInterval, float attackInterval) : base(updateInterval)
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
                if (player.mentalStatus == SoldierMentalStatus.Panic)
                {
                    Debug.Log("panicking cant melee");
                }

                return;
            }

            if (player.attackTarget != null)
            {
                var dist = Utils.Dist1(player.attackTarget.GetBoundsPosition(player.GetPosition()), player.GetPosition());

                if (dist <= player.meleeDistance)
                {
                    if (player.nextMeleeAttackTime < Time.time)
                    {
                        player.nextMeleeAttackTime = Time.time + meleeAttackInterval;

                        if (player.meleeBar != null)
                        {
                            player.meleeBarShown = true;
                        }

                        player.SetMeleeAttacking(true);

                        //character.SetMovementAutorotation(false);
                        //character.SetRotationTarget(characterAi.AttackTarget.GetPosition());

                        player.BeginMeleeAttack(player.attackTarget.gameObject);
                    }
                }
                else
                {
                    player.SetMeleeAttacking(false);
                }
            }
            else
            {
                player.SetMeleeAttacking(false);
            }
        }
    }
}
