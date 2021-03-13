using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.RotateChainTrap
{
    public sealed class RotateChainTrapMoreHitsUpgrade : Upgrade
    {
        public RotateChainTrapMoreHitsUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(RotateChainTrapLongerDurationUpgrade) });
        }

        public override string GetName()
        {
            return "Rotating Duration";
        }

        public override string GetShortDescription()
        {
            return "trap rotates for a long time";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.RotateChainTrap)ch;

            trap.damageDealInterval /= 2f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
