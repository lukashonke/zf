using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public enum ZombieClass
    {
        Infected,
        Possessed,
        Zombie
    }

    public enum ZombieType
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

        public ZombieType type;

        public int count = 1;

        public float delaySec;

        public int holeIndex;

        public static GameObject GetPrefab(ZombieType type)
        {
            switch (type)
            {
                case ZombieType.Infected: return Gamesystem.Instance.infectedPrefab;
                case ZombieType.InfectedRunner: return Gamesystem.Instance.infectedRunnerPrefab;
                case ZombieType.InfectedArmored: return Gamesystem.Instance.infectedArmoredPrefab;
                case ZombieType.Possessed: return Gamesystem.Instance.possessedPrefab;
                case ZombieType.PossessedRunner: return null;
                case ZombieType.PossessedArmored: return null;
                case ZombieType.Zombie: return Gamesystem.Instance.infectedPrefab;
                case ZombieType.ZombieRunner: return null;
                case ZombieType.ZombieArmored: return null;
            }

            return null;
        }
    }
}
