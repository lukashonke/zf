using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Workers
{
    public class CarryThreeDeadUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Add 1 dead zombie carry capacity";
        }

        public override string GetDescription()
        {
            return "Can carry 3 dead zombies.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Worker) ch;

            trap.maximumCarry = 3; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new CarryThreeDeadUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(CarryTenDeadUpgrade)};
        }
    }
}
