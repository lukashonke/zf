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
        [JsonProperty][FoldoutGroup("Storage")]
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();

        [JsonProperty][FoldoutGroup("Storage")]
        public int capacity = 100 * 100;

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

        public virtual void RecalcTakenCapacity()
        {
            int sum = 0;
            foreach (var kp in resources)
            {
                sum += kp.Value * kp.Key.GetSlotsTaken();
            }

            this.storedResourcesCapacity = sum;
        }

        public virtual int GetTakenCapacity()
        {
            return storedResourcesCapacity;
        }

        public virtual bool IsFree()
        {
            return GetTakenCapacity() < capacity;
        }

        public virtual int GetRemainingCapacity()
        {
            return capacity - GetTakenCapacity();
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

            RecalcTakenCapacity();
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
        /// returns how many resources have been actually removed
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
        /// returns how many resources have been actually removed
        /// </summary>
        public virtual int RemoveZombieCorpseFromStorage(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            return 0;
        }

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

        public override string GetInfoPanelTitle()
        {
            return $"Storage Box";
        }

        public override string GetInfoPanelStatsDescription()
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

        public virtual bool ResourcesStoredCountToGlobalResources()
        {
            return true;
        }
    }

    public enum BoxType
    {
        Generic,
        Wood,
        Corpse
    }
}
