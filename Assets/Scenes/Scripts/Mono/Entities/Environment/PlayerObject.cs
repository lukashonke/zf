using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Mono.Entities.Environment
{
    /// <summary>
    /// natural object which can be deleted by player
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class PlayerObject : NaturalObject
    {
    }
}
