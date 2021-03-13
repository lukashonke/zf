using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.RotateChainTrap
{
    public sealed class RotateChainTrapHigherDamageUpgrade : Upgrade
    {
        public RotateChainTrapHigherDamageUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(RotateChainTrapLongerDurationUpgrade) });
        }

        public override string GetName()
        {
            return "Chain Spikes";
        }

        public override string GetShortDescription()
        {
            return "trap deals more damage to hit enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.RotateChainTrap)ch;

            trap.damage += 15;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
