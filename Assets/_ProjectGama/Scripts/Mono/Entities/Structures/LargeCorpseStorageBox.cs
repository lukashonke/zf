using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Newtonsoft.Json;
using Sirenix.OdinInspector;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// represents a box for storing corpses
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeCorpseStorageBox : CorpseStorageBox
    {
        public LargeCorpseStorageBox()
        {
            width = 2;
        }
    }
}
