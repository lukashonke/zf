using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;

namespace _ProjectGama.Scripts.Data.DamageModifiers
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
            if (!attackType.IsMagicalDamageAttackType())
            {
                var resistedDamage = (int)(damage * resistance);

                damage -= resistedDamage;
            }
        }
    }
}
