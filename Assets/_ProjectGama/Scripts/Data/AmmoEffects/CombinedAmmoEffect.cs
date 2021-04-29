using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    /// <summary>
    /// use this to combine multiple ammo effects
    /// </summary>
    [Serializable]
    public class CombinedAmmoEffect : BaseAmmoEffect
    {
        public List<BaseAmmoEffect> effects;

        public CombinedAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, List<BaseAmmoEffect> effects) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.effects = effects;
        }

        public override string GetDefaultName()
        {
            return "USE CUSTOM NAME";
        }

        public override string GetDefaultDescription()
        {
            return "USE CUSTOM DESCRIPTION";
        }

        public override void CalculateDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            for (var index = 0; index < effects.Count; index++)
            {
                var baseAmmoEffect = effects[index];

                baseAmmoEffect.CalculateDamage(ref damage, isCritical, attackType, receiver, dealer);
            }
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            for (var index = 0; index < effects.Count; index++)
            {
                var baseAmmoEffect = effects[index];

                baseAmmoEffect.OnProjectileHit(projectile, targetEntity, isCritical);
            }
        }

        public override void ApplyProjectileProperties(Projectile projectile)
        {
            base.ApplyProjectileProperties(projectile);

            for (var index = 0; index < effects.Count; index++)
            {
                var baseAmmoEffect = effects[index];

                baseAmmoEffect.ApplyProjectileProperties(projectile);
            }
        }
    }
}
