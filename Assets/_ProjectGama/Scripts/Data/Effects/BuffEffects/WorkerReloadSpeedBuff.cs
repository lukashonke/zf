using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class WorkerReloadSpeedBuff : DebuffEffect
    {
        [Tooltip("0 = no change, 0.1 = 10% longer, -0.1 = 10% faster")]
        public float multiply;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Worker worker)
            {
                worker.reloadTrapSpeedMul += multiply;
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Worker worker)
            {
                worker.reloadTrapSpeedMul -= multiply;
            }        
        }
    }
}