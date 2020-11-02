using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers
{
    public class ExpertMeleeTrainingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "ExpertMeleeTrainingUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            //soldier.meleeCriticalHitChance = 900; // store previous val
            //soldier.meleeAttackInterval = 4f;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new ExpertMeleeTrainingUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(MeleeTrainingUpgrade)};
        }
    }
}
