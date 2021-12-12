using System.Collections;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Common.Aiming;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using DarkTonic.MasterAudio;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Skills
{
    [CreateAssetMenu(fileName = "NEW SKILL", menuName = "Gama/Skills/" + nameof(ProjectileSkill))]
    public class ProjectileSkill : Skill
    {
        public BaseAmmoEffect ammoEffect;

        public PlayerAiming aiming;

        public int noiseEmited;

        [SoundGroup]
        public string shotSound;
        
        public bool rotateTowardsTarget = true;
        
        public int projectilesShot = 1;
        public float fireSpreadDegrees = 1;
        
        public ParticleSystem shootingEffect;

        public AttackType attackType;

        public int projectileDamage;
        
        public int projectileCriticalRate = 0;
        public int projectilePierceChance = 0;
        public int projectilePierceMaxCount = 1;
        public int projectilePierceChanceDecreaseWhenPenetrated = 0;
        
        public int? projectileVelocity = null;
        public int projectileVelocityAdd = 0;
        
        public int? projectileForceApply = null;
        
        public override TriggerResult Trigger(EntitySkill entitySkillData, Entity entity, TriggerType triggerType, SkillTriggerData skillTriggerData)
        {
            if (entity is Character character)
            {
                if (triggerType == TriggerType.ClickOnSkill)
                {
                    entity.StartAiming(aiming, (result) =>
                    {
                        if (result == AimingCallbackType.Confirm)
                        {
                            entity.StartCoroutine(FireCoroutine(character, character.aimingState.position, entitySkillData));
                        }
                    });
                
                    return TriggerResult.StartedAiming;
                }
            }

            return TriggerResult.None;
        }

        private IEnumerator FireCoroutine(Character character, Vector3 target, EntitySkill entitySkillData)
        {
            character.SetIsCastingSkill(true, this, castDuration);

            if (rotateTowardsTarget)
            {
                character.SetRotationTarget(target);
            }

            yield return new WaitForSeconds(castDuration);

            if (rotateTowardsTarget)
            {
                character.SetRotationTarget(null);
            }
            
            Fire(character, target);
            entitySkillData.SetTriggerResult(TriggerResult.Trigered);
            
            character.SetIsCastingSkill(false);
            //character.Message("skill triggered");
        }
        
        public virtual void Fire(Entity entity, Vector3 target)
        {
            var angle = -((fireSpreadDegrees * projectilesShot) / 2f - (fireSpreadDegrees / 2f));
            
            var muzzle = entity is Soldier soldier ? soldier.muzzle.transform.position : entity.GetPosition();

            for (int i = 0; i < projectilesShot; i++)
            {
                FireOneProjectile(entity, target, angle, muzzle);

                angle += fireSpreadDegrees;
            }

            entity.PlaySound(shotSound);

            if(shootingEffect != null)
            {
                shootingEffect.transform.position = muzzle;
                shootingEffect.Play();
            }

            if (noiseEmited > 0)
            {
                entity.EmitSound(noiseEmited, 20f);
            }
        }
        
        private void FireOneProjectile(Entity entity, Vector3 target, float angle, Vector3 pos)
        {
            var projectilePrefab = ammoEffect.projectilePrefab;
            var projectileInstance = PoolManager.Pools[Pools.Projectiles].Spawn(projectilePrefab, pos, entity.transform.rotation, null).gameObject;
            //var rb = projectileInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = projectileInstance.GetComponent<Collider2D>();
            var projectile = projectileInstance.GetComponent<Projectile>();

            projectile.Initialize();
            projectile.team = entity.team;
            projectile.owner = entity;
            projectile.attackType = attackType;
            projectile.damage = projectileDamage;
            projectile.critRate = projectileCriticalRate;
            projectile.pierceChance = this.projectilePierceChance;
            projectile.pierceMaxCount = this.projectilePierceMaxCount;
            projectile.pierceChanceDecreaseWhenPenetrated = this.projectilePierceChanceDecreaseWhenPenetrated;
            projectile.projectileAmmoEffect = ammoEffect;

            if (projectileForceApply.HasValue)
            {
                projectile.forceApply = projectileForceApply.Value;
            }

            ammoEffect.ApplyProjectileProperties(projectile);

            projectile.ResetIgnoredColliders();
            
            projectile.IgnoreCollider(entity.triggerCollider);
            /*if (entity.parentEntity != null)
            {
                projectile.IgnoreCollider(entity.parentEntity.GetComponent<Collider2D>());

                if (entity.parentEntity.GetEntity() is Wall wall)
                {
                    foreach (Wall neighbourWall in wall.neighbourWalls)
                    {
                        if (IsNextToTrap(neighbourWall))
                        {
                            projectile.IgnoreCollider(neighbourWall.physicsCollider);
                        }
                    }
                }
            }*/

            Vector3 direction;
            var projectileRotation = Quaternion.Euler(new Vector3(0, 0, angle));

            if (target == Vector3.zero)
            {
                direction = entity.GetForwardVector(angle);
            }
            else
            {
                Quaternion newRotation = Quaternion.LookRotation(pos - target, Vector3.forward);
                newRotation.x = 0;
                newRotation.y = 0;
                projectile.transform.rotation = newRotation;
                direction = (projectileRotation * (target - pos).normalized);
            }

            projectile.transform.rotation *= projectileRotation;

            var projectileSpeed = ((projectileVelocity ?? projectile.speed) + (projectileVelocityAdd));
            var projectileDirection = direction * projectileSpeed;
            if (projectile.usePhysics)
            {
                projectile.ShootPhysics(projectileDirection);
            }
            else
            {
                projectile.ShootInterpolate(projectileSpeed, direction);
            }
        }
        
        public override bool CanTrigger(EntitySkill entitySkill, Entity entity, SkillTriggerData skillTriggerData)
        {
            return CanCastActiveSkill(entity);
        }

        public override EntitySkill CreateEntitySkill(Entity owner)
        {
            return new ProjectileSkillData();
        }
    }
    
    public class ProjectileSkillData : EntitySkill
    {
        
    }
}