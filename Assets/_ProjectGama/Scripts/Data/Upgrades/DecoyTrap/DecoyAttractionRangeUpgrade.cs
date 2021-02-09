using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.DecoyTrap
{
    /*public sealed class DecoyAttractionRangeUpgrade : Upgrade
    {
        public DecoyAttractionRangeUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(DecoyHp2Upgrade), typeof(DecoyHp4Upgrade),  },
                new Type[] { typeof(DecoyHappinessUpgrade), typeof(DecoySpikesUpgrade) } });
        }

        public override string GetName()
        {
            return "Incense Sticks";
        }

        public override string GetShortDescription()
        {
            return "attracts enemies even if they can't see this trap";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.DecoyTrap) ch;

            trap.generateHate = true;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            throw new NotImplementedException();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[0];
        }
    }*/
}
