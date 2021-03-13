using System;
using Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.CorpsePullTrap
{
    public sealed class CorpsePullTrapEmptingUpgrade : Upgrade
    {
        public CorpsePullTrapEmptingUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(CorpsePullTrapCapacity1Upgrade) });
        }

        public override string GetName()
        {
            return "Automatic Emptying";
        }

        public override string GetShortDescription()
        {
            return "collected corpses are automatically moved to the main storage";
        }

        public override string GetLongDescription()
        {
            return "collected corpses are automatically moved to the main storage";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.CorpsePullTrap) ch;

            trap.teleportCorpsesToMainStorage = true;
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
