using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps
{
    /*public class HugeAmmoMagazineUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Huge ammo magazine";
        }

        public override string GetShortDescription()
        {
            return "100 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ArrowTrap) ch;

            trap.maxAmmo = 100; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new HugeAmmoMagazineUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 10000), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(LargeAmmoMagazineUpgrade)};
        }
    }*/
}
