using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapRangeUpgrade : Upgrade
    {
        public ArrowTrapRangeUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ArrowTrapManualAimingUpgrade )});
        }

        public override string GetName()
        {
            return "Improved Range";
        }

        public override string GetShortDescription()
        {
            return "trap fires 50% further";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.maxTriggerDistanceFromTrap += trap.maxTriggerDistanceFromTrap / 2;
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
