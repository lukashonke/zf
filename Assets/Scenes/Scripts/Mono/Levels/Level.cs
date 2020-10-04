using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Levels
{
    public interface ILevel
    {
        bool IsFinished();

        bool CanSkipToDay();

        void OnNight();

        void OnCommand(string s);
    }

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
