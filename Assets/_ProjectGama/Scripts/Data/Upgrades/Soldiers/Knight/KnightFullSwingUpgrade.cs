using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers.Knight
{
    public class KnightFullSwingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "KnightFullSwingUpgrade";
        }

        public override string GetShortDescription()
        {
            return "Knight hits in 360 degrees";
        }

        public override void Apply(Entity ch)
        {
            // logic handled inside KnightCombat
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override Upgrade Clone()
        {
            return new KnightFullSwingUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }
    }
}
