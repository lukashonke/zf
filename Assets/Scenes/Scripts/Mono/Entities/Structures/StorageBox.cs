using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public class StorageBox : Structure
    {
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();
        //TODO accept resources + link to storage room if any

        public StorageBox()
        {
            width = 1;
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

        public virtual int GetCapacity()
        {
            return 100;
        }

        public virtual int CountStoredResources()
        {
            return resources.Sum(v => v.Value);
        }

        public virtual bool IsFree()
        {
            return CountStoredResources() < GetCapacity();
        }

        public virtual void AddDropped(List<Entity> dropped)
        {
            foreach (Resource entity in dropped.OfType<Resource>())
            {
                if (!resources.ContainsKey(entity.GetResourceType()))
                {
                    resources.Add(entity.GetResourceType(), 0);
                }
                resources[entity.GetResourceType()] += 1;

                //TODO store inside
                Gamesystem.Instance.Status.AddResource(1, entity.GetResourceType());
                entity.DeleteMe();
            }
        }

        public virtual List<Resource> Retrieve(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource)) return new List<Resource>();

            if (resources[resource] >= ammount)
            {
                resources[resource] -= ammount;
            }

            else return new List<Resource>();

            List<Resource> retValue = new List<Resource>();

            switch (resource)
            {
                case GameResource.Wood:
                {
                    for (int i = 0; i < ammount; i++)
                    {
                        var r = Instantiate(Gamesystem.Instance.woodResource, GetPosition(), Quaternion.identity);

                        retValue.Add(r.GetEntity() as Resource);
                    }

                    break;
                }
                default:
                {
                    throw new NotImplementedException();
                }
            }

            return retValue;
        }

        public override void DeleteMe(bool destroyGameobject = true)
        {
            foreach (var kp in resources)
            {
                Gamesystem.Instance.Status.RemoveResource(kp.Value, kp.Key);
            }

            base.DeleteMe(destroyGameobject);
        }

        public virtual BoxType GetStorageBoxType()
        {
            return BoxType.Generic;
        }

        public override string GetInfoPanelTitle()
        {
            return $"Storage Box";
        }

        public override string GetInfoPanelStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Capacity: {CountStoredResources()} / {GetCapacity()}");

            foreach (var kp in resources)
            {
                if (kp.Value > 0)
                    sb.AppendLine($"{kp.Key.ToString()}: {kp.Value}");
            }

            return sb.ToString();
        }
    }

    public enum BoxType
    {
        Generic,
        Wood,
        Corpse
    }
}
