using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapFourProjectilesUpgrade : Upgrade
    {
        public ArrowTrapFourProjectilesUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ArrowTrapDoubleShotUpgrade) });
        }

        public override string GetName()
        {
            return "Quadruple Arrow";
        }

        public override string GetShortDescription()
        {
            return "trap fires 4 arrows at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire 4 arrows at once.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap)ch;

            trap.projectilesShot = 4;
            trap.maxAmmo = 4;
            trap.ammo = 4;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 10), new ItemCost(GameResource.Money, 20), };
        }
    }
}
