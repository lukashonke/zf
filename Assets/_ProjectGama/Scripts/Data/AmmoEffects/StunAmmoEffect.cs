using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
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
    [Serializable]
    public class StunAmmoEffect : BaseAmmoEffect
    {
        public int stunChance;
        public float stunDuration;

        public StunAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, int stunChance, float stunDuration) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.stunChance = stunChance;
            this.stunDuration = stunDuration;
        }

        public override string GetDefaultName()
        {
            return "Stun";
        }

        public override string GetDefaultDescription()
        {
            return "Hit enemies are stunned";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (targetEntity is Character character)
            {
                if (Utils.ChanceCheck(stunChance))
                {
                    var duration = this.stunDuration;

                    Utils.CalculateFinalDamage(ref duration, false, AttackType.Stun, targetEntity, projectile.owner);

                    if (duration > 0.1f)
                    {
                        character.ReceiveStun(duration);
                    }

                    /*if (Utils.ChanceCheck(applyDamageWeaknessChance))
                    {
                        character.AddDamageModifier(new DamageResistance(Time.time + applyDamageWeaknessDuration, -applyDamageWeaknessStrength));
                    }*/
                }
            }
        }
    }
}
