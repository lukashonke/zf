using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps
{
    public class HeightStabilisatorUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Height Calibration";
        }

        public override string GetDescription()
        {
            return "critical chance increased from 10% to 20%";
        }

        public override void Apply(Character ch)
        {
            var trap = (Mono.Entities.Traps.ArrowTrap) ch;

            trap.primaryCriticalHitChance = 200;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new HeightStabilisatorUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 2000), };
        }
    }
}
