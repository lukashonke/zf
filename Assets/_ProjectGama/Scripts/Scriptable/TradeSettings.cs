using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Trade Settings", menuName = "Gama/Configuration/Trade Settings")]
    public class TradeSettings : SerializedScriptableObject
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "resource")]
        public List<TradeItem> resources = new List<TradeItem>();
    }

    [Serializable]
    public class TradeItem
    {
        public GameResource resource;
        public int initialAmount;

        public bool visibleInResourcesOverview = true;

        public int boughtAmountFirstButton = 10;
        public int boughtAmountSecondButton = 100;

        public bool canBeBoughtForMoney = true;
        public int priceFor1WhenBoughtForMoney = 10;
    }
}
