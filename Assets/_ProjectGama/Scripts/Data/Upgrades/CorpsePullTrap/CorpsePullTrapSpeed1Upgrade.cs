using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap
{
    public sealed class CorpsePullTrapSpeed1Upgrade : Upgrade
    {
        public CorpsePullTrapSpeed1Upgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(CorpsePullTrapCapacity1Upgrade) });
        }

        public override string GetName()
        {
            return "Pull Speed";
        }

        public override string GetShortDescription()
        {
            return "pull speed +50%";
        }

        public override string GetLongDescription()
        {
            return "pull speed +50%";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.CorpsePullTrap) ch;

            trap.drainSpeed += .5f;
            trap.reloadTrapSpeed -= 0.5f;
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
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 100) };
        }
    }
}
