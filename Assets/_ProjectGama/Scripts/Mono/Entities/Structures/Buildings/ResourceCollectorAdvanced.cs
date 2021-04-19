using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ResourceCollectorAdvanced : ResourceCollector
    {
        public ResourceCollectorAdvanced()
        {
        }

        private static HashSet<GameResource> collectedResources = new HashSet<GameResource>() {GameResource.Iron, GameResource.Explosium, GameResource.DemonEssence };

        public override HashSet<GameResource> GetCollectedResources()
        {
            return collectedResources;
        }
    }
}
