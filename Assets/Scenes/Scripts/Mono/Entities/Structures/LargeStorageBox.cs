using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeStorageBox : StorageBox
    {
        public LargeStorageBox()
        {
            width = 2;
        }
    }
}
