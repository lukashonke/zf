using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.GunTrap;
using Assets._ProjectGama.Scripts.Data.Upgrades.ShipCannonTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap
{
    public sealed class ShipCannonTrapReloadSpeed2Upgrade : Upgrade
    {
        public ShipCannonTrapReloadSpeed2Upgrade()
        {
            SetConditionUpgrades(new Type[] { typeof(ShipCannonTrapReloadSpeed1Upgrade )});
        }

        public override string GetName()
        {
            return "Reload Speed II";
        }

        public override string GetShortDescription()
        {
            return "increases reload speed by 60%";
        }

        public override string GetLongDescription()
        {
            return "increases reload speed by 60%";
        }

        public override void Apply(Entity ch)
        {
            var trap = (ShootingTrap) ch;

            trap.reloadTrapSpeed -= 0.45f;
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch2;
        }

        public override int GetUpgradeIndex()
        {
            return 1;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 100), new ItemCost(GameResource.DemonEssence, 400) };
        }
    }
}
