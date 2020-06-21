using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class AmmoBackpackUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "AmmoBackpackUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            var toAdd = (int) (soldier.totalAmmoCapacity * 1.5);
            soldier.totalAmmoCapacity += toAdd;
            soldier.currentAmmoCapacity += toAdd;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new AmmoBackpackUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }
    }
}
