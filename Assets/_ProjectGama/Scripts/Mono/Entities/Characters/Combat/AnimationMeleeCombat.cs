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
    public class AnimationMeleeCombat : CharacterCombat
    {
        private float meleeAttackTime;
        private float meleeAttackEnd;

        private HashSet<Entity> meleeHitEntities;

        private int maxHits = 1;

        public float maxAngleToAttack = 10f;

        private AnimationClip clip;

        public AnimationMeleeCombat(Soldier soldier) : base(soldier)
        {

        }

        public override void Start()
        {
            base.Start();
        }
        
        public override void InitializeAiModules()
        {
            base.InitializeAiModules();
            
            clip = this.character.animationReferences["melee"];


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

            if (meleeHitEntities == null)
            {
                meleeHitEntities = new HashSet<Entity>();
            }

            character.StartCoroutine(AttackCoroutine());
        }

        public override bool CanBeginMeleeAttack(GameObject target)
        {
            return CanAttack((Soldier) character, target);
        }
        
        public override bool IsWithinAttackRange(float attackTargetDistance, bool useDist2=false)
        {
            if (useDist2)
            {
                return attackTargetDistance <= character.meleeDistance * character.meleeDistance;
            }
            
            return attackTargetDistance <= character.meleeDistance;
        }

        private IEnumerator AttackCoroutine()
        {
            var soldier = (Soldier) character;
            var weapon = soldier.weapon;

            soldier.SetIsCurrentlyMeleeAttacking();
            soldier.stopAutoRotation = true;

            meleeAttackTime = 0;
            meleeAttackEnd = clip.length;
            meleeHitEntities = new HashSet<Entity>();

            //TODO zavest neco jako meleeAttackReuse misto meleeAttackInterval a ten zrusit.

            character.PlaySound(character.meleeStartSoundEffect);

            while (meleeAttackTime < meleeAttackEnd)
            {
                meleeAttackTime += Time.fixedDeltaTime * soldier.meleeAttackSpeedMul;

                yield return new WaitForFixedUpdate();
            }

            soldier.stopAutoRotation = false;

            soldier.ResetMeleeAttack();
        }

        public override void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            var soldier = (Soldier) character;

            if (soldier.isCurrentlyMeleeAttacking)
            {
                if (notifyParentAboutCollisions.gameObject.name == "Weapon")
                {
                    var entity = collision.gameObject.GetEntity();
                    if (entity != null && entity.isAlive && !entity.IsFriendly(soldier) && (!meleeHitEntities?.Contains(entity) ?? true))
                    {
                        if (!Utils.CalculateAttackMiss(entity, soldier, character.attackType))
                        {
                            if (meleeHitEntities.Count < maxHits)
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
                        }
                        else
                        {
                            entity.Message("Miss!");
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
                angleToAttackTarget = Math.Abs(Utils.AngleToTarget(soldier.rb.transform.rotation, soldier.GetPosition(), soldier.attackTarget.GetPosition()));
            }

            var retValue = angleToAttackTarget < this.maxAngleToAttack;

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

    public enum AnimationCombatId
    {
        VanDinci
    }
}
