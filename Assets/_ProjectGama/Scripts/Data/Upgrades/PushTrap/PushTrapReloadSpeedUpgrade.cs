using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapReloadSpeedUpgrade : Upgrade
    {
        public PushTrapReloadSpeedUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(PushTrapSpikesUpgrade), typeof(PushTrapChainsawUpgrade),  },
                new Type[] { typeof(PushTrapForceUpgrade), typeof(PushTrapStunUpgrade) } });
        }

        public override string GetName()
        {
            return "Reload Speed";
        }

        public override string GetShortDescription()
        {
            return "trap deals more damage to hit enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ReloadingTrap)ch;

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
