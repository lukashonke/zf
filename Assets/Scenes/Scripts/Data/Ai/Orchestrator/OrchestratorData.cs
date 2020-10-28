using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Data.Ai.Orchestrator
{
    [JsonObject(MemberSerialization.OptIn)]
    public class OrchestratorData
    {
        public float nextOrchestrationTime;

        public float nextZombieFindTime;

        public float nextResourceToCarryFindTime;
    }
}
