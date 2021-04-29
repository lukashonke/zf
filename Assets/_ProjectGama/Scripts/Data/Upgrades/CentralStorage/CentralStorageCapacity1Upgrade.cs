using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace _ProjectGama.Scripts.Data.Upgrades.CentralStorage
{
    public sealed class CentralStorageCapacity1Upgrade : Upgrade
    {
        public CentralStorageCapacity1Upgrade()
        {
        }

        public override string GetName()
        {
            return "Resources Capacity +100%";
        }

        public override string GetShortDescription()
        {
            return "Increases max amount of resources in storage by 100%";
        }

        public override string GetLongDescription()
        {
            return "Increases max amount of resources in storage by 100%";
        }

        public override void Apply(Entity ch)
        {
            foreach (var key in Gamestatus.Instance.resourceLimits.Keys)
            {
                Gamestatus.Instance.resourceLimits[key] *= 2;
            }
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override bool OnApplyUpgradeCloseContextMenu()
        {
            return true;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 5) };
        }

        public override bool IsGlobal()
        {
            return true;
        }
    }
}