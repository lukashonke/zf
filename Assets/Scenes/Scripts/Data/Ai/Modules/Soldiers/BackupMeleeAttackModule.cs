using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if enemy gets too close, melee attack him
    /// </summary>
    public class BackupMeleeAttackModule : AiModule
    {
        public float meleeAttackInterval;

        public BackupMeleeAttackModule(float updateInterval, float attackInterval) : base(updateInterval)
        {
            this.meleeAttackInterval = attackInterval;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;

            if (character.attackingDisabled) return;

            if (player.isCurrentlyMeleeAttacking || player.status == SoldierStatus.Panic)
            {
                if (player.status == SoldierStatus.Panic)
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
                    if (player.nextMeleeAttack < Time.time)
                    {
                        player.nextMeleeAttack = Time.time + meleeAttackInterval;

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
