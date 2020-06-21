using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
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

        public override int GetCost()
        {
            return 500;
        }
    }
}
