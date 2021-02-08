using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap
{
    public sealed class GunTrapPierceUpgrade : Upgrade
    {
        public GunTrapPierceUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(GunTrapDualShotUpgrade )});
        }

        public override string GetName()
        {
            return "Piercing +1";
        }

        public override string GetShortDescription()
        {
            return "gun bullet will pierce one more enemy";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.projectilePierceMaxCount++;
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
