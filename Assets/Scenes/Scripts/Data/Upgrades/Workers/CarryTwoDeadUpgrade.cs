using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Workers
{
    public class CarryTwoDeadUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "Add 1 dead zombie carry capacity";
        }

        public override string GetDescription()
        {
            return "Can carry 2 dead zombies.";
        }

        public override void Apply(Character ch)
        {
            var trap = (Worker) ch;

            trap.maximumCarryDeadBody = 2; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new CarryTwoDeadUpgrade();
        }

        public override int GetCost()
        {
            return 1000;
        }

        public override Type[] GetConditionUpgrades()
        {
            return base.GetConditionUpgrades();
        }
    }
}
