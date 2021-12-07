using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types
{
    [Serializable]
    public class AttackNearbyStructurePrefabVariantType : AbstractPrefabVariantType
    {
        public float rangeToScanForStructures = 20f;

        public float movedDistancePerSecond = 0.016f;

        public override void ApplyOnStart(GameObject variantGo, GameObject child)
        {
            var entity = child.GetEntity();
            if (entity != null)
            {
                if (entity is Zombie z)
                {
                    z.slowlyWanderCloserToPlayer = false;
                    
                    z.slowlyWanderToAnyBuildings = true;
                    z.slowlyWanderToAnyStructureRadius = rangeToScanForStructures;
                    
                    z.wanderCloserToPlayerDistancePerSecond = movedDistancePerSecond;
                    z.SetRandomWanderDistanceDecreasePerSecond(z.wanderCloserToPlayerDistancePerSecond);
                }
            }
            
        }
        
        public override void DrawGizmos(GameObject obj)
        {
            Gizmos.color = new Color(.5f, .75f, .75f, 0.25f);
            Gizmos.DrawWireSphere(obj.transform.position, rangeToScanForStructures);
        }
    }
}