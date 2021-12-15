using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Data.Effects.BuffEffects;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class MultipleCustomAmmoEffect : BaseAmmoEffect
    {
        public List<Effect> effects;
        
        public override string GetDefaultName()
        {
            return "Custom Effects";
        }

        public override string GetDefaultDescription()
        {
            return "Effects are wildly unknown.";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (effects != null && targetEntity is Character character)
            {
                foreach (var effect in effects)
                {
                    character.GetEffects().AddEffect(character, effect);
                }
            }
        }
    }
}