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
using Assets._ProjectGama.Scripts.Mono.Scenarios;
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
            var woodenWall = new BuildMenuItem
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
                description = "Basic wall to protect against monsters.",
                additionalDescription = new List<string>() {},
                buildOnGround = true
            };
            /*var woodenWall = new BuildMenuItem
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
            };*/
            
            var stoneWall = new BuildMenuItem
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
                description = "More durable wall which also makes monsters less likely to decide to claw their way through it.",
                additionalDescription = new List<string>() {},
                buildOnGround = true,
                upgrades = new List<PrefabIds>() {PrefabIds.ThinWoodenWall}
            };
            /*var stoneWall = new BuildMenuItem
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
            };*/

            Items = new BuildMenuCategory[]
            {
                new BuildMenuCategory { label = "Walls", items = new List<BuildMenuItem>()
                {
                    woodenWall, 
                    //woodenWall,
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
                        description = "Basic gate to guard against monsters.",
                        additionalDescription = new List<string>() { },
                        upgrades = new List<PrefabIds>() {PrefabIds.ThinWoodenWall, PrefabIds.WoodenWall, PrefabIds.StoneThinWall, PrefabIds.StoneWall },
                        buildOnGround = true
                    },
                    woodenBarricadeSeeThrough,
                    stoneWall,
                    //stoneWall,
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
                        description = "Strong gate to guard against monsters.",
                        additionalDescription = new List<string>() { },
                        buildOnGround = true,
                        upgrades = new List<PrefabIds>() {PrefabIds.WoodenDoor, PrefabIds.ThinWoodenWall, PrefabIds.WoodenWall, PrefabIds.StoneThinWall, PrefabIds.StoneWall }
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
                        ignoreNearbyMonstersChecks = true,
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
                }},
                new BuildMenuCategory { label = "Baits", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombiePathBait,
                        label = "Path Bait (Zombie)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.zombiePathBaitTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Monsters prefer to walk near this trap. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WerewolfPathBait,
                        label = "Path Bait (Werewolf)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.werewolfPathBaitTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Monsters prefer to walk near this trap. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonPathBait,
                        label = "Path Bait (Skeleton)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.skeletonPathBaitTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Monsters prefer to walk near this trap. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.VampirePathBait,
                        label = "Path Bait (Vampire)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.vampirePathBaitTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Monsters prefer to walk near this trap. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodDemonPathBait,
                        label = "Path Bait (Wood Demon)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 10)},
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.woodDemonPathBaitTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Monsters prefer to walk near this trap. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieBait,
                        label = "Attack Bait (Zombie)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.zombieBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Zombies will attack this bait. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WerewolfBait,
                        label = "Attack Bait (Werewolf)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.werewolfBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Werewolves will attack this bait. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Attack Bait (Skeleton)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.skeletonBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Skeletons will attack this bait. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Attack Bait (Vampire)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.vampireBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Vampires will attack this bait. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonBait,
                        label = "Attack Bait (Wood Demon)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200) },
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.woodDemonBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Wooden Demons will attack this bait. Use this to control their movement.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieRepulsor,
                        label = "Repulsor (Zombie)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.zombieRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Zombies will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WerewolfRepulsor,
                        label = "Repulsor (Werewolf)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.werewolfRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Werewolves will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SkeletonRepulsor,
                        label = "Repulsor (Skeleton)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.skeletonRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Skeletons will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.VampireRepulsor,
                        label = "Repulsor (Vampire)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.vampireRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Vampires will do their best to not step on this object",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodDemonRepulsor,
                        label = "Repulsor (Wood Demon)",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.woodDemonRepulsor,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        ignoreNearbyMonstersChecks = true,
                        description = "Wood Demons will do their best to not step on this object",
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
                        id = PrefabIds.Barracks,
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
                        description = "DOES NOT DO ANYTHING YET! Required for purchasing and upgrading Heroes.",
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
                        ignoreNearbyMonstersChecks = true,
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "can rotate in wide angle", "must be built on wall" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "can rotate in wide angle", "must be built on wall" },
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
                        ignoreNearbyMonstersChecks = true,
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
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "must be built on wall side" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SoulExtractorTrap,
                        label = "Soul Extractor Trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50), new ItemCost(GameResource.Stone, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.corpsePullTrap,
                            snapToTileCenter = true
                        },
                        material = Gamesystem.References.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "can rotate in wide angle", "must be built on wall", "noisy - attracts monsters" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall", "noisy - attracts monsters" },
                    },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() {  },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotateChainTrap,
                        label = "Rotating Chain trap",
                        priceItems = new ItemCost[] {new ItemCost(GameResource.Stone, 100), new ItemCost(GameResource.Iron, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.References.rotateChainTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Deals damage to nearby enemies.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() {  },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "you get one for free!", "disappears when destroyed" },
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
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall", "very loud" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall" },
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
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "explodes when destroyed" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall", "noisy - attracts monsters" },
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
                        requiredStructures = new List<Type>() { typeof(Wall), typeof(DynamicSpriteWall) },
                        ignoreNearbyMonstersChecks = true,
                        placeWallBelowItem = woodenWall,
                        additionalDescription = new List<string>() { "must be built on wall", "noisy - attracts monsters" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.HealingWell,
                        label = "Healing Well",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.healingWell,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Heals nearby soldiers.",
                        additionalDescription = new List<string>() { "" },
                    },
                }},
                new BuildMenuCategory { label = "Soldiers", setsWarriorWaypointOnRightClick = true, setsWorkerWaypointOnRightClick = true, items = new List<BuildMenuItem>()
                {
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
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetSoldierType(SoldierType.Bowman)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a bow and light armor.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "strong versus single monsters", "fast and silent" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Spearman,
                        label = "Spearman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 300), new ItemCost(GameResource.Wood, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierSpearmanPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetSoldierType(SoldierType.Spearman)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a spear and light armor.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "strong against weak enemies", "easily overwhelmed" }, 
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
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetSoldierType(SoldierType.Knight)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Heavily armored soldier with a hammer.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "tanky versus multiple enemies", "very slow" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Gunman,
                        label = "Gunman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 700), new ItemCost(GameResource.Explosium, 50)},
                        //priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.References.soldierBlunderbussPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.soldierBlunderbussPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetSoldierType(SoldierType.Gunman)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding blunderbuss and light armor.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "strong ranged damage", "noisy - attracts monsters" }, 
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
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetSoldierType(SoldierType.Machinegunman)
                        },
                        buildOnGround = true,
                        //requiredRooms = new List<RoomType> {RoomType.Barracks },
                        spawnAtWarriorPortal = true,
                        consumesPopulationLimit = true,
                        builtWithoutPosition = true,
                        description = "Soldier wielding a machinegun and light armor.",
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "strong ranged damage", "noisy - attracts monsters" },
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
                        ignoreNearbyMonstersChecks = true,
                        additionalDescription = new List<string>() { "TODO" },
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
                        description = "Worker is required for obtaining resources.",
                        ignoreNearbyMonstersChecks = true,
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
                        ignoreBuildChecks = true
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
                        description = "Demon-essence-enhanced zombie.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieBloaterWeak,
                        label = "Weak Zombie Bloater",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.bloaterZombieWeak,
                        },
                        ignoreBuildChecks = true,
                        description = "TODO",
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true,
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
                        ignoreBuildChecks = true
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
                        label = "100 Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieCrippledPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 100; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(Gamesystem.References.zombieCrippledPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        ignoreBuildChecks = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "10 Aggressive Zombies",
                        hiddenInPriceSettings = true,
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.References.zombieSkinnyPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    var z = Gamesystem.CreateObject(Gamesystem.References.zombieSkinnyPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                    z.GetZombie().SetScriptedBehaviour(new AttackWaveGroupBehaviourStep()
                                    {
                                        behaviour = AttackWaveGroupBehaviour.MoveToPlayer
                                    });
                                }
                                
                                go.GetZombie().SetScriptedBehaviour(new AttackWaveGroupBehaviourStep()
                                {
                                    behaviour = AttackWaveGroupBehaviour.MoveToPlayer
                                });
                            }
                        },
                        ignoreBuildChecks = true
                    },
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
                        ignoreBuildChecks = true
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
                        ignoreBuildChecks = true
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
                        ignoreBuildChecks = true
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
                        ignoreBuildChecks = true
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                        ignoreBuildChecks = true,
                        buildDuration = 0,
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
                    item.buildDuration = Gamestatus.Instance.GetBaseItemBuildDuration(item.id);
                }
            }
        }

    }
}
