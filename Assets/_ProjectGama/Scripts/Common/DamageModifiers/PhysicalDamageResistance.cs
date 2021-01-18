using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Common.DamageModifiers
{
    public class PhysicalDamageResistance : DamageModifier
    {
        private readonly float resistance;

        public PhysicalDamageResistance(float validUntil, float resistance) : base(validUntil)
        {
            this.resistance = resistance;
        }

        public override void ApplyReceivedDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            if (attackType == AttackType.Melee || attackType == AttackType.Ranged ||
                attackType == AttackType.PhysicalExplosion)
            {
                var resistedDamage = (int)(damage * resistance);

                damage -= resistedDamage;
            }
        }
    }
}
