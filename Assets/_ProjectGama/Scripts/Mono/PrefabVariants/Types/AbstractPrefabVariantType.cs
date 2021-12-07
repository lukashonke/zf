using System;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types
{
    [Serializable]
    public abstract class AbstractPrefabVariantType
    {
        public abstract void ApplyOnStart(GameObject variantGo, GameObject child);

        public virtual void DrawGizmos(GameObject obj)
        {
            
        }
    }
}