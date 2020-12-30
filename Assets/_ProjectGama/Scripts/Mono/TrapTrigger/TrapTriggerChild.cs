using Assets._ProjectGama.Scripts.Interfaces;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.TrapTrigger
{
    /// <summary>
    /// Single trigger for the trap.
    /// Resends collision notifications to the linked parent.
    /// </summary>
    public class TrapTriggerChild : MonoBehaviour
    {
        protected ITriggerable triggerable;

        public void SetTriggerTarget(ITriggerable triggerable)
        {
            this.triggerable = triggerable;
        }

        public void Awake()
        {
        }

        public void Start()
        {
        }

        public void RefreshParent()
        {
            triggerable.RefreshTrigger();
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            triggerable.OnCollisionEnter2D(collision);
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            triggerable.OnCollisionExit2D(collision);
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            triggerable.OnCollisionStay2D(collision);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            triggerable.OnTriggerEnter2D(collision);
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            triggerable.OnTriggerExit2D(collision);
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            triggerable.OnTriggerStay2D(collision);
        }
    }
}
