using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapForceUpgrade : Upgrade
    {
        public PushTrapForceUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(PushTrapStunUpgrade) });
        }

        public override string GetName()
        {
            return "Force Upgrade";
        }

        public override string GetShortDescription()
        {
            return "trap deals more damage to hit enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.PushTrap)ch;

            trap.shootSpeed *= 2;

            trap.handle.rb.mass *= 3f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
