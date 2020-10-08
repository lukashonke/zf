using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;

namespace Assets.Scenes.Scripts.Mono
{
    public static class MapEditorItems
    {
        public static BuildMenuCategory[] BuildItemsTree()
        {
            return new BuildMenuCategory[]
            {
                new BuildMenuCategory { label = "Structures", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Wooden wall",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 1)},
                        action = Action.Buy,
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
                        label = "Wooden wall room",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 1)},
                        action = Action.Buy,
                        tool = BuildTool.RectWalls,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenWallPrefab,
                            snapToTileCenter = true
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Wooden door",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Wood, 1)},
                        action = Action.Buy,
                        entity = new TiledBuildEntity
                        {
                            prefab = Gamesystem.Instance.woodenDoor,
                            snapToTileCenter = true
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Destroy",
                        priceItems = new ItemCost[0],
                        action = Action.DeleteStructure,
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
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Barracks,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Storage",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.Storage,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie Morgue",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new RoomDefineEntity()
                        {
                            roomType = RoomType.ZombieStorage,
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            deletePlaceholder = Gamesystem.Instance.roomDeletePlaceholder
                        }
                    }
                }},
                new BuildMenuCategory { label = "Decorations", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Wooden floor",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.woodenFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Sand Path",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.sandPathFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Stone Path",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.stonePathFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                    new BuildMenuItem
                    {
                        label = "Concrete floor",
                        action = Action.Buy,
                        tool = BuildTool.Rect,
                        entity = new TileBuildEntity()
                        {
                            placeholder = Gamesystem.Instance.roomPlaceholder,
                            tile = Gamesystem.Instance.concreteFloorTile,
                            tilemap = Gamesystem.Instance.CustomFloorsTilemap
                        }
                    },
                }},
                new BuildMenuCategory { label = "Objects", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Lamp",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.lampPrefab,
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Battery CCTV",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 50)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.cctv,
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 100)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.storageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.Storage },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Large Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeStorageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.Storage },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Corpse Storage Box",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeCorpseStorageBox,
                            snapToTileCenter = true
                        },
                        requiredRooms = new List<RoomType> {RoomType.ZombieStorage },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Wood Storage",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 200)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.largeWoodStorageBox,
                            snapToTileCenter = true
                        },
                        buildOnGround = true
                    },
                }},
                new BuildMenuCategory { label = "Traps", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Arrow trap",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.arrowTrapPrefab,
                            snapToTileCenter = true
                        },
                        iconPath = "Sprites/Traps/CrossbowTrap/crossbow",
                        materialPath = "Materials/Trap2Material",
                        description = new ArrowTrap().GetInfoPanelBriefDescription(),
                        requiredStructures = new List<Type>() { typeof(WoodenWall) }
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie bait",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 500)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity
                        {
                            prefab = Gamesystem.Instance.zombieBaitPrefab,
                            snapToTileCenter = true
                        },
                        buildOnGround = true
                    },
                }},
                new BuildMenuCategory { label = "Soldiers", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Soldier - handgun",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierPrefab,
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - crossbow",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, 2000)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierCrossbowPrefab,
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - SMG",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierSmgPrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().ChangeWeapon(SoldierHolder.SoldierWeapon.Smg)
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Soldier - rifle",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, 3000)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.soldierRiflePrefab,
                            onSpawnAction = (go) => go.GetComponent<Soldier>().ChangeWeapon(SoldierHolder.SoldierWeapon.Rifle)
                        },
                        buildOnGround = true
                    },
                    new BuildMenuItem
                    {
                        label = "Worker",
                        priceItems = new ItemCost[]{new ItemCost(GameResource.Money, 400)},
                        priceDaily = new ItemCost[]{new ItemCost(GameResource.Money, 400)},
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.workerPrefab,
                        },
                        buildOnGround = true
                    },
                }},
                new BuildMenuCategory { label = "Admin", items = new List<BuildMenuItem>()
                {
                    new BuildMenuItem
                    {
                        label = "Infected",
                        priceItems = new ItemCost[0],
                        priceDaily = new ItemCost[0],
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Infected Leader",
                        action = Action.Buy,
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
                        label = "Infected Runner",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedRunnerPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Infected Armored",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.infectedArmoredPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombiePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie Leader",
                        action = Action.Buy,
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
                        label = "Possessed",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.possessedPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Possessed",
                        action = Action.Buy,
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
                        label = "Dummy zombie",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.shootingTargetPrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Zombie hole",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.zombieSpawnerPrefab,
                            snapToTileCenter = true
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Tree",
                        action = Action.Buy,
                        entity = new SpawnBuildEntity()
                        {
                            prefab = Gamesystem.Instance.treePrefab,
                        },
                        canBuildNearZombies = true
                    },
                    new BuildMenuItem
                    {
                        label = "Delete",
                        action = Action.DeleteLiving
                    }
                }}
            };

        }

    }
}
