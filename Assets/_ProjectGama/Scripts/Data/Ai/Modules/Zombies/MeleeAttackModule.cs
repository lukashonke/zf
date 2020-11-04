using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if attack target is nearby, melee attack him
    /// </summary>
    public class MeleeAttackModule : AiModule
    {
        /// <summary>
        /// how often can melee triggered by this module attack happen
        /// </summary>
        public float meleeAttackInterval;

        /// <summary>
        /// when can next melee attack happen
        /// </summary>
        private float nextMeleeAttack = 0f;

        public MeleeAttackModule(float updateInterval, float attackInterval) : base(updateInterval)
        {
            this.meleeAttackInterval = attackInterval;
        }

        public override void OnStart(Character character)
        {
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackingDisabled) return;

            if (character.isCurrentlyMeleeAttacking)
            {
                if (nextMeleeAttack < Time.time)
                {
                    character.isCurrentlyMeleeAttacking = false;
                    Debug.LogError($"Melee attack got stuck, had to clean it up.");
                }

                return;
            }

            if (character.attackTarget != null && character.attackTarget.isAlive)
            {
                var dist = Utils.Dist1(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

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
