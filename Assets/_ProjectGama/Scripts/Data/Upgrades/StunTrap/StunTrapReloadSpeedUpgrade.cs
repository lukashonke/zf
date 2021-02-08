using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap
{
    public sealed class StunTrapReloadSpeedUpgrade : Upgrade
    {
        public StunTrapReloadSpeedUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(StunTrapManualAimUpgrade) }, new Type[] { typeof(StunTrapTripleShotUpgrade) } });
        }

        public override string GetName()
        {
            return "Reload Speed";
        }

        public override string GetShortDescription()
        {
            return "trap is reloaded much faster";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ShootingTrap) ch;

            trap.reloadTrapSpeed *= 0.5f;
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
