using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Price Settings", menuName = "Gama/Configuration/Price Settings")]
    public class PriceSettings : SerializedScriptableObject
    {
        public Dictionary<PrefabIds, ItemCosts> costs = new Dictionary<PrefabIds, ItemCosts>();
        
        public Dictionary<UpgradeIds, UpgradeCosts> upgradeCosts = new Dictionary<UpgradeIds, UpgradeCosts>();

        public ItemCosts GetCosts(PrefabIds id)
        {
            if (costs.ContainsKey(id)) return costs[id];
            return null;
        }

        [Button("Fill from code")]
        public void Fill()
        {
            foreach (var g in Gamesystem.Instance.buildingSettings.ItemsLookup)
            {
                if (!costs.ContainsKey(g.Key))
                {
                    costs[g.Key] = new ItemCosts();
                    
                    costs[g.Key].buyCosts = g.First().priceItems.ToList();
                    costs[g.Key].sellReceive = g.First().sellItems.ToList();
                }
            }

            foreach (UpgradeIds id in Enum.GetValues(typeof(UpgradeIds)))
            {
                if (!upgradeCosts.ContainsKey(id))
                {
                    upgradeCosts[id] = new UpgradeCosts();
                }
            }
        }
        
        [Button("RESET from code")]
        public void Reset()
        {
            foreach (var g in Gamesystem.Instance.buildingSettings.ItemsLookup)
            {
                if (!costs.ContainsKey(g.Key))
                {
                    costs[g.Key] = new ItemCosts();
                }

                costs[g.Key].buyCosts = g.First().priceItems.ToList();
                costs[g.Key].sellReceive = g.First().sellItems.ToList();
            }

            foreach (UpgradeIds id in Enum.GetValues(typeof(UpgradeIds)))
            {
                if (!upgradeCosts.ContainsKey(id))
                {
                    upgradeCosts[id] = new UpgradeCosts();
                }
            }
        }

        public Dictionary<PrefabIds, ItemCosts> CopyCosts()
        {
            return (Dictionary<PrefabIds, ItemCosts>) SerializationUtility.CreateCopy(costs);
        }
        
        public Dictionary<UpgradeIds, UpgradeCosts> CopyUpgradeCosts()
        {
            return (Dictionary<UpgradeIds, UpgradeCosts>) SerializationUtility.CreateCopy(upgradeCosts);
        }
    }

    [Serializable]
    public class ItemCosts
    {
        public List<ItemCost> buyCosts;
        
        public List<ItemCost> sellReceive;

        public bool isLocked = false;

        public float buildDuration = 1f;
    }
    
    [Serializable]
    public class UpgradeCosts
    {
        public List<ItemCost> buyCosts;

        public float buildDuration = 1;
    }
}
