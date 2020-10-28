using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Upgrades.Soldiers
{
    public class BodyArmorUpgrade : Upgrade
    {
        public override string GetName()
        {
            return "BodyArmorUpgrade";
        }

        public override string GetDescription()
        {
            return "TODO";
        }

        public override void Apply(Character ch)
        {
            var soldier = (Soldier) ch;

            soldier.maxHp = 50; // store previous val
            soldier.hp = soldier.maxHp;
        }

        public override void Revert(Character ch)
        {
            
        }

        public override Upgrade Clone()
        {
            return new BodyArmorUpgrade();
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Money, 500), };
        }
    }
}
