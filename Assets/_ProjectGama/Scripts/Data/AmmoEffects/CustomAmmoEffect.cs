using System;
using _ProjectGama.Scripts.Data.Effects.BuffEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class CustomAmmoEffect : BaseAmmoEffect
    {
        public Effect effect;
        
        public override string GetDefaultName()
        {
            return "Custom Effect";
        }

        public override string GetDefaultDescription()
        {
            return "Effects are wildly unknown.";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (effect != null && targetEntity is Character character)
            {
                character.GetEffects().AddEffect(character, effect, effect.CreateStackId(character.GetEntityId()));
            }
        }
    }
}