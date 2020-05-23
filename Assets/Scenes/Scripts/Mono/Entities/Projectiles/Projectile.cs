using System;
using System.Collections.Generic;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Projectiles
{
    public class Projectile : Entity // TODO extract Bullet
    {
        public Entity owner;

        public bool dealtDamage = false;

        public float speed;
        public float range;
        public float projectileLifetime;
        public int damage = 1;

        public bool destroyOnContact = false;
        public int collideWithDeadBodyChance = 30;

        private List<Entity> ignores = null;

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

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            if (dealtDamage) return;

            if (collision.gameObject != null)
            {
                var hitEntity = collision.gameObject.GetEntity();
                if (hitEntity == null || (ignores != null && ignores.Contains(hitEntity)))
                {
                    return;
                }

                if ((hitEntity is Character) && hitEntity.IsFriendly(this))
                {
                    return;
                }

                if (hitEntity is Structure && hitEntity.IsFriendly(this))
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

                    return;
                }

                if (!hitEntity.isAlive && !Utils.ChanceCheck(collideWithDeadBodyChance))
                {
                    if(ignores == null) ignores = new List<Entity>();
                    ignores.Add(hitEntity);
                    return;
                }

                dealtDamage = true;

                var ownerCharacter = this.owner as Character;

                if (ownerCharacter != null)
                {
                    var crit = CalculateIsCritical();
                    if (crit)
                    {
                        damage = (int) Math.Round(damage * ownerCharacter.criticalDamageMultiplier);

                        Gamesystem.Instance.GamespaceCanvas.AddMessage(hitEntity.GetPosition(), "Critical!", 1f);
                    }
                }

                hitEntity.DealDamage(damage, this, false);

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

        public bool CalculateIsCritical()
        {
            if (this.owner is Character ownerCharacter)
            {
                if (ownerCharacter.criticalHitChance > 0)
                {
                    return Random.Range(0, 1000) < ownerCharacter.criticalHitChance;
                }
            }

            return false;
        }

        public override void OnCollisionExit2D(Collision2D collision)
        {
            base.OnCollisionExit2D(collision);
        }

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log("OnTriggerEnter2D");
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            Debug.Log("OnTriggerExit2D");
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            Debug.Log("OnTriggerStay2D");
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
    }
}
