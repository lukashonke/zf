using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapStunDurationUpgrade : Upgrade
    {
        public StunTrapStunDurationUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(StunTrapTripleShotUpgrade) });
        }

        public override string GetName()
        {
            return "Longer Stun";
        }

        public override string GetShortDescription()
        {
            return "increases stun duration";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.stunDuration *= 2f;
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
