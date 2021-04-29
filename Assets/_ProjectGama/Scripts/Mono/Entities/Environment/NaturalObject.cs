using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    /// <summary>
    /// some nature object in the game world.
    /// Eg. stone, tree
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class NaturalObject : Entity
    {
        [FormerlySerializedAs("workerAccessPoints")] public List<Vector3> accessPoints;

        private Entity[] accessPointsTaken;

        public override void Awake()
        {
            base.Awake();

            accessPointsTaken = new Entity[accessPoints.Count];
        }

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

        public virtual Vector3? GetAccessPoint(Vector3 from, Entity entity)
        {
            var position = GetPosition();
            if (accessPoints.Count == 0) return position;
                
            float lowestDist = float.MaxValue;

            int retValueIndex = -1;
            Vector3? retValue = null;
            for (int i = 0; i < accessPoints.Count; i++)
            {
                if (IsAccessPointTaken(i)) continue;

                var point = accessPoints[i] + position;

                var dist = Utils.Dist2(from, point);

                if (dist < lowestDist)
                {
                    lowestDist = dist;
                    retValue = point;
                    retValueIndex = i;
                }
            }

            if (retValue.HasValue)
            {
                accessPointsTaken[retValueIndex] = entity;
            }

            return retValue;
        }

        private bool IsAccessPointTaken(int index)
        {
            var takenBy = accessPointsTaken[index];

            if (takenBy == null || !takenBy.isAlive)
            {
                return false;
            }

            return true;
        }

        public virtual void FreeAccessPoint(Entity entity)
        {
            if (accessPoints.Count == 0) return;
            
            var index = Array.IndexOf(accessPointsTaken, entity);
            if (index >= 0)
            {
                accessPointsTaken[index] = null;
            }
        }
    }
}
