using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SpearmanCombat : CharacterCombat
    {
        private float meleeAttackStart;
        private float meleeAttackEnd;

        private HashSet<Entity> meleeHitEntities;

        public SpearmanCombat(Soldier soldier) : base(soldier)
        {

        }

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            character.StartCoroutine(SpearAttackCoroutine());
        }

        private IEnumerator SpearAttackCoroutine()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            meleeAttackStart = 0;
            meleeAttackEnd = soldier.meleeAttackDuration;
            meleeHitEntities = new HashSet<Entity>();

            var origPosition = new Vector3(weapon.transform.localPosition.x, weapon.transform.localPosition.y, weapon.transform.localPosition.z);

            while (meleeAttackStart < meleeAttackEnd)
            {
                var weaponHeading = Utils.GetLocalHeading(weapon.transform);

                var value = soldier.meleeAnimationCurve.Evaluate(meleeAttackStart) - 1;

                meleeAttackStart += Time.deltaTime;

                weapon.transform.localPosition = origPosition + (weaponHeading * value);

                yield return null;
            }

            weapon.transform.localPosition = origPosition;
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            var soldier = (Soldier) character;

            if (soldier.isCurrentlyMeleeAttacking)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Spear")
                {
                    var entity = collision.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(soldier) && !meleeHitEntities.Contains(entity))
                    {
                        meleeHitEntities.Add(entity);

                        int damage = soldier.meleeDamage + Random.Range(-soldier.meleeDamageRandomAdd, soldier.meleeDamageRandomAdd);
                        soldier.CalculateCritical(null, ref damage, AttackType.Melee, entity);

                        entity.ReceiveDamage(damage, soldier);

                        soldier.OnAttack(entity, damage);
                    }
                }
            }
        }

        public override bool HasMeleeAttack()
        {
            return true;
        }
    }
}
