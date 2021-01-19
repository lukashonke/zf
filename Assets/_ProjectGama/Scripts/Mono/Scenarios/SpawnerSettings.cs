using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sirenix.OdinInspector;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class SpawnerSettings : SerializedMonoBehaviour
    {
        [JsonProperty]
        [TabGroup("Attacks")]
        [Title("Prescriped waves of attacks.")]
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "generatedWaveName")]
        public List<AttackWave> attackWaves = new List<AttackWave>();
    }
}
