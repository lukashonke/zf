using System;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum MonsterClass // TODO rename to monster class
    {
        ZombieCrippled,
        ZombieWeak,
        Zombie,
        ZombieEnhanced,
        Werewolf,
        Skeleton,
        Vampire,
        WoodDemon,
        Demon
    }
    
    public static class MonsterClassExtensions
    {
        public static bool IsZombieType(this MonsterClass monsterClass)
        {
            switch (monsterClass)
            {
                case MonsterClass.ZombieCrippled:
                case MonsterClass.ZombieWeak:
                case MonsterClass.Zombie:
                case MonsterClass.ZombieEnhanced:
                    return true;
                default:
                    return false;
            }
        }
    }
}