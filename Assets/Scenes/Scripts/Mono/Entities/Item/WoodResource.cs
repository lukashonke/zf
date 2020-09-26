using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Item
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WoodResource : Resource
    {
        public override GameResource GetResourceType()
        {
            return GameResource.Wood;
        }
    }
}
