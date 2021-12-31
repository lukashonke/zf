using System;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types
{
    [Serializable]
    public class PassivePrefabVariantType : AbstractPrefabVariantType
    {
        public override void ApplyOnStart(GameObject variantGo, GameObject child)
        {
            var entity = child.GetEntity();
            if (entity != null)
            {
                if (entity is Zombie z)
                {
                    if (z.randomAggressivity != null)
                    {
                        z.randomAggressivity.enable = false;
                    }
                    
                    z.slowlyWanderCloserToPlayer = false;
                    z.slowlyWanderToAnyBuildings = false;
                }
            }        
        }
    }
}