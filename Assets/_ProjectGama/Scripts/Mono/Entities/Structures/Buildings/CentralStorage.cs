using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Data.Upgrades.CentralStorage;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CentralStorage : Structure
    {
        public CentralStorage()
        {
        }
    }
}
