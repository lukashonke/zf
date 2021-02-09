using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.Soldiers
{
    /*public class FullBodyArmorUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "FullBodyArmorUpgrade";
        }

        public override string GetShortDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.maxHp = 100; // store previous val
            soldier.moveSpeed = 0.8f;
            soldier.hp = soldier.maxHp;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            throw new NotImplementedException();
        }

        public override Upgrade Clone()
        {
            return new FullBodyArmorUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }
    }*/
}
