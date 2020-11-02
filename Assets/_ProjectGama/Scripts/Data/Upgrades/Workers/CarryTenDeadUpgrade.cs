using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Workers
{
    public class CarryTenDeadUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Add 5 dead zombie carry capacity";
        }

        public override string GetDescription()
        {
            return "Can carry 10 dead zombies.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Worker) ch;

            trap.maximumCarry = 10; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new CarryTenDeadUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return base.GetConditionUpgrades();
        }
    }
}
