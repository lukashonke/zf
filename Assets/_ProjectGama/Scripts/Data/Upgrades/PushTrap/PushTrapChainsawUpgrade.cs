using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap
{
    public sealed class PushTrapChainsawUpgrade : Upgrade
    {
        public PushTrapChainsawUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(PushTrapSpikesUpgrade) });
        }

        public override string GetName()
        {
            return "Chainsaw";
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
            //var trap = (Mono.Entities.Traps.WallSpikesTrap)ch;

            //trap.damage += 15;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
