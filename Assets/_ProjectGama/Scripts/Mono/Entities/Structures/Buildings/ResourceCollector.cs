using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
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
    }
}
