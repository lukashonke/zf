using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.DamageModifiers;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class PierceAmmoEffect : BaseAmmoEffect
    {
        public int? pierceCountAdd;
        public int? pierceCountSet;

        public PierceAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, int? pierceCountAdd, int? pierceCountSet) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.pierceCountAdd = pierceCountAdd;
            this.pierceCountSet = pierceCountSet;
        }

        public override string GetDefaultName()
        {
            if (pierceCountAdd != null)
            {
                return "Pierced enemies +" + pierceCountAdd;
            }

            if (pierceCountSet != null)
            {
                return "Pierce " + pierceCountSet + " enemies";
            }

            return "No effect";
        }

        public override string GetDefaultDescription()
        {
            if (pierceCountAdd != null)
            {
                return "Pierced enemies +" + pierceCountAdd;
            }

            if (pierceCountSet != null)
            {
                return "Pierce " + pierceCountSet + " enemies";
            }

            return "No effect";
        }

        public override void ApplyProjectileProperties(Projectile projectile)
        {
            base.ApplyProjectileProperties(projectile);

            if (pierceCountSet != null)
            {
                projectile.pierceMaxCount = this.pierceCountSet.Value;
            }
            else if (pierceCountAdd != null)
            {
                projectile.pierceMaxCount += this.pierceCountAdd.Value;
            }
        }
    }
}
