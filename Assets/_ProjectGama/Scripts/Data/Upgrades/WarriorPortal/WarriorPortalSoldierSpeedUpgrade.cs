using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data.Upgrades.ArrowTrap;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;

namespace Assets._ProjectGama.Scripts.Data.Upgrades.WarriorPortal
{
    public sealed class WarriorPortalSoldierSpeedUpgrade : Upgrade
    {
        public WarriorPortalSoldierSpeedUpgrade()
        {
        }

        public override string GetName()
        {
            return "Soldier Speed +10%";
        }

        public override string GetShortDescription()
        {
            return "TODO";
        }

        public override string GetLongDescription()
        {
            return "TODO";
        }

        public override void Apply(Entity ch)
        {
            if (ch is Soldier soldier)
            {
                soldier.RecalculateMovementSpeed();
            }
        }

        public override UpgradeBranch GetUpgradeBranch()
        {
            return UpgradeBranch.Branch1;
        }

        public override int GetUpgradeIndex()
        {
            return 0;
        }

        public override bool OnApplyUpgradeCloseContextMenu()
        {
            return true;
        }

        public override ItemCost[] GetResourceCost()
        {
            return new ItemCost[] { new ItemCost(GameResource.Wood, 5) };
        }

        public override bool IsGlobal()
        {
            return true;
        }
    }
}
