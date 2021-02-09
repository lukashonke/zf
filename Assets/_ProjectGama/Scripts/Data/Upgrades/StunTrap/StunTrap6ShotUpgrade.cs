using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrap6ShotUpgrade : Upgrade
    {
        public StunTrap6ShotUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(StunTrap3ShotUpgrade) });
        }

        public override string GetName()
        {
            return "6 Bullets";
        }

        public override string GetShortDescription()
        {
            return "fires 6 projectiles instead of 3";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilesShot = 6;
            trap.maxAmmo = 6;
            trap.ammo = 6;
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
