using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class KeepPosition : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset;

        public void Update()
        {
            if (target == null)
            {
                Destroy(this);
                return;
            }
            this.transform.position = target.position + offset;
        }
    }
}
