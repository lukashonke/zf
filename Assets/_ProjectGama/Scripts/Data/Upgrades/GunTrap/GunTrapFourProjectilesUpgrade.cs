using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapFourProjectilesUpgrade : Upgrade
    {
        public GunTrapFourProjectilesUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(GunTrapDualShotUpgrade) });
        }

        public override string GetName()
        {
            return "Quadruple Shot";
        }

        public override string GetShortDescription()
        {
            return "trap fires 4 bullets at once";
        }

        public override string GetLongDescription()
        {
            return "Improves firepower of this trap by making it fire 4 bullets at once.";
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
            throw new NotImplementedException();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
