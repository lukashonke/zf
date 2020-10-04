using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Levels;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class StorageBox : Structure
    {
        [JsonProperty] public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();

        public int capacity = 100;
        //TODO accept resources + link to storage room if any

        public StorageBox()
        {
            width = 1;
        }

        public override void Start()
        {
            base.Start();

            UpdatePermanentTextInfo();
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

        public virtual int GetCountStoredResources()
        {
            return resources.Sum(v => v.Value);
        }

        public virtual bool IsFree()
        {
            return GetCountStoredResources() < capacity;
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
                Gamesystem.Instance.Status.AddResource(1, entity.GetResourceType(), false);
                entity.DeleteMe();
            }

            UpdatePermanentTextInfo();
        }

        /// <summary>
        /// returns how much was added
        /// </summary>
        public virtual int AddResourceToStorage(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource))
            {
                resources.Add(resource, 0);
            }

            int currentStored = GetCountStoredResources();
            int canBeAdded = this.capacity - currentStored;

            int toAdd = Math.Min(canBeAdded, ammount);

            if (toAdd > 0)
            {
                resources[resource] += toAdd;
            }

            return toAdd;
        }

        /// <summary>
        /// returns how many resources have been actually removed
        /// </summary>
        public virtual int RemoveResourceFromStorage(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource)) return 0;

            if (resources[resource] >= ammount)
            {
                resources[resource] -= ammount;
                return ammount;
            }
            else
            {
                var toRemove = resources[resource];
                resources[resource] = 0;
                return toRemove;
            } 
        }

        /// <summary>
        /// returns how many resources have been actually removed
        /// </summary>
        public virtual int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            return 0;
        }

        public virtual List<Resource> Retrieve(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource)) return new List<Resource>();

            if (resources[resource] >= ammount)
            {
                resources[resource] -= ammount;
            }
            else
            {
                return new List<Resource>();
            } 

            Gamesystem.Instance.Status.RemoveResource(ammount, resource);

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

            UpdatePermanentTextInfo();

            return retValue;
        }

        public override void DeleteMe(bool destroyGameobject = true)
        {
            foreach (var kp in resources)
            {
                Gamesystem.Instance.Status.RemoveResource(kp.Value, kp.Key, false);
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

            sb.AppendLine($"Capacity: {GetCountStoredResources()} / {capacity}");

            foreach (var kp in resources)
            {
                if (kp.Value > 0)
                    sb.AppendLine($"{kp.Key.ToString()}: {kp.Value}");
            }

            return sb.ToString();
        }

        public override string GetPermanentTextInfo()
        {
            if (this.permanentInfo != null)
            {
                return $"{GetCountStoredResources()} / {capacity}";
            }

            return null;
        }

        public override void RegisterObject(GameObject prefab)
        {
            base.RegisterObject(prefab);
            GameobjectSelector.Instance.storages.Add(this);
        }

        public override void UnregisterObject()
        {
            base.UnregisterObject();
            GameobjectSelector.Instance.storages.Remove(this);
        }
    }

    public enum BoxType
    {
        Generic,
        Wood,
        Corpse
    }
}
