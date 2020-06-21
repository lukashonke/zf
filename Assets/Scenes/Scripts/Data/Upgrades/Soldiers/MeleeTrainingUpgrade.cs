using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class MeleeTrainingUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "MeleeTrainingUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.meleeCriticalHitChance = 900; // store previous val
            soldier.meleeAttackInterval = 5f;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new MeleeTrainingUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }
    }
}
