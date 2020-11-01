using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [Obsolete("functionality removed from game")]
    [JsonObject(MemberSerialization.OptIn)]
    public class AmmoBox : Structure
    {
        public AmmoBox()
        {
            width = 2;
        }

        public override bool HasBoundsBox()
        {
            return false;
        }

        public override Vector3 GetPosition()
        {
            if(this.transform.parent == null)
                return base.GetPosition();
            else
            {
                return this.transform.parent.position;
            }
        }
    }
}
