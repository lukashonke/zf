using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class SpawnerSettings : MonoBehaviour
    {
        [JsonProperty]
        public List<AttackWave> attackWaves = new List<AttackWave>();
    }
}
