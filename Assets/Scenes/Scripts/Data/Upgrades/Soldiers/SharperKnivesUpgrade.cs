using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class SharperKnivesUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "SharperKnivesUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.meleeDamage = 20; // store previous val
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new SharperKnivesUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }
    }
}
