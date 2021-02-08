using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapManualAimingUpgrade : Upgrade
    {
        public ArrowTrapManualAimingUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(ArrowTrapDoubleShotUpgrade) });
        }

        public override string GetName()
        {
            return "Manual Aiming";
        }

        public override string GetShortDescription()
        {
            return "trap rotates 45 degrees to aim at enemies";
        }

        public override string GetLongDescription()
        {
            return "Improves accuracy of this trap by enabling workers to aim this trap at incoming enemies in a wide angle.";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.canAutoAim = true;
            trap.maxAngleToAutoFire = 45f;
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
