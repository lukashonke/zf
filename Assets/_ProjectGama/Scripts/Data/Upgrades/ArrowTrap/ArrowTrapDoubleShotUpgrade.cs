using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapDoubleShotUpgrade : Upgrade
    {
        public ArrowTrapDoubleShotUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(ArrowTrapManualAimingUpgrade) });
        }

        public override string GetName()
        {
            return "Dual Arrow";
        }

        public override string GetShortDescription()
        {
            return "trap fires two arrows at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire two arrows at once.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilesShot = 2;
            trap.maxAmmo = 2;
            trap.ammo = 2;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 10) };
        }
    }
}
