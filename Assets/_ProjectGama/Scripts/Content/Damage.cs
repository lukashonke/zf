using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>How attack types fare against armor: Content/damage.json.</summary>
    [Serializable]
    public class DamageDef
    {
        /// <summary>
        /// Armor strength formula: damage * attack type multiplier * (1 - (k * armor strength) / (1 + k * |armor strength|)).
        /// </summary>
        public float defStrengthConstant = 0.06f;

        /// <summary>More means more damage from hitting walls.</summary>
        public float collisionDamageMultiplier = 2f;

        /// <summary>
        /// Damage multiplier by the target's armor type, then the attack type: 1.5 = damage +50%, 0.5 = damage -50%.
        /// A pair that is not listed is 1.
        /// </summary>
        public Dictionary<ArmorType, Dictionary<AttackType, float>> multipliers = new Dictionary<ArmorType, Dictionary<AttackType, float>>();

        public float GetDamageMultiplier(AttackType attackType, ArmorType armorType) =>
            multipliers.TryGetValue(armorType, out var byAttack) && byAttack.TryGetValue(attackType, out var value) ? value : 1f;

        public DamageMulType GetDamageMultiplierType(AttackType attackType, ArmorType armorType)
        {
            var val = GetDamageMultiplier(attackType, armorType);

            if (val > 2.01f) return DamageMulType.HighWeakness;
            if (val > 1.51f) return DamageMulType.MediumWeakness;
            if (val > 1.01f) return DamageMulType.LowWeakness;

            if (val > 0.99f) return DamageMulType.Neutral;

            if (val > 0.66f) return DamageMulType.LowResistance;
            if (val > 0.33f) return DamageMulType.MediumResistance;

            return DamageMulType.HighResistance;
        }
    }

    public enum DamageMulType
    {
        Neutral, // 1
        HighResistance, // 0-0.25
        MediumResistance, // 0.26-0.75
        LowResistance, // 0.76-0.99

        HighWeakness, // 2.01+
        MediumWeakness, // 1.51-2
        LowWeakness // 1.01-1.5
    }
}
