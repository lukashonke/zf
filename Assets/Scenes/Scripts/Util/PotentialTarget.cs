using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Util
{
    /// <summary>
    /// helper class
    /// </summary>
    public class PotentialTarget
    {
        public PotentialTarget(GameObject gameObject, Collider2D collider, float distance, float distanceRandomMul, int currentAttackers)
        {
            this.distance = distance + (Random.Range(0, distanceRandomMul));
            this.collider = collider;
            this.currentAttackers = currentAttackers;

            var entity = gameObject.GetEntity();
            if (entity != null)
            {
                if (entity is Structure)
                {
                    attackPriority = 100;
                }
                else if (entity is Trap)
                {
                    attackPriority = 1;
                }
                else attackPriority = 10;
            }
            else
            {
                attackPriority = 10;
            }
        }

        public Collider2D collider;
        public float distance;
        public int attackPriority;
        public int currentAttackers;
    }
}
