using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ShipCannonTrap
{
    public sealed class ShipCannonPowerUpgrade : Upgrade
    {
        public ShipCannonPowerUpgrade()
        {
            //SetDisjunctiveUpgrades(new Type[] { typeof(GunTrapManualAimingUpgrade) });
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

        public override void Apply(Character ch)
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
            return new ItemCost[0];
        }
    }
}
