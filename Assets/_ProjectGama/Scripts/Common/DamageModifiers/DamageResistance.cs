using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;

namespace Assets._ProjectGama.Scripts.Common.DamageModifiers
{
    public class DamageResistance : DamageModifier
    {
        private readonly float resistance;

        public DamageResistance(float validUntil, float resistance) : base(validUntil)
        {
            this.resistance = resistance;
        }

        public override void ApplyReceivedDamage(ref int damage, bool isCritical, AttackType attackType, Entity receiver, Entity dealer)
        {
            var resistedDamage = (int) (damage * resistance);

            damage -= resistedDamage;
        }
    }
}
