using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types
{
    [Serializable]
    public class AggressivePrefabVariantType : AbstractPrefabVariantType
    {
        public float multiplyWanderTowardsPlayerSpeed = 2.0f;

        public override void ApplyOnStart(GameObject variantGo, GameObject child)
        {
            var entity = child.GetEntity();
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