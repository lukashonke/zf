using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Price Settings", menuName = "Gama/Configuration/Price Settings")]
    public class PriceSettings : SerializedScriptableObject
    {
        [Title("Prices of buildable items")]
        [InlineButton("RefreshCosts", "Refresh")]
        [TableList(IsReadOnly = true)]
        public List<ItemCosts> costsData = new List<ItemCosts>();
        
        [Title("Prices of upgrades")]
        [InlineButton("RefreshUpgradeCosts", "Refresh")]
        [TableList(IsReadOnly = true)]
        public List<UpgradeCosts> upgradeCostsData = new List<UpgradeCosts>();
        
        [HideInInspector]private Dictionary<PrefabIds, ItemCosts> costs = new Dictionary<PrefabIds, ItemCosts>();
        [HideInInspector]private Dictionary<UpgradeIds, UpgradeCosts> upgradeCosts = new Dictionary<UpgradeIds, UpgradeCosts>();

        public void Initialize()
        {
            costs = costsData.ToDictionary(c => c.prefabId, c => c);
            upgradeCosts = upgradeCostsData.ToDictionary(c => c.upgradeId, c => c);
        }

        public ItemCosts GetCosts(PrefabIds id)
        {
            if (costs.ContainsKey(id)) return costs[id];
            return null;
        }

        private void RefreshCosts()
        {
            foreach (var g in Gamesystem.Instance.buildingSettings.Items.SelectMany(s => s.items).Where(p => !p.hiddenInPriceSettings).ToLookup(s => s.id))
            {
                if (costsData.All(c => c.prefabId != g.Key))
                {
                    var costs = new ItemCosts()
                    {
                        prefabId = g.Key,
                        preview = Gamesystem.Instance.visualSettings.GetPrefabIcon(g.Key)
                    };
                    
                    costs.buyCosts = g.First(p => !p.hiddenInPriceSettings).priceItems.ToList();
                    costs.sellReceive = g.First().sellItems.ToList();
                    
                    costsData.Add(costs);
                }
            }
        }
        
        private void RefreshUpgradeCosts()
        {
            foreach (UpgradeIds id in Enum.GetValues(typeof(UpgradeIds)))
            {
                if (upgradeCostsData.All(c => c.upgradeId != id))
                {
                    upgradeCostsData.Add(new UpgradeCosts()
                    {
                        upgradeId = id
                    });
                }
            }
        }

        [Button("Remove All"), GUIColor(1, 0, 0)]
        public void Remove()
        {
            costsData.Clear();
            upgradeCostsData.Clear();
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
        [PreviewField(ObjectFieldAlignment.Left)]
        [TableColumnWidth(80, Resizable = false)]
        [ReadOnly]
        public Sprite preview;
        
        [TableColumnWidth(180, Resizable = false)]
        [ReadOnly]
        public PrefabIds prefabId;
        
        [TableList(AlwaysExpanded = true)]
        public List<ItemCost> buyCosts;
        
        [TableList(AlwaysExpanded = true)]
        public List<ItemCost> sellReceive;

        [TableColumnWidth(60, Resizable = false)]
        public bool isLocked = false;

        [TableColumnWidth(100, Resizable = false)]
        public float buildDuration = 1f;

        [TableColumnWidth(300, Resizable = false)]
        public List<ScriptableUpgrade> upgrades;
    }
    
    [Serializable]
    public class UpgradeCosts
    {
        [TableColumnWidth(200, Resizable = false)][ReadOnly]
        public UpgradeIds upgradeId;
        
        [TableList(AlwaysExpanded = true)]
        public List<ItemCost> buyCosts;

        [TableColumnWidth(100, Resizable = false)]
        public float buildDuration = 1;
    }
}
