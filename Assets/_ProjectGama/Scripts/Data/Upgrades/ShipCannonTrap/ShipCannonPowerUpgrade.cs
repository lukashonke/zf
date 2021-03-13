using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ShipCannonTrap
{
    public sealed class ShipCannonPowerUpgrade : Upgrade
    {
        public ShipCannonPowerUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(ShipCannonPowerUpgrade )});
        }

        public override string GetName()
        {
            return "More Explosium";
        }

        public override string GetShortDescription()
        {
            return "increases power of this trap";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.ShipCannonTrap) ch;

            trap.projectileVelocityAdd = 50;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 100) };
        }
    }
}
