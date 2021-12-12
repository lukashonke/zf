using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Data.Effects.BuffEffects;
using Assets._ProjectGama.Scripts.Common;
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
        public StunEffect effect = new StunEffect();
        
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
                character.GetEffects().AddEffect(character, effect);

                /*if (Utils.ChanceCheck(applyDamageWeaknessChance))
                {
                    character.AddDamageModifier(new DamageResistance(Time.time + applyDamageWeaknessDuration, -applyDamageWeaknessStrength));
                }*/
            }
        }
    }
}
