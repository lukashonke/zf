using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps.RotateChainTrapUtils
{
    public class ChainOfRotateTrap : MonoBehaviour
    {
        public Vector3 chainDefaultPos;
        public float chainDefaultRot;

        public ChainOfRotateTrap parent;
        public Rigidbody2D rb;
        public DistanceJoint2D chainJoint;
        public new Collider2D collider;

        private void Awake()
        {
            throw new NotImplementedException();
        }

        private void Start()
        {
            throw new NotImplementedException();
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            throw new NotImplementedException();
        }

        public void OnCollisionStay2D(Collision2D collision)
        {
            throw new NotImplementedException();
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            throw new NotImplementedException();
        }

        public void OnTriggerExit2D(Collider2D collision)
        {
            throw new NotImplementedException();
        }

        internal void SwitchCollider(bool v)
        {
            throw new NotImplementedException();
        }
    }
}
