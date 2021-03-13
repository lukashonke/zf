using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap
{
    public sealed class CorpsePullTrapCapacity1Upgrade : Upgrade
    {
        public CorpsePullTrapCapacity1Upgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(CorpsePullTrapSpeed1Upgrade) });
        }

        public override string GetName()
        {
            return "Corpse Capacity x2";
        }

        public override string GetShortDescription()
        {
            return "TODO";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.CorpsePullTrap) ch;

            trap.deadBodiesCapacity *= 2;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 100) };
        }
    }
}
