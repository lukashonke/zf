namespace _ProjectGama.Scripts.Common
{
    public enum AttackType
    {
        Default,
        
        Melee,
        MeleePiercing,
        
        Arrow,
        HugeArrow,
        StoneBullet,
        IronBullet,
        Blaster,
        
        Cannon,
        
        Magic,
        
        PhysicalExplosion,
        PhysicalForce,
        
        Bleed,
        Reflected
    }

    public static class AttackTypeExtensions
    {
        public static bool IsMeleeAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Melee 
                   || attackType == AttackType.MeleePiercing;
        }
        
        public static bool IsRangedAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Arrow
                   || attackType == AttackType.StoneBullet
                   || attackType == AttackType.IronBullet
                   || attackType == AttackType.Cannon
                   || attackType == AttackType.HugeArrow
                   || attackType == AttackType.Blaster;
        }
        
        /// <summary>
        /// means this attack type is not reduced by armors
        /// </summary>
        public static bool IsStaticDamageAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Bleed
                   || attackType == AttackType.Reflected;
        }
        
        public static bool IsMagicalDamageAttackType(this AttackType attackType)
        {
            return attackType == AttackType.Magic;
        }
    }
}