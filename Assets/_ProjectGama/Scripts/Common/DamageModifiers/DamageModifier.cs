using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common.DamageModifiers
{
    public abstract class DamageModifier
    {
        private readonly float validUntil;

        public DamageModifier(float validUntil)
        {
            this.validUntil = validUntil;
        }

        public abstract void ApplyReceivedDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer);

        public bool IsValid()
        {
            return validUntil > Time.time;
        }
    }
}
