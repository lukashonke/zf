using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public abstract class CollisionBehaviour : MonoBehaviour
    {
        public virtual Entity GetParent()
        {
            return null;
        }

    }
}
