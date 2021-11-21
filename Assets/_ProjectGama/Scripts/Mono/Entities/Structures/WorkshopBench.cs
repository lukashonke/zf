using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WorkshopBench : Structure
    {
        public GameResource craftedResource = GameResource.ImprovedArrow;

        /// <summary>
        /// resources currently in this workshop
        /// </summary>
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();

        public Worker assignedWorker = null;
        public long assignedWorkerId = 0;

        public WorkshopBench()
        {
            width = 2;
        }

        public int GetResourcesAmount(GameResource resource)
        {
            if (!resources.ContainsKey(resource)) return 0;

            return resources[resource];
        }

        public void AddResource(GameResource resource, int ammount)
        {
            if (!resources.ContainsKey(resource)) resources.Add(resource, ammount);
            else resources[resource] += ammount;
        }

        public override void ReceiveCarryingEntity(Entity e)
        {
            if (e is Resource res)
            {
                AddResource(res.GetResourceType(), res.amount);
                e.DeleteMe();
            }
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (assignedWorker != null)
            {
                assignedWorkerId = assignedWorker.GetEntityId();
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (assignedWorkerId > 0)
            {
                assignedWorker = (Worker)Gamesystem.Instance.GetEntityById(assignedWorkerId);
            }
        }

        public void SetCurrentlyCraftedResource(GameResource resource)
        {
            //TODO update sprite
            craftedResource = resource;
        }

        public bool CanFunction()
        {
            return true;
        }

        public override Vector3 GetPosition()
        {
            if (this.transform.parent == null)
                return base.GetPosition();
            else
            {
                return this.transform.parent.position;
            }
        }
    }
}
