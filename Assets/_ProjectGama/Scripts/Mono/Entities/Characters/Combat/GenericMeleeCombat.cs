using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    /// <summary>
    /// combat which doesnt use physical weapons, but automatically deals damage after character melee animation finishes
    /// </summary>
    public class GenericMeleeCombat : CharacterCombat
    {
        private GameObject meleeAttackTarget;

        public GenericMeleeCombat(Character character) : base(character)
        {
        }

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            meleeAttackTarget = target;
        }

        public override void MeleeAttackAnimationHit()
        {
            base.MeleeAttackAnimationHit();

            if (character.isCurrentlyMeleeAttacking && meleeAttackTarget != null && character.isAlive)
            {
                var targetEntity = meleeAttackTarget.GetEntity();
                if (targetEntity != null)
                {
                    var dist = Utils.Dist1(character.GetPosition(), targetEntity.GetBoundsPosition(character.GetPosition()));

                    int damage = character.meleeDamage + Random.Range(-character.meleeDamageRandomAdd, character.meleeDamageRandomAdd);

                    if (dist <= character.meleeDistance)
                    {
                        character.CalculateCritical(null, ref damage, AttackType.Melee, targetEntity);

                        targetEntity.ReceiveDamage(damage, character);

                        if (character is Worker worker && worker.harvestTarget == targetEntity)
                        {
                            if (targetEntity is Tree tree)
                            {
                                character.EmitSound(tree.harvestSoundEmited);
                            }
                        }
                    }

                    character.OnAttack(targetEntity, damage);
                }
            }
        }

        public override bool HasMeleeAttack()
        {
            return true;
        }
    }
}
