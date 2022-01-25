using System;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace _ProjectGama.Scripts.Data.Effects.BuffEffects
{
    [Serializable]
    public class StunEffect : DebuffEffect
    {
        public override void Apply(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.isStunned = true;
                if (character.renderer != null)
                {
                    character.StartCoroutine(EffectUtils.Flicker(character.renderer, character.defaultSpriteColor, Color.cyan, 0.3f, effectData.duration));
                }
                character.RecalculateMovementSpeed();
            }
        }

        public override void Remove(Entity entity, EffectData effectData)
        {
            if (entity is Character character)
            {
                character.isStunned = false;
                character.RecalculateMovementSpeed();
            }        
        }

        public override float CalculateDuration(Entity entity, Entity source = null)
        {
            var dur = this.duration;

            Utils.CalculateFinalDamage(ref dur, false, AttackType.Stun, entity, source);

            return dur;
        }
    }
}