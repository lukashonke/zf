using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapManualAimUpgrade : Upgrade
    {
        public StunTrapManualAimUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(StunTrapTripleShotUpgrade) });
        }

        public override string GetName()
        {
            return "Manual Aiming";
        }

        public override string GetShortDescription()
        {
            return "worker can aim this trap at enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.canAutoAimIfWorkerIsNearby = true;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
