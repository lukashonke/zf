using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.RotateChainTrap
{
    public sealed class RotateChainTrapLongerDurationUpgrade : Upgrade
    {
        public RotateChainTrapLongerDurationUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(RotateChainTrapHigherDamageUpgrade) });
        }

        public override string GetName()
        {
            return "More Hits";
        }

        public override string GetShortDescription()
        {
            return "trap hits twice as many enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.RotateChainTrap) ch;

            trap.rotateDuration += 15;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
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
