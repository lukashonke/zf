using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    public sealed class DecoyHappinessUpgrade : Upgrade
    {
        public DecoyHappinessUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(DecoyHp2Upgrade) });
        }

        public override string GetName()
        {
            return "Comforting Scent";
        }

        public override string GetShortDescription()
        {
            return "when killed, releases a cloud of scent that makes nearby monsters less dangerous for some time";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.sedationExplosionCloudOnDie = true;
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
