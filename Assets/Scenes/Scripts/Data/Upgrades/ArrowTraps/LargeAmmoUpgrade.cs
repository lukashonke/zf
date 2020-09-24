using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class LargeAmmoUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Add large ammo magazine";
        }

        public override string GetDescription()
        {
            return "10 shots before needing to reload.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.maxAmmo = 10; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new LargeAmmoUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 4000), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(AmmoUpgrade)};
        }
    }
}
