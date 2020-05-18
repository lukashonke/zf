using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Projectiles
{
    public class Projectile : Entity
    {
        public GameObject owner;

        public bool dealtDamage = false;

        public float speed;
        public float range;
        public float projectileLifetime;
        public int damage = 1;

        public override void Start()
        {
            base.Start();
            Object.Destroy(this.gameObject, GetProjectileLifetimeFromRange(range));
        }

        public void Fire(Vector3 direction)
        {

        }

        public override void OnCollisionEnter2D(Collision2D collision)
        {
            base.OnCollisionEnter2D(collision);

            if (dealtDamage) return;

            if (collision.gameObject != null)
            {
                var hitEntity = collision.gameObject.GetEntity();
                if (hitEntity == null)
                {
                    return;
                }

                if (hitEntity is Character && hitEntity.IsFriendly(this))
                {
                    return;
                }

                dealtDamage = true;

                hitEntity.DealDamage(damage, this);

                var rb = this.gameObject.GetComponent<Rigidbody2D>();
                rb.velocity = new Vector2();
                Destroy(rb);
                Destroy(this.GetComponent<Collider2D>());
                this.gameObject.transform.parent = hitEntity.transform;
            }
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
    }
}
