using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.WallSpikesTrap
{
    public sealed class WallSpikesTrapImpactDamageUpgrade : Upgrade
    {
        public WallSpikesTrapImpactDamageUpgrade()
        {
            //SetDisjunctiveUpgrades(new Type[] { typeof(RotateChainTrapLongerDurationUpgrade) });
        }

        public override string GetName()
        {
            return "TODO";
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

        public override UpgradeBranch GetUpgradeBranch()
        {
            throw new System.NotImplementedException();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }
}
