using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapDualShotUpgrade : Upgrade
    {
        public GunTrapDualShotUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapManualAimingUpgrade) });
        }

        public override string GetName()
        {
            return "2 Bullets";
        }

        public override string GetShortDescription()
        {
            return "trap fires two bullets at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire two bullets at once.";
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
