using Assets._ProjectGama.Scripts.Common;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Item
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SulfurResource : Resource
    {
        public override GameResource GetResourceType()
        {
            return GameResource.Sulfur;
        }
    }
}
