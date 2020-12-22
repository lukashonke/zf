using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Wall : Structure
    {
        public override bool CanWalkOnThisEntity()
        {
            return false;
        }
    }
}
