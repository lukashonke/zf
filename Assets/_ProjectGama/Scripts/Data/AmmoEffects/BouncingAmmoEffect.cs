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
    public class BouncingAmmoEffect : BaseAmmoEffect
    {
        public int bleedChance;
        public float projectileBleedIntervalSec;
        public int projectileApplyBleedDamagePerTick;
        public float projectileBleedDuration;

        public override string GetDefaultName()
        {
            return "Bounce";
        }

        public override string GetDefaultDescription()
        {
            return "Ricochet from enemies";
        }

        public override void OnProjectileHit(Projectile projectile, Entity targetEntity, bool isCritical)
        {
            var rb = projectile.GetComponent<Rigidbody2D>();
            //rb.velocity = null;
            //base.OnProjectileHit(projectile, targetEntity, isCritical);

            //projectile.

        }
    }
}
