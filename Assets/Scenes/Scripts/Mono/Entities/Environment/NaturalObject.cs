using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class NaturalObject : Entity
    {
        public override void RegisterObject(GameObject prefab)
        {
            GameobjectSelector.Instance.genericObjects.Add(this);
        }

        public override void UnregisterObject()
        {
            GameobjectSelector.Instance.genericObjects.Remove(this);
        }

        public virtual bool IsFriendly(Entity target)
        {
            return true;
        }
    }
}
