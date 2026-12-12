using System;
using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Common
{
    /// <summary>
    /// Prefab ids were a numbered enum until December 2026, and saves from then hold the numbers. This table maps each
    /// old number to the id that replaced it. It is frozen: never edit or extend it.
    /// </summary>
    public static class LegacyPrefabIds
    {
        private static readonly string[] ByNumber =
        {
            "Unknown", "WoodenWall", "ArrowTrap", "ZombieSpawner", "Zombie", "Possessed",
            "Soldier", "Worker", "ZombieBait", "WoodenDoor", "Tree", "Lamp",
            "ShootingTarget", "AmmoBox", "Infected", "InfectedRunner", "InfectedArmored", "StorageBox",
            "LargeStorageBox", "TreeResource", "StoneResource", "LargeWoodStorageBox", "LargeCorpseStorageBox", "Cctv",
            "BlockedPath", "SpreadArrowTrap", "MudTrap", "WallSpikesTrap", "PushTrap", "RotateChainTrap",
            "WorkshopBench", "DefaultArrowResource", "ThinWoodenWall", "StoneRock", "ExplosiumRock", "ExplosiumResource",
            "DefaultStoneBulletResource", "StoneWall", "Werewolf", "ArmoredSkeleton", "FoodResource", "DemonEssenceResource",
            "Bed", "Barracks", "FruitBush", "CropField", "Oven", "WheatResource",
            "GunTrap", "CctvSmall", "CorpseStorageBox", "StoneBricks", "StonePath", "Spearman",
            "Bowman", "Crossbowman", "Gunman", "Knight", "Machinegunman", "BlowupManTrap",
            "ZombieEnhanced", "ZombieFat", "ZombieSkinny", "WerewolfBait", "SkeletonBait", "ZombieWeak",
            "Scientist", "WoodenBarricade", "ZombiePathVisualiser", "DecoyTrap", "MonsterExtractor", "CorpseResource",
            "StunTrap", "ZombieRepulsor", "WerewolfRepulsor", "SkeletonRepulsor", "ShipCannonTrap", "SoulExtractorTrap",
            "ZombieFatWeak", "ZombieSkinnyWeak", "ZombieFatEnhanced", "ZombieSkinnyEnhanced", "ZombieBloater", "BearTrap",
            "StoneDoor", "WorkerPortal", "PiercingArrowResource", "PiercingStoneBulletResource", "WoodenPassage", "StonePassage",
            "RotatingArrowTrap", "RotatingGunTrap", "RotatingStunTrap", "WoodenFloor", "BaseCenter", "BaseCenterCctv",
            "ZombieCrippled", "ZombieSkinnyCrippled", "ZombieFatCrippled", "Leshy", "Vodyanoy", "ZombieHouse",
            "StrongZombieHouse", "Farm", "Stairs", "WoodenBunker", "StoneThinWall", "StoneBunker",
            "TreasureChest", "Tree2", "DeadTree", "IronResource", "Skeleton", "BloaterZombie",
            "Wolf", "Vampire", "Dryad", "IronRock", "BloaterZombieEnhanced", "LycanSpreader",
            "DemonicLeshy", "VampireBait", "WoodDemonBait", "BallistaTrap", "Cottage", "SmallObelisk",
            "CentralStorage", "Forge", "Tavern", "ResourceCollectorBasic", "ResourceCollectorAdvanced", "SolarBurner",
            "VanDinci", "FlamethrowerTrap", "MachinegunTrap", "ShotgunTrap", "AdminPlaceholder", "ZombiePathBait",
            "ZombiePathBaitTile", "HealingWell", "ZombieBloaterWeak", "VeryStrongZombieHouse", "SkeletonPathBait", "SkeletonPathBaitTile",
            "WerewolfPathBait", "WerewolfPathBaitTile", "VampirePathBait", "VampirePathBaitTile", "WoodDemonPathBait", "WoodDemonPathBaitTile",
            "SkeletonPathVisualiser", "WerewolfPathVisualiser", "VampirePathVisualiser", "WoodDemonPathVisualiser", "VodyanoyMiniBoss", "VampireRepulsor",
            "WoodDemonRepulsor", "InvincibleZombie", "ZombieCorpse", "WorkerAdvanced", "WorkerBag", "WoodenBarricadeSolid",
            "WoodenBarricadeAttackableAutomatically", "Tree3", "LargeOven", "BaseCenterHen", "WoodenTower",
        };

        /// <summary>The id of an old PrefabIds number; 0 is no prefab ("").</summary>
        public static string Name(long number)
        {
            if (number < 0 || number >= ByNumber.Length)
                throw new ArgumentOutOfRangeException(nameof(number), number, $"No prefab had the number {number}; the old numbers ran from 0 to {ByNumber.Length - 1}.");
            return number == 0 ? PrefabIds.Unknown : ByNumber[number];
        }
    }

    /// <summary>Reads a prefab id that an old save wrote as its PrefabIds number, or a current string id.</summary>
    public class LegacyPrefabIdJsonConverter : JsonConverter<string>
    {
        public override void WriteJson(JsonWriter writer, string value, JsonSerializer serializer) => writer.WriteValue(value);

        public override string ReadJson(JsonReader reader, Type objectType, string existingValue, bool hasExistingValue, JsonSerializer serializer) =>
            reader.TokenType == JsonToken.Integer ? LegacyPrefabIds.Name(Convert.ToInt64(reader.Value)) : (string) reader.Value;
    }
}
