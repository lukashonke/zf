using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Data.Ai.Orchestrator
{
    public class OrchestratorData
    {
        [JsonIgnore] public float nextOrchestrationTime;

        [JsonIgnore] public float nextZombieFindTime;

        [JsonIgnore] public float nextResourceToCarryFindTime;
    }
}
