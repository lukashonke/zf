using System;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombie
{
    public class BackupMeleeAttackModule : AiModule
    {
        public float meleeAttackInterval;
        private float nextMeleeAttack = 0f;

        public BackupMeleeAttackModule(ref float updateInterval, ref float attackInterval) : base(ref updateInterval)
        {
            this.meleeAttackInterval = attackInterval;
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnAttack(Character character, BaseAi characterAi, Entity target, int damage)
        {
            base.OnAttack(character, characterAi, target, damage);

            //character.SetMovementAutorotation(true);
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var player = (Player) character;

            if (player.isCurrentlyAttacking || player.status == SoldierStatus.Panic || player.status == SoldierStatus.FastRetreat)
            {
                return;
            }

            if (player.AttackTarget != null)
            {
                var dist = Utils.DistSqr(player.AttackTarget.GetBoundsPosition(player.GetPosition()), player.GetPosition());

                if (dist <= player.meleeDistance)
                {
                    if (nextMeleeAttack < Time.time)
                    {
                        nextMeleeAttack = Time.time + meleeAttackInterval;

                        player.SetMeleeAttacking(true);

                        //character.SetMovementAutorotation(false);
                        //character.SetRotationTarget(characterAi.AttackTarget.GetPosition());

                        player.BeginMeleeAttack(player.AttackTarget.gameObject);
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
