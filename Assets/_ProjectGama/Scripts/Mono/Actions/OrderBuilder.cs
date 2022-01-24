using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    public static class OrderBuilder
    {
        public static List<PlayerOrder> BuildOrders(PrefabIds prefab)
        {
            var settings = Gamesystem.Instance.purchasableSettings.GetSettings(prefab);
            return settings.purchasables.Select(OrderBuilder.CreateOrder).Where(su => su != null).ToList();
        }
        
        private static PlayerOrder CreateOrder(PurchasableWrapper purchasable)
        {
            if (purchasable.purchasable is PurchasableBuild purchasableBuild)
            {
                var id = purchasableBuild.prefab;
                var buildItem = Gamesystem.Instance.buildingSettings.ItemsLookup[id].First();

                buildItem.buildDuration = Gamestatus.Instance.GetBaseItemBuildDuration(id);

                return new PlayerBuyOrder()
                {
                    preferedSlotIndex = purchasable.slot,
                    defaultLabel = purchasableBuild.name,
                    menuItem = buildItem,
                    icon = Gamesystem.Instance.visualSettings.prefabIcons[id]
                };
            }
            else if (purchasable.purchasable is UnlockUpgrade unlockBuild)
            {
                return CreateUnlockOrder(purchasable.slot, unlockBuild.name, unlockBuild.shortDescription, null, unlockBuild, unlockBuild.unlocks, purchasable.buyCosts, purchasable.buyDuration, unlockBuild.requiresPurchased, unlockBuild.requiresUnlocked, unlockBuild.icon, unlockBuild.requiresBuiltBuildings);
            }
            else if (purchasable.purchasable is ScriptableUpgrade scriptableUpgrade)
            {
                return CreateBuyUpgradeOrder(purchasable.slot, scriptableUpgrade.name, scriptableUpgrade.shortDescription, scriptableUpgrade.icon, null, scriptableUpgrade, purchasable.buyDuration, purchasable.buyCosts, scriptableUpgrade.requiresPurchased, scriptableUpgrade.requiresUnlocked, null, scriptableUpgrade.requiresBuiltBuildings);
            }
            else if (purchasable.purchasable is ScriptableEntityUpgrade scriptableEntityUpgrade)
            {
                // handled differently
                return null;
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        
        private static PlayerBuyOrder CreateUnlockOrder(int slot, string label, string description,
            List<string> additionalDescription, Purchasable purchasable, List<PrefabIds> unlock, List<ItemCost> cost,
            float buyDuration, List<Purchasable> requiredUpgrades, List<PrefabIds> requiredUnlocks, Sprite sprite,
            List<PrefabIds> requiresBuiltBuildings)
        {
            return new PlayerBuyOrder()
            {
                preferedSlotIndex = slot,
                defaultLabel = label,
                menuItem = new BuildMenuItem
                {
                    purchasable = purchasable,
                    label = label,
                    priceItems = cost.ToArray(),
                    entity = new UnlockBuildEntity()
                    {
                        unlocked = unlock,
                        isVisibleFunc = selected =>
                        {
                            if (requiredUpgrades != null && requiredUpgrades.Any())
                            {
                                if (requiredUpgrades.Any(u => !Gamestatus.Instance.HasAppliedUpgradeId(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiredUnlocks != null && requiredUnlocks.Any())
                            {
                                if (requiredUnlocks.Any(u => Gamestatus.Instance.IsLocked(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiresBuiltBuildings != null && requiresBuiltBuildings.Any())
                            {
                                foreach (PrefabIds prefabIds in requiresBuiltBuildings)
                                {
                                    var entities = GameobjectHolder.Instance.GetEntitiesByPrefabId(prefabIds);
                                    if (entities == null || !entities.Any() || entities.All(e => e == null || !e.isAlive))
                                    {
                                        return false;
                                    }    
                                }
                            }

                            return true;
                        } 
                    },
                    description = description,
                    additionalDescription = additionalDescription,
                    buildDuration = buyDuration,
                    icon = sprite != null ? sprite : Gamesystem.Instance.visualSettings.prefabIcons[unlock.First()]
                },
                icon = sprite != null ? sprite : Gamesystem.Instance.visualSettings.prefabIcons[unlock.First()]
            };
        }

        public static PlayerBuyOrder CreateBuyUpgradeOrder(int slot, string label, string description, Sprite icon,
            List<string> additionalDescription, ScriptableUpgrade upgrade, float buildDuration, List<ItemCost> cost,
            List<Purchasable> requiredUpgrades = null, List<PrefabIds> requiredUnlocks = null,
            List<PrefabIds> unlocks = null, List<PrefabIds> requiresBuiltBuildings = null)
        {
            return new PlayerBuyOrder()
            {
                preferedSlotIndex = slot,
                defaultLabel = label,
                menuItem = new BuildMenuItem
                {
                    purchasable = upgrade,
                    label = label,
                    priceItems = cost.ToArray(),
                    entity = new UpgradeBuildEntity()
                    {
                        upgrade = upgrade,
                        isVisibleFunc = selected =>
                        {
                            if (requiredUpgrades != null && requiredUpgrades.Any())
                            {
                                if (requiredUpgrades.Any(u => !Gamestatus.Instance.HasAppliedUpgradeId(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiredUnlocks != null && requiredUnlocks.Any())
                            {
                                if (requiredUnlocks.Any(u => Gamestatus.Instance.IsLocked(u)))
                                {
                                    return false;
                                }
                            }
                            
                            if (requiresBuiltBuildings != null && requiresBuiltBuildings.Any())
                            {
                                foreach (PrefabIds prefabIds in requiresBuiltBuildings)
                                {
                                    var entities = GameobjectHolder.Instance.GetEntitiesByPrefabId(prefabIds);
                                    if (entities == null || !entities.Any() || entities.All(e => e == null || !e.isAlive))
                                    {
                                        return false;
                                    }    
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