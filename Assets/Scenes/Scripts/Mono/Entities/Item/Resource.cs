using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Item
{
    /// <summary>
    /// represents a dropped Resource item on the ground.
    /// Can be picked up by worker.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Resource : Entity
    {
        [JsonProperty] public long? markedCarriedById = null;

        public abstract GameResource GetResourceType();

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }
    }
}
