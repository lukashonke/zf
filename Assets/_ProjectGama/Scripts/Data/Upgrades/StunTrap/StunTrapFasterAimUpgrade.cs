using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapFasterAimUpgrade : Upgrade
    {
        public StunTrapFasterAimUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(StunTrapManualAimUpgrade )});
        }

        public override string GetName()
        {
            return "Faster Aiming";
        }

        public override string GetShortDescription()
        {
            return "increases aiming speed, angle and accuracy";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.rotationSpeed *= 2;
            trap.autoshootAngle = 70;
            trap.chanceProjectileCollideWithDeadBodyMul = 0.5f;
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
