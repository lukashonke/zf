using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// a passive trap that does not require reloading.
    /// Eg Wall spikes, Mud trap, etc.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class StationaryTrap : Structure
    {
        
    }
}
