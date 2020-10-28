using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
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
