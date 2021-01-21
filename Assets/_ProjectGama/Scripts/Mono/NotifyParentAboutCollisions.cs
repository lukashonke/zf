using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class NotifyParentAboutCollisions : MonoBehaviour
    {
        public Entity toNotify;

        public void Start()
        {
            if (toNotify.isBuildingPlaceholder)
            {
                toNotify = null;
                return;
            }

            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), toNotify.triggerCollider);

            if(toNotify.physicsCollider != toNotify.triggerCollider)
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), toNotify.physicsCollider);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            toNotify?.OnNotifiedCollisionEnter2D(this, collision);
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            toNotify?.OnNotifiedCollisionExit2D(this, collision);
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            toNotify?.OnNotifiedCollisionStay2D(this, collision);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            toNotify?.OnNotifiedTriggerEnter2D(this, collision);
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            toNotify?.OnNotifiedTriggerExit2D(this, collision);
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            toNotify?.OnNotifiedTriggerStay2D(this, collision);
        }
    }
}
