using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers
{
    public class ExpertCombatTrainingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "ExpertCombatTrainingUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            //soldier.baseAccuracy += 50;
            //soldier.baseCriticalRate += 50; // TODO
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new ExpertCombatTrainingUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(CombatTrainingUpgrade)};
        }
    }
}
