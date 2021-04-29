using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.AmmoEffects
{
    [Serializable]
    public class BleedAmmoEffect : BaseAmmoEffect
    {
        public int bleedChance;
        public float projectileBleedIntervalSec;
        public int projectileApplyBleedDamagePerTick;
        public float projectileBleedDuration;

        public BleedAmmoEffect(string uiAmmoTypeTitle, GameResource requiredResource, int requiredResourceAmount, BaseAmmoEffectClass effectClass, int bleedChance, float projectileBleedIntervalSec, int projectileApplyBleedDamagePerTick, float projectileBleedDuration) : base(uiAmmoTypeTitle, requiredResource, requiredResourceAmount, effectClass)
        {
            this.bleedChance = bleedChance;
            this.projectileBleedIntervalSec = projectileBleedIntervalSec;
            this.projectileApplyBleedDamagePerTick = projectileApplyBleedDamagePerTick;
            this.projectileBleedDuration = projectileBleedDuration;
        }

        public override string GetDefaultName()
        {
            return "Bleed";
        }

        public override string GetDefaultDescription()
        {
            return "Hit enemies will bleed";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            base.OnProjectileHit(projectile, targetEntity, isCritical);

            if (Utils.ChanceCheck(bleedChance))
            {
                if (targetEntity is Character character)
                {
                    character.SetBleeding(true, Time.time + projectileBleedDuration, projectileApplyBleedDamagePerTick, projectileBleedIntervalSec);
                }
            }
        }
    }
}
