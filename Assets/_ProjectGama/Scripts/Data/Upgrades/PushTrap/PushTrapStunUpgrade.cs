using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapStunUpgrade : Upgrade
    {
        public PushTrapStunUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(PushTrapSpikesUpgrade) });
        }

        public override string GetName()
        {
            return "Stun";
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

            //trap.stunDuration = 4f;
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
