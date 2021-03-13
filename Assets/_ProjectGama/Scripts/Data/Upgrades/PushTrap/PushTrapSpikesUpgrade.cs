using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapSpikesUpgrade : Upgrade
    {
        public PushTrapSpikesUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(PushTrapStunUpgrade) });
        }

        public override string GetName()
        {
            return "Spikes";
        }

        public override string GetShortDescription()
        {
            return "trap deals small damage to hit enemies";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.PushTrap)ch;

            trap.dealDamageOnContact = 15;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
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
