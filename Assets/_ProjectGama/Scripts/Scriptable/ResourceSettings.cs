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
    [CreateAssetMenu(fileName = "Resource Settings", menuName = "Gama/Configuration/Resource Settings")]
    [Title("Resource Settings [developer only]", "Specifies Resource parameters.")]
    public class ResourceSettings : SerializedScriptableObject
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "resource")]
        public List<TradeItem> resources = new List<TradeItem>();
        
        public int initialPopulationLimitBoost = 20;

        public bool automaticWorkerManagement;
    }

    [Serializable]
    public class TradeItem
    {
        public GameResource resource;
        public int initialAmount;

        public bool visibleInResourcesOverview = true;

        public int slotTaken = 100;

        public int initialLimitInStorage = 0;

        public int activityPointPerResource = 0;

        public int boughtAmountFirstButton = 10;
        public int boughtAmountSecondButton = 100;

        public bool canBeBoughtForMoney = true;

        [ShowIf("canBeBoughtForMoney")] public int priceFor1WhenBoughtForMoney = 1;

        public bool canBeCrafted = false;

        [ShowIfGroup("canBeCrafted")] public int craftAmmount = 1;
        [ShowIfGroup("canBeCrafted")][TableList] public List<CraftCost> costToCraft = new List<CraftCost>();
        [ShowIfGroup("canBeCrafted")] public float craftDuration = 0f;
    }

    [Serializable]
    public class CraftCost
    {
        public GameResource resource = GameResource.Wood;
        public int ammount = 1;
    }
}
