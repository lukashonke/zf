using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class AccuracyDebuffEffect : DebuffEffect
    {
        [Tooltip("0 = no change, 1 = doubles accuracy, -0.25 = -25% to accuracy")]
        public float multiply;

        [Tooltip("0 = no change, 1 = adds 1 accuracy, -0.25 = decreased accuracy by 0.25")]
        public float add;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.attackAccuracyAdd += add;
                character.attackAccuracyMul += multiply;
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.attackAccuracyAdd -= add;
                character.attackAccuracyMul -= multiply;
            }        
        }
    }
}