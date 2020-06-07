using System;
using Pathfinding;

namespace Assets.Scenes.Scripts.Gamesettings
{
    [Serializable]
    public class Settings
    {
        public ZombieSettings zombie;
        public SoldierSettings soldier;
        public PossessedSettings possessed;

        public PathfindingSettings pathfinding;
    }

    [Serializable]
    public class PathfindingSettings
    {
        public uint PenaltyPerClaimedNode = 100;
        public uint PenaltyReducePerClaimed = 100 * 10;
    }

    [Serializable]
    public class SoldierSettings
    {
        public int hp;
        public float speed;
    }

    [Serializable]
    public class ZombieSettings
    {
        public int hp;
        public float speed;
    }

    [Serializable]
    public class PossessedSettings
    {
        public int hp;
        public float speed;
    }
}
