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
using Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers.Knight;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using PathologicalGames;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    public class KnightCombat : CharacterCombat
    {
        private float meleeAttackTime;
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

        public override void BeginMeleeAttack(GameObject target)
        {
            base.BeginMeleeAttack(target);

            character.StartCoroutine(SwordAttackCoroutine());
        }
        
        public override bool IsWithinAttackRange(float attackTargetDistance, bool useDist2=false)
        {
            if (useDist2)
            {
                return attackTargetDistance <= character.meleeDistance * character.meleeDistance;
            }
            
            return attackTargetDistance <= character.meleeDistance;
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

        public bool hasFullSwing = true;
        public const float swingContraDuration = 0.1f;
        public const float swingStopDuration = 0.05f;

        public int firstTorque = -10;
        public float continousTorque = 2;

        public int maxHitsPerSwing = 4;
        private int currentHitsPerSwing;

        private bool isHitting;

        private int rotationDirection = -1; // -1 = clock-wise

        private IEnumerator SwordAttackCoroutine()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            AnimationCurve animationCurve;
            if (hasFullSwing)
            {
                animationCurve = Gamesystem.Instance.combatAnimationSettings.knightMeleeAnimationFullSwing;
            }
            else
            {
                animationCurve = Gamesystem.Instance.combatAnimationSettings.knightMeleeAnimationHalfSwing;
            }

            soldier.SetIsCurrentlyMeleeAttacking();
            isHitting = false;

            currentHitsPerSwing = 0;

            meleeAttackTime = 0;
            meleeAttackEnd = soldier.meleeAttackDuration;
            meleeHitEntities = new HashSet<Entity>();

            soldier.stopAutoRotation = true;
            const float speed = 2;

            var origRotation = soldier.transform.rotation;
            var origWeaponRotation = weapon.transform.localRotation;

            soldier.ApplyTorque(firstTorque * rotationDirection);

            yield return new WaitForSeconds(swingContraDuration);

            soldier.StopTorque();

            yield return new WaitForSeconds(swingStopDuration);

            isHitting = true;
            
            character.SetMovementStoppedDueToMeleeAttack(Time.time + Gamesystem.Instance.combatAnimationSettings.knightMeleeStartBlockMovementTime);

            character.PlaySound(character.meleeStartSoundEffect);

            var origPosition = new Vector3(weapon.transform.localPosition.x, weapon.transform.localPosition.y,
                weapon.transform.localPosition.z);
            while (meleeAttackTime < meleeAttackEnd)
            {
                soldier.ApplyTorque(animationCurve.Evaluate(meleeAttackTime) * rotationDirection);

                meleeAttackTime += Time.fixedDeltaTime * soldier.meleeAttackSpeedMul;

                yield return new WaitForFixedUpdate();
            }

            soldier.stopAutoRotation = false;

            isHitting = false;

            weapon.transform.localPosition = origPosition;

            soldier.ResetMeleeAttack();
        }

        public override void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            var soldier = (Soldier) character;

            if (isHitting && soldier.isCurrentlyMeleeAttacking && currentHitsPerSwing < maxHitsPerSwing)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Sword")
                {
                    var entity = collision.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(soldier) && !meleeHitEntities.Contains(entity))
                    {
                        if (!Utils.CalculateAttackMiss(entity, character, character.attackType))
                        {
                            currentHitsPerSwing++;
                            meleeHitEntities.Add(entity);

                            int damage = soldier.GetMeleeDamage();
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

        public override bool HasMeleeAttack()
        {
            return true;
        }

        public override bool HasMeleeAttackAnimation()
        {
            return false;
        }

        public override bool CombatHandlesMeleeAttackState()
        {
            return true;
        }
    }
}
