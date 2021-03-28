using Assets._ProjectGama.Scripts.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Item
{
    /// <summary>
    /// represents a dropped Resource item on the ground.
    /// Can be picked up by worker.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Resource : Entity
    {
        [JsonProperty] public long? markedCarriedById = null;

        public int amount = 1;

        public abstract GameResource GetResourceType();

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }

        public override bool CanBeSelectedByPlayer()
        {
            return false;
        }

        public virtual int GetCarryCapacityMultiplier()
        {
            return 5;
        }
        
        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }
    }
}
