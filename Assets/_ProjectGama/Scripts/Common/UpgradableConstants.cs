using System;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace _ProjectGama.Scripts.Common
{
    /// <summary>
    /// List of constants that are used in the game but can be affected by Upgrades
    /// </summary>
    [Serializable]
    public class UpgradableConstants
    {
        [Upgradable]
        public int age = 1;

        [Upgradable] 
        public bool automaticTrapReload = true;

        [Upgradable]
        public int buildCapacityTokens = 20;

        [Upgradable] public int woodCapacityAdd = 0;
        [Upgradable] public int stoneCapacityAdd = 0;
        [Upgradable] public int ironCapacityAdd = 0;
        [Upgradable] public int explosiumCapacityAdd = 0;
        [Upgradable] public int monsterEssenceCapacityAdd = 0;

        [Upgradable] public float trapBuildSpeedMul = 1.0f;
        [Upgradable] public float baitBuildSpeedMul = 1.0f;
        [Upgradable] public float wallBuildSpeedMul = 1.0f;
        [Upgradable] public float buildingBuildSpeedMul = 1.0f;
        [Upgradable] public float soldierBuildSpeedMul = 1.0f;
        [Upgradable] public float workerBuildSpeedMul = 1.0f;
        [Upgradable] public float allBuildSpeedMul = 1.0f;
    }
}