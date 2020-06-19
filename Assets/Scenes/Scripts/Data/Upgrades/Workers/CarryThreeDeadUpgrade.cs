using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Workers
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

            trap.maximumCarryDeadBody = 3; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new CarryThreeDeadUpgrade();
        }

        public override int GetCost()
        {
            return 1000;
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(CarryTwoDeadUpgrade)};
        }
    }
}
