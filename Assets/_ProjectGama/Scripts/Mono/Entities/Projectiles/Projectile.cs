using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Projectiles
{
    /// <summary>
    /// Represents a shot projectile
    /// TODO optimize so this does not inherit from Entity?
    /// TODO use objectpooling 
    /// </summary>
    public class Projectile : Entity
    {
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
        public int damageRandomAdd = 2;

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

        /// <summary>
        /// upon contact, this projectile is destroy
        /// (eg. bullet is destroyed immediatelly, arrow stays there for some time)
        /// </summary>
        public bool destroyOnContact = false;

        /// <summary>
        /// list of entities that are ignored in collision.
        /// TODO optimize
        /// </summary>
        public List<Entity> ignores = null;

        public override void Start()
        {
            base.Start();

            // schedule this projectile to be destroyed after some time
            Object.Destroy(this.gameObject, GetProjectileLifetimeFromRange(range));
        }

        public override void OnKill(Entity target)
        {
            base.OnKill(target);

            if (owner != null)
            {
                owner.OnKill(target);
            }
        }

        public void OnCollisionOrTriggerEnter(GameObject colliding, bool isFromTriggerMethod, bool isCollidingViaTriggerCollider)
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
                    this.gameObject.transform.parent = hitEntity.transform;    
                    if (destroyOnContact)
                    {
                        if(!isCollidingViaTriggerCollider)
                        {
                            this.DeleteMe();                    
                        }
                    }
                    else
                    {
                        if (!isCollidingViaTriggerCollider)
                        {
                            rb.velocity = new Vector2();
                            Destroy(rb);
                            Destroy(this.GetComponent<Collider2D>());
                        }
                    }

                    return;
                }

                if (!hitEntity.isAlive)
                {
                    if (!Utils.ChanceCheck(hitEntity.GetProjectileCollideWithDeadAndCancelBodyChance()))
                    {
                        if(ignores == null) ignores = new List<Entity>();
                        ignores.Add(hitEntity);
                        return;
                    }

                    if (Utils.ChanceCheck(hitEntity.GetProjectileColliderWithDeadBodyAndAlterDamageChance()))
                    {
                        damage = (int)Math.Round(damage * hitEntity.GetProjectileCollideWithDeadBodyAlterMul());
                    }
                }

                entitiesDealtDamageTo ++;

                var ownerCharacter = this.owner as Character;

                if (ownerCharacter != null)
                {
                    ownerCharacter.CalculateCritical(this, ref damage, AttackType.Ranged, hitEntity);
                }

                var finalDamage = damage + Random.Range(-damageRandomAdd, damageRandomAdd);
                hitEntity.ReceiveDamage(finalDamage, this);

                if (ownerCharacter != null)
                {
                    ownerCharacter.OnAttack(hitEntity, finalDamage);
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
                        rb.velocity = new Vector2();
                        Destroy(rb);
                        Destroy(this.GetComponent<Collider2D>());
                    }
                }
            }
        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            OnCollisionOrTriggerEnter(collision.gameObject, false, false); // TODO check if collders have to be trigger
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            OnCollisionOrTriggerEnter(collider.gameObject, true, collider.isTrigger);
        }

        public override void OnCollisionExit2D(Collision2D collision)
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
        }

        public float GetProjectileLifetimeFromRange(float range)
        {
            if(range > 0)
                return range/(speed) + 0.5f;
            
            return projectileLifetime;
        }

        public override Entity GetRepresentingEntity()
        {
            return owner;
        }

        public override void RegisterObject(GameObject prefab)
        {
        }

        public override void UnregisterObject()
        {
        }
    }

    public enum AttackType
    {
        Ranged,
        Melee
    }
}
