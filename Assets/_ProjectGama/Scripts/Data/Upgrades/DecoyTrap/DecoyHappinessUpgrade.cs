using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    public sealed class DecoyHappinessUpgrade : Upgrade
    {
        public DecoyHappinessUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(DecoySpikesUpgrade) });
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

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.sedationExplosionCloudOnDie = true;
            trap.sedationDuration = 20f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 400) };
        }
    }
}
