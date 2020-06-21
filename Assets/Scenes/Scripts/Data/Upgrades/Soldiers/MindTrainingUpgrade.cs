using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class MindTrainingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "MindTrainingUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.panicChancePerSingleZombie = 5; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new MindTrainingUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }
    }
}
