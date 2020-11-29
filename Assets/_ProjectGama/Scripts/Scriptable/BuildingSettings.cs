using System;
using System.Collections.Generic;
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
    public class BuildingSettings : SerializedScriptableObject
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "label")]
        public BuildMenuCategory[] Items;

        [Button]
        public void InitDefault()
        {
            Items = new BuildMenuCategory[]
            {
                new BuildMenuCategory { label = "Structures", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenWall,
                        label = "Wooden Wall",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1) },
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                        //iconPath = ""
                        //materialPath = ""
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenWall,
                        label = "Wooden Wall room",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        action = BuildAction.Buy,
                        tool = BuildTool.RectWalls,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenWall,
                        label = "Wooden Fence",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 1) },
                        action = BuildAction.Buy,
                        tool = BuildTool.Line,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.thinWoodenWall,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                        //iconPath = ""
                        //materialPath = ""
                    },
                    new BuildMenuItem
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
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WoodenDoor,
                        label = "Wooden Gate",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 2)},
                        action = BuildAction.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenDoor,
                            snapToTileCenter = true
                        },
                        description = "Basic wall to guard against zombies.",
                        additionalDescription = new List<string>() { "can be breached by zombies" },
                    },
                    new BuildMenuItem
                    {
                        label = "Destroy",
                        priceItems = new ItemCost[0],
                        action = BuildAction.DeleteStructure,
                        tool = BuildTool.Rect,
                        entity = new TiledBuildEntity
                        {
                        }
                    }
                }},
                new BuildMenuCategory { label = "Rooms", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Barracks",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Barracks,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            //deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Storage",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Storage,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        },
                        description = "Defined space for storing resources into storage boxes.",
                        additionalDescription = new List<string>() { "only 1 can be defined" },
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie Morgue",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.ZombieStorage,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        },
                        description = "Defined space for storing dead zombies into storage boxes.",
                        additionalDescription = new List<string>() { "only 1 can be defined" },
                    },
                    new BuildMenuItem
                    {
                        label = "Workshop",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Workshop,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        },
                        description = "Various items can be crafted here.",
                    },
                }},
                new BuildMenuCategory { label = "Decorations", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Wooden floor",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.woodenFloorTile,
                            tileType = TileType.CustomFloor
                        },
                        description = "Decorative flooring.",
                    },
                    new BuildMenuItem
                    {
                        label = "Stone Path",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.stonePathFloorTile,
                            tileType = TileType.CustomFloor
                        },
                        description = "Decorative flooring.",
                    },
                    new BuildMenuItem
                    {
                        label = "Concrete floor",
                        action = BuildAction.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.concreteFloorTile,
                            tileType = TileType.CustomFloor
                        },
                        description = "Decorative flooring.",
                    },
                }},
                new BuildMenuCategory { label = "Objects", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.Lamp,
                        label = "Lamp",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.lampPrefab,
                        },
                        buildOnGround = true,
                        description = "Decorative lamp.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Cctv,
                        label = "Battery CCTV",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200), new ItemCost(GameResource.Wood, 5)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.cctv,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        
                        description = "Enables vision over area. Runs on batteries so electricity is not needed.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.StorageBox,
                        label = "Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.storageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.Storage },
                        buildOnGround = true,
                        description = "Small Box for storing resources.",
                        additionalDescription = new List<string>() { "must be built in storage room" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.LargeStorageBox,
                        label = "Large Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 150)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeStorageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.Storage },
                        buildOnGround = true,
                        description = "Large Box for storing resources.",
                        additionalDescription = new List<string>() { "must be built in storage room" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.LargeCorpseStorageBox,
                        label = "Corpse Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeCorpseStorageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.ZombieStorage },
                        buildOnGround = true,
                        description = "Large Box for storing dead zombies.",
                        additionalDescription = new List<string>() { "must be built in zombie morgue" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.LargeWoodStorageBox,
                        label = "Wood Storage",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeWoodStorageBox,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = "Place where your woodcutters put wood before it gets transported to the central storage room.",
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WorkshopBench,
                        label = "Workshop Bench",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 10)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.workshopBench,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.Workshop },
                        buildOnGround = true,
                        description = "TODO",
                        additionalDescription = new List<string>() { "must be built in workshop room" },
                    },
                }},
                new BuildMenuCategory { label = "Traps", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.ArrowTrap,
                        label = "Crossbow trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 20)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.arrowTrapPrefab,
                            snapToTileCenter = true
                        },
                        icon = Gamesystem.Instance.genericIcon,
                        material = Gamesystem.Instance.trapBlueUiMaterial,
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new ArrowTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "every shot consumes arrows" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.SpreadArrowTrap,
                        label = "Spread Crossbow trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 25)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.spreadArrowTrap,
                            snapToTileCenter = true
                        },
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new SpreadArrowTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "every shot consumes arrows" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.PushTrap,
                        label = "Push trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 25)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.pushTrap,
                            snapToTileCenter = true
                        },
                        requiredStructures = new List<Type>() { typeof(Wall) },
                        description = new PushTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "TODO" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.MudTrap,
                        label = "Mud trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.mudTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new MudTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "slows down zombies and soldiers" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.WallSpikesTrap,
                        label = "Wall Spike trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.wallSpikesTrap,
                            snapToTileCenter = true
                        },
                        buildOnWallSide = true,
                        description = new WallSpikesTrap().GetUiBriefDescription(),
                        additionalDescription = new List<string>() { "TODO" },
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombiebait,
                        label = "Zombie bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 20)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.zombieBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.RotateChainTrap,
                        label = "Rotate chain trap",
                        priceItems = new ItemCost[] {new ItemCost(GameResource.Money, 100)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.rotateChainTrap,
                            snapToTileCenter = true
                        },
                        buildOnGround = true,
                        description = new ZombieBait().GetUiBriefDescription(),
                    }
                }},
                new BuildMenuCategory { label = "Soldiers", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - handgun",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierPrefab,
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a 9mm handgun.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes pistol ammo per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Spearman",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierSpearmanPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Spear)
                        },
                        buildOnGround = true,
                        description = "TODO",
                        additionalDescription = new List<string>() { "wage is paid every day", "wields a spear" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Knight",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierKnightPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Sword)
                        },
                        buildOnGround = true,
                        description = "TODO",
                        additionalDescription = new List<string>() { "wage is paid every day", "wields a sword" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - Blunderbuss",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierBlunderbussPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Blunderbuss)
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a blunderbuss.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes pistol ammo per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - Crossbow",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierCrossbowPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierCrossbowPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Crossbow)
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a crossbow. Excellent at taking down single zombies silently.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes arrow per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - bow",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierCrossbowPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierBowPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Bow)
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a bow. Excellent at taking down single zombies silently.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes arrow per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - SMG",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierSmgPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierSmgPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Smg)
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a machine gun. Excellent at taking down groups of zombies from close distance.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes pistol ammo per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - rifle",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierRiflePrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierRiflePrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().SetWeapon(SoldierWeapon.Rifle)
                        },
                        buildOnGround = true,
                        description = "Basic soldier wielding a rifle. Excellent at taking down groups of zombies from medium to long distance.",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes rifle ammo per shooting", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Worker,
                        label = "Worker",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 400)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.workerPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.workerPrefab,
                        },
                        buildOnGround = true,
                        description = "Basic worker that will do all that chores around the base, such as transporting resources, dead bodies, mining or crafting in workshop.",
                        additionalDescription = new List<string>() { "can have different roles", "wields a knife" }, 
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Soldier,
                        label = "Soldier - SPINE test",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 1)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, Gamesystem.Instance.soldierPrefab.GetPlayer().dailyWage)},
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierSpineTestPrefab,
                        },
                        buildOnGround = true,
                        description = "Test this like shit",
                        additionalDescription = new List<string>() { "wage is paid every day", "consumes pistol ammo per shooting", "wields a knife" }, 
                    },
                }},
                new BuildMenuCategory { label = "Admin", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        id = PrefabIds.Infected,
                        label = "Infected HORDE",
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                            onSpawnAction = go =>
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    var pos = Utils.GenerateRandomPositionAround(go.transform.position, 1f, 0.1f);
                                    Gamesystem.CreateObject(Gamesystem.Instance.infectedPrefab, pos, Quaternion.Euler(0, 0, Random.Range(0, 360)), true);
                                }
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Infected,
                        label = "Infected",
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Infected,
                        label = "Infected Leader",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.InfectedRunner,
                        label = "Infected Runner",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedRunnerPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.InfectedArmored,
                        label = "Infected Armored",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedArmoredPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Zombie",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombiePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Zombie Leader",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombiePrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Possessed,
                        label = "Possessed",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.possessedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Possessed,
                        label = "Possessed Leader",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.possessedPrefab,
                            onSpawnAction = (go) =>
                            {
                                go.GetZombie().isZombieLeader = true;
                            }
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Zombie,
                        label = "Dummy zombie",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.shootingTargetPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.ZombieSpawner,
                        label = "Zombie hole",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombieSpawnerPrefab,
                            snapToTileCenter = true
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        id = PrefabIds.Tree,
                        label = "Tree",
                        action = BuildAction.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.treePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Delete",
                        action = BuildAction.DeleteLiving
                    }
                }}
            };

        }

    }
}
