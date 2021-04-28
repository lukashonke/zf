using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Mono.Building;
using nTools.PrefabPainter;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    public static class OrderBuilder
    {
        public static PlayerBuyOrder CreateBuildOrder(int slot, string label, PrefabIds id)
        {
            return new PlayerBuyOrder()
            {
                preferedSlotIndex = slot,
                defaultLabel = label,
                menuItem = Gamesystem.Instance.buildingSettings.ItemsLookup[id].First(),
                icon = Gamesystem.Instance.visualSettings.prefabIcons[id]
            };
        }

        public static PlayerBuyOrder CreateUnlockOrder(int slot, string label, string description, List<string> additionalDescription, UpgradeIds id, PrefabIds unlock, float buildDuration, List<UpgradeIds> requiredUpgrades=null, List<PrefabIds> requiredUnlocks=null)
        {
            return new PlayerBuyOrder()
            {
                preferedSlotIndex = slot,
                defaultLabel = label,
                menuItem = new BuildMenuItem
                {
                    upgradeId = id,
                    label = label,
                    priceItems = Gamestatus.Instance.GetUpgradeCosts(id) ?? new ItemCost[0],
                    entity = new UnlockBuildEntity()
                    {
                        unlocked = unlock,
                        isVisibleFunc = selected =>
                        {
                            if (requiredUpgrades != null)
                            {
                                if (requiredUpgrades.Any(u => !Gamestatus.Instance.HasAppliedUpgradeId(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiredUnlocks != null)
                            {
                                if (requiredUnlocks.Any(u => Gamestatus.Instance.IsLocked(u)))
                                {
                                    return false;
                                }
                            }

                            return true;
                        } 
                    },
                    description = description,
                    additionalDescription = additionalDescription,
                    buildDuration = buildDuration,
                    icon = Gamesystem.Instance.visualSettings.prefabIcons[unlock]
                },
                icon = Gamesystem.Instance.visualSettings.prefabIcons[unlock]
            };
        }

        public static PlayerBuyOrder CreateBuyUpgradeOrder(int slot, string label, string description, Sprite icon, List<string> additionalDescription, UpgradeIds id, float buildDuration, Upgrade upgrade, List<UpgradeIds> requiredUpgrades=null, List<PrefabIds> requiredUnlocks=null)
        {
            return new PlayerBuyOrder()
            {
                preferedSlotIndex = slot,
                defaultLabel = label,
                menuItem = new BuildMenuItem
                {
                    label = label,
                    priceItems = Gamestatus.Instance.GetUpgradeCosts(id) ?? new ItemCost[0],
                    entity = new UpgradeBuildEntity()
                    {
                        upgrade = upgrade,
                        isVisibleFunc = selected =>
                        {
                            if (requiredUpgrades != null)
                            {
                                if (requiredUpgrades.Any(u => !Gamestatus.Instance.HasAppliedUpgradeId(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiredUnlocks != null)
                            {
                                if (requiredUnlocks.Any(u => Gamestatus.Instance.IsLocked(u)))
                                {
                                    return false;
                                }
                            }

                            return true;
                        } 
                    },
                    description = description,
                    additionalDescription = additionalDescription,
                    buildDuration = buildDuration,
                    icon = icon
                },
                icon = icon
            };
        }
    }
}