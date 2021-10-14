using System;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class HpRegenBuffEffect : BuffEffect
    {
        [Tooltip("0 = no change, 100 = add 100HP per regen tick")]
        public int regenerateHpAmmountAdd;

        [Tooltip("0 = no change, -5 = it takes 5 less seconds to start HP regeneration since last received any damage")]
        public float regenerateHpDelaySinceReceivingDamageAdd;

        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.regenerateHpAmount += regenerateHpAmmountAdd;
                character.regenerateHpDelaySinceReceivingDamage += regenerateHpDelaySinceReceivingDamageAdd;
            }
            else if (entity is Structure structure)
            {
                structure.regenerateHpAmount += regenerateHpAmmountAdd;
                structure.delayToRegenerateHpSinceReceivedDamage += regenerateHpDelaySinceReceivingDamageAdd;
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.regenerateHpAmount -= regenerateHpAmmountAdd;
                character.regenerateHpDelaySinceReceivingDamage -= regenerateHpDelaySinceReceivingDamageAdd;
            }
            else if (entity is Structure structure)
            {
                structure.regenerateHpAmount -= regenerateHpAmmountAdd;
                structure.delayToRegenerateHpSinceReceivedDamage -= regenerateHpDelaySinceReceivingDamageAdd;
            }
        }
    }
}