using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class AmmoMagazineUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Ammo Magazine";
        }

        public override string GetDescription()
        {
            return "5 shots before needing to reload";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.maxAmmo = 5; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new AmmoMagazineUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 2000), };
        }
    }
}
