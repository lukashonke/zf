using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Price Settings", menuName = "Gama/Configuration/Price Settings")]
    public class PriceSettings : SerializedScriptableObject
    {
        public Dictionary<PrefabIds, ItemCosts> costs = new Dictionary<PrefabIds, ItemCosts>();

        public ItemCosts GetCosts(PrefabIds id)
        {
            if (costs.ContainsKey(id)) return costs[id];
            return null;
        }
    }

    [Serializable]
    public class ItemCosts
    {
        public List<ItemCost> buyCosts;
        
        public List<ItemCost> sellReceive;
    }
}
