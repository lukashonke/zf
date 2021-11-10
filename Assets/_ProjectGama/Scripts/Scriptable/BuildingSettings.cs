using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    /// <summary>
    /// represents a tree of items that can be built and purchased by player (bottom bar in UI).
    /// Editable from ingame and automatically serialized into file.
    /// </summary>
    [CreateAssetMenu(fileName = "Build Settings", menuName = "Gama/Configuration/Build Settings")]
    [Title("Building Settings [developer only]", "Specifies items that can be built or purchased.")]
    public class BuildingSettings : SerializedScriptableObject
    {
        public float automaticConstructionSpeedMul = 1f;
        
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "label")]
        public BuildMenuCategory[] Items;
        
        [HideInInspector] public ILookup<PrefabIds, BuildMenuItem> ItemsLookup;
        
        [Button("Initialize building settings from code")][GUIColor(0, 1, 0)]
        public void InitDefault()
        {
            var woodenBarricade = new BuildMenuItem
            {
                id = PrefabIds.WoodenBarricade,
                label = "Wooden Barricade",
                priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1) },
                sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 0) },
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.woodenBarricade,
                    snapToTileCenter = true,
                },
                description = "Basic wall to guard against zombies. Very low strength.",
                additionalDescription = new List<string>() {},
                buildOnGround = true
            };
            var woodenBarricadeSeeThrough = new BuildMenuItem
            {
                id = PrefabIds.WoodenBarricade,
                label = "Wooden Barricade",
                priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1) },
                sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 0) },
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.woodenBarricadeSeeThroughPrefab,
                    snapToTileCenter = true,
                },
                description = "Basic barricade to slow down monsters. Soldiers and monsters can see and shoot through.",
                additionalDescription = new List<string>() {},
                buildOnGround = true
            };
            var woodenFence = new BuildMenuItem
            {
                id = PrefabIds.ThinWoodenWall,
                label = "Wooden Wall",
                priceItems = new ItemCost[] {new ItemCost(GameResource.Wood, 2)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Wood, 1)},
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.thinWoodenWall,
                    snapToTileCenter = true
                },
                description = "Thin basic wall to guard against zombies.",
                additionalDescription = new List<string>() {},
                buildOnGround = true
            };
            var woodenWall = new BuildMenuItem
            {
                id = PrefabIds.WoodenWall,
                label = "Wooden Platform",
                priceItems = new ItemCost[] {new ItemCost(GameResource.Wood, 4)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Wood, 2)},
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.woodenWallPrefab,
                    snapToTileCenter = true
                },
                description = "Wide basic wall to guard against monsters.",
                additionalDescription = new List<string>() {"can carry traps"},
                buildOnGround = true
            };
            
            var stoneFence = new BuildMenuItem
            {
                id = PrefabIds.StoneThinWall,
                label = "Stone Wall",
                priceItems = new ItemCost[] {new ItemCost(GameResource.Stone, 2)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Stone, 1)},
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.thinStoneWall,
                    snapToTileCenter = true
                },
                description = "Thin strong wall to guard against zombies.",
                additionalDescription = new List<string>() {},
                buildOnGround = true
            };
            var stoneWall = new BuildMenuItem
            {
                id = PrefabIds.StoneWall,
                label = "Stone Platform",
                priceItems = new ItemCost[] {new ItemCost(GameResource.Stone, 4)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Stone, 2)},
                action = BuildAction.Buy,
                tool = BuildTool.Line,
                entity = new TiledBuildEntity
                {
                    prefab = Gamesystem.References.stoneWallPrefab,
                    snapToTileCenter = true
                },
                description = "Wide strong wall to guard against zombies.",
                additionalDescription = new List<string>() { "can carry traps" },
                buildOnGround = true
                //iconPath = ""
                //materialPath = ""
            };

            var woodenPathway = new BuildMenuItem
            {
                id = PrefabIds.WoodenPassage,
                label = "Passage - Wooden Wall",
                hiddenInPriceSettings = true,
                priceItems = new ItemCost[] {new ItemCost(GameResource.Wood, 2)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Wood, 1)},
                action = BuildAction.Buy,
                tool = BuildTool.Rect,
                entity = new PassageBuildEntity()
                {
                    passagePrefab = null,
                    placeholder = Gamesystem.References.passagePlaceholder,
                    //tile = Gamesystem.References.stonePathFloorTile,
                    //tileType = TileType.CustomFloor,
                    encloseWith = woodenFence
                },
                description = "Creates passage surrounded by Wooden Walls.",
            };

            var stonePathway = new BuildMenuItem
            {
                id = PrefabIds.StonePassage,
                label = "Passage - Stone Wall",
                hiddenInPriceSettings = true,
                priceItems = new ItemCost[] {new ItemCost(GameResource.Stone, 2)},
                sellItems = new ItemCost[] {new ItemCost(GameResource.Stone, 1)},
                action = BuildAction.Buy,
                tool = BuildTool.Rect,
                entity = new PassageBuildEntity()
                {
                    passagePrefab = null,
                    placeholder = Gamesystem.References.passagePlaceholder,
                    tile = Gamesystem.References.stonePathFloorTile,
                    tileType = TileType.CustomFloor,
                    encloseWith = stoneWall
                },
                description = "Creates passage surrounded by Stone Walls.",
            };

            Items = new BuildMenuCategory[]
            {
                new BuildMenuCategory { label = "Walls", items = new List<BuildMenuItem>()
                {
                    //woodenPathway, 
                    //woodenBarricade, 
                    woodenBarricadeSeeThrough,
                    woodenFence, 
                    woodenWall,
                    //stonePathway,
                    stoneFence,
                    stoneWall,
                    
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.WoodenWall,
                        label = "Wooden Wall room",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 5)},
                        action = BuildAction.Buy,
                        tool = BuildTool.RectWalls,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                    },*/
                   
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.WoodenWall,
                        label = "Wooden Fence room",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1) },
                        action = BuildAction.Buy,
                        tool = BuildTool.RectWalls,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.thinWoodenWall,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                        //iconPath = ""
                        //materialPath = ""
                    },*/

                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenDoor,
                        label = "Wooden Gate",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        action = BuildAction.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.References.woodenDoor,
                            snapToTileCenter = true
                        },
                        description = "Basic gate to guard against zombies.",
                        additionalDescription = new List<string>() { },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.StoneDoor,
                        label = "Stone Gate",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 2)},
                        action = BuildAction.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.References.stoneDoor,
                            snapToTileCenter = true
                        },
                        description = "Strong gate to guard against zombies.",
                        additionalDescription = new List<string>() { },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.StoneBunker,
                        label = "Outpost",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 2)},
                        action = BuildAction.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.References.woodenBunker,
                            snapToTileCenter = true
                        },
                        description = "Soldiers can get into this building and fire through walls.",
                        additionalDescription = new List<string>() { "" },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Destroy",
                        priceItems = new ItemCost[0],
                        hiddenInPriceSettings = true,
                        action = BuildAction.DeleteStructure,
                        tool = BuildTool.Rect,
                        cursorType = CorsorType.Delete,
                        entity = new TiledBuildEntity
                        {
                        }
                    }
                }},
                new BuildMenuCategory { label = "Rooms", items = new List<BuildMenuItem>()
                {
                    /*new BuildMenuItem
                    {
                        label = "Storage",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Storage,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder
                        },
                        description = "Defined place for storing resources into storage boxes.",
                        additionalDescription = new List<string>() { "3x3", "only 1 can be defined" },
                        limitUnits = 1
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Woodcutters Hut",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.WoodcuttersHut,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Woodcutters can carry wood here.",
                        additionalDescription = new List<string>() { "2x2 + walls" },
                    },
                    new BuildMenuItem
                    {
                        label = "Mining Hut",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.MinersHut,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Miners can carry ores and stores here.",
                        additionalDescription = new List<string>() { "2x2 + walls" },
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Workshop",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Workshop,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined place for crafting basic items such as ammo.",
                        additionalDescription = new List<string>() { "3x3 + walls" },
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Worker Quarters",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.WorkerQuarters,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined space where workers will be summoned.",
                        additionalDescription = new List<string>() { "3x3 + walls" },
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Warrior Quarters",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.WarriorQuarters,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined space where soldiers will be summoned.",
                        additionalDescription = new List<string>() { "3x3 + walls" },
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Monster Extractor",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.ZombieExtractor,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined space for extracting dead monsters.",
                        additionalDescription = new List<string>() { "3x3 + walls" },
                        limitUnits = 1
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Hero Lounge",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.HeroLounge,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined space for your heroes to rest and get stronger.",
                        additionalDescription = new List<string>() { "3x3 + walls" },
                    },*/
                    /*new BuildMenuItem
                    {
                        label = "Farm",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Farm,
                            placeholder = Gamesystem.References.roomPlaceholder,
                            deletePlaceholder = Gamesystem.References.roomDeletePlaceholder,
                            encloseWith = woodenWall
                        },
                        description = "Defined space for increasing your population limit.",
                        additionalDescription = new List<string>() { "4x3 + walls" },
                    },*/
                }},
                new BuildMenuCategory { label = "Baits", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.PathBaitTileTrap,
                        label = "Monster-Friendly Floor",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.pathBaitTileTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Monsters prefer to walk on these tiles. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombiebait,
                        label = "Zombie bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.zombieBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WerewolfBait,
                        label = "Werewolf bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.werewolfBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Skeleton bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.skeletonBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Vampire bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.vampireBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Wood Demon bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.woodDemonBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieRepulsor,
                        label = "Zombie Repulsor",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.zombieRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Zombies will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WerewolfRepulsor,
                        label = "Werewolf Repulsor",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.werewolfRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Werewolves will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonRepulsor,
                        label = "Skeleton Repulsor",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.skeletonRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Skeletons will do their best to not step on this object",
                    },
                }},
                new BuildMenuCategory { label = "Buildings", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.ResourceCollectorBasic,
                        label = "Resource Collector",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.resourceCollectorBasic,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        freeUnits = 1,
                        description = "Required for harvesting Wood and Stone.",
                        additionalDescription = new List<string>() { "first one is free" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SmallObelisk,
                        label = "Obelisk",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.miniObelisk,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Extends Build Area.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Cottage,
                        label = "House",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Money, 50)}, // + gold
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.cottage,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Extends population limit",
                    },
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.WorkerPortal,
                        label = "Worker Quarters",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 200), new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.workerPortal,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Allows you to hire workers.",
                        additionalDescription = new List<string>() { "" },
                    },*/
                    new BuildMenuItem
                    {
                        id = PrefabIds.WarriorPortal,
                        label = "Barracks",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 200), new ItemCost(GameResource.Money, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.warriorPortal,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Allows you to hire soldiers.",
                        additionalDescription = new List<string>() { "" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Forge,
                        label = "Forge",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 400), new ItemCost(GameResource.Stone, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.forge,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Required for purchasing offensive upgrades.",
                        additionalDescription = new List<string>() { "" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Tavern,
                        label = "Tavern",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 400), new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Stone, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.heroPub,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Required for purchasing and upgrading Heroes.",
                        additionalDescription = new List<string>() { "" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.CentralStorage,
                        label = "Central Storage",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 400), new ItemCost(GameResource.Wood, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.centralStorage,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Required for purchasing economical upgrades.",
                        additionalDescription = new List<string>() { "" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ResourceCollectorAdvanced,
                        label = "Resource Collector II",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Stone, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.resourceCollectorAdvanced,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Required for harvesting Iron, Explosium and Monster Essence.",
                        additionalDescription = new List<string>() { "" },
                    },
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.Lamp,
                        label = "Torch",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 1)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.lampPrefab,
                        },
                        buildOnGround = true,
                        description = "Decorative lamp.",
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.Cctv,
                        label = "Eye of Vision",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.cctv,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Enables vision over large area.",
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.CctvSmall,
                        label = "Little Eye of Vision",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.cctvSmall,
                            snapToTileCenter = false
                        },
                        buildOnGround = true,
                        description = "Enables vision over small area.",
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.Bed,
                        label = "Bed",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 10)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.bed,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.HeroLounge },
                        buildOnGround = true,
                        description = "-currently unused-",
                        additionalDescription = new List<string>() { "must be built in Barracks room" },
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.Farm,
                        label = "Farm",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 50), new ItemCost(GameResource.Money, 500)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.farm,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Increases population limit.",
                        additionalDescription = new List<string>() { "TODO" },
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.MonsterExtractor,
                        label = "Monster Extractor",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 50), new ItemCost(GameResource.Money, 500)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.monsterExtractor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Required to extract essence from monsters.",
                        additionalDescription = new List<string>() { "" },
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.LargeStorageBox,
                        label = "Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 20)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.largeStorageBox,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Large Box for storing resources.",
                        additionalDescription = new List<string>() { "must be built in Storage room" },
                        freeUnits = 1,
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.CorpseStorageBox,
                        label = "Corpse Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 5), new ItemCost(GameResource.Stone, 5)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.corpseStorageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.ZombieExtractor },
                        buildOnGround = true,
                        description = "Small Box for storing dead zombies.",
                        additionalDescription = new List<string>() { "must be built in zombie morgue", "first one is free" },
                        freeUnits = 1,
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.LargeCorpseStorageBox,
                        label = "Corpse Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 10), new ItemCost(GameResource.Stone, 10)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.largeCorpseStorageBox,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Large Box for storing dead zombies.",
                        additionalDescription = new List<string>() { "must be built in storage room" },
                        freeUnits = 1,
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.StorageBox,
                        label = "Mining Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.Money, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.storageBox,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Box which can be placed anywhere for storing resources so that workers do not have to carry it all the way to the main base.",
                        additionalDescription = new List<string>() { "" },
                    },*/
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.WorkshopBench,
                        label = "Workshop Bench",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.Money, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.workshopBench,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Bench which can be used to craft simple items, such as ammo.",
                        additionalDescription = new List<string>() { "" },
                    },*/
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenFloor,
                        label = "Wooden floor",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.References.roomPlaceholder,
                            tile = Gamesystem.References.woodenFloorTile,
                            tileType = TileType.CustomFloor
                        },
                        description = "Decorative flooring.",
                    },
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.StonePath,
                        label = "Stone Path",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.References.roomPlaceholder,
                            tile = Gamesystem.References.stonePathFloorTile,
                            tileType = TileType.CustomFloor,
                        },
                        description = "Decorative flooring.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.StoneBricks,
                        label = "Stone Bricks",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.References.roomPlaceholder,
                            tile = Gamesystem.References.stoneBricksFloorTile,
                            tileType = TileType.CustomFloor
                        },
                        description = "Decorative flooring.",
                    },*/
                }},
                new BuildMenuCategory { label = "Traps", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.SolarBurner,
                        label = "Solar Burner Trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.solarBurnerTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new SolarBurnerTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotatingArrowTrap,
                        label = "Rotating Crossbow trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.rotatingArrowTrapPrefab,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new RotatingArrowTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "can rotate in wide angle", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotatingGunTrap,
                        label = "Rotating Gun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 50), new ItemCost(GameResource.Explosium, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.rotatingGunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new RotatingGunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "can rotate in wide angle", "must be built on wall platform", "loud" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ArrowTrap,
                        label = "Dual Crossbow trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 125)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.arrowTrapPrefab,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new ArrowTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "required a worker", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.MudTrap,
                        label = "Mud trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.mudTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new MudTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "must be built on ground" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WallSpikesTrap,
                        label = "Wall Spike trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 30)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.wallSpikesTrap,
                            snapToTileCenter = true
                        },
                        buildOnWallSide = true,
                        description = new WallSpikesTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "must be built on wall side" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.BallistaTrap,
                        label = "Ballista",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 300)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.ballistaTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new BallistaTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.DecoyTrap,
                        label = "Decoy Trap",
                        priceItems = new ItemCost[] {new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.DemonEssence, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.decoyTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new DecoyTrap().GetUiBriefDescription(),
                        freeUnits = 1,
                        additionalDescription = new List<string>() { "you get one for free!", "disappears when destroyed" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.CorpsePullTrap,
                        label = "Soul Extractor Trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.Stone, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.corpsePullTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new CorpsePullTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.GunTrap,
                        label = "Dual Gun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 150), new ItemCost(GameResource.Explosium, 150)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.gunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new GunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform", "loud" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ShipCannonTrap,
                        label = "Cannon trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 300), new ItemCost(GameResource.Explosium, 300)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.shipCannonTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        description = new ShipCannonTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform", "very loud" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotatingStunTrap,
                        label = "Rotating Stun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Stone, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.rotatingStunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new StunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "can rotate in wide angle", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.FlamethrowerTrap,
                        label = "Flamethrower Trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Explosium, 200), new ItemCost(GameResource.Iron, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.flamethrowerTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description =  new FlamethrowerTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform" },
                    },
                    /*new BuildMenuItem
                    {
                        id = PrefabIds.StunTrap,
                        label = "Stun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.Stone, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.stunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new StunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "every shot consumes stone ammo" },
                    },*/
                    new BuildMenuItem
                    {
                        id = PrefabIds.PushTrap,
                        label = "Push trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.pushTrap,
                            snapToTileCenter = true
                        },
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new PushTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.BearTrap,
                        label = "Bear trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Iron, 25)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.bearTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new BearTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires worker to reload" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotateChainTrap,
                        label = "Rotating chain trap",
                        priceItems = new ItemCost[] {new ItemCost(GameResource.Stone, 100), new ItemCost(GameResource.Iron, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.rotateChainTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new RotateChainTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "genius mechanism automatically reloads this trap" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.BlowupManTrap,
                        label = "Kaboom trap",
                        priceItems = new ItemCost[] {new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.DemonEssence, 50), new ItemCost(GameResource.Explosium, 30)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.blowupManTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new BlowupManTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "disappears when destroyed" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.MachinegunTrap,
                        label = "Machinegun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Iron, 300), new ItemCost(GameResource.Explosium, 400)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.machinegunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new MachinegunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform", "loud" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ShotgunTrap,
                        label = "Shotgun trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Stone, 200), new ItemCost(GameResource.Explosium, 300)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.shotgunTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new ShotgunTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "requires a worker", "must be built on wall platform", "loud" },
                    },
                }},
                new BuildMenuCategory { label = "Soldiers", setsWarriorWaypointOnRightClick = true, setsWorkerWaypointOnRightClick = true, items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.Spearman,
                        label = "Spearman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 300), new ItemCost(GameResource.Wood, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierSpearmanPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Spear)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a spear and light armor.",
                        additionalDescription = new List<string>() { "strong against weak enemies", "easily overwhelmed" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Bowman,
                        label = "Bowman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 300), new ItemCost(GameResource.Wood, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.soldierBowPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierBowPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Bow)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a bow and light armor.",
                        additionalDescription = new List<string>() { "strong versus single monsters", "silent shooting" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Knight,
                        label = "Knight",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 700), new ItemCost(GameResource.Iron, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.soldierKnightPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierKnightPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Sword)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Heavily armored soldier with a hammer.",
                        additionalDescription = new List<string>() { "strong versus multiple enemies", "slow" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Blunderbussman,
                        label = "Blunderbussman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 700), new ItemCost(GameResource.Explosium, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.soldierBlunderbussPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierBlunderbussPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Blunderbuss)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding blunderbuss and light armor.",
                        additionalDescription = new List<string>() { "slow reload", "loud shooting" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Machinegunman,
                        label = "Machinegunman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 700), new ItemCost(GameResource.Explosium, 100), new ItemCost(GameResource.Iron, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.soldierBlunderbussPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierMachinegunPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Smg)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a machinegun and light armor.",
                        additionalDescription = new List<string>() { "loud shooting" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Scientist,
                        label = "Scientist",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 1000), new ItemCost(GameResource.DemonEssence, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierMagePrefab,
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = false,
                        limitUnits = 1,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a special blaster gun shooting Monster Essence projectiles.",
                        additionalDescription = new List<string>() { "medium-loud shooting" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Worker,
                        label = "Worker",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 20), new ItemCost(GameResource.Wood, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.workerPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.workerPrefab,
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWorkerPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Worker is required for obtaining resources and handling traps.",
                        additionalDescription = new List<string>() { "weak melee attack" }, 
                    },
                }},
                new BuildMenuCategory { label = "Admin", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieCrippled,
                        label = "Crippled Zombie",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieCrippledPrefab,
                        },
                        description = "Extremely slow zombie. More like annoyance for player than challenge.",
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Weak Zombie",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieWeakPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "Slow zombie.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Zombie",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombiePrefab,
                        },
                        canBuildNearZombies = true,
                        description = "Regular zombie.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Enhanced Zombie",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieEnhancedPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "Demon-essence-enhanced zombie.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieBloater,
                        label = "Zombie Bloater",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.bloaterZombie,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.BloaterZombieEnhanced,
                        label = "Enhanced Zombie Bloater",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.bloaterZombieEnhanced,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Zombie Corpse",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieCorpsePrefab,
                        },
                        canBuildNearZombies = true,
                        description = "A corpse.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Skeleton,
                        label = "Skeleton",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.skeleton,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ArmoredSkeleton,
                        label = "Armored Skeleton",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.armoredSkeleton,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Wolf,
                        label = "Wolf",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.wolf,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Werewolf,
                        label = "Werewolf",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.werewolfPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.LycanSpreader,
                        label = "Lycan Spreader",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.lycanSpreader,
                        },
                        canBuildNearZombies = true,
                        description = "TODO",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Dryad,
                        label = "Dryad",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.dryad,
                        },
                        canBuildNearZombies = true,
                        description = "A wood demon",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Leshy,
                        label = "Leshy",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.leshyPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "A wood demon",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.DemonicLeshy,
                        label = "Demonic Leshy",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.demonicLeshyPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "A wood demon",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Vampire,
                        label = "Vampire",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.vampire,
                        },
                        canBuildNearZombies = true,
                        description = "A vampire",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Vodyanoy,
                        label = "Vodyanoy (TODO)",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.vodyanoyPrefab,
                        },
                        canBuildNearZombies = true,
                        description = "A demon",
                    },
                    new BuildMenuItem // TODO skeleton a werewolf nemaji utok
                    {
                        id = PrefabIds.Zombie,
                        hiddenInPriceSettings = true,
                        label = "Dummy",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.shootingTargetPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Delete",
                        hiddenInPriceSettings = true,
                        action = BuildAction.DeleteLiving,
                        cursorType = CorsorType.Delete,
                    }
                }},
                new BuildMenuCategory { label = "AdminHordes", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Crippled Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieCrippledPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(Gamesystem.References.zombieCrippledPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Weak Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieWeakPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(Gamesystem.References.zombieWeakPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombiePrefab,
                            onSpawnAction = go =>
                            {
                                List<GameObject> zombies = new List<GameObject>() { Gamesystem.References.zombiePrefab, Gamesystem.References.zombieFatPrefab, Gamesystem.References.zombieSkinnyPrefab };

                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(zombies[Random.Range(0, zombies.Count)], pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Demonic Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieEnhancedPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(Gamesystem.References.zombieEnhancedPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        canBuildNearZombies = true
                    },
                    
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Spearman",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierSpearmanPrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Bowman",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierBowPrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Knight",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierKnightPrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Gunman",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierBlunderbussPrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Machinegunman",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierMachinegunPrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.AdminPlaceholder,
                        label = "Scientist",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierMagePrefab,
                        },
                        canBuildNearZombies = false,
                        description = "Admin spawn soldier",
                    },
                    
                    new BuildMenuItem
                    {
                        label = "Delete",
                        hiddenInPriceSettings = true,
                        action = BuildAction.DeleteLiving,
                        cursorType = CorsorType.Delete,
                    }
                }}
            };
            
            ItemsLookup = Items.SelectMany(s => s.items).ToLookup(s => s.id);

            foreach (BuildMenuItem item in Items.SelectMany(s =>s.items))
            {
                var costs = Gamesystem.Instance.priceSettings.GetCosts(item.id);
                if (costs != null)
                {
                    item.priceItems = costs.buyCosts.ToArray();
                    item.sellItems = costs.sellReceive.ToArray();
                    item.buildDuration = Gamestatus.Instance.GetItemBuildDuration(item.id);
                }
            }
        }

    }
}
