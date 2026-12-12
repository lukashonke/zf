namespace Assets._ProjectGama.Scripts.Common
{
    /// <summary>
    /// Prefab ids are strings: an entity prefab names its own in Entity.prefabId, and content (Content/*.json) and
    /// saves refer to prefabs by it. These constants are only the ids code names; a new prefab needs none.
    /// </summary>
    public static class PrefabIds
    {
        /// <summary>No prefab: projectiles, which are pooled and never looked up by id.</summary>
        public const string Unknown = "";

        public const string AdminPlaceholder = "AdminPlaceholder";
        public const string Barracks = "Barracks";
        public const string Bed = "Bed";
        public const string CorpseStorageBox = "CorpseStorageBox";
        public const string CropField = "CropField";
        public const string Lamp = "Lamp";
        public const string LargeCorpseStorageBox = "LargeCorpseStorageBox";
        public const string LargeOven = "LargeOven";
        public const string LargeStorageBox = "LargeStorageBox";
        public const string MonsterExtractor = "MonsterExtractor";
        public const string Oven = "Oven";
        public const string ResourceCollectorAdvanced = "ResourceCollectorAdvanced";
        public const string ResourceCollectorBasic = "ResourceCollectorBasic";
        public const string StoneThinWall = "StoneThinWall";
        public const string StoneWall = "StoneWall";
        public const string StorageBox = "StorageBox";
        public const string ThinWoodenWall = "ThinWoodenWall";
        public const string WoodenDoor = "WoodenDoor";
        public const string WoodenWall = "WoodenWall";
        public const string WorkerPortal = "WorkerPortal";
        public const string WorkshopBench = "WorkshopBench";
    }

    /// <summary>What kind of thing an entity prefab is, set on its Entity; build speed upgrades and the validator use it.</summary>
    public enum EntityCategory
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
}
