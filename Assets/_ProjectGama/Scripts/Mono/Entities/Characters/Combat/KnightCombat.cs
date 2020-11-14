using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    public class KnightCombat : CharacterCombat
    {
        private float meleeAttackStart;
        private float meleeAttackEnd;

        private HashSet<Entity> meleeHitEntities;

        public KnightCombat(Character character) : base(character)
        {
        }

        public override void Start()
        {
            base.Start();

            character.StartCoroutine(RandomSwordMovement());
        }



        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            character.StartCoroutine(SwordAttackCoroutine());
        }

        private IEnumerator RandomSwordMovement()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            var weaponRotation = soldier.weapon.transform.localRotation;

            var minRotation = Quaternion.Euler(new Vector3(0, 0, -5)) * weaponRotation;
            var maxRotation = Quaternion.Euler(new Vector3(0, 0, 5)) * weaponRotation;

            float status = .5f;
            bool adding = true;
            const float speedShake = 2;

            while (character.isAlive && !character.isCurrentlyMeleeAttacking)
            {
                if (soldier.rb.angularVelocity < 0.001f)
                {
                    if (adding)
                    {
                        status += Time.deltaTime * speedShake;
                        if (status >= 1) adding = false;
                    }
                    else
                    {
                        status -= Time.deltaTime * speedShake;
                        if (status <= 0) adding = true;
                    }

                    weapon.transform.localRotation = Quaternion.Lerp(minRotation, maxRotation, status);
                }
                

                yield return null;
            }
        }

        private IEnumerator SwordAttackCoroutine()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            meleeAttackStart = 0;
            meleeAttackEnd = soldier.meleeAttackDuration;
            meleeHitEntities = new HashSet<Entity>();

            soldier.stopAutoRotation = true;
            const float speed = 2;

            var origRotation = soldier.transform.rotation;
            var origWeaponRotation = weapon.transform.localRotation;

            soldier.rb.AddTorque(-4);

            yield return new WaitForSeconds(0.2f);

            var origPosition = new Vector3(weapon.transform.localPosition.x, weapon.transform.localPosition.y,
                weapon.transform.localPosition.z);
            while (meleeAttackStart < meleeAttackEnd)
            {
                soldier.rb.AddTorque(2);

                meleeAttackStart += Time.deltaTime;

                yield return null;
            }

            soldier.stopAutoRotation = false;

            weapon.transform.localPosition = origPosition;
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            var soldier = (Soldier) character;

            if (soldier.isCurrentlyMeleeAttacking)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Sword")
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

        public override bool HasMeleeAttackAnimation()
        {
            return false;
        }
    }
}
