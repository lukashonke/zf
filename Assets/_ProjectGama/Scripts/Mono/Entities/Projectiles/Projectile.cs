using System;
using System.Collections;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using PathologicalGames;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Android;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Projectiles
{
    /// <summary>
    /// Represents a shot projectile
    /// TODO optimize so this does not inherit from Entity - should not be difficult
    /// </summary>
    public class Projectile : Entity
    {
        public Collider2D collider;
        public TrailRenderer trailRenderer;

        public GameObject spawnObjectOnFire;
        public float spawnObjectOnFireLifetime;

        public GameObject spawnObjectOnHit;
        public float spawnedObjectLifetime;

        public bool forceAlwaysSpawnObjectOnHit;

        public GameResource projectileType;

        public BaseAmmoEffect projectileAmmoEffect;

        /// <summary>
        /// owner who shit this projectiel
        /// </summary>
        public Entity owner;

        /// <summary>
        /// original target of this projectile (who was supposed to be hit by it)
        /// </summary>
        public GameObject originalTarget;

        /// <summary>
        /// true if it was determined that this projectile will miss its target
        /// </summary>
        public bool isMiss;

        /// <summary>
        /// upon hit, chance that this projectile will be a critical hit
        /// </summary>
        public int critRate;

        /// <summary>
        /// how many entities received damage from this projectile
        /// TODO is this needed? duplicate with 'piercedCount'? 
        /// </summary>
        public int entitiesDealtDamageTo = 0;

        /// <summary>
        /// speed / velocity of the projectile - how fast it flies when its shooted
        /// </summary>
        public float speed;

        /// <summary>
        /// how far can the projectile fly before it disappears
        /// </summary>
        public float range;

        /// <summary>
        /// how long will the projectile live before it disappears.
        /// If 'range' > 0, this parameter is ignored and lifetime is calculated dynamically.
        /// </summary>
        public float projectileLifetime;

        /// <summary>
        /// base damage dealt by this projectiel
        /// </summary>
        public int damage = 10;

        /// <summary>
        /// random value that is added or subtracted from the damage
        /// </summary>
        public int damageRandomAdd = 0;

        public float forceApply = 50;

        /// <summary>
        /// chance that this projectile will pierce its target and continue (able to hit more than 1 target)
        /// </summary>
        public int pierceChance = 0;

        /// <summary>
        /// number of targets that can be hit by this projectile
        /// </summary>
        public int pierceMaxCount = 1;

        /// <summary>
        /// how much the 'pierceChance' decreases by each already pierced target
        /// </summary>
        public int pierceChanceDecreaseWhenPenetrated = 0;

        /// <summary>
        /// how many enemies were already pierced by this projectile
        /// </summary>
        public int piercedCount = 0;

        public float chanceProjectileCollideWithDeadBodyMul = 1;

        /// <summary>
        /// upon contact, this projectile is destroy
        /// (eg. bullet is destroyed immediatelly, arrow stays there for some time)
        /// </summary>
        public bool destroyOnContact = false;

        public float lifetimeUntilDespawned = 5f;

        public Action<Entity, bool> onHitAction = null;

        /// <summary>
        /// list of entities that are ignored in collision.
        /// TODO optimize
        /// </summary>
        public List<Entity> ignores = null;

        public HashSet<Collider2D> ignoredColliders;

        public bool usePhysics = false;

        private ParticleSystem[] particleSystems;

        private bool despawned = false;

        private bool originalIsMiss;
        private int originalEntitiesDealtDamageTo;
        private int originalCritRate;
        private float originalSpeed;
        private float originalRange;
        private float originalProjectileLifetime;
        private int originalDamage;
        private int originalDamageRandomAdd;
        private int originalPierceChance;
        private int originalPierceMaxCount;
        private int originalPierceChanceDecreaseWhenPenetrated;
        private int originalPiercedCount;
        private bool originalDestroyOnContact;
        private float originalForceApply;
        private float originalChanceProjectileCollideWithDeadBodyMul;
        private int originalLayer;
        private Vector3 originalScale;

        public override void Awake()
        {
            base.Awake();
            
            collider = GetComponent<Collider2D>();

            trailRenderer = GetComponent<TrailRenderer>();

            particleSystems = GetComponentsInChildren<ParticleSystem>();

            ignoredColliders = new HashSet<Collider2D>();

            SavePrefabParameters();

            // schedule this projectile to be destroyed after some time
            //Object.Destroy(this.gameObject, GetProjectileLifetimeFromRange(range));
        }

        private void SavePrefabParameters()
        {
            this.originalIsMiss = isMiss;
            this.originalEntitiesDealtDamageTo = entitiesDealtDamageTo;
            this.originalCritRate = critRate;
            this.originalSpeed = speed;
            this.originalRange = range;
            this.originalProjectileLifetime = projectileLifetime;
            this.originalDamage = damage;
            this.originalDamageRandomAdd = damageRandomAdd;
            this.originalPierceChance = pierceChance;
            this.originalPierceMaxCount = pierceMaxCount;
            this.originalPierceChanceDecreaseWhenPenetrated = pierceChanceDecreaseWhenPenetrated;
            this.originalPiercedCount = piercedCount;
            this.originalDestroyOnContact = destroyOnContact;
            this.originalForceApply = forceApply;
            this.originalChanceProjectileCollideWithDeadBodyMul = chanceProjectileCollideWithDeadBodyMul;
            this.originalLayer = this.gameObject.layer;
            this.originalScale = this.gameObject.transform.localScale;
        }

        public void Initialize()
        {
            if (!enabled) enabled = true;

            RestorePrefabParameters();
        }

        public void IgnoreCollider(Collider2D otherCollider)
        {
            if (!usePhysics) return;
            
            if (otherCollider != null)
            {
                Physics2D.IgnoreCollision(this.collider, otherCollider);
                ignoredColliders.Add(otherCollider);    
            }
        }

        private void RestorePrefabParameters()
        {
            this.isMiss = originalIsMiss;
            this.entitiesDealtDamageTo = originalEntitiesDealtDamageTo;
            this.critRate = originalCritRate;
            this.speed = originalSpeed;
            this.range = originalRange;
            this.projectileLifetime = originalProjectileLifetime;
            this.damage = originalDamage;
            this.damageRandomAdd = originalDamageRandomAdd;
            this.pierceChance = originalPierceChance;
            this.pierceMaxCount = originalPierceMaxCount;
            this.pierceChanceDecreaseWhenPenetrated = originalPierceChanceDecreaseWhenPenetrated;
            this.piercedCount = originalPiercedCount;
            this.destroyOnContact = originalDestroyOnContact;
            this.forceApply = originalForceApply;
            this.chanceProjectileCollideWithDeadBodyMul = originalChanceProjectileCollideWithDeadBodyMul;
            this.gameObject.transform.localScale = originalScale;
            this.gameObject.layer = originalLayer;

            this.owner = null;
            this.attackType = AttackType.Default;
            this.originalTarget = null;
            this.ignores = null;
            this.onHitAction = null;

            this.projectileAmmoEffect = null;
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (owner != null)
            {
                owner.OnKill(target);
            }
        }

        public override void OnSpawned()
        {
            despawned = false;

            AddPhysics();
            
            PoolManager.Pools[Pools.Projectiles].Despawn(this.transform, GetProjectileLifetimeFromRange(range));    
            /*if (usePhysics)
            {
            }*/

            if (spawnObjectOnFire != null)
            {
                var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnFire, this.gameObject.transform.position, this.gameObject.transform.rotation);
                PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnObjectOnFireLifetime);
            }

            if (particleSystems.Length > 0)
            {
                foreach (ParticleSystem ps in particleSystems)
                {
                    ps.Play();
                }
            }
        }

        public override void OnDespawned()
        {
            despawned = true;

            RestorePrefabParameters();
            
            if (particleSystems.Length > 0)
            {
                foreach (ParticleSystem ps in particleSystems)
                {
                    ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
            }
        }

        public void ResetIgnoredColliders()
        {
            if (!usePhysics) return;
            
            foreach (var otherCollider in ignoredColliders)
            {
                if (otherCollider != null)
                {
                    Physics2D.IgnoreCollision(collider, otherCollider, false);
                }
            }
            ignoredColliders.Clear();
        }

        public override void DeleteMe()
        {
            this.transform.parent = null;
            RemovePhysics();

            if (!despawned)
            {
                PoolManager.Pools[Pools.Projectiles].Despawn(this.transform);
            }
        }

        public override void RemovePhysics()
        {
            if (usePhysics)
            {
                rb.linearVelocity = new Vector2();
                rb.bodyType = RigidbodyType2D.Kinematic;
                triggerCollider.enabled = false;
            }
            
            if (trailRenderer != null)
            {
                trailRenderer.enabled = false;
                trailRenderer.Clear();
            }
        }

        public override void AddPhysics()
        {
            if (usePhysics)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                triggerCollider.enabled = true;
            }

            if (trailRenderer != null)
            {
                trailRenderer.enabled = true;
            }
        }

        public InterpolatePositionParams interpolateParams;
        public struct InterpolatePositionParams
        {
            public Vector3 targetPos;
            public Vector3 direction;
            public float speed;
            public Vector3 shotFrom;
            public Entity targetEntity;
        }

        public float projectileWidth = 0.1f;

        public void ShootInterpolate(float speed, Vector3 direction, Entity target = null)
        {
            var position = GetPosition();
            Vector3 projectileTargetPos;
            
            if (target == null)
            {
                var layer = 1 << Utils.ENEMIES_LAYER; // TODO unhardcode to enable monsters to fire too

                var hit = Physics2D.Raycast(position, direction, range, layer);
                if (hit)
                {
                    target = hit.collider.GetEntity();
                }
                else
                {
                    var perpendicular = Utils.GetPerpendicularVector(direction).normalized;
                    
                    var hit2 = Physics2D.Raycast(position + (perpendicular * projectileWidth), direction, range, layer);
                    Debug.DrawRay(position + (perpendicular * projectileWidth), direction, Color.blue, 2f);
                    if (hit2)
                    {
                        target = hit.collider.GetEntity();
                    }
                    else
                    {
                        var hit3 = Physics2D.Raycast(position - (perpendicular * projectileWidth), direction, range, layer);
                        Debug.DrawRay(position - (perpendicular * projectileWidth), direction, Color.blue, 2f);
                        if (hit3)
                        {
                            target = hit.collider.GetEntity();
                        }
                    }
                }
            }

            if (target != null)
            {
                projectileTargetPos = GetPosition() + direction * Utils.Dist1(GetPosition(), target.GetPosition());
            }
            else
            {
                projectileTargetPos = GetPosition() + (direction * range);
            }

            interpolateParams = new InterpolatePositionParams()
            {
                speed = speed,
                shotFrom = position,
                direction = Utils.GetDirectionVector(projectileTargetPos, GetPosition()).normalized,
                targetPos = projectileTargetPos,
                targetEntity = target
            };

            GameobjectHolder.Instance.AddInterpolatedProjectile(this);
        }
        
        public void ShootPhysics(Vector3 velocity, Entity target=null)
        {
            rb.linearVelocity = velocity;
        }

        public enum HitResult
        {
            None,
            DestroyProjectile,
            Miss
        }

        /// <summary>
        /// Hit not triggered by physics, but simulated, with 100% accuracy
        /// </summary>
        /// <returns></returns>
        public bool SimulatedHit()
        {
            var res = SimulatedHitInternal();

            if (res == HitResult.Miss)
            {
                interpolateParams.targetEntity = null;
            }
            
            return res != HitResult.Miss;
        }
        
        private HitResult SimulatedHitInternal()
        {
            var currentTarget = interpolateParams.targetEntity;
            
            if (currentTarget == null) return HitResult.DestroyProjectile;
            
            if (entitiesDealtDamageTo >= pierceMaxCount) return HitResult.DestroyProjectile;
            
            //TODO simulate shooting through corpses? Lower chance of accurracy
            
            if (!currentTarget.isAlive)
            {
                return HitResult.DestroyProjectile;;
            }

            if (currentTarget is Character ch && forceApply > 0)
            {
                var armorTypeMul = Utils.GetAttackToArmorDamageMultiplier(attackType, ch.armorType);
                
                ch.ApplyForce(interpolateParams.direction * forceApply * armorTypeMul);
            }

            entitiesDealtDamageTo ++;

            var ownerCharacter = this.owner as Character;
            bool isCritical = false;

            if (!Utils.CalculateAttackMiss(currentTarget, this, attackType))
            {
                if (ownerCharacter != null)
                {
                    isCritical = ownerCharacter.CalculateCritical(this, ref damage, attackType, currentTarget);
                }

                var finalDamage = damage + Random.Range(-damageRandomAdd, damageRandomAdd);

                // calculate base damage
                Utils.CalculateFinalDamage(ref finalDamage, isCritical, attackType, currentTarget, ownerCharacter);

                // apply AmmoEffect modifier
                projectileAmmoEffect?.CalculateDamage(ref finalDamage, isCritical, attackType, currentTarget, ownerCharacter);

                var collisionPosition = currentTarget.physicsCollider.ClosestPoint(interpolateParams.shotFrom);

                var result = currentTarget.ReceiveDamage(finalDamage, this, isCritical, collisionPosition, attackType);
            
                // run onhit triggers
                onHitAction?.Invoke(currentTarget, isCritical);
                projectileAmmoEffect?.OnProjectileHit(this, currentTarget, isCritical);
                
                if (ownerCharacter != null)
                {
                    ownerCharacter.OnAttack(currentTarget, finalDamage);
                }
                
                if (result.canPlayAdditionalHitEffect || forceAlwaysSpawnObjectOnHit)
                {
                    if (spawnObjectOnHit != null)
                    {
                        var position = this.gameObject.transform.position;
                        if (owner != null)
                        {
                            position = currentTarget.GetBoundsPosition(owner.GetPosition());
                        }
                        var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnHit, position, this.gameObject.transform.rotation);
                        PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnedObjectLifetime);
                    }
                }
                
                currentTarget.PlayOnProjectileHitSound(this.projectileType);
            }
            else
            {
                currentTarget.Message("Miss!");
            }

            bool projectileStop = true;

            //TODO recalculate projectile continuing further as it pierces multiple targets
            /*if (pierceChance > 0)
            {
                if (Utils.ChanceCheck(pierceChance, 1000))
                {
                    projectileStop = false;
                    pierceChance -= pierceChanceDecreaseWhenPenetrated;
                    piercedCount++;
                }
            }*/

            if (projectileStop)
            {
                //this.gameObject.transform.SetParent(currentTarget.transform);
                this.gameObject.transform.parent = currentTarget.transform;    
                if (destroyOnContact)
                {
                    this.DeleteMe();                    
                }
                else
                {
                    this.RemovePhysics();
                    StartCoroutine(DespawnAfterSomeTime(lifetimeUntilDespawned));
                }
            }

            return HitResult.None;
        }

        public void OnCollisionOrTriggerEnter(GameObject colliding, bool isFromTriggerMethod, bool isCollidingViaTriggerCollider, Vector3 collisionPosition)
        {
            if (entitiesDealtDamageTo >= pierceMaxCount) return;

            if (colliding != null)
            {
                var hitEntity =  colliding.GetEntity();
                if (hitEntity == null || hitEntity == owner || (ignores != null && ignores.Contains(hitEntity)))
                {
                    return;
                }

                if ((hitEntity is Character) && hitEntity.IsFriendly(this))
                {
                    return;
                }

                if (hitEntity is NaturalObject)
                {
                    if (!isCollidingViaTriggerCollider)
                    {
                        if (spawnObjectOnHit != null)
                        {
                            var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnHit, this.gameObject.transform.position, this.gameObject.transform.rotation);
                            PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnedObjectLifetime);
                        }

                        hitEntity.PlayOnProjectileHitSound(this.projectileType);

                        // ignore trees
                        this.DeleteMe();
                    }
                    
                    return;
                }

                if (isMiss && colliding == originalTarget)
                {
                    return;
                }

                if (hitEntity is Structure && hitEntity.IsFriendly(this))
                {
                    if (destroyOnContact)
                    {
                        if(!isCollidingViaTriggerCollider)
                        {
                            this.gameObject.transform.parent = hitEntity.transform;    
                            if (spawnObjectOnHit != null)
                            {
                                var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnHit, this.gameObject.transform.position, this.gameObject.transform.rotation);
                                PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnedObjectLifetime);
                            }

                            hitEntity.PlayOnProjectileHitSound(this.projectileType);

                            this.DeleteMe();   
                        }
                    }
                    else
                    {
                        if (!isCollidingViaTriggerCollider)
                        {
                            if (spawnObjectOnHit != null)
                            {
                                var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnHit, this.gameObject.transform.position, this.gameObject.transform.rotation);
                                PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnedObjectLifetime);
                            }

                            hitEntity.PlayOnProjectileHitSound(this.projectileType);

                            this.RemovePhysics();
                            StartCoroutine(DespawnAfterSomeTime(lifetimeUntilDespawned));
                        }
                    }

                    return;
                }

                if (!hitEntity.isAlive)
                {
                    if (!Utils.ChanceCheck((int) (hitEntity.GetProjectileCollideWithDeadAndCancelBodyChance() * chanceProjectileCollideWithDeadBodyMul)))
                    {
                        if(ignores == null) ignores = new List<Entity>();
                        ignores.Add(hitEntity);
                        return;
                    }

                    if (Utils.ChanceCheck((int) (hitEntity.GetProjectileColliderWithDeadBodyAndAlterDamageChance() * chanceProjectileCollideWithDeadBodyMul)))
                    {
                        damage = (int)Math.Round(damage * hitEntity.GetProjectileCollideWithDeadBodyAlterMul());
                    }
                }

                if (hitEntity is Character ch && forceApply > 0)
                {
                    var armorTypeMul = Utils.GetAttackToArmorDamageMultiplier(attackType, ch.armorType);
                    
                    ch.ApplyForce(this.rb.linearVelocity.normalized * forceApply * armorTypeMul);
                }

                entitiesDealtDamageTo ++;

                var ownerCharacter = this.owner as Character;
                bool isCritical = false;

                if (!Utils.CalculateAttackMiss(hitEntity, this, attackType))
                {
                    if (ownerCharacter != null)
                    {
                        isCritical = ownerCharacter.CalculateCritical(this, ref damage, attackType, hitEntity);
                    }

                    var finalDamage = damage + Random.Range(-damageRandomAdd, damageRandomAdd);

                    // calculate base damage
                    Utils.CalculateFinalDamage(ref finalDamage, isCritical, attackType, hitEntity, ownerCharacter);

                    // apply AmmoEffect modifier
                    projectileAmmoEffect?.CalculateDamage(ref finalDamage, isCritical, attackType, hitEntity, ownerCharacter);

                    var result = hitEntity.ReceiveDamage(finalDamage, this, isCritical, collisionPosition, attackType);
                
                    // run onhit triggers
                    onHitAction?.Invoke(hitEntity, isCritical);
                    projectileAmmoEffect?.OnProjectileHit(this, hitEntity, isCritical);
                    
                    if (ownerCharacter != null)
                    {
                        ownerCharacter.OnAttack(hitEntity, finalDamage);
                    }
                    
                    if (result.canPlayAdditionalHitEffect || forceAlwaysSpawnObjectOnHit)
                    {
                        if (spawnObjectOnHit != null)
                        {
                            var position = this.gameObject.transform.position;
                            if (owner != null)
                            {
                                position = hitEntity.GetBoundsPosition(owner.GetPosition());
                            }
                            var spawned = PoolManager.Pools[Pools.Effects].Spawn(spawnObjectOnHit, position, this.gameObject.transform.rotation);
                            PoolManager.Pools[Pools.Effects].Despawn(spawned, spawnedObjectLifetime);
                        }
                    }
                    
                    hitEntity.PlayOnProjectileHitSound(this.projectileType);
                }
                else
                {
                    hitEntity.Message("Miss!");
                }

                bool projectileStop = true;

                if (pierceChance > 0)
                {
                    if (Utils.ChanceCheck(pierceChance, 1000))
                    {
                        projectileStop = false;
                        pierceChance -= pierceChanceDecreaseWhenPenetrated;
                        piercedCount++;
                    }
                }

                if (projectileStop)
                {
                    this.gameObject.transform.parent = hitEntity.transform;    
                    if (destroyOnContact)
                    {
                        this.DeleteMe();                    
                    }
                    else
                    {
                        this.RemovePhysics();
                        StartCoroutine(DespawnAfterSomeTime(lifetimeUntilDespawned));
                    }
                }
            }
        }

        private IEnumerator DespawnAfterSomeTime(float time)
        {
            yield return new WaitForSeconds(time);

            if (gameObject.activeInHierarchy)
            {
                // object was activated while waiting here
                yield break;
            }
            else
            {
                DeleteMe();
            }
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);
            
            if (!usePhysics) return;
            
            if (ignoredColliders.Contains(collision.collider))
            {
                return;
            }

            OnCollisionOrTriggerEnter(collision.gameObject, false, false, collision.otherCollider.ClosestPoint(owner?.GetPosition() ?? gameObject.transform.position));
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            if (!usePhysics) return;

            if (ignoredColliders.Contains(collider))
            {
                return;
            }

            OnCollisionOrTriggerEnter(collider.gameObject, true, collider.isTrigger, collider.ClosestPoint(owner?.GetPosition() ?? gameObject.transform.position));
        }

        /*public override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);
        }

        public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }

        public override void OnTriggerStay2D(Collider2D collision)
        {
            base.OnTriggerStay2D(collision);
        }*/

        public float GetProjectileLifetimeFromRange(float range)
        {
            if(range > 0)
                return range/(speed) + .1f;
            
            return projectileLifetime;
        }

        public override Entity GetRepresentingEntity()
        {
            return owner ?? this;
        }
        
        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }

        public override void RegisterObject(GameObject prefab)
        {
        }

        public override void UnregisterObject()
        {
        }

        public override void OnDisable()
        {
            base.OnDisable();


        }
    }
}
