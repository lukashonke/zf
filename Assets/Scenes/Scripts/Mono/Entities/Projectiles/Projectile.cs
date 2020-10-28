using System;
using System.Collections.Generic;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Environment;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Tree = Assets.Scenes.Scripts.Mono.Entities.Environment.Tree;

namespace Assets.Scenes.Scripts.Mono.Entities.Projectiles
{
    /// <summary>
    /// Represents a shot projectile
    /// TODO optimize so this does not inherit from Entity?
    /// </summary>
    public class Projectile : Entity
    {
        public Entity owner;
        public GameObject originalTarget;
        public bool isMiss;

        public int aimStrength;
        public float aimDuration;
        public float targetRange;
        public int critRate;

        public int dealtDamage = -1;

        public float speed;
        public float range;
        public float projectileLifetime;
        public int damage = 10;
        public int damageRandomAdd = 2;

        public int pierceChance = 0;
        public int pierceMaxCount = 1;
        public int pierceChanceDecreaseWhenPenetrated = 0;
        public int piercedCount = 0;

        public bool destroyOnContact = false;

        public List<Entity> ignores = null;

        public override void Start()
        {
            base.Start();
            Object.Destroy(this.gameObject, GetProjectileLifetimeFromRange(range));
        }

        public void Fire(Vector3 direction)
        {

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
            if (dealtDamage >= pierceMaxCount) return;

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

                dealtDamage ++;

                var ownerCharacter = this.owner as Character;

                if (ownerCharacter != null)
                {
                    ownerCharacter.CalculateCritical(this, ref damage, AttackType.Ranged, hitEntity);
                }

                var finalDamage = damage + Random.Range(-damageRandomAdd, damageRandomAdd);
                hitEntity.ReceiveDamage(finalDamage, this, false);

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

        public void Fire(GameObject target)
        {
            //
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
