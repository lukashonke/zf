using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using PathologicalGames;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SpearmanCombat : CharacterCombat
    {
        private float meleeAttackTime;
        private float meleeAttackEnd;

        private HashSet<Entity> meleeHitEntities;

        private int maxHits = 1;

        public SpearmanCombat(Soldier soldier) : base(soldier)
        {

        }

        public override void Start()
        {
            base.Start();

            character.StartCoroutine(RandomSpearMovement());
        }
        
        public override void InitializeAiModules()
        {
            base.InitializeAiModules();

            var attackClosestModule = new AttackClosestModule(0.1f, true, () => true, true, true);
            combatModules.Add(attackClosestModule);
            character.Ai.Modules.Add(attackClosestModule);

            var meleeAttackModule = new SoldierMeleeAttackModule(.05f);
            combatModules.Add(meleeAttackModule);
            character.Ai.Modules.Add(meleeAttackModule);
        }
        
        public override bool IsWithinAttackRange(float attackTargetDistance, bool useDist2=false)
        {
            if (useDist2)
            {
                return attackTargetDistance <= character.meleeDistance * character.meleeDistance;
            }
            
            return attackTargetDistance <= character.meleeDistance;
        }

        private IEnumerator RandomSpearMovement()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            var weaponRotation = soldier.weapon.transform.localRotation;

            var minRotation = Quaternion.Euler(new Vector3(0, 0, -5)) * weaponRotation;
            var maxRotation = Quaternion.Euler(new Vector3(0, 0, 5)) * weaponRotation;

            float status = .5f;
            bool adding = true;
            const float speedShake = 2;

            while (character.isAlive)
            {
                if (!character.isCurrentlyMeleeAttacking)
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

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            character.StartCoroutine(SpearAttackCoroutine());
        }

        public override bool CanBeginMeleeAttack(GameObject target)
        {
            return CanAttack((Soldier) character, target);
        }

        private IEnumerator SpearAttackCoroutine()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            soldier.SetIsCurrentlyMeleeAttacking();
            soldier.stopAutoRotation = true;

            meleeAttackTime = 0;
            meleeAttackEnd = soldier.meleeAttackDuration;
            var fixedRotationEnd = soldier.meleeAttackFixedRotationDuration;
            meleeHitEntities = new HashSet<Entity>();

            character.PlaySound(character.meleeStartSoundEffect);

            var origPosition = new Vector3(weapon.transform.localPosition.x, weapon.transform.localPosition.y, weapon.transform.localPosition.z);

            while (meleeAttackTime < meleeAttackEnd)
            {
                var weaponHeading = Utils.GetLocalHeading(weapon.transform);

                var value = Gamesystem.Instance.combatAnimationSettings.spearmanAnimation.Evaluate(meleeAttackTime);

                meleeAttackTime += Time.fixedDeltaTime * soldier.meleeAttackSpeedMul;

                weapon.transform.localPosition = origPosition + (weaponHeading * value);

                if (fixedRotationEnd < meleeAttackTime)
                {
                    soldier.stopAutoRotation = false;
                }
                
                yield return new WaitForFixedUpdate();
            }
            
            soldier.stopAutoRotation = false;

            weapon.transform.localPosition = origPosition;

            soldier.ResetMeleeAttack();
        }

        public override void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            var soldier = (Soldier) character;

            if (soldier.isCurrentlyMeleeAttacking)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Spear")
                {
                    var entity = collision.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(soldier) && !meleeHitEntities.Contains(entity))
                    {
                        if (meleeHitEntities.Count < maxHits)
                        {
                            if (!Utils.CalculateAttackMiss(entity, soldier, character.attackType))
                            {
                                meleeHitEntities.Add(entity);

                                int damage = soldier.meleeDamage + Random.Range(-soldier.meleeDamageRandomAdd, soldier.meleeDamageRandomAdd);
                                var isCritical = soldier.CalculateCritical(null, ref damage, character.attackType, entity);

                                Utils.CalculateFinalDamage(ref damage, isCritical, character.attackType, entity, character);

                                entity.ReceiveDamage(damage, soldier, isCritical, collision.ClosestPoint(notifyParentAboutCollisions.gameObject.transform.position), character.attackType);

                                entity.PlaySound(soldier.GetMeleeHitEntitySound(entity, isCritical));

                                soldier.OnAttack(entity, damage);
                                
                                var spawned = PoolManager.Pools[Pools.Effects].Spawn(Gamesystem.References.hitEffect, collision.ClosestPoint(soldier.GetPosition()), Utils.RandomRotation());
                                PoolManager.Pools[Pools.Effects].Despawn(spawned, 1f);
                            }
                            else
                            {
                                entity.Message("Miss!");
                            }
                        }
                    }
                }
            }
        }

        private float angleToAttackTarget;
        private float nextAngleToAttackTargetTime;
        private float angleToAttackTimeInterval = .05f;

        public bool CanAttack(Soldier soldier, GameObject target)
        {
            //if (nextAngleToAttackTargetTime < Time.time && soldier.attackTarget != null)
            {
                nextAngleToAttackTargetTime = Time.time + angleToAttackTimeInterval;
                angleToAttackTarget = Math.Abs(Utils.AngleToTarget(soldier.transform.rotation, soldier.GetPosition(), soldier.attackTarget.GetPosition()));
            }

            //TODO nový panic rezim - bude random strilet
            var retValue = angleToAttackTarget < 6f;

            return retValue;
        }

        public override bool HasMeleeAttack()
        {
            return true;
        }

        public override bool CombatHandlesMeleeAttackState()
        {
            return true;
        }
    }
}
