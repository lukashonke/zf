using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps.PushTrapUtils
{
    public class PushTrapHandle : MonoBehaviour
    {
        public PushTrap parent;

        private void Awake()
        {
            parent = GetComponentInParent<PushTrap>();
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            parent.OnCollisionEnter2D(collision);
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            parent.OnCollisionExit2D(collision);
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
            parent.OnCollisionStay2D(collision);
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            parent.OnTriggerEnter2D(collision);
        }

        public void OnTriggerExit2D(Collider2D collision)
        {
            parent.OnTriggerExit2D(collision);
        }

        public void OnTriggerStay2D(Collider2D collision)
        {
            parent.OnTriggerStay2D(collision);
        }
    }
}
