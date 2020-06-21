using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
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

            soldier.meleeCriticalHitChance = 900970; // store previous val
            soldier.meleeAttackInterval = 4f;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new ExpertMeleeTrainingUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(MeleeTrainingUpgrade)};
        }
    }
}
