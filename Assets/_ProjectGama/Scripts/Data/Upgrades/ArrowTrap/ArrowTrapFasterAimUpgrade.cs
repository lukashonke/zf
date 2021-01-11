using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapFasterAimUpgrade : Upgrade
    {
        public ArrowTrapFasterAimUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ArrowTrapManualAimingUpgrade )});
        }

        public override string GetName()
        {
            return "Faster Aiming";
        }

        public override string GetShortDescription()
        {
            return "increases aiming speed of this trap";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.rotationSpeed += (trap.rotationSpeed / 2);
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
