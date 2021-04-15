using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Scriptable;
using Newtonsoft.Json;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class WarriorPortal : Structure
    {
        public WarriorPortal()
        {
            width = 3;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();
        }
        
        public override bool HasSpawnWaypoint()
        {
            return true;
        }
        
        private static PlayerOrder[] actions;
        public static List<PlayerOrder> GetActions()
        {
            if (actions == null)
            {
                actions = new PlayerOrder[]
                {
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 0,
                        defaultLabel = "Spearman",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Spearman].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Spearman]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 1,
                        defaultLabel = "Bowman",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Bowman].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Bowman]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 2,
                        defaultLabel = "Knight",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Knight].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Knight]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 3,
                        defaultLabel = "Blunderbussman",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Blunderbussman].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Blunderbussman]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 4,
                        defaultLabel = "Machinegunman",
                        menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[PrefabIds.Machinegunman].First(),
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.Machinegunman]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 5,
                        defaultLabel = "TEST Build Speed Upgrade",
                        menuItem = new BuildMenuItem
                        {
                            label = "TEST Build Speed Upgrade",
                            priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            entity = new UpgradeBuildEntity()
                            {
                                upgrade = new WarriorPortalBuildUpgrade()
                            },
                            description = "Increase build speed +50%",
                            additionalDescription = new List<string>() { "huhu", "haha" },
                            buildDuration = 5f,
                            icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal] 
                        },
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 6,
                        defaultLabel = "TEST Build Count +1",
                        menuItem = new BuildMenuItem
                        {
                            label = "TEST Build Count +1",
                            priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            entity = new UpgradeBuildEntity()
                            {
                                upgrade = new WarriorPortalBuildCountUpgrade()
                            },
                            description = "Build Count +1",
                            additionalDescription = new List<string>() { "huhu", "haha" },
                            buildDuration = 5f,
                            icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal] 
                        },
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal]
                    },
                    new PlayerBuyOrder()
                    {
                        preferedSlotIndex = 7,
                        defaultLabel = "TEST Global Speed Upgrade",
                        menuItem = new BuildMenuItem
                        {
                            label = "TEST Global Speed Upgrade",
                            priceItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            sellItems = new ItemCost[] { new ItemCost(GameResource.Wood, 5) },
                            entity = new UpgradeBuildEntity()
                            {
                                upgrade = new WarriorPortalSoldierSpeedUpgrade()
                                //TODO add condition
                            },
                            description = "Increase soldier speed +10%",
                            additionalDescription = new List<string>() { "huhu", "haha" },
                            buildDuration = 5f,
                            icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal] 
                        },
                        icon = Gamesystem.Instance.visualSettings.prefabIcons[PrefabIds.WarriorPortal]
                    },
                };
            }

            return actions.ToList();
        }
    }
}
