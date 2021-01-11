using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps
{
    /*public class LargeAmmoMagazineUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Large ammo magazine";
        }

        public override string GetShortDescription()
        {
            return "20 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ArrowTrap) ch;

            trap.maxAmmo = 20; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new LargeAmmoMagazineUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 4000), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(AmmoMagazineUpgrade)};
        }
    }*/
}
