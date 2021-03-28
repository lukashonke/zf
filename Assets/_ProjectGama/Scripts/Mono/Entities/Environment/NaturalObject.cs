using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    /// <summary>
    /// some nature object in the game world.
    /// Eg. stone, tree
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class NaturalObject : Entity
    {
        public override void Update()
        {
            
        }

        public override void FixedUpdate()
        {
            
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }

        public override bool IsFriendly(Entity target)
        {
            return true;
        }

        public override bool CanReceiveGlobalUpgrade()
        {
            return false;
        }

        public virtual void DoAnyBackgroundCheck()
        {
        }
    }
}
