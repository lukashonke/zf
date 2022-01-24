using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ResourceCollectorAdvanced : ResourceCollector
    {
        public ResourceCollectorAdvanced()
        {
        }

        private static HashSet<GameResource> collectedResources = new HashSet<GameResource>() {GameResource.Iron, GameResource.Explosium, GameResource.DemonEssence, GameResource.Corpse };

        public override HashSet<GameResource> GetCollectedResources()
        {
            return collectedResources;
        }

        public override void DropAndStoreEntity(IEnumerable<Entity> dropped)
        {
            foreach (CorpseResource entity in dropped.OfType<CorpseResource>())
            {
                var resourceType = GameResource.DemonEssence;
                if (!resources.ContainsKey(resourceType))
                {
                    resources.Add(resourceType, 0);
                }
        
                var limit = Gamestatus.Instance.GetResourceCapacityLimit(resourceType);

                var toAdd = entity.amount * Gamesystem.Instance.GetZombiePrefab(entity.zombieId).essenceAwardedValue;
                if (limit > 0)
                {
                    if (resources[resourceType] + toAdd > limit)
                    {
                        toAdd = limit - resources[resourceType];
                    }
                }
        
                resources[resourceType] += toAdd;

                entity.DeleteMe();
                        
                RecalcTakenCapacity();
                UpdatePermanentTextInfo();
            }
            
            base.DropAndStoreEntity(dropped.Except(dropped.OfType<CorpseResource>()));
        }
    }
}
