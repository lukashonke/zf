using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    public sealed class DecoySpikesUpgrade : Upgrade
    {
        public DecoySpikesUpgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(DecoyHappinessUpgrade) });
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

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.meleeReflectDamageMul += 0.2f;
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
