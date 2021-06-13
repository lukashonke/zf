using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Cottage : Structure
    {
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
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
