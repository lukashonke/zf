using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class MeleeDamageBuffEffect : DebuffEffect
    {
        [Tooltip("0 = no change, 0.1 = 10% more melee damage, -0.1 = 10% less melee damage")]
        public float multiply;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.meleeDamageMul += multiply;
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.meleeDamageMul -= multiply;
            }        
        }
    }
}