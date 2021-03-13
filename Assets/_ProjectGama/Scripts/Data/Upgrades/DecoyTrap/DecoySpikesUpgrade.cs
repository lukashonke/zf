using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    public sealed class DecoySpikesUpgrade : Upgrade
    {
        public DecoySpikesUpgrade()
        {
            SetDisjunctiveUpgrades(new Type[] { typeof(DecoyHp2Upgrade) });
        }

        public override string GetName()
        {
            return "Reflect Damage";
        }

        public override string GetShortDescription()
        {
            return "20% of received melee damage is reflected back";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.meleeReflectDamageMul += 0.2f;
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
