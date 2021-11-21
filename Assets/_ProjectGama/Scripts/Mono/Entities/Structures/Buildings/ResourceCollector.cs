using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ResourceCollector : StorageBox
    {
        public ResourceCollector()
        {
        }

        public override Type GetRepresentingTypeForGameobjectHolder()
        {
            return typeof(StorageBox);
        }
        
        public bool CanHarvest(Entity entity)
        {
            if (entity is Tree && GetCollectedResources().Contains(GameResource.Wood))
            {
                return true;
            }

            if (entity is Rock rock && GetCollectedResources().Contains(rock.resource))
            {
                return true;
            }

            return false;
        }
    }
}
