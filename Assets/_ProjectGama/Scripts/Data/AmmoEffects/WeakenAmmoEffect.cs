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

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    public class WeakenAmmoEffect : BaseAmmoEffect
    {
        public readonly int applyDamageWeaknessChance;
        public readonly float applyDamageWeaknessDuration;
        public readonly float applyDamageWeaknessStrength;

        public WeakenAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, int applyDamageWeaknessChance, float applyDamageWeaknessDuration, float applyDamageWeaknessStrength) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.applyDamageWeaknessChance = applyDamageWeaknessChance;
            this.applyDamageWeaknessDuration = applyDamageWeaknessDuration;
            this.applyDamageWeaknessStrength = applyDamageWeaknessStrength;
        }

        public override string GetDefaultName()
        {
            return "Weaken";
        }

        public override string GetDefaultDescription()
        {
            return "Hit enemies deal less damage";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (targetEntity is Character character)
            {
                if (Utils.ChanceCheck(applyDamageWeaknessChance))
                {
                    character.AddDamageModifier(new DamageResistance(Time.time + applyDamageWeaknessDuration, -applyDamageWeaknessStrength));
                }
            }
        }
    }
}
