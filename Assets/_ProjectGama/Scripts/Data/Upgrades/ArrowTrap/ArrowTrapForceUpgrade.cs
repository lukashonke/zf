using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ArrowTrapForceUpgrade : Upgrade
    {
        public ArrowTrapForceUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ArrowTrapDoubleShotUpgrade )});
        }

        public override string GetName()
        {
            return "Huge Force";
        }

        public override string GetShortDescription()
        {
            return "increases damage and push back effect";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectileDamage += 15;
            trap.projectileVelocity = 30;
            trap.projectileForceApply = 500;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
