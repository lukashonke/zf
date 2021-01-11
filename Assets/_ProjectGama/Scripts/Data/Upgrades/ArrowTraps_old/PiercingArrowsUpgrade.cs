using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTraps
{
    /*[Obsolete]
    public class PiercingArrowsUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Arrow penetrate multiple targets";
        }

        public override string GetShortDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (ArrowTrap) ch;

            trap.projectilePierceChance = 500;
            trap.projectilePierceMaxCount = 2;
            trap.projectilePierceChanceDecreaseWhenPenetrated = 0;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new PiercingArrowsUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 2000), };
        }
    }*/
}
