using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.KaboomTrap
{
    /*public sealed class KaboomAttractionRangeUpgrade : Upgrade
    {
        public KaboomAttractionRangeUpgrade()
        {
            SetConditionUpgrades(new List<Type[]> { new Type[] { typeof(KaboomHp2Upgrade), typeof(KaboomHp4Upgrade),  },
                new Type[] { typeof(KaboomStunUpgrade), typeof(KaboomPiercingUpgrade) } });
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
