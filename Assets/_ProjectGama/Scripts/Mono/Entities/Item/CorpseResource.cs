using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Item
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CorpseResource : Resource
    {
        public ZombieClass zombieClass;
        public ZombieSubClass zombieSubClass;
        public ZombieCorpseDamage corpseDamage;

        public override GameResource GetResourceType()
        {
            return GameResource.Corpse;
        }

        public override int GetCarryCapacityMultiplier()
        {
            return 1;
        }
    }
}
