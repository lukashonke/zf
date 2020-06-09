using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Zombie
{
    public class MeleeAttackModule : AiModule
    {
        public float meleeAttackInterval;
        private float nextMeleeAttack = 0f;

        public MeleeAttackModule(ref float updateInterval, ref float attackInterval) : base(ref updateInterval)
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
            if (character.isCurrentlyAttacking)
            {
                return;
            }

            if (character.attackTarget != null && character.attackTarget.isAlive)
            {
                var dist = Utils.DistSqr(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                if (dist <= character.meleeDistance)
                {
                    if (nextMeleeAttack < Time.time)
                    {
                        nextMeleeAttack = Time.time + meleeAttackInterval;

                        character.SetMeleeAttacking(true);

                        //character.SetMovementAutorotation(false);
                        //character.SetRotationTarget(characterAi.AttackTarget.GetPosition());

                        character.BeginMeleeAttack(character.attackTarget.gameObject);
                    }
                }
                else
                {
                    character.SetMeleeAttacking(false);
                }
            }
            else
            {
                character.SetMeleeAttacking(false);
            }
        }
    }
}
