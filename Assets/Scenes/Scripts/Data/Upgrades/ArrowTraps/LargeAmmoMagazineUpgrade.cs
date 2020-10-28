using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class LargeAmmoMagazineUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Large ammo magazine";
        }

        public override string GetDescription()
        {
            return "20 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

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
    }
}
