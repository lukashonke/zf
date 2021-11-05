using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants
{
    public class AggressivePrefabVariant : PrefabVariant
    {
        public float multiplyWanderTowardsPlayerSpeed = 2.0f;
        
        public override void ApplyOnStart(GameObject e)
        {
            var entity = e.GetEntity();
            if (entity != null)
            {
                if (entity is Zombie z)
                {
                    z.wanderCloserToPlayerDistancePerSecond *= multiplyWanderTowardsPlayerSpeed;
                    z.SetRandomWanderDistanceDecreasePerSecond(z.wanderCloserToPlayerDistancePerSecond);
                }
            }
        }
    }
}
