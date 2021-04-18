using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ResourceCollectorAdvanced : ResourceCollector
    {
        public ResourceCollectorAdvanced()
        {
        }

        private static HashSet<GameResource> collectedResources = new HashSet<GameResource>() {GameResource.Iron, GameResource.Explosium, GameResource.DemonEssence };

        public override HashSet<GameResource> GetCollectedResources()
        {
            return collectedResources;
        }
    }
}
