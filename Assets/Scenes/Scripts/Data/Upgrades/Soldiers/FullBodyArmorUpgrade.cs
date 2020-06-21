using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class FullBodyArmorUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "FullBodyArmorUpgrade";
        }

        public override string GetDescription()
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

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new FullBodyArmorUpgrade();
        }

        public override int GetCost()
        {
            return 500;
        }

        public override Type[] GetConditionUpgrades()
        {
            return new[] {typeof(BodyArmorUpgrade)};
        }
    }
}
