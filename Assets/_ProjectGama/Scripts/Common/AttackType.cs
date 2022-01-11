namespace _ProjectGama.Scripts.Common
{
    public enum AttackType
    {
        Default = 0,
        
        MeleeSmashing = 1,
        MeleePiercing = 2,
        
        Arrow = 3, // 
        StoneBullet = 5, // basic stone round bullets
        IronBullet = 6, // advanced high speed penetration bullets
        MonsterEssenceBlaster = 7, // 
        
        SiegePiercing = 4, // ballista
        SiegeCrushing = 8, // cannon
        
        Magic = 9,
        
        PhysicalExplosion = 10,
        PhysicalForce = 11,
        
        Bleed = 12, // damage caused by bleeding
        Reflected = 13, // damage was reflected by some shield
        
        Heat = 14,
        Cold = 15,

        Stun = 16,
        
        /// <summary>
        /// Special type of damage which deals damage equal to percent of targets HP, eg. value 100 of this attack type deals 10% worth of enemy HP
        /// </summary>
        PercentualDamage = 17,
        
        Poison = 18,
        
        SilverBullet = 19,
    }

    public static class AttackTypeExtensions
    {
        public static bool IsMeleeAttackType(this AttackType attackType)
        {
            return attackType == AttackType.MeleeSmashing 
                   || attackType == AttackType.MeleePiercing;
        }
        
        public static bool IsRangedAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Arrow
                   || attackType == AttackType.StoneBullet
                   || attackType == AttackType.IronBullet
                   || attackType == AttackType.SiegeCrushing
                   || attackType == AttackType.SiegePiercing
                   || attackType == AttackType.MonsterEssenceBlaster
                   || attackType == AttackType.Stun;
        }
        
        /// <summary>
        /// means this attack type is not reduced by armors
        /// </summary>
        public static bool IsStaticDamageAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Reflected;
        }
        
        public static bool IsMagicalDamageAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Magic;
        }
    }
}