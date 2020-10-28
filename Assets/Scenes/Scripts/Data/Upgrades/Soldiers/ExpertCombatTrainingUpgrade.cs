using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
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
