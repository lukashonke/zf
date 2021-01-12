using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Data.Ai.Orchestrator
{
    /// <summary>
    /// entity orchestration data
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class OrchestratorData
    {
        public float nextOrchestrationTime;

        public float nextZombieFindTime;

        public float nextResourceToCarryFindTime;

        public float nextConstructionEntityFindTime;

        public float nextFarmWorkTime;

        public float nextMonsterExtractTime;
    }
}
