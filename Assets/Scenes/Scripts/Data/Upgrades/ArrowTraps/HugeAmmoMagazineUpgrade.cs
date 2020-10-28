using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class HugeAmmoMagazineUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Huge ammo magazine";
        }

        public override string GetDescription()
        {
            return "100 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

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
    }
}
