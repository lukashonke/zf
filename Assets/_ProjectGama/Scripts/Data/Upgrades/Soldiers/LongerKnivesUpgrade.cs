using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers
{
    public class LongerKnivesUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "LongerKnivesUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.meleeDistance = 0.85f; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new LongerKnivesUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }
    }
}
