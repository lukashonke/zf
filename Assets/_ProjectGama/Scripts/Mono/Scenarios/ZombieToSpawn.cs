using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public enum ZombieClass
    {
        Infected,
        Possessed,
        Zombie
    }

    public enum ZombieSubClass
    {
        Infected,
        InfectedRunner,
        InfectedArmored,
        Possessed,
        PossessedRunner,
        PossessedArmored,
        Zombie,
        ZombieRunner,
        ZombieArmored
    }

    public class ZombieToSpawn
    {
        public bool isIgnored;
        public bool wasSpawned;

        public ZombieSubClass type;

        public int count = 1;

        public float delaySec;

        public int holeIndex;

        public static GameObject GetPrefab(ZombieSubClass type)
        {
            switch (type)
            {
                case ZombieSubClass.Infected: return Gamesystem.Instance.infectedPrefab;
                case ZombieSubClass.InfectedRunner: return Gamesystem.Instance.infectedRunnerPrefab;
                case ZombieSubClass.InfectedArmored: return Gamesystem.Instance.infectedArmoredPrefab;
                case ZombieSubClass.Possessed: return Gamesystem.Instance.possessedPrefab;
                case ZombieSubClass.PossessedRunner: return null;
                case ZombieSubClass.PossessedArmored: return null;
                case ZombieSubClass.Zombie: return Gamesystem.Instance.infectedPrefab;
                case ZombieSubClass.ZombieRunner: return null;
                case ZombieSubClass.ZombieArmored: return null;
            }

            return null;
        }
    }
}
