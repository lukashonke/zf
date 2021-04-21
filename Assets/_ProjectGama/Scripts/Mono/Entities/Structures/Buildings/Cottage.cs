using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Cottage : Structure
    {
        public int populationLimitGenerate;
        
        public Cottage()
        {
        }

        public override void Start()
        {
            base.Start();
            
            Gamestatus.Instance.UpdatePopulationLimit();
        }

        public virtual int GetPopulationLimitGenerate()
        {
            return populationLimitGenerate;
        }
    }
}
