using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class PrebuiltUpgrades
    {
        public Character trap;

        [Button]
        public void Init()
        {
            if (trap == null) return;

            upgrades = trap.GetAvailableUpgrades().Select(u => u.Purchasable.name).ToList();
        }

        [JsonProperty]
        public List<string> upgrades = new List<string>();
    }
}
