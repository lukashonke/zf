using System;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum ZombieClass // TODO rename to monster class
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
        public static bool IsZombieType(this ZombieClass zombieClass)
        {
            switch (zombieClass)
            {
                case ZombieClass.ZombieCrippled:
                case ZombieClass.ZombieWeak:
                case ZombieClass.Zombie:
                case ZombieClass.ZombieEnhanced:
                    return true;
                default:
                    return false;
            }
        }
    }
}