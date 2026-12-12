using System;
using Pathfinding.Ionic.Zip;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum PrefabIds
    {
        Unknown = 0,
        WoodenWall = 1,
        ArrowTrap = 2,

        ZombieSpawner = 3,

        Zombie = 4,
        Possessed = 5,

        Soldier = 6,
        Worker = 7,

        ZombieBait = 8,
        WoodenDoor = 9,

        Tree = 10,
        Lamp = 11,

        ShootingTarget = 12,
        AmmoBox = 13,

        Infected = 14,
        InfectedRunner = 15,
        InfectedArmored = 16,

        StorageBox = 17,
        LargeStorageBox = 18,

        TreeResource = 19,
        StoneResource = 20,

        LargeWoodStorageBox = 21,
        LargeCorpseStorageBox = 22,

        Cctv = 23,
        BlockedPath = 24,

        SpreadArrowTrap = 25,
        MudTrap = 26,
        WallSpikesTrap = 27,
        PushTrap = 28,
        RotateChainTrap = 29,

        WorkshopBench = 30,
        DefaultArrowResource = 31,

        ThinWoodenWall = 32,

        StoneRock = 33,
        ExplosiumRock = 34,

        ExplosiumResource = 35,
        DefaultStoneBulletResource = 36,

        StoneWall = 37,
        Werewolf = 38,
        ArmoredSkeleton = 39,

        FoodResource = 40,
        DemonEssenceResource = 41,

        Bed = 42,
        Barracks = 43,
        FruitBush = 44,
        CropField = 45,

        Oven = 46,

        WheatResource = 47,
        GunTrap = 48,
        CctvSmall = 49,

        CorpseStorageBox = 50,
        StoneBricks = 51,
        StonePath = 52,

        Spearman = 53,
        Bowman = 54,
        Crossbowman = 55,
        Gunman = 56,
        Knight = 57,
        Machinegunman = 58,
        BlowupManTrap = 59,

        ZombieEnhanced = 60,
        ZombieFat = 61,
        ZombieSkinny = 62,

        WerewolfBait = 63,
        SkeletonBait = 64,

        ZombieWeak = 65,
        Scientist = 66,
        WoodenBarricade = 67,

        ZombiePathVisualiser = 68,
        DecoyTrap = 69,

        MonsterExtractor = 70,

        CorpseResource = 71,
        StunTrap = 72,

        ZombieRepulsor = 73,
        WerewolfRepulsor = 74,
        SkeletonRepulsor = 75,
        ShipCannonTrap = 76,
        SoulExtractorTrap = 77,

        ZombieFatWeak = 78,
        ZombieSkinnyWeak = 79,

        ZombieFatEnhanced = 80,
        ZombieSkinnyEnhanced = 81,

        ZombieBloater = 82,
        BearTrap = 83,
        StoneDoor = 84,

        WorkerPortal = 85,

        PiercingArrowResource = 86,
        PiercingStoneBulletResource = 87,

        WoodenPassage = 88,
        StonePassage = 89,

        RotatingArrowTrap = 90,
        RotatingGunTrap = 91,
        RotatingStunTrap = 92,

        WoodenFloor = 93,
        BaseCenter = 94,
        BaseCenterCctv = 95,
        
        ZombieCrippled = 96,
        ZombieSkinnyCrippled = 97,
        ZombieFatCrippled = 98,

		Leshy = 99,
        Vodyanoy = 100,

		ZombieHouse = 101,
        StrongZombieHouse = 102,
        
        Farm = 103,
        
        Stairs = 104,
        WoodenBunker = 105,
        
        StoneThinWall = 106,
        
        StoneBunker = 107,
        
        TreasureChest = 108,
        
        Tree2 = 109,
        DeadTree = 110,
        
        IronResource = 111,
        Skeleton = 112,
        BloaterZombie = 113,
        Wolf = 114,
        Vampire = 115,
        Dryad = 116,
        
        IronRock = 117,
        BloaterZombieEnhanced = 118,
        
        LycanSpreader = 119,
        
        DemonicLeshy = 120,
        
        VampireBait = 121,
        WoodDemonBait = 122,
        
        BallistaTrap = 123,

        Cottage = 124,
        SmallObelisk = 125,
        CentralStorage = 126,
        Forge = 127,
        Tavern = 128,
        ResourceCollectorBasic = 129,
        ResourceCollectorAdvanced = 130,
        SolarBurner = 131,
        VanDinci = 132,
        FlamethrowerTrap = 133,
        
        MachinegunTrap = 134,
        ShotgunTrap = 135,
        
        
        AdminPlaceholder = 136,
        
        ZombiePathBait = 137,
        ZombiePathBaitTile = 138,
        HealingWell = 139,
        
        ZombieBloaterWeak = 140,       
        VeryStrongZombieHouse = 141,
        
        SkeletonPathBait = 142,
        SkeletonPathBaitTile = 143,
        WerewolfPathBait = 144,
        WerewolfPathBaitTile = 145,
        VampirePathBait = 146,
        VampirePathBaitTile = 147,
        WoodDemonPathBait = 148,
        WoodDemonPathBaitTile = 149,
        
        SkeletonPathVisualiser = 150,
        WerewolfPathVisualiser = 151,
        VampirePathVisualiser = 152,
        WoodDemonPathVisualiser = 153,
        
        VodyanoyMiniBoss = 154,
        
        VampireRepulsor = 155,
        WoodDemonRepulsor = 156,

        // Variants that shared the id of the prefab they copy; each keeps that prefab's kind and texts.
        InvincibleZombie = 157,
        ZombieCorpse = 158,
        WorkerAdvanced = 159,
        WorkerBag = 160,
        WoodenBarricadeSolid = 161,
        WoodenBarricadeAttackableAutomatically = 162,
        Tree3 = 163,
        LargeOven = 164,
        BaseCenterHen = 165,
        WoodenTower = 166,
    } // pro lepsi mergovani, na konci radku vzdy carku

    public enum PrefabIdType
    {
        Unknown,
        Worker,
        Soldier,
        Trap,
        Wall,
        Building,
        Monster,
        Bait
    }

    public static class PrefabIdsUtils
    {
        public static PrefabIdType GetPrefabIdType(this PrefabIds id)
        {
            switch (id)
            {
                case PrefabIds.Worker:
                case PrefabIds.WorkerAdvanced:
                case PrefabIds.WorkerBag:
                    return PrefabIdType.Worker;
                case PrefabIds.Bowman:
                case PrefabIds.Spearman:
                case PrefabIds.Knight:
                case PrefabIds.Gunman:
                case PrefabIds.Machinegunman:
                case PrefabIds.Scientist:
                case PrefabIds.VanDinci:
                    return PrefabIdType.Soldier;
                case PrefabIds.StoneBunker:
                case PrefabIds.StoneDoor:
                case PrefabIds.StonePassage:
                case PrefabIds.StoneWall:
                case PrefabIds.StoneThinWall:
                case PrefabIds.WoodenBarricade:
                case PrefabIds.WoodenBarricadeSolid:
                case PrefabIds.WoodenBarricadeAttackableAutomatically:
                case PrefabIds.WoodenBunker:
                case PrefabIds.WoodenTower:
                case PrefabIds.WoodenDoor:
                case PrefabIds.WoodenWall:
                case PrefabIds.ThinWoodenWall:
                case PrefabIds.WoodenPassage:
                    return PrefabIdType.Wall;
                case PrefabIds.Cottage:
                case PrefabIds.ResourceCollectorBasic:
                case PrefabIds.ResourceCollectorAdvanced:
                case PrefabIds.Forge:
                case PrefabIds.CentralStorage:
                case PrefabIds.BaseCenter:
                case PrefabIds.BaseCenterHen:
                case PrefabIds.Tavern:
                case PrefabIds.HealingWell:
                case PrefabIds.SmallObelisk:
                case PrefabIds.Barracks:
                case PrefabIds.WorkerPortal:
                    return PrefabIdType.Building;
                case PrefabIds.ArrowTrap:
                case PrefabIds.BallistaTrap:
                case PrefabIds.BearTrap:
                case PrefabIds.DecoyTrap:
                case PrefabIds.FlamethrowerTrap:
                case PrefabIds.GunTrap:
                case PrefabIds.MachinegunTrap:
                case PrefabIds.MudTrap:
                case PrefabIds.PushTrap:
                case PrefabIds.ShotgunTrap:
                case PrefabIds.StunTrap:
                case PrefabIds.BlowupManTrap:
                case PrefabIds.RotateChainTrap:
                case PrefabIds.RotatingArrowTrap:
                case PrefabIds.RotatingGunTrap:
                case PrefabIds.RotatingStunTrap:
                case PrefabIds.ShipCannonTrap:
                case PrefabIds.SpreadArrowTrap:
                case PrefabIds.WallSpikesTrap:
                case PrefabIds.SoulExtractorTrap:
                    return PrefabIdType.Trap;
                case PrefabIds.ZombiePathBait: 
                case PrefabIds.SkeletonPathBait:
                case PrefabIds.WerewolfPathBait:
                case PrefabIds.VampirePathBait:
                case PrefabIds.ZombiePathBaitTile:
                case PrefabIds.WoodDemonPathBait:
                case PrefabIds.SkeletonPathBaitTile:
                case PrefabIds.WerewolfPathBaitTile:
                case PrefabIds.VampirePathBaitTile:
                case PrefabIds.WoodDemonPathBaitTile:
                    
                case PrefabIds.SkeletonBait:
                case PrefabIds.VampireBait:
                case PrefabIds.WerewolfBait:
                case PrefabIds.WoodDemonBait:
                case PrefabIds.ZombieBait:
                    return PrefabIdType.Bait;
                case PrefabIds.Zombie:
                case PrefabIds.InvincibleZombie:
                case PrefabIds.ZombieCorpse:
                case PrefabIds.Possessed:
                case PrefabIds.ShootingTarget:
                case PrefabIds.Infected:
                case PrefabIds.InfectedRunner:
                case PrefabIds.InfectedArmored:
                case PrefabIds.Werewolf:
                case PrefabIds.ArmoredSkeleton:
                case PrefabIds.ZombieEnhanced:
                case PrefabIds.ZombieFat:
                case PrefabIds.ZombieSkinny:
                case PrefabIds.ZombieWeak:
                case PrefabIds.ZombieFatWeak:
                case PrefabIds.ZombieSkinnyWeak:
                case PrefabIds.ZombieFatEnhanced:
                case PrefabIds.ZombieSkinnyEnhanced:
                case PrefabIds.ZombieBloater:
                case PrefabIds.ZombieCrippled:
                case PrefabIds.ZombieSkinnyCrippled:
                case PrefabIds.ZombieFatCrippled:
                case PrefabIds.Leshy:
                case PrefabIds.Vodyanoy:
                case PrefabIds.Skeleton:
                case PrefabIds.BloaterZombie:
                case PrefabIds.Wolf:
                case PrefabIds.Vampire:
                case PrefabIds.Dryad:
                case PrefabIds.BloaterZombieEnhanced:
                case PrefabIds.LycanSpreader:
                case PrefabIds.DemonicLeshy:
                case PrefabIds.ZombieBloaterWeak:
                    return PrefabIdType.Monster;
            }

            return PrefabIdType.Unknown;
        }
    }
}