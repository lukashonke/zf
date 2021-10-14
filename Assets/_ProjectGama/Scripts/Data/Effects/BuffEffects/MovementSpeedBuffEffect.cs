using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class MovementSpeedBuffEffect : BuffEffect
    {
        [Tooltip("0 = no change, 1 = doubles speed, -0.25 = -25% to speed")]
        public float multiply;

        [Tooltip("0 = no change, 1 = adds 1 speed, -0.25 = decreased speed by 0.25")]
        public float add;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.moveSpeedEffectsAdd += add;
                character.moveSpeedEffectsMul += multiply;
                character.RecalculateMovementSpeed();
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.moveSpeedEffectsAdd -= add;
                character.moveSpeedEffectsMul -= multiply;
                character.RecalculateMovementSpeed();
            }        
        }
    }
}