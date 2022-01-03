using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.PrefabVariants.Types;
using FunkyCode;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants
{
    public class PrefabVariant : SerializedMonoBehaviour
    {
        public List<AbstractPrefabVariantType> variantTypes = new List<AbstractPrefabVariantType>();
        
        public void Start()
        {
            if (this.transform == null) return;
            if (this.transform.childCount == 0) return;

            List<Transform> transforms = new List<Transform>();

            foreach (Transform tr in transform)
                transforms.Add(tr);

            foreach (Transform child in transforms)
            {
                child.transform.parent = this.transform.parent;
                
                ApplyOnStart(child.gameObject);    
            }
            
            var light = this.gameObject.GetComponent<Light2D>();
            if (light != null) // workaround - light not being disabled when object is destroyed
            {
                light.enabled = false;
            }

            Destroy(this);
        }

        public void ApplyOnStart(GameObject e)
        {
            if (variantTypes != null)
            {
                foreach (var variantType in variantTypes)
                {
                    if (variantType != null)
                    {
                        variantType.ApplyOnStart(this.gameObject, e);
                    }
                    else
                    {
                        Debug.LogError("PrefabVariant:ApplyOnStart:43-variantType is null");
                    }
                }
            }   
        }

        public void OnDrawGizmosSelected()
        {
            if (variantTypes != null)
            {
                foreach (var variantType in variantTypes)
                {
                    variantType.DrawGizmos(this.gameObject);
                }
            }
        }
    }
}
