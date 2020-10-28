using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    [Obsolete]
    public class PiercingArrowsUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Arrow penetrate multiple targets";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.arrowPierceChance = 500;
            trap.arrowPierceMaxCount = 2;
            trap.arrowPierceChanceDecreaseWhenPenetrated = 0;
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
    }
}
