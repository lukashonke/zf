using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrap3ShotUpgrade : Upgrade
    {
        public StunTrap3ShotUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(StunTrapManualAimUpgrade) });
        }

        public override string GetName()
        {
            return "3 Bullets";
        }

        public override string GetShortDescription()
        {
            return "trap fires three bullets with spread at once";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilesShot = 3;
            trap.maxAmmo = 3;
            trap.ammo = 3;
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
