using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class PushbackAmmoEffect : BaseAmmoEffect
    {
        public float forceApply;

        public PushbackAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, float forceApply) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.forceApply = forceApply;
        }

        public override string GetDefaultName()
        {
            return "Push";
        }

        public override string GetDefaultDescription()
        {
            return "Hit enemies are pushed";
        }

        public override void ApplyProjectileProperties(Projectile projectile)
        {
            base.ApplyProjectileProperties(projectile);

            projectile.forceApply = forceApply;
        }

        /*public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (targetEntity is Character ch)
            {
                ch.ApplyForce(projectile.rb.velocity.normalized * forceApply);
            }
        }*/
    }
}
