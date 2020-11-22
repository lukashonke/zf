using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// represents a generic box for storing resources of all kinds
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class StorageBox : Structure
    {
        [JsonProperty][FoldoutGroup("Storage")][Tooltip("resources and their amounts stored in this box")]
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();

        [JsonProperty][FoldoutGroup("Storage")][Tooltip("maximum storage capacity for this box")]
        public int capacity = 100 * 100;

        /// <summary>
        /// current capacity taken
        /// </summary>
        protected int storedResourcesCapacity;

        public StorageBox()
        {
            width = 1;
        }

        public override void Start()
        {
            base.Start();

            RecalcTakenCapacity();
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

        /// <summary>
        /// recalculate how much storage capacity is already taken by stored resources
        /// </summary>
        public virtual void RecalcTakenCapacity()
        {
            int sum = 0;
            foreach (var kp in resources)
            {
                sum += kp.Value * kp.Key.GetSlotsTaken();
            }

            this.storedResourcesCapacity = sum;
        }

        /// <summary>
        /// returns how much storage capacity is already taken by stored resources
        /// </summary>
        public virtual int GetTakenCapacity()
        {
            return storedResourcesCapacity;
        }

        /// <summary>
        /// true if this storage box is not full in terms of storage capacity
        /// </summary>
        public virtual bool IsFree()
        {
            return GetTakenCapacity() < capacity;
        }

        /// <summary>
        /// returns how much storage capacity is left to be filled
        /// </summary>
        /// <returns></returns>
        public virtual int GetRemainingCapacity()
        {
            return capacity - GetTakenCapacity();
        }

        /// <summary>
        /// stores a carried entity to this storage
        /// </summary>
        public virtual void DropAndStoreEntity(List<Entity> dropped)
        {
            foreach (Resource entity in dropped.OfType<Resource>()) // only entities of type Resource can be stored here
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

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();
        }

        /// <summary>
        /// store resource to this storage, recalculate capacity and updates storage box UI indicators. 
        /// returns how much of the resource was actually stored (not all of it might've been stored due to lacking capacity)
        /// </summary>
        public virtual int AddResourceToStorage(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource))
            {
                resources.Add(resource, 0);
            }

            int currentStored = GetTakenCapacity();
            int remainingCapacity = this.capacity - currentStored;
            int toBeAddedCapacity = ammount * resource.GetSlotsTaken();

            int toAddCapacity = Math.Min(remainingCapacity, toBeAddedCapacity);
            int toAdd = toAddCapacity / resource.GetSlotsTaken();

            if (toAdd > 0)
            {
                resources[resource] += toAdd;
            }

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();

            return toAdd;
        }

        /// <summary>
        /// remove resource from storage, recalculate capacity and updates storage box UI indicators. 
        /// returns how many resources have been actually removed (it will return less than desired 'ammount' if less resources is stored in the storage)
        /// </summary>
        public virtual int RemoveResourceFromStorage(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource)) return 0;

            if (resources[resource] >= ammount)
            {
                resources[resource] -= ammount;

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();

                return ammount;
            }
            else
            {
                var toRemove = resources[resource];
                resources[resource] = 0;

                RecalcTakenCapacity();
                UpdatePermanentTextInfo();

                return toRemove;
            } 
        }

        /// <summary>
        /// remove zombies from storage, recalculate capacity and updates storage box UI indicators. 
        /// returns how many zombies have been actually removed (it will return less than desired 'ammount' if less resources is stored in the storage)
        /// </summary>
        public virtual int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            return 0;
        }

        public int GetResourcesAmount(GameResource resource)
        {
            if (!resources.ContainsKey(resource)) return 0;

            return resources[resource];
        }
        /// <summary>
        /// Retrieve resource from the storage and returns living Entities of type Resource to represent the retrieves resources that can be physically carried
        /// </summary>
        /// <param name="resource">resource to retrieve from storage box</param>
        /// <param name="ammount">desired ammount to retrieve. If less resources than desired ammount is in storage, returns empty list</param>
        /// <param name="removeFromGlobalStorage">if true, also remove resources from the global storage in Gamestatus</param>
        /// <returns>entities that represent the retrieved resources</returns>
        public virtual List<Resource> Retrieve(GameResource resource, int ammount, bool removeFromGlobalStorage)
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

            if (removeFromGlobalStorage)
            {
                Gamesystem.Instance.Status.RemoveResource(ammount, resource);
            }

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

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();

            return retValue;
        }

        public override void DeleteMe()
        {
            foreach (var kp in resources)
            {
                Gamesystem.Instance.Status.RemoveResource(kp.Value, kp.Key, false);
            }

            base.DeleteMe();
        }

        public virtual BoxType GetStorageBoxType()
        {
            return BoxType.Generic;
        }

        public override string GetEntityUiTitle()
        {
            return $"Storage Box";
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Capacity: {GetTakenCapacity()} / {capacity}");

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
                return $"{GetTakenCapacity()/100f} / {capacity/100f}";
            }

            return null;
        }

        public override void RegisterObject(GameObject prefab)
        {
            base.RegisterObject(prefab);
            GameobjectHolder.Instance.storages.Add(this);
        }

        public override void UnregisterObject()
        {
            base.UnregisterObject();
            GameobjectHolder.Instance.storages.Remove(this);
        }

        /// <summary>
        /// if true, resources stored in this storage are counted in Gamestatus class and stuff can be purchased with these resources.
        /// False is used for temporary storages where items are stored before transporting them to the main storage
        /// </summary>
        public virtual bool ResourcesStoredCountToGlobalResources()
        {
            return true;
        }
    }

    public enum BoxType
    {
        /// <summary>
        /// store all kinds of Resources
        /// </summary>
        Generic,

        /// <summary>
        /// store only Wood
        /// </summary>
        Wood,

        /// <summary>
        /// store only dead zombies
        /// </summary>
        Corpse
    }
}
