using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class EffectivityBuffEffect : BuffEffect
    {
        [Tooltip("0 = no change, -0.5 = add 50% boost, 0.5 = decrease reload duration by 50%")]
        public float reloadTrapMul = 0f;

        [Tooltip("0 = no change, 1 = add 1s duration to reloading, -2.5 = decrease reload duration by 2.5s")]
        public float reloadTrapAdd = 0;

        [Tooltip("0 = no change, 0.5 = building in this structure is 50% faster, -0.5 = building is this structure is 50% slower")]
        public float buildingBoost;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Trap trap)
            {
                trap.reloadTrapSpeedMul += reloadTrapMul;
                trap.reloadTrapSpeedAdd += reloadTrapAdd;
            }
            else if (entity is Structure structure)
            {
                structure.buildingBoost += buildingBoost;
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Trap trap)
            {
                trap.reloadTrapSpeedMul -= reloadTrapMul;
                trap.reloadTrapSpeedAdd -= reloadTrapAdd;
            }
            else if (entity is Structure structure)
            {
                structure.buildingBoost -= buildingBoost;
            }        }
    }
}