using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WorkshopBench : Structure
    {
        /// <summary>
        /// resources currently in this workshop
        /// </summary>
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();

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
                AddResource(res.GetResourceType(), 1);
                e.DeleteMe();
            }
        }
    }
}
