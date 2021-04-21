using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ResourceCollectorBasic : ResourceCollector
    {
        public ResourceCollectorBasic()
        {
        }

        private static HashSet<GameResource> collectedResources = new HashSet<GameResource>() {GameResource.Wood, GameResource.Stone };

        public override HashSet<GameResource> GetCollectedResources()
        {
            return collectedResources;
        }
    }
}
