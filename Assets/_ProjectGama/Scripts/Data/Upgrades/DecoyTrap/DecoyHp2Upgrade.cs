using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    public sealed class DecoyHp2Upgrade : Upgrade
    {
        public DecoyHp2Upgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(DecoySpikesUpgrade) });
        }

        public override string GetName()
        {
            return "Health x2";
        }

        public override string GetShortDescription()
        {
            return "HP +100%";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.maxHp *= 2;
            trap.hp = trap.maxHp;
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
