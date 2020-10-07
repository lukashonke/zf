using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    //TODO use this object for all walls

    [JsonObject(MemberSerialization.OptIn)]
    public class WoodenWall : Structure
    {
        public override void Start()
        {
            base.Start();
        }
    }
}
