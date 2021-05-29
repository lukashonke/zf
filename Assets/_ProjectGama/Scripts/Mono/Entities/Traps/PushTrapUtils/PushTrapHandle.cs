using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps.PushTrapUtils
{
    public class PushTrapHandle : CollisionBehaviour
    {
        public Vector3 handleDefaultPos;
        public float handleDefaultRot;

        public PushTrap parent;
        public Rigidbody2D rb;
        public DistanceJoint2D handleJoint;
        public new Collider2D collider;

        void Awake()
        {
            parent = GetComponentInParent<PushTrap>();
            rb = GetComponent<Rigidbody2D>();
            handleJoint = GetComponent<DistanceJoint2D>();
            collider = GetComponent<Collider2D>();
        }

        void Start()
        {
            handleDefaultPos = rb.position;
            handleDefaultRot = rb.rotation;
        }

        public void SwitchCollider(bool b)
        {
            collider.enabled = b;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            parent?.OnHandlePhysicsCollision(collision);
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            parent?.OnHandleTriggerCollision(collision);
        }

        public void OnTriggerExit2D(Collider2D collision)
        {
        }

        public void OnTriggerStay2D(Collider2D collision)
        {
        }

        public override Entity GetParent()
        {
            return parent;
        }
    }
}
