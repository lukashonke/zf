using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.PrefabVariants
{
    public abstract class PrefabVariant : MonoBehaviour
    {
        public void Start()
        {
            var child = this.transform.GetChild(0);

            child.transform.parent = this.transform.parent;

            ApplyOnStart(child.gameObject);

            Destroy(this);
        }

        public abstract void ApplyOnStart(GameObject e);
    }
}
