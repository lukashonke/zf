using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class ExpertMindTrainingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "ExpertMindTrainingUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.panicChancePerSingleZombie = 2; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new ExpertMindTrainingUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(MindTrainingUpgrade)};
        }
    }
}
